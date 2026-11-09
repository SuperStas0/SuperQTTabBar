using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;

class Patcher
{
    ModuleDefinition src;
    ModuleDefinition dst;
    Dictionary<TypeDefinition, TypeDefinition> tmap = new Dictionary<TypeDefinition, TypeDefinition>();
    Dictionary<MethodDefinition, MethodDefinition> mmap = new Dictionary<MethodDefinition, MethodDefinition>();
    Dictionary<FieldDefinition, FieldDefinition> fmap = new Dictionary<FieldDefinition, FieldDefinition>();

    static int Main(string[] args)
    {
        if (args.Length < 3)
        {
            Console.Error.WriteLine("usage: Patcher <original.dll> <built.dll> <output.dll> [reference dir]");
            return 2;
        }
        try
        {
            new Patcher().Run(args[0], args[1], args[2], args.Length > 3 ? args[3] : null);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("FAILED: " + ex);
            return 1;
        }
    }

    void Run(string origPath, string builtPath, string outPath, string refDir)
    {
        ReaderParameters rp = new ReaderParameters();
        rp.ReadingMode = ReadingMode.Immediate;
        DefaultAssemblyResolver resolver = new DefaultAssemblyResolver();
        if (refDir != null)
        {
            resolver.AddSearchDirectory(refDir);
        }
        rp.AssemblyResolver = resolver;
        dst = ModuleDefinition.ReadModule(origPath, rp);
        src = ModuleDefinition.ReadModule(builtPath, rp);

        List<TypeDefinition> roots = new List<TypeDefinition>();
        foreach (TypeDefinition t in src.Types)
        {
            if (t.FullName == "QTTabBarLib.TabColorRules" || t.FullName == "QTTabBarLib.TabColorRulesForm")
            {
                roots.Add(t);
            }
        }
        if (roots.Count != 2)
        {
            throw new Exception("color rule types not found in built dll");
        }
        foreach (TypeDefinition t in roots)
        {
            if (dst.GetType(t.FullName) != null)
            {
                throw new Exception("type already exists in original: " + t.FullName);
            }
            CloneShell(t, null);
        }
        foreach (KeyValuePair<TypeDefinition, TypeDefinition> p in tmap.ToList())
        {
            CloneMembers(p.Key, p.Value);
        }
        foreach (KeyValuePair<MethodDefinition, MethodDefinition> p in mmap.ToList())
        {
            if (p.Key.HasBody)
            {
                CopyBody(p.Key, p.Value);
            }
        }
        foreach (KeyValuePair<TypeDefinition, TypeDefinition> p in tmap.ToList())
        {
            CopyAttributes(p.Key, p.Value);
            foreach (FieldDefinition f in p.Key.Fields)
            {
                CopyAttributes(f, fmap[f]);
            }
            foreach (MethodDefinition m in p.Key.Methods)
            {
                CopyAttributes(m, mmap[m]);
                for (int i = 0; i < m.Parameters.Count; i++)
                {
                    CopyAttributes(m.Parameters[i], mmap[m].Parameters[i]);
                }
            }
        }

        PatchOnMouseDown();
        PatchDrawTab();

        dst.Attributes &= ~ModuleAttributes.StrongNameSigned;
        dst.Write(outPath);
        Console.WriteLine("written " + outPath);
    }

    void CloneShell(TypeDefinition s, TypeDefinition parent)
    {
        TypeDefinition n = new TypeDefinition(s.Namespace, s.Name, s.Attributes);
        tmap[s] = n;
        if (parent == null)
        {
            dst.Types.Add(n);
        }
        else
        {
            parent.NestedTypes.Add(n);
        }
        foreach (TypeDefinition nt in s.NestedTypes)
        {
            CloneShell(nt, n);
        }
    }

