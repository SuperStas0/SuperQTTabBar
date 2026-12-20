using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Mono.Cecil;
using Mono.Cecil.Cil;

class Patcher
{
    ModuleDefinition src;
    ModuleDefinition dst;
    Dictionary<TypeDefinition, TypeDefinition> tmap = new Dictionary<TypeDefinition, TypeDefinition>();
    Dictionary<MethodDefinition, MethodDefinition> mmap = new Dictionary<MethodDefinition, MethodDefinition>();
    Dictionary<FieldDefinition, FieldDefinition> fmap = new Dictionary<FieldDefinition, FieldDefinition>();
    static string[] rootNames = new string[] { "QTTabBarLib.SuperGroups", "QTTabBarLib.SuperGroupsForm", "QTTabBarLib.WindowMerger", "QTTabBarLib.LaunchFilter", "QTTabBarLib.DialogSizer", "QTTabBarLib.SessionKeeper", "QTTabBarLib.MaximizeGuard", "QTTabBarLib.FastPath" };

    static int Main(string[] args)
    {
        if (args.Length < 3)
        {
            Console.Error.WriteLine("usage: Patcher <original.dll> <built.dll> <output.dll> [reference dir]");
            return 2;
        }
        try
        {
            new Patcher().run(args[0], args[1], args[2], args.Length > 3 ? args[3] : null);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("FAILED: " + ex);
            return 1;
        }
    }

    void run(string origPath, string builtPath, string outPath, string refDir)
    {
        var rp = new ReaderParameters();
        rp.ReadingMode = ReadingMode.Immediate;
        var resolver = new DefaultAssemblyResolver();
        if (refDir != null)
        {
            resolver.AddSearchDirectory(refDir);
        }
        rp.AssemblyResolver = resolver;
        dst = ModuleDefinition.ReadModule(origPath, rp);
        src = ModuleDefinition.ReadModule(builtPath, rp);

        var roots = new List<TypeDefinition>();
        foreach (var t in src.Types)
        {
            if (rootNames.Contains(t.FullName))
            {
                roots.Add(t);
            }
        }
        if (roots.Count != rootNames.Length)
        {
            throw new Exception("patch types not found in built dll");
        }
        foreach (var t in roots)
        {
            if (dst.GetType(t.FullName) != null)
            {
                throw new Exception("type already exists in original: " + t.FullName);
            }
            cloneShell(t, null);
        }
        foreach (var p in tmap.ToList())
        {
            cloneMembers(p.Key, p.Value);
        }
        foreach (var p in mmap.ToList())
        {
            if (p.Key.HasBody)
            {
                copyBody(p.Key, p.Value);
            }
        }
        foreach (var p in tmap.ToList())
        {
            copyAttributes(p.Key, p.Value);
            foreach (var f in p.Key.Fields)
            {
                copyAttributes(f, fmap[f]);
            }
            foreach (var m in p.Key.Methods)
            {
                copyAttributes(m, mmap[m]);
                for (var i = 0; i < m.Parameters.Count; i++)
                {
                    copyAttributes(m.Parameters[i], mmap[m].Parameters[i]);
                }
            }
        }

        patchDrawTab();
        patchLayout();
        patchPrologue("QTTabBarLib.QTTabBarClass", "ProcessStartups", "WindowMerger::begin", false);
        patchPrologue("QTTabBarLib.QTTabBarClass", "AddStartUpTabs", "WindowMerger::tryMerge", true);
        patchPrologue("QTTabBarLib.ExplorerProcessCaptor", "Execute", "LaunchFilter::skip", true);
        redirectCalls("QTTabBarLib.QTTabBarClass", "AddStartUpTabs", "InstanceManager::Count(", "QTTabBarLib.SessionKeeper", "count", 1);
        redirectCalls("QTTabBarLib.ExplorerManager", "InstallHooks", "PInvoke::SetWindowsHookEx(", "QTTabBarLib.FastPath", "setHook", 4);
        redirectCalls("QTTabBarLib.QTabControl", "DrawTab", "ImageCollection::get_Item(System.String)", "QTTabBarLib.FastPath", "getIcon", 1);
        redirectLoads("QTTabBarLib.MenuUtility", "InMenuLoop", "QTTabBarLib.FastPath", "isMenuOpen");
        findMethod(dst, "QTTabBarLib.QTTabBarClass", "AddStartUpTabs").IsAssembly = true;
        findField("QTTabBarLib.QTTabBarClass", "fStartUpsSkipped").IsAssembly = true;
        findField("QTTabBarLib.QTTabBarClass", "fFirstNavigationCompleted").IsAssembly = true;
        findField("QTTabBarLib.TabBarBase", "fProcessingStartups").IsFamilyOrAssembly = true;

        dst.Attributes &= ~ModuleAttributes.StrongNameSigned;
        var tempPath = outPath + ".tmp";
        dst.Write(tempPath);
        if (File.Exists(outPath))
        {
            File.Replace(tempPath, outPath, null);
        }
        else
        {
            File.Move(tempPath, outPath);
        }
        Console.WriteLine("written " + outPath);
    }