    void CloneMembers(TypeDefinition s, TypeDefinition n)
    {
        if (s.HasGenericParameters)
        {
            throw new Exception("generic type not supported: " + s.FullName);
        }
        if (s.BaseType != null)
        {
            n.BaseType = IT(s.BaseType);
        }
        foreach (InterfaceImplementation ii in s.Interfaces)
        {
            n.Interfaces.Add(new InterfaceImplementation(IT(ii.InterfaceType)));
        }
        if (s.HasLayoutInfo)
        {
            n.PackingSize = s.PackingSize;
            n.ClassSize = s.ClassSize;
        }
        foreach (FieldDefinition f in s.Fields)
        {
            FieldDefinition nf = new FieldDefinition(f.Name, f.Attributes, IT(f.FieldType));
            if (f.HasConstant)
            {
                nf.Constant = f.Constant;
            }
            if (f.InitialValue != null && f.InitialValue.Length > 0)
            {
                throw new Exception("field data not supported: " + f.FullName);
            }
            if (f.HasLayoutInfo && f.Offset >= 0)
            {
                nf.Offset = f.Offset;
            }
            n.Fields.Add(nf);
            fmap[f] = nf;
        }
        foreach (MethodDefinition m in s.Methods)
        {
            if (m.HasGenericParameters || m.HasOverrides || m.HasPInvokeInfo)
            {
                throw new Exception("unsupported method: " + m.FullName);
            }
            MethodDefinition nm = new MethodDefinition(m.Name, m.Attributes, dst.TypeSystem.Void);
            nm.ImplAttributes = m.ImplAttributes;
            nm.SemanticsAttributes = m.SemanticsAttributes;
            nm.HasThis = m.HasThis;
            nm.ExplicitThis = m.ExplicitThis;
            nm.CallingConvention = m.CallingConvention;
            nm.ReturnType = IT(m.ReturnType);
            foreach (ParameterDefinition p in m.Parameters)
            {
                ParameterDefinition np = new ParameterDefinition(p.Name, p.Attributes, IT(p.ParameterType));
                if (p.HasConstant)
                {
                    np.Constant = p.Constant;
                }
                nm.Parameters.Add(np);
            }
            n.Methods.Add(nm);
            mmap[m] = nm;
        }
        foreach (PropertyDefinition p in s.Properties)
        {
            PropertyDefinition np = new PropertyDefinition(p.Name, p.Attributes, IT(p.PropertyType));
            np.HasThis = p.HasThis;
            if (p.GetMethod != null)
            {
                np.GetMethod = mmap[p.GetMethod];
            }
            if (p.SetMethod != null)
            {
                np.SetMethod = mmap[p.SetMethod];
            }
            foreach (ParameterDefinition pp in p.Parameters)
            {
                np.Parameters.Add(new ParameterDefinition(pp.Name, pp.Attributes, IT(pp.ParameterType)));
            }
            n.Properties.Add(np);
            CopyAttributes(p, np);
        }
        foreach (EventDefinition e in s.Events)
        {
            EventDefinition ne = new EventDefinition(e.Name, e.Attributes, IT(e.EventType));
            if (e.AddMethod != null)
            {
                ne.AddMethod = mmap[e.AddMethod];
            }
            if (e.RemoveMethod != null)
            {
                ne.RemoveMethod = mmap[e.RemoveMethod];
            }
            if (e.InvokeMethod != null)
            {
                ne.InvokeMethod = mmap[e.InvokeMethod];
            }
            n.Events.Add(ne);
            CopyAttributes(e, ne);
        }
    }

    void CopyAttributes(ICustomAttributeProvider s, ICustomAttributeProvider d)
    {
        if (!s.HasCustomAttributes)
        {
            return;
        }
        foreach (CustomAttribute ca in s.CustomAttributes)
        {
            CustomAttribute n = new CustomAttribute(IM(ca.Constructor));
            foreach (CustomAttributeArgument a in ca.ConstructorArguments)
            {
                n.ConstructorArguments.Add(MapArg(a));
            }
            foreach (CustomAttributeNamedArgument a in ca.Fields)
            {
                n.Fields.Add(new CustomAttributeNamedArgument(a.Name, MapArg(a.Argument)));
            }
            foreach (CustomAttributeNamedArgument a in ca.Properties)
            {
                n.Properties.Add(new CustomAttributeNamedArgument(a.Name, MapArg(a.Argument)));
            }
            d.CustomAttributes.Add(n);
        }
    }

    CustomAttributeArgument MapArg(CustomAttributeArgument a)
    {
        return new CustomAttributeArgument(IT(a.Type), MapArgValue(a.Value));
    }

    object MapArgValue(object v)
    {
        if (v is TypeReference)
        {
            return IT((TypeReference)v);
        }
        if (v is CustomAttributeArgument)
        {
            return MapArg((CustomAttributeArgument)v);
        }
        CustomAttributeArgument[] arr = v as CustomAttributeArgument[];
        if (arr != null)
        {
            return arr.Select(x => MapArg(x)).ToArray();
        }
        return v;
    }

    TypeDefinition MapDef(TypeDefinition t)
    {
        TypeDefinition n;
        if (tmap.TryGetValue(t, out n))
        {
            return n;
        }
        TypeDefinition d = dst.GetType(t.FullName);
        if (d == null)
        {
            throw new Exception("type missing in original: " + t.FullName);
        }
        return d;
    }

    bool Own(TypeReference t)
    {
        TypeDefinition d = t as TypeDefinition;
        return d != null && d.Module == src;
    }

    GenericParameter NewGP(int position, GenericParameterType type)
    {
        IGenericParameterProvider owner;
        if (type == GenericParameterType.Type)
        {
            owner = new TypeReference(string.Empty, "Owner", dst, dst.TypeSystem.CoreLibrary);
        }
        else
        {
            owner = new MethodReference("Owner", dst.TypeSystem.Void);
        }
        GenericParameter result = null;
        for (int i = 0; i <= position; i++)
        {
            result = new GenericParameter("T" + i, owner);
            owner.GenericParameters.Add(result);
        }
        return result;
    }

    TypeReference IT(TypeReference t)
    {
        if (t == null)
        {
            return null;
        }
        GenericParameter gp = t as GenericParameter;
        if (gp != null)
        {
            return NewGP(gp.Position, gp.Type);
        }
        ArrayType at = t as ArrayType;
        if (at != null)
        {
            ArrayType na = new ArrayType(IT(at.ElementType), at.Rank);
            if (!at.IsVector)
            {
                for (int i = 0; i < at.Rank; i++)
                {
                    na.Dimensions[i] = at.Dimensions[i];
                }
            }
            return na;
        }
        ByReferenceType br = t as ByReferenceType;
        if (br != null)
        {
            return new ByReferenceType(IT(br.ElementType));
        }
        PointerType pt = t as PointerType;
        if (pt != null)
        {
            return new PointerType(IT(pt.ElementType));
        }
        PinnedType pin = t as PinnedType;
        if (pin != null)
        {
            return new PinnedType(IT(pin.ElementType));
        }
        RequiredModifierType rm = t as RequiredModifierType;
        if (rm != null)
        {
            return new RequiredModifierType(IT(rm.ModifierType), IT(rm.ElementType));
        }
        OptionalModifierType om = t as OptionalModifierType;
        if (om != null)
        {
            return new OptionalModifierType(IT(om.ModifierType), IT(om.ElementType));
        }
        GenericInstanceType git = t as GenericInstanceType;
        if (git != null)
        {
            GenericInstanceType ng = new GenericInstanceType(IT(git.ElementType));
            foreach (TypeReference a in git.GenericArguments)
            {
                ng.GenericArguments.Add(IT(a));
            }
            return ng;
        }
        if (Own(t))
        {
            return MapDef((TypeDefinition)t);
        }
        if (t.Scope == src)
        {
            throw new Exception("unresolved own type reference: " + t.FullName);
        }
        return dst.ImportReference(t);
    }