    void cloneShell(TypeDefinition s, TypeDefinition parent)
    {
        var n = new TypeDefinition(s.Namespace, s.Name, s.Attributes);
        tmap[s] = n;
        if (parent == null)
        {
            dst.Types.Add(n);
        }
        else
        {
            parent.NestedTypes.Add(n);
        }
        foreach (var nt in s.NestedTypes)
        {
            cloneShell(nt, n);
        }
    }

    void cloneMembers(TypeDefinition s, TypeDefinition n)
    {
        if (s.HasGenericParameters)
        {
            throw new Exception("generic type not supported: " + s.FullName);
        }
        if (s.BaseType != null)
        {
            n.BaseType = importType(s.BaseType);
        }
        foreach (var ii in s.Interfaces)
        {
            n.Interfaces.Add(new InterfaceImplementation(importType(ii.InterfaceType)));
        }
        if (s.HasLayoutInfo)
        {
            n.PackingSize = s.PackingSize;
            n.ClassSize = s.ClassSize;
        }
        foreach (var f in s.Fields)
        {
            var nf = new FieldDefinition(f.Name, f.Attributes, importType(f.FieldType));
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
        foreach (var m in s.Methods)
        {
            if (m.HasGenericParameters || m.HasOverrides || m.MethodReturnType.HasMarshalInfo || m.Parameters.Any(x => x.HasMarshalInfo))
            {
                throw new Exception("unsupported method: " + m.FullName);
            }
            var nm = new MethodDefinition(m.Name, m.Attributes, dst.TypeSystem.Void);
            nm.ImplAttributes = m.ImplAttributes;
            nm.SemanticsAttributes = m.SemanticsAttributes;
            nm.HasThis = m.HasThis;
            nm.ExplicitThis = m.ExplicitThis;
            nm.CallingConvention = m.CallingConvention;
            nm.ReturnType = importType(m.ReturnType);
            foreach (var p in m.Parameters)
            {
                var np = new ParameterDefinition(p.Name, p.Attributes, importType(p.ParameterType));
                if (p.HasConstant)
                {
                    np.Constant = p.Constant;
                }
                nm.Parameters.Add(np);
            }
            if (m.HasPInvokeInfo)
            {
                nm.PInvokeInfo = new PInvokeInfo(m.PInvokeInfo.Attributes, m.PInvokeInfo.EntryPoint, moduleReference(m.PInvokeInfo.Module.Name));
            }
            n.Methods.Add(nm);
            mmap[m] = nm;
        }
        foreach (var p in s.Properties)
        {
            var np = new PropertyDefinition(p.Name, p.Attributes, importType(p.PropertyType));
            np.HasThis = p.HasThis;
            if (p.GetMethod != null)
            {
                np.GetMethod = mmap[p.GetMethod];
            }
            if (p.SetMethod != null)
            {
                np.SetMethod = mmap[p.SetMethod];
            }
            foreach (var pp in p.Parameters)
            {
                np.Parameters.Add(new ParameterDefinition(pp.Name, pp.Attributes, importType(pp.ParameterType)));
            }
            n.Properties.Add(np);
            copyAttributes(p, np);
        }
        foreach (var e in s.Events)
        {
            var ne = new EventDefinition(e.Name, e.Attributes, importType(e.EventType));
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
            copyAttributes(e, ne);
        }
    }

    ModuleReference moduleReference(string name)
    {
        foreach (var r in dst.ModuleReferences)
        {
            if (string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return r;
            }
        }
        var n = new ModuleReference(name);
        dst.ModuleReferences.Add(n);
        return n;
    }

    void copyAttributes(ICustomAttributeProvider s, ICustomAttributeProvider d)
    {
        if (!s.HasCustomAttributes)
        {
            return;
        }
        foreach (var ca in s.CustomAttributes)
        {
            var n = new CustomAttribute(importMethod(ca.Constructor));
            foreach (var a in ca.ConstructorArguments)
            {
                n.ConstructorArguments.Add(mapArgument(a));
            }
            foreach (var a in ca.Fields)
            {
                n.Fields.Add(new CustomAttributeNamedArgument(a.Name, mapArgument(a.Argument)));
            }
            foreach (var a in ca.Properties)
            {
                n.Properties.Add(new CustomAttributeNamedArgument(a.Name, mapArgument(a.Argument)));
            }
            d.CustomAttributes.Add(n);
        }
    }

    CustomAttributeArgument mapArgument(CustomAttributeArgument a)
    {
        return new CustomAttributeArgument(importType(a.Type), mapArgumentValue(a.Value));
    }

    object mapArgumentValue(object v)
    {
        if (v is TypeReference)
        {
            return importType((TypeReference)v);
        }
        if (v is CustomAttributeArgument)
        {
            return mapArgument((CustomAttributeArgument)v);
        }
        var arr = v as CustomAttributeArgument[];
        if (arr != null)
        {
            return arr.Select(x => mapArgument(x)).ToArray();
        }
        return v;
    }

    TypeDefinition mapDefinition(TypeDefinition t)
    {
        if (tmap.TryGetValue(t, out var n))
        {
            return n;
        }
        var d = dst.GetType(t.FullName);
        if (d == null)
        {
            throw new Exception("type missing in original: " + t.FullName);
        }
        return d;
    }

    bool isOwn(TypeReference t)
    {
        var d = t as TypeDefinition;
        return d != null && d.Module == src;
    }

    GenericParameter newGenericParameter(int position, GenericParameterType type)
    {
        var owner = type == GenericParameterType.Type
            ? (IGenericParameterProvider)new TypeReference(string.Empty, "Owner", dst, dst.TypeSystem.CoreLibrary)
            : new MethodReference("Owner", dst.TypeSystem.Void);
        for (var i = 0; i < position; i++)
        {
            owner.GenericParameters.Add(new GenericParameter("T" + i, owner));
        }
        var parameter = new GenericParameter("T" + position, owner);
        owner.GenericParameters.Add(parameter);
        return parameter;
    }

    TypeReference importType(TypeReference t)
    {
        if (t == null)
        {
            return null;
        }
        var gp = t as GenericParameter;
        if (gp != null)
        {
            return newGenericParameter(gp.Position, gp.Type);
        }
        var at = t as ArrayType;
        if (at != null)
        {
            var na = new ArrayType(importType(at.ElementType), at.Rank);
            if (!at.IsVector)
            {
                for (var i = 0; i < at.Rank; i++)
                {
                    na.Dimensions[i] = at.Dimensions[i];
                }
            }
            return na;
        }
        var br = t as ByReferenceType;
        if (br != null)
        {
            return new ByReferenceType(importType(br.ElementType));
        }
        var pt = t as PointerType;
        if (pt != null)
        {
            return new PointerType(importType(pt.ElementType));
        }
        var pin = t as PinnedType;
        if (pin != null)
        {
            return new PinnedType(importType(pin.ElementType));
        }
        var rm = t as RequiredModifierType;
        if (rm != null)
        {
            return new RequiredModifierType(importType(rm.ModifierType), importType(rm.ElementType));
        }
        var om = t as OptionalModifierType;
        if (om != null)
        {
            return new OptionalModifierType(importType(om.ModifierType), importType(om.ElementType));
        }
        var git = t as GenericInstanceType;
        if (git != null)
        {
            var ng = new GenericInstanceType(importType(git.ElementType));
            foreach (var a in git.GenericArguments)
            {
                ng.GenericArguments.Add(importType(a));
            }
            return ng;
        }
        if (isOwn(t))
        {
            return mapDefinition((TypeDefinition)t);
        }
        if (t.Scope == src)
        {
            throw new Exception("unresolved own type reference: " + t.FullName);
        }
        return dst.ImportReference(t);
    }

    static string signature(MethodReference m)
    {
        var sb = new StringBuilder();
        sb.Append(m.ReturnType.FullName).Append(" ").Append(m.Name).Append("(");
        for (var i = 0; i < m.Parameters.Count; i++)
        {
            if (i > 0)
            {
                sb.Append(",");
            }
            sb.Append(m.Parameters[i].ParameterType.FullName);
        }
        sb.Append(")");
        return sb.ToString();
    }

    MethodReference importMethod(MethodReference mr)
    {
        var gim = mr as GenericInstanceMethod;
        if (gim != null)
        {
            var ng = new GenericInstanceMethod(importMethod(gim.ElementMethod));
            foreach (var a in gim.GenericArguments)
            {
                ng.GenericArguments.Add(importType(a));
            }
            return ng;
        }
        var md = mr as MethodDefinition;
        if (md != null && md.Module == src)
        {
            if (mmap.TryGetValue(md, out var mapped))
            {
                return mapped;
            }
            var owner = mapDefinition(md.DeclaringType);
            var sig = signature(md);
            foreach (var c in owner.Methods)
            {
                if (signature(c) == sig)
                {
                    return c;
                }
            }
            throw new Exception("method missing in original: " + md.FullName);
        }
        var n = new MethodReference(mr.Name, importType(mr.ReturnType), importType(mr.DeclaringType));
        n.HasThis = mr.HasThis;
        n.ExplicitThis = mr.ExplicitThis;
        n.CallingConvention = mr.CallingConvention;
        foreach (var g in mr.GenericParameters)
        {
            n.GenericParameters.Add(new GenericParameter(g.Name, n));
        }
        foreach (var p in mr.Parameters)
        {
            n.Parameters.Add(new ParameterDefinition(importType(p.ParameterType)));
        }
        return n;
    }

    FieldReference importField(FieldReference fr)
    {
        var fd = fr as FieldDefinition;
        if (fd != null && fd.Module == src)
        {
            if (fmap.TryGetValue(fd, out var mapped))
            {
                return mapped;
            }
            var owner = mapDefinition(fd.DeclaringType);
            foreach (var c in owner.Fields)
            {
                if (c.Name == fd.Name && c.FieldType.FullName == fd.FieldType.FullName)
                {
                    return c;
                }
            }
            throw new Exception("field missing in original: " + fd.FullName);
        }
        return new FieldReference(fr.Name, importType(fr.FieldType), importType(fr.DeclaringType));
    }

    object mapOperand(object op, Dictionary<Instruction, Instruction> imap, Func<VariableDefinition, VariableDefinition> vmap, MethodBody sb, MethodBody db, MethodDefinition dm)
    {
        if (op == null)
        {
            return null;
        }
        var t = op as TypeReference;
        if (t != null)
        {
            return importType(t);
        }
        var m = op as MethodReference;
        if (m != null)
        {
            return importMethod(m);
        }
        var f = op as FieldReference;
        if (f != null)
        {
            return importField(f);
        }
        var ins = op as Instruction;
        if (ins != null)
        {
            return imap[ins];
        }
        var arr = op as Instruction[];
        if (arr != null)
        {
            return arr.Select(x => imap[x]).ToArray();
        }
        var v = op as VariableDefinition;
        if (v != null)
        {
            return vmap(v);
        }
        var p = op as ParameterDefinition;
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

    static Instruction blank(Instruction s)
    {
        var n = Instruction.Create(OpCodes.Nop);
        n.OpCode = s.OpCode;
        return n;
    }

    void copyBody(MethodDefinition s, MethodDefinition d)
    {
        var sb = s.Body;
        var db = d.Body;
        db.InitLocals = sb.InitLocals;
        var vm = new Dictionary<VariableDefinition, VariableDefinition>();
        foreach (var v in sb.Variables)
        {
            var nv = new VariableDefinition(importType(v.VariableType));
            db.Variables.Add(nv);
            vm[v] = nv;
        }
        var imap = new Dictionary<Instruction, Instruction>();
        foreach (var i in sb.Instructions)
        {
            imap[i] = blank(i);
        }
        foreach (var i in sb.Instructions)
        {
            var ni = imap[i];
            ni.Operand = mapOperand(i.Operand, imap, v => vm[v], sb, db, d);
            db.Instructions.Add(ni);
        }
        foreach (var h in sb.ExceptionHandlers)
        {
            var nh = new ExceptionHandler(h.HandlerType);
            nh.TryStart = imap[h.TryStart];
            nh.TryEnd = h.TryEnd == null ? null : imap[h.TryEnd];
            nh.HandlerStart = h.HandlerStart == null ? null : imap[h.HandlerStart];
            nh.HandlerEnd = h.HandlerEnd == null ? null : imap[h.HandlerEnd];
            nh.FilterStart = h.FilterStart == null ? null : imap[h.FilterStart];
            nh.CatchType = h.CatchType == null ? null : importType(h.CatchType);
            db.ExceptionHandlers.Add(nh);
        }
    }

    static MethodDefinition findMethod(ModuleDefinition m, string type, string name)
    {
        var t = m.GetType(type);
        var matches = t.Methods.Where(x => x.Name == name).ToArray();
        if (matches.Length != 1)
        {
            throw new Exception("expected one " + type + "::" + name + " but found " + matches.Length);
        }
        return matches[0];
    }

    FieldDefinition findField(string type, string name)
    {
        var matches = dst.GetType(type).Fields.Where(x => x.Name == name).ToArray();
        if (matches.Length != 1)
        {
            throw new Exception("expected one " + type + "::" + name + " but found " + matches.Length);
        }
        return matches[0];
    }

    void redirectCalls(string type, string name, string marker, string newType, string newName, int count)
    {
        var target = findMethod(dst, newType, newName);
        var found = 0;
        foreach (var i in findMethod(dst, type, name).Body.Instructions)
        {
            var called = i.Operand as MethodReference;
            if (called == null || called.FullName.IndexOf(marker) < 0)
            {
                continue;
            }
            if ((i.OpCode.Code != Code.Call && i.OpCode.Code != Code.Callvirt) || called.ReturnType.FullName != target.ReturnType.FullName || called.Parameters.Count + (called.HasThis ? 1 : 0) != target.Parameters.Count)
            {
                throw new Exception("unexpected call in " + name + ": " + called.FullName);
            }
            i.OpCode = OpCodes.Call;
            i.Operand = target;
            found++;
        }
        if (found != count)
        {
            throw new Exception("expected " + count + " calls in " + name + " but found " + found);
        }
    }

    void redirectLoads(string type, string name, string newType, string newName)
    {
        var field = findField(type, name);
        var target = findMethod(dst, newType, newName);
        var found = 0;
        foreach (var t in dst.GetTypes())
        {
            foreach (var m in t.Methods)
            {
                if (!m.HasBody)
                {
                    continue;
                }
                foreach (var i in m.Body.Instructions)
                {
                    if (i.Operand != field || i.OpCode.Code == Code.Stsfld)
                    {
                        continue;
                    }
                    if (i.OpCode.Code != Code.Ldsfld)
                    {
                        throw new Exception("unexpected use of " + name + " in " + m.FullName);
                    }
                    i.OpCode = OpCodes.Call;
                    i.Operand = target;
                    found++;
                }
            }
        }
        if (found == 0)
        {
            throw new Exception("no loads of " + name);
        }
        Console.WriteLine("redirected " + found + " loads of " + name);
    }

    static OpCode toLong(OpCode c)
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

    static void expandBranches(MethodBody b)
    {
        foreach (var i in b.Instructions)
        {
            i.OpCode = toLong(i.OpCode);
        }
    }

    VariableDefinition sameLocal(MethodBody db, VariableDefinition v, VariableDefinition extra, int extraIndex)
    {
        if (v.Index == extraIndex)
        {
            return extra;
        }
        var o = db.Variables[v.Index];
        if (o.VariableType.FullName != v.VariableType.FullName)
        {
            throw new Exception("local " + v.Index + " type mismatch: " + o.VariableType.FullName + " vs " + v.VariableType.FullName);
        }
        return o;
    }

    List<Instruction> transplant(MethodDefinition sm, int lo, int hi, MethodDefinition dm, Dictionary<Instruction, Instruction> outside, VariableDefinition extra, int extraIndex)
    {
        var imap = new Dictionary<Instruction, Instruction>(outside);
        var made = new List<Instruction>();
        for (var k = lo; k <= hi; k++)
        {
            var n = blank(sm.Body.Instructions[k]);
            imap[sm.Body.Instructions[k]] = n;
            made.Add(n);
        }
        for (var k = lo; k <= hi; k++)
        {
            var n = imap[sm.Body.Instructions[k]];
            n.Operand = mapOperand(sm.Body.Instructions[k].Operand, imap, v => sameLocal(dm.Body, v, extra, extraIndex), sm.Body, dm.Body, dm);
        }
        return made;
    }

    void patchPrologue(string type, string name, string marker, bool early)
    {
        var sm = findMethod(src, type, name);
        var dm = findMethod(dst, type, name);
        var si = sm.Body.Instructions;
        var call = -1;
        for (var k = 0; k < si.Count; k++)
        {
            if (si[k].OpCode.Code == Code.Call && si[k].Operand.ToString().IndexOf(marker) >= 0)
            {
                call = k;
                break;
            }
        }
        if (call != 1 || (si[0].OpCode.Code != Code.Ldarg_0 && si[0].OpCode.Code != Code.Ldarg_1))
        {
            throw new Exception("unexpected " + name + " patch shape");
        }
        var end = call;
        if (early)
        {
            if (si[call + 1].OpCode.Code != Code.Brfalse && si[call + 1].OpCode.Code != Code.Brfalse_S)
            {
                throw new Exception("unexpected " + name + " patch branch");
            }
            end = -1;
            for (var k = call + 2; k < si.Count; k++)
            {
                if (si[k].OpCode.Code == Code.Ret)
                {
                    end = k;
                    break;
                }
            }
            if (end < 0)
            {
                throw new Exception("unexpected " + name + " patch end");
            }
        }
        var first = dm.Body.Instructions[0];
        var outside = new Dictionary<Instruction, Instruction>();
        outside[si[end + 1]] = first;
        var made = transplant(sm, 0, end, dm, outside, null, -1);
        var il = dm.Body.GetILProcessor();
        foreach (var n in made)
        {
            il.InsertBefore(first, n);
        }
        expandBranches(dm.Body);
    }

    void patchDrawTab()
    {
        var sm = findMethod(src, "QTTabBarLib.QTabControl", "DrawTab");
        var dm = findMethod(dst, "QTTabBarLib.QTabControl", "DrawTab");
        var oi = dm.Body.Instructions;
        var hit = -1;
        var hits = 0;
        for (var k = 0; k + 4 < oi.Count; k++)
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
        var cont = oi[hit + 5];
        var jumps = oi.Where(x => x.Operand == (object)cont).ToList();
        if (jumps.Count != 2)
        {
            throw new Exception("DrawTab expected 2 branches to continuation, found " + jumps.Count);
        }
        if (jumps[0].Previous.Operand.ToString().IndexOf("QTabItem::get_Group()") < 0 || jumps[1].Previous.Operand.ToString().IndexOf("GroupItemInfo::get_HasValidColor()") < 0)
        {
            throw new Exception("DrawTab branch shape unexpected");
        }

        var si = sm.Body.Instructions;
        var lo = -1;
        var hi = -1;
        for (var k = 0; k + 1 < si.Count; k++)
        {
            if (si[k + 1].OpCode.Code == Code.Callvirt && si[k + 1].Operand.ToString().IndexOf("QTabItem::get_CurrentPath()") >= 0
                && si[k + 2].Operand != null && si[k + 2].Operand.ToString().IndexOf("SuperGroups::getColor") >= 0)
            {
                lo = k;
                break;
            }
        }
        if (lo < 0)
        {
            throw new Exception("built DrawTab patch not found");
        }
        for (var k = lo; k < si.Count; k++)
        {
            if (si[k].OpCode.Code == Code.Call && si[k].Operand.ToString().IndexOf("SuperGroups::paint") >= 0)
            {
                hi = k;
                break;
            }
        }
        if (hi < 0)
        {
            throw new Exception("built DrawTab patch end not found");
        }

        var extraIndex = -1;
        for (var k = lo; k <= hi; k++)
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
        var extra = new VariableDefinition(dst.TypeSystem.Int32);
        dm.Body.Variables.Add(extra);
        var outside = new Dictionary<Instruction, Instruction>();
        outside[si[hi + 1]] = cont;
        var made = transplant(sm, lo, hi, dm, outside, extra, extraIndex);

        var il = dm.Body.GetILProcessor();
        il.InsertBefore(cont, Instruction.Create(OpCodes.Br, cont));
        foreach (var n in made)
        {
            il.InsertBefore(cont, n);
        }
        foreach (var j in jumps)
        {
            j.Operand = made[0];
        }
        expandBranches(dm.Body);
    }

    static VariableDefinition loadedLocal(Instruction i, MethodBody b)
    {
        switch (i.OpCode.Code)
        {
            case Code.Ldloc_0: return b.Variables[0];
            case Code.Ldloc_1: return b.Variables[1];
            case Code.Ldloc_2: return b.Variables[2];
            case Code.Ldloc_3: return b.Variables[3];
            case Code.Ldloc:
            case Code.Ldloc_S: return (VariableDefinition)i.Operand;
        }
        return null;
    }

    static VariableDefinition storedLocal(Instruction i, MethodBody b)
    {
        switch (i.OpCode.Code)
        {
            case Code.Stloc_0: return b.Variables[0];
            case Code.Stloc_1: return b.Variables[1];
            case Code.Stloc_2: return b.Variables[2];
            case Code.Stloc_3: return b.Variables[3];
            case Code.Stloc:
            case Code.Stloc_S: return (VariableDefinition)i.Operand;
        }
        return null;
    }

    static bool isLess(Instruction i)
    {
        return i.OpCode.Code == Code.Ble || i.OpCode.Code == Code.Ble_S;
    }

    static bool callsGetItem(Instruction i)
    {
        return (i.OpCode.Code == Code.Callvirt || i.OpCode.Code == Code.Call) && i.Operand.ToString().IndexOf("::get_Item(") >= 0;
    }

    static void retarget(MethodBody body, Instruction from, Instruction to, List<Instruction> except)
    {
        foreach (var i in body.Instructions)
        {
            if (i.Operand == (object)from && !except.Contains(i))
            {
                i.Operand = to;
            }
        }
    }

    static void insertAll(ILProcessor il, Instruction before, List<Instruction> made)
    {
        foreach (var n in made)
        {
            il.InsertBefore(before, n);
        }
        retarget(il.Body, before, made[0], made);
    }

    void patchLayout()
    {
        var dm = findMethod(dst, "QTTabBarLib.QTabControl", "LayoutTabItems");
        var breaks = findMethod(dst, "QTTabBarLib.SuperGroups", "breaksBefore");
        var offset = findMethod(dst, "QTTabBarLib.SuperGroups", "rowOffset");
        var body = dm.Body;
        var oi = body.Instructions;
        var wrapHits = 0;
        var capHits = 0;
        var wrapPos = -1;
        var capPos = -1;
        VariableDefinition index = null;
        VariableDefinition wrapWidth = null;
        VariableDefinition prevWidth = null;
        VariableDefinition nextWidth = null;
        Instruction wrapAt = null;
        Instruction wrapBreak = null;
        Instruction resetLoad = null;
        Instruction capAt = null;
        Instruction capBreak = null;
        VariableDefinition capIndex = null;
        for (var k = 4; k + 12 < oi.Count; k++)
        {
            if (oi[k].OpCode.Code != Code.Call || oi[k].Operand.ToString().IndexOf("QTabControl::CalculateWidth") < 0)
            {
                continue;
            }
            var width = storedLocal(oi[k + 1], body);
            var added = loadedLocal(oi[k + 3], body);
            if (width == null || added == null || oi[k + 2].OpCode.Code != Code.Ldloc_0 || !callsGetItem(oi[k - 1]))
            {
                continue;
            }
            if (added == width && oi[k + 4].OpCode.Code == Code.Add && oi[k + 5].OpCode.Code == Code.Ldloc_1 && isLess(oi[k + 6]))
            {
                if (oi[k + 11].OpCode.Code != Code.Ldc_I4_0 || oi[k + 12].OpCode.Code != Code.Stloc_0)
                {
                    throw new Exception("LayoutTabItems wrap block shape unexpected");
                }
                wrapAt = oi[k + 2];
                wrapBreak = oi[k + 7];
                resetLoad = oi[k + 11];
                index = loadedLocal(oi[k - 2], body);
                wrapWidth = width;
                wrapPos = k;
                wrapHits++;
            }
            else if (added != width && oi[k + 4].OpCode.Code == Code.Add && loadedLocal(oi[k + 5], body) == width && oi[k + 6].OpCode.Code == Code.Add && oi[k + 7].OpCode.Code == Code.Ldloc_1 && isLess(oi[k + 8]) && oi[k - 2].OpCode.Code == Code.Add && oi[k - 3].OpCode.Code == Code.Ldc_I4_1)
            {
                capAt = oi[k + 2];
                capBreak = oi[k + 9];
                capIndex = loadedLocal(oi[k - 4], body);
                prevWidth = added;
                nextWidth = width;
                capPos = k;
                capHits++;
            }
        }
        if (wrapHits != 1 || capHits != 1 || index == null || index != capIndex || wrapPos > capPos)
        {
            throw new Exception("LayoutTabItems anchors: wrap " + wrapHits + ", cap " + capHits);
        }
        Instruction initLoad = null;
        var initHits = 0;
        for (var k = 0; k + 1 < wrapPos; k++)
        {
            if (oi[k].OpCode.Code == Code.Ldc_I4_0 && storedLocal(oi[k + 1], body) == index)
            {
                initLoad = oi[k];
                initHits++;
            }
        }
        Instruction leftTest = null;
        var leftHits = 0;
        for (var k = wrapPos; k + 1 < capPos; k++)
        {
            if (oi[k].OpCode.Code == Code.Ldloc_0 && (oi[k + 1].OpCode.Code == Code.Brtrue || oi[k + 1].OpCode.Code == Code.Brtrue_S))
            {
                leftTest = oi[k + 1];
                leftHits++;
            }
        }
        if (initHits != 1 || leftHits != 1)
        {
            throw new Exception("LayoutTabItems anchors: init " + initHits + ", left " + leftHits);
        }

        var il = body.GetILProcessor();
        var made = new List<Instruction>();
        made.Add(Instruction.Create(OpCodes.Ldarg_0));
        made.Add(Instruction.Create(OpCodes.Ldc_I4_0));
        made.Add(Instruction.Create(OpCodes.Call, offset));
        made.Add(Instruction.Create(OpCodes.Stloc_0));
        insertAll(il, initLoad, made);

        made = new List<Instruction>();
        made.Add(Instruction.Create(OpCodes.Ldarg_0));
        made.Add(Instruction.Create(OpCodes.Ldloc, index));
        made.Add(Instruction.Create(OpCodes.Ldloc_0));
        made.Add(Instruction.Create(OpCodes.Ldloc, wrapWidth));
        made.Add(Instruction.Create(OpCodes.Ldloc_1));
        made.Add(Instruction.Create(OpCodes.Call, breaks));
        made.Add(Instruction.Create(OpCodes.Brtrue, wrapBreak));
        insertAll(il, wrapAt, made);

        made = new List<Instruction>();
        made.Add(Instruction.Create(OpCodes.Ldarg_0));
        made.Add(Instruction.Create(OpCodes.Ldloc, index));
        insertAll(il, resetLoad, made);
        resetLoad.OpCode = OpCodes.Call;
        resetLoad.Operand = offset;

        made = new List<Instruction>();
        made.Add(Instruction.Create(OpCodes.Ldarg_0));
        made.Add(Instruction.Create(OpCodes.Ldloc, index));
        made.Add(Instruction.Create(OpCodes.Call, offset));
        made.Add(Instruction.Create(OpCodes.Sub));
        foreach (var n in made)
        {
            il.InsertBefore(leftTest, n);
        }

        made = new List<Instruction>();
        made.Add(Instruction.Create(OpCodes.Ldarg_0));
        made.Add(Instruction.Create(OpCodes.Ldloc, index));
        made.Add(Instruction.Create(OpCodes.Ldc_I4_1));
        made.Add(Instruction.Create(OpCodes.Add));
        made.Add(Instruction.Create(OpCodes.Ldloc_0));
        made.Add(Instruction.Create(OpCodes.Ldloc, prevWidth));
        made.Add(Instruction.Create(OpCodes.Add));
        made.Add(Instruction.Create(OpCodes.Ldloc, nextWidth));
        made.Add(Instruction.Create(OpCodes.Ldloc_1));
        made.Add(Instruction.Create(OpCodes.Call, breaks));
        made.Add(Instruction.Create(OpCodes.Brtrue, capBreak));
        insertAll(il, capAt, made);
        expandBranches(body);
    }
}