    static string Sig(MethodReference m)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(m.ReturnType.FullName).Append(' ').Append(m.Name).Append('(');
        for (int i = 0; i < m.Parameters.Count; i++)
        {
            if (i > 0)
            {
                sb.Append(',');
            }
            sb.Append(m.Parameters[i].ParameterType.FullName);
        }
        sb.Append(')');
        return sb.ToString();
    }

    MethodReference IM(MethodReference mr)
    {
        GenericInstanceMethod gim = mr as GenericInstanceMethod;
        if (gim != null)
        {
            GenericInstanceMethod ng = new GenericInstanceMethod(IM(gim.ElementMethod));
            foreach (TypeReference a in gim.GenericArguments)
            {
                ng.GenericArguments.Add(IT(a));
            }
            return ng;
        }
        MethodDefinition md = mr as MethodDefinition;
        if (md != null && md.Module == src)
        {
            MethodDefinition mapped;
            if (mmap.TryGetValue(md, out mapped))
            {
                return mapped;
            }
            TypeDefinition owner = MapDef(md.DeclaringType);
            string sig = Sig(md);
            foreach (MethodDefinition c in owner.Methods)
            {
                if (Sig(c) == sig)
                {
                    return c;
                }
            }
            throw new Exception("method missing in original: " + md.FullName);
        }
        MethodReference n = new MethodReference(mr.Name, IT(mr.ReturnType), IT(mr.DeclaringType));
        n.HasThis = mr.HasThis;
        n.ExplicitThis = mr.ExplicitThis;
        n.CallingConvention = mr.CallingConvention;
        foreach (GenericParameter g in mr.GenericParameters)
        {
            n.GenericParameters.Add(new GenericParameter(g.Name, n));
        }
        foreach (ParameterDefinition p in mr.Parameters)
        {
            n.Parameters.Add(new ParameterDefinition(IT(p.ParameterType)));
        }
        return n;
    }

    FieldReference IF(FieldReference fr)
    {
        FieldDefinition fd = fr as FieldDefinition;
        if (fd != null && fd.Module == src)
        {
            FieldDefinition mapped;
            if (fmap.TryGetValue(fd, out mapped))
            {
                return mapped;
            }
            TypeDefinition owner = MapDef(fd.DeclaringType);
            foreach (FieldDefinition c in owner.Fields)
            {
                if (c.Name == fd.Name && c.FieldType.FullName == fd.FieldType.FullName)
                {
                    return c;
                }
            }
            throw new Exception("field missing in original: " + fd.FullName);
        }
        return new FieldReference(fr.Name, IT(fr.FieldType), IT(fr.DeclaringType));
    }

    delegate VariableDefinition VarMap(VariableDefinition v);

    object MapOperand(object op, Dictionary<Instruction, Instruction> imap, VarMap vmap, MethodBody sb, MethodBody db, MethodDefinition dm)
    {
        if (op == null)
        {
            return null;
        }
        TypeReference t = op as TypeReference;
        if (t != null)
        {
            return IT(t);
        }
        MethodReference m = op as MethodReference;
        if (m != null)
        {
            return IM(m);
        }
        FieldReference f = op as FieldReference;
        if (f != null)
        {
            return IF(f);
        }
        Instruction ins = op as Instruction;
        if (ins != null)
        {
            return imap[ins];
        }
        Instruction[] arr = op as Instruction[];
        if (arr != null)
        {
            return arr.Select(x => imap[x]).ToArray();
        }
        VariableDefinition v = op as VariableDefinition;
        if (v != null)
        {
            return vmap(v);
        }
        ParameterDefinition p = op as ParameterDefinition;
        if (p != null)
        {
            if (p == sb.ThisParameter)
            {
                return db.ThisParameter;
            }
            return dm.Parameters[p.Index];
        }
        if (op is CallSite)
        {
            throw new Exception("callsite not supported");
        }
        return op;
    }

    static Instruction Blank(Instruction s)
    {
        Instruction n = Instruction.Create(OpCodes.Nop);
        n.OpCode = s.OpCode;
        return n;
    }

    void CopyBody(MethodDefinition s, MethodDefinition d)
    {
        MethodBody sb = s.Body;
        MethodBody db = d.Body;
        db.InitLocals = sb.InitLocals;
        Dictionary<VariableDefinition, VariableDefinition> vm = new Dictionary<VariableDefinition, VariableDefinition>();
        foreach (VariableDefinition v in sb.Variables)
        {
            VariableDefinition nv = new VariableDefinition(IT(v.VariableType));
            db.Variables.Add(nv);
            vm[v] = nv;
        }
        Dictionary<Instruction, Instruction> imap = new Dictionary<Instruction, Instruction>();
        foreach (Instruction i in sb.Instructions)
        {
            imap[i] = Blank(i);
        }
        foreach (Instruction i in sb.Instructions)
        {
            Instruction ni = imap[i];
            ni.Operand = MapOperand(i.Operand, imap, v => vm[v], sb, db, d);
            db.Instructions.Add(ni);
        }
        foreach (ExceptionHandler h in sb.ExceptionHandlers)
        {
            ExceptionHandler nh = new ExceptionHandler(h.HandlerType);
            nh.TryStart = imap[h.TryStart];
            nh.TryEnd = h.TryEnd == null ? null : imap[h.TryEnd];
            nh.HandlerStart = h.HandlerStart == null ? null : imap[h.HandlerStart];
            nh.HandlerEnd = h.HandlerEnd == null ? null : imap[h.HandlerEnd];
            nh.FilterStart = h.FilterStart == null ? null : imap[h.FilterStart];
            nh.CatchType = h.CatchType == null ? null : IT(h.CatchType);
            db.ExceptionHandlers.Add(nh);
        }
    }

    static MethodDefinition Find(ModuleDefinition m, string type, string name)
    {
        TypeDefinition t = m.GetType(type);
        MethodDefinition[] r = t.Methods.Where(x => x.Name == name).ToArray();
        if (r.Length != 1)
        {
            throw new Exception("expected one " + type + "::" + name + " but found " + r.Length);
        }
        return r[0];
    }

    static OpCode Long(OpCode c)
    {
        switch (c.Code)
        {
            case Code.Br_S: return OpCodes.Br;
            case Code.Brfalse_S: return OpCodes.Brfalse;
            case Code.Brtrue_S: return OpCodes.Brtrue;
            case Code.Beq_S: return OpCodes.Beq;
            case Code.Bge_S: return OpCodes.Bge;
            case Code.Bgt_S: return OpCodes.Bgt;
            case Code.Ble_S: return OpCodes.Ble;
            case Code.Blt_S: return OpCodes.Blt;
            case Code.Bne_Un_S: return OpCodes.Bne_Un;
            case Code.Bge_Un_S: return OpCodes.Bge_Un;
            case Code.Bgt_Un_S: return OpCodes.Bgt_Un;
            case Code.Ble_Un_S: return OpCodes.Ble_Un;
            case Code.Blt_Un_S: return OpCodes.Blt_Un;
            case Code.Leave_S: return OpCodes.Leave;
        }
        return c;
    }

    static void ExpandBranches(MethodBody b)
    {
        foreach (Instruction i in b.Instructions)
        {
            i.OpCode = Long(i.OpCode);
        }
    }

    VariableDefinition SameLocal(MethodBody db, VariableDefinition v, VariableDefinition extra, int extraIndex)
    {
        if (v.Index == extraIndex)
        {
            return extra;
        }
        VariableDefinition o = db.Variables[v.Index];
        if (o.VariableType.FullName != v.VariableType.FullName)
        {
            throw new Exception("local " + v.Index + " type mismatch: " + o.VariableType.FullName + " vs " + v.VariableType.FullName);
        }
        return o;
    }

    List<Instruction> Transplant(MethodDefinition sm, int lo, int hi, MethodDefinition dm, Dictionary<Instruction, Instruction> outside, VariableDefinition extra, int extraIndex)
    {
        Dictionary<Instruction, Instruction> imap = new Dictionary<Instruction, Instruction>(outside);
        List<Instruction> made = new List<Instruction>();
        for (int k = lo; k <= hi; k++)
        {
            Instruction n = Blank(sm.Body.Instructions[k]);
            imap[sm.Body.Instructions[k]] = n;
            made.Add(n);
        }
        for (int k = lo; k <= hi; k++)
        {
            Instruction n = imap[sm.Body.Instructions[k]];
            n.Operand = MapOperand(sm.Body.Instructions[k].Operand, imap, v => SameLocal(dm.Body, v, extra, extraIndex), sm.Body, dm.Body, dm);
        }
        return made;
    }

    void PatchOnMouseDown()
    {
        MethodDefinition sm = Find(src, "QTTabBarLib.QTabControl", "OnMouseDown");
        MethodDefinition dm = Find(dst, "QTTabBarLib.QTabControl", "OnMouseDown");
        Collection<Instruction> si = sm.Body.Instructions;
        int end = -1;
        for (int k = 0; k < si.Count; k++)
        {
            if (si[k].OpCode.Code == Code.Ret)
            {
                end = k;
                break;
            }
        }
        if (end < 0 || si[end - 1].ToString().IndexOf("TabColorRulesForm::ShowEditor") < 0)
        {
            throw new Exception("unexpected OnMouseDown patch shape");
        }
        Instruction first = dm.Body.Instructions[0];
        Dictionary<Instruction, Instruction> outside = new Dictionary<Instruction, Instruction>();
        outside[si[end + 1]] = first;
        List<Instruction> made = Transplant(sm, 0, end, dm, outside, null, -1);
        ILProcessor il = dm.Body.GetILProcessor();
        foreach (Instruction n in made)
        {
            il.InsertBefore(first, n);
        }
        ExpandBranches(dm.Body);
    }

    void PatchDrawTab()
    {
        MethodDefinition sm = Find(src, "QTTabBarLib.QTabControl", "DrawTab");
        MethodDefinition dm = Find(dst, "QTTabBarLib.QTabControl", "DrawTab");
        Collection<Instruction> oi = dm.Body.Instructions;
        int hit = -1;
        int hits = 0;
        for (int k = 0; k + 4 < oi.Count; k++)
        {
            if (oi[k].OpCode.Code == Code.Ldsfld && oi[k].Operand.ToString().EndsWith("Scts::TabGroupColor")
                && oi[k + 1].OpCode.Code == Code.Call && oi[k + 1].Operand.ToString().Contains("Config::Get(")
                && oi[k + 2].OpCode.Code == Code.Ldc_I4_2
                && oi[k + 3].OpCode.Code == Code.Clt
                && (oi[k + 4].OpCode.Code == Code.Stloc || oi[k + 4].OpCode.Code == Code.Stloc_S))
            {
                hit = k;
                hits++;
            }
        }
        if (hits != 1)
        {
            throw new Exception("DrawTab anchor matches: " + hits);
        }
        Instruction cont = oi[hit + 5];
        List<Instruction> jumps = oi.Where(x => x.Operand == (object)cont).ToList();
        if (jumps.Count != 2)
        {
            throw new Exception("DrawTab expected 2 branches to continuation, found " + jumps.Count);
        }
        if (jumps[0].Previous.Operand.ToString().IndexOf("QTabItem::get_Group()") < 0 || jumps[1].Previous.Operand.ToString().IndexOf("GroupItemInfo::get_HasValidColor()") < 0)
        {
            throw new Exception("DrawTab branch shape unexpected");
        }

        Collection<Instruction> si = sm.Body.Instructions;
        int lo = -1;
        int hi = -1;
        for (int k = 0; k + 1 < si.Count; k++)
        {
            if (si[k + 1].OpCode.Code == Code.Callvirt && si[k + 1].Operand.ToString().IndexOf("QTabItem::get_CurrentPath()") >= 0
                && si[k + 2].Operand != null && si[k + 2].Operand.ToString().IndexOf("TabColorRules::GetColor") >= 0)
            {
                lo = k;
                break;
            }
        }
        if (lo < 0)
        {
            throw new Exception("built DrawTab patch not found");
        }
        for (int k = lo; k < si.Count; k++)
        {
            if (si[k].OpCode.Code == Code.Call && si[k].Operand.ToString().IndexOf("Graphic::DrawGroupColor") >= 0)
            {
                hi = k;
                break;
            }
        }
        if (hi < 0)
        {
            throw new Exception("built DrawTab patch end not found");
        }

        int extraIndex = -1;
        for (int k = lo; k <= hi; k++)
        {
            if (si[k].OpCode.Code == Code.Stloc || si[k].OpCode.Code == Code.Stloc_S)
            {
                extraIndex = ((VariableDefinition)si[k].Operand).Index;
                break;
            }
        }
        if (extraIndex < 0)
        {
            throw new Exception("built DrawTab patch local not found");
        }
        VariableDefinition extra = new VariableDefinition(dst.TypeSystem.Int32);
        dm.Body.Variables.Add(extra);
        Dictionary<Instruction, Instruction> outside = new Dictionary<Instruction, Instruction>();
        outside[si[hi + 1]] = cont;
        List<Instruction> made = Transplant(sm, lo, hi, dm, outside, extra, extraIndex);

        ILProcessor il = dm.Body.GetILProcessor();
        il.InsertBefore(cont, Instruction.Create(OpCodes.Br, cont));
        foreach (Instruction n in made)
        {
            il.InsertBefore(cont, n);
        }
        foreach (Instruction j in jumps)
        {
            j.Operand = made[0];
        }
        ExpandBranches(dm.Body);
    }
}
