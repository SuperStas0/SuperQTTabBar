using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Xml.Linq;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class CommandButtonInfo
	{
		public CommandButtonInfo()
		{
			this.ID = CommandButtonInfo.serialNumber++;
			this.ResolutionTimeout = Config.ResolverLongTimeout;
		}

		public CommandButtonInfo(CommandButtonInfo parent, int persistentID) : this()
		{
			this.Parent = parent;
			this.persistentID = persistentID;
		}

		public CommandButtonInfo(RegistryKey rk, CommandButtonInfo cbiParent = null) : this(cbiParent, RegistryUtil.GetValueSafe<int>(rk, "PersistentID", CommandButtonManager.CreatePersistentID()))
		{
			this.Type = EnumValidator.GetValueSafe<CommandType>(RegistryUtil.GetValueSafe<int>(rk, "Type", 0), CommandType.BuiltIn);
			this.SubType = EnumValidator.GetValueSafe<CommandSubType>(RegistryUtil.GetValueSafe<int>(rk, "SubType", 0), CommandSubType.Normal);
			this.FileAction = EnumValidator.GetValueSafe<CommandFileAction>(RegistryUtil.GetValueSafe<int>(rk, "Action", 0), CommandFileAction.Default);
			this.GroupAction = EnumValidator.GetValueSafe<CommandGroupAction>(RegistryUtil.GetValueSafe<int>(rk, "Action", 0), CommandGroupAction.Default);
			this.CommandID = RegistryUtil.GetValueSafe<int>(rk, "CommandID", 0);
			this.TextLabelEnabled = (RegistryUtil.GetValueSafe<int>(rk, "LabelEnabled", 0) == 1);
			this.ImageDisabled = (RegistryUtil.GetValueSafe<int>(rk, "NoImage", 0) == 1);
			this.DisplayText = (rk.GetValue("DisplayText") as string);
			this.TooltipText = (rk.GetValue("TooltipText") as string);
			this.IconResource = (rk.GetValue("IconResource") as string);
			this.IDL = (rk.GetValue("IDL") as byte[]);
			this.Path = (rk.GetValue("Path") as string);
			this.IsGroupFile = QGroupOpener.IsGroupFile(this.Path);
			this.IsSlow = PathString.IsNetwork(this.Path);
			this.Arguments = (rk.GetValue("Arguments") as string[]);
			this.Verb = (rk.GetValue("Verb") as string);
			this.ResolutionTimeout = Config.EnsureRange(RegistryUtil.GetValueSafe<int>(rk, "Timeout", 200), 60000, 0);
			this.PluginID = (rk.GetValue("PluginID") as string);
			this.GroupNames = (rk.GetValue("GroupNames") as string[]);
			string text = rk.GetValue("GroupName") as string;
			if (this.GroupNames == null && !string.IsNullOrEmpty(text))
			{
				this.GroupNames = text.AsArray<string>();
			}
			this.SkipResolution = (RegistryUtil.GetValueSafe<int>(rk, "SkipResolution", 0) == 1);
			this.KeyboardShortcut = RegistryUtil.GetValueSafe<int>(rk, "KeyboardShortcut", 0);
			this.Fixation = RegistryUtil.GetValueSafe<int>(rk, "Fixation", 0);
			this.MaxWaitForReturnValue = Config.EnsureRange(RegistryUtil.GetValueSafe<int>(rk, "MaxReturnValueWait", 10000), 60000, 0);
			this.Options = (rk.GetValue("Options") as byte[]);
			if (rk.SubKeyCount > 0)
			{
				List<CommandButtonInfo> list = new List<CommandButtonInfo>();
				foreach (string text2 in rk.GetSubKeyNames())
				{
					if (!string.IsNullOrEmpty(text2))
					{
						using (RegistryKey registryKey = rk.OpenSubKey(text2))
						{
							list.Add(new CommandButtonInfo(registryKey, this));
						}
					}
				}
				this.SubItems = ((list.Count > 0) ? list : null);
			}
		}

		public CommandButtonInfo(XElement item, CommandButtonInfo cbiParent = null, bool fRecreatePID = false) : this(cbiParent, -1)
		{
			int num;
			if (fRecreatePID || !int.TryParse((string)item.Attribute("PersistentID"), out num) || num == 0)
			{
				num = CommandButtonManager.CreatePersistentID();
			}
			int commandID;
			int.TryParse((string)item.Element("CommandID"), out commandID);
			int value;
			Config.TryParse((string)item.Element("ResolutionTimeout"), 200, out value);
			int keyboardShortcut;
			int.TryParse((string)item.Element("KeyboardShortcut"), out keyboardShortcut);
			int fixation;
			int.TryParse((string)item.Element("Fixation"), out fixation);
			int value2;
			Config.TryParse((string)item.Element("MaxReturnValueWait"), 10000, out value2);
			bool textLabelEnabled;
			bool.TryParse((string)item.Element("LabelVisibility"), out textLabelEnabled);
			bool imageDisabled;
			bool.TryParse((string)item.Element("NoImage"), out imageDisabled);
			bool skipResolution;
			bool.TryParse((string)item.Element("SkipResolution"), out skipResolution);
			List<string> list = new List<string>();
			XElement xelement = item.Element("Args");
			if (xelement != null)
			{
				foreach (XElement xelement2 in xelement.Elements("Item"))
				{
					list.Add(xelement2.Value);
				}
			}
			List<string> list2 = new List<string>();
			XElement xelement3 = item.Element("Groups");
			if (xelement3 != null)
			{
				using (IEnumerator<XElement> enumerator = xelement3.Elements("Group").GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						XElement xelement4 = enumerator.Current;
						string value3 = xelement4.Value;
						if (!string.IsNullOrEmpty(value3))
						{
							list2.Add(value3);
						}
					}
					goto IL_222;
				}
			}
			string text = (string)item.Element("Group");
			if (!string.IsNullOrEmpty(text))
			{
				list2.Add(text);
			}
			IL_222:
			this.persistentID = num;
			this.Type = EnumValidator.GetValueSafe<CommandType>((string)item.Attribute("Type"), CommandType.BuiltIn);
			this.SubType = EnumValidator.GetValueSafe<CommandSubType>((string)item.Attribute("SubType"), CommandSubType.Normal);
			this.FileAction = EnumValidator.GetValueSafe<CommandFileAction>((string)item.Element("FileAction"), CommandFileAction.Default);
			this.GroupAction = EnumValidator.GetValueSafe<CommandGroupAction>((string)item.Element("GroupAction"), CommandGroupAction.Default);
			this.CommandID = commandID;
			this.TextLabelEnabled = textLabelEnabled;
			this.ImageDisabled = imageDisabled;
			this.DisplayText = (string)item.Element("DisplayText");
			this.TooltipText = (string)item.Element("TooltipText");
			this.IconResource = (string)item.Element("IconResource");
			this.IDL = PersistenceReader.ParseByteArray((string)item.Element("IDL"));
			this.Path = (string)item.Element("Path");
			this.IsGroupFile = QGroupOpener.IsGroupFile(this.Path);
			this.IsSlow = PathString.IsNetwork(this.Path);
			this.Arguments = ((list.Count == 0) ? null : list.ToArray());
			this.Verb = (string)item.Element("Verb");
			this.ResolutionTimeout = Config.EnsureRange(value, 60000, 0);
			this.PluginID = (string)item.Element("PluginID");
			this.GroupNames = ((list2.Count == 0) ? null : list2.ToArray());
			this.SkipResolution = skipResolution;
			this.KeyboardShortcut = keyboardShortcut;
			this.Fixation = fixation;
			this.MaxWaitForReturnValue = Config.EnsureRange(value2, 60000, 0);
			this.Options = PersistenceReader.ParseByteArray((string)item.Element("Options"));
			List<CommandButtonInfo> list3 = new List<CommandButtonInfo>();
			XElement xelement5 = item.Element("SubItems");
			if (xelement5 != null)
			{
				foreach (XElement item2 in xelement5.Elements("CommandButton"))
				{
					list3.Add(new CommandButtonInfo(item2, this, fRecreatePID));
				}
			}
			this.SubItems = ((list3.Count > 0) ? list3 : null);
		}

		public CommandButtonInfo Clone(bool fCloneSubItems = true, bool fGuaranteeID = false, bool fCloneKeyShortcuts = false)
		{
			CommandButtonInfo commandButtonInfo = new CommandButtonInfo();
			commandButtonInfo.Type = this.Type;
			commandButtonInfo.SubType = this.SubType;
			commandButtonInfo.FileAction = this.FileAction;
			commandButtonInfo.GroupAction = this.GroupAction;
			commandButtonInfo.CommandID = this.CommandID;
			commandButtonInfo.TextLabelEnabled = this.TextLabelEnabled;
			commandButtonInfo.ImageDisabled = this.ImageDisabled;
			commandButtonInfo.DisplayText = this.DisplayText;
			commandButtonInfo.TooltipText = this.TooltipText;
			commandButtonInfo.IconResource = this.IconResource;
			commandButtonInfo.IDL = this.IDL;
			commandButtonInfo.Path = this.Path;
			commandButtonInfo.IsGroupFile = this.IsGroupFile;
			commandButtonInfo.IsSlow = this.IsSlow;
			if (this.Arguments != null)
			{
				commandButtonInfo.Arguments = (string[])this.Arguments.Clone();
			}
			commandButtonInfo.Verb = this.Verb;
			commandButtonInfo.ResolutionTimeout = this.ResolutionTimeout;
			commandButtonInfo.PluginID = this.PluginID;
			if (this.GroupNames != null)
			{
				commandButtonInfo.GroupNames = (string[])this.GroupNames.Clone();
			}
			commandButtonInfo.SkipResolution = this.SkipResolution;
			if (fCloneKeyShortcuts)
			{
				commandButtonInfo.KeyboardShortcut = this.KeyboardShortcut;
				commandButtonInfo.TemporaryKeyboardShortcut = this.TemporaryKeyboardShortcut;
				commandButtonInfo.KeyChanged = this.KeyChanged;
			}
			commandButtonInfo.Fixation = this.Fixation;
			commandButtonInfo.MaxWaitForReturnValue = this.MaxWaitForReturnValue;
			commandButtonInfo.ExpandTypeDependentMembers = this.ExpandTypeDependentMembers;
			commandButtonInfo.StateEvent = this.StateEvent;
			commandButtonInfo.DropNotAllowed = this.DropNotAllowed;
			commandButtonInfo.UseModifierKeys = this.UseModifierKeys;
			commandButtonInfo.Event = this.Event;
			commandButtonInfo.TargetView = this.TargetView;
			commandButtonInfo.WindowSize = this.WindowSize;
			commandButtonInfo.NoWaitForReturnValue = this.NoWaitForReturnValue;
			commandButtonInfo.PluginInformation = this.PluginInformation;
			commandButtonInfo.fIsFolderRetrieved = this.fIsFolderRetrieved;
			commandButtonInfo.fIsFolder = this.fIsFolder;
			if (fGuaranteeID)
			{
				if (this.IDObject == null)
				{
					this.IDObject = new object();
				}
				commandButtonInfo.IDObject = this.IDObject;
			}
			if (this.SubItems != null)
			{
				commandButtonInfo.SubItems = new List<CommandButtonInfo>();
				if (fCloneSubItems)
				{
					using (IEnumerator<CommandButtonInfo> enumerator = this.SubItems.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							CommandButtonInfo commandButtonInfo2 = enumerator.Current;
							CommandButtonInfo commandButtonInfo3 = commandButtonInfo2.Clone(true, fGuaranteeID, fCloneKeyShortcuts);
							commandButtonInfo3.Parent = commandButtonInfo;
							commandButtonInfo.SubItems.Add(commandButtonInfo3);
						}
						goto IL_291;
					}
				}
				foreach (CommandButtonInfo item in this.SubItems)
				{
					commandButtonInfo.SubItems.Add(item);
				}
			}
			IL_291:
			commandButtonInfo.Parent = this.Parent;
			return commandButtonInfo;
		}

		public void CopyFrom(CommandButtonInfo cbiSource)
		{
			this.Parent = cbiSource.Parent;
			this.Type = cbiSource.Type;
			this.SubType = cbiSource.SubType;
			this.FileAction = cbiSource.FileAction;
			this.GroupAction = cbiSource.GroupAction;
			this.CommandID = cbiSource.CommandID;
			this.TextLabelEnabled = cbiSource.TextLabelEnabled;
			this.ImageDisabled = cbiSource.ImageDisabled;
			this.DisplayText = cbiSource.DisplayText;
			this.TooltipText = cbiSource.TooltipText;
			this.IconResource = cbiSource.IconResource;
			this.IDL = cbiSource.IDL;
			this.Path = cbiSource.Path;
			this.Arguments = cbiSource.Arguments;
			this.Verb = cbiSource.Verb;
			this.ResolutionTimeout = cbiSource.ResolutionTimeout;
			this.PluginID = cbiSource.PluginID;
			this.GroupNames = cbiSource.GroupNames;
			this.SkipResolution = cbiSource.SkipResolution;
			this.Fixation = cbiSource.Fixation;
			this.MaxWaitForReturnValue = cbiSource.MaxWaitForReturnValue;
			this.ExpandTypeDependentMembers = cbiSource.ExpandTypeDependentMembers;
			this.StateEvent = cbiSource.StateEvent;
			this.DropNotAllowed = cbiSource.DropNotAllowed;
			this.UseModifierKeys = cbiSource.UseModifierKeys;
			this.Event = cbiSource.Event;
			this.TargetView = cbiSource.TargetView;
			this.WindowSize = cbiSource.WindowSize;
			this.NoWaitForReturnValue = cbiSource.NoWaitForReturnValue;
			this.PluginInformation = cbiSource.PluginInformation;
			this.TemporaryKeyboardShortcut = cbiSource.TemporaryKeyboardShortcut;
			this.KeyChanged = cbiSource.KeyChanged;
			this.fIsFolderRetrieved = false;
			this.fIsFolder = false;
			this.IsSlow = PathString.IsNetwork(this.Path);
			this.IsGroupFile = cbiSource.IsGroupFile;
			this.SubItems = cbiSource.SubItems;
		}

		public XElement SerializeToXElement()
		{
			XElement xelement = new XElement("CommandButton", new object[]
			{
				new XAttribute("Type", this.Type),
				new XAttribute("SubType", this.SubType),
				new XAttribute("PersistentID", this.PersistentID)
			});
			if (this.UseCommandID)
			{
				xelement.Add(new XElement("CommandID", this.CommandID));
			}
			if (this.Type == CommandType.File)
			{
				xelement.Add(new XElement("FileAction", this.FileAction));
			}
			else if (this.Type == CommandType.Group)
			{
				xelement.Add(new XElement("GroupAction", this.FileAction));
			}
			if (this.TextLabelEnabled)
			{
				xelement.Add(new XElement("LabelVisibility", this.TextLabelEnabled));
			}
			if (this.ImageDisabled)
			{
				xelement.Add(new XElement("NoImage", this.ImageDisabled));
			}
			if (!string.IsNullOrEmpty(this.DisplayText))
			{
				xelement.Add(new XElement("DisplayText", this.DisplayText));
			}
			if (!string.IsNullOrEmpty(this.TooltipText))
			{
				xelement.Add(new XElement("TooltipText", this.TooltipText));
			}
			if (!string.IsNullOrEmpty(this.IconResource))
			{
				xelement.Add(new XElement("IconResource", this.IconResource));
			}
			if (!ShellMethods.IsIDLNullOrEmpty(this.IDL))
			{
				xelement.Add(new XElement("IDL", PersistenceWriter.ByteArrayToString(this.IDL)));
			}
			if (!string.IsNullOrEmpty(this.Path))
			{
				xelement.Add(new XElement("Path", this.Path));
			}
			if (this.Arguments != null && this.Arguments.Length != 0)
			{
				XElement xelement2 = new XElement("Args");
				foreach (string content in this.Arguments)
				{
					xelement2.Add(new XElement("Item", content));
				}
				xelement.Add(xelement2);
			}
			if (!string.IsNullOrEmpty(this.Verb))
			{
				xelement.Add(new XElement("Verb", this.Verb));
			}
			if (this.ResolutionTimeout != 200)
			{
				xelement.Add(new XElement("ResolutionTimeout", this.ResolutionTimeout));
			}
			if (!string.IsNullOrEmpty(this.PluginID))
			{
				xelement.Add(new XElement("PluginID", this.PluginID));
			}
			if (this.GroupNames != null && this.GroupNames.Length != 0)
			{
				XElement xelement3 = new XElement("Groups");
				foreach (string content2 in this.GroupNames)
				{
					xelement3.Add(new XElement("Group", content2));
				}
				xelement.Add(xelement3);
			}
			if (this.SkipResolution)
			{
				xelement.Add(new XElement("SkipResolution", this.SkipResolution));
			}
			if (this.KeyboardShortcut != 0)
			{
				xelement.Add(new XElement("KeyboardShortcut", this.KeyboardShortcut));
			}
			if (this.Fixation != 0)
			{
				xelement.Add(new XElement("Fixation", this.Fixation));
			}
			if (this.MaxWaitForReturnValue != 10000)
			{
				xelement.Add(new XElement("MaxReturnValueWait", this.MaxWaitForReturnValue));
			}
			if (!this.OptionIsDefault)
			{
				xelement.Add(new XElement("Options", PersistenceWriter.ByteArrayToString(this.Options)));
			}
			if (this.SubItems != null && this.SubItems.Count > 0)
			{
				XElement xelement4 = new XElement("SubItems");
				foreach (CommandButtonInfo commandButtonInfo in this.SubItems)
				{
					xelement4.Add(commandButtonInfo.SerializeToXElement());
				}
				xelement.Add(xelement4);
			}
			return xelement;
		}

		public void SerializeToRegistry(RegistryKey rkParent, int iName)
		{
			using (RegistryKey registryKey = rkParent.CreateSubKey(iName.ToString("D4")))
			{
				registryKey.SetValue("PersistentID", this.PersistentID);
				registryKey.SetValue("Type", (int)this.Type);
				registryKey.SetValue("SubType", (int)this.SubType);
				registryKey.SetValue("Action", (int)((this.Type == CommandType.Group) ? this.GroupAction : ((CommandGroupAction)this.FileAction)));
				registryKey.SetValue("CommandID", this.CommandID);
				registryKey.SetValue("LabelEnabled", this.TextLabelEnabled ? 1 : 0);
				if (this.ImageDisabled)
				{
					registryKey.SetValue("NoImage", 1);
				}
				if (!string.IsNullOrEmpty(this.DisplayText))
				{
					registryKey.SetValue("DisplayText", this.DisplayText);
				}
				if (!string.IsNullOrEmpty(this.TooltipText))
				{
					registryKey.SetValue("TooltipText", this.TooltipText);
				}
				if (!string.IsNullOrEmpty(this.IconResource))
				{
					registryKey.SetValue("IconResource", this.IconResource);
				}
				if (!ShellMethods.IsIDLNullOrEmpty(this.IDL))
				{
					registryKey.SetValue("IDL", this.IDL);
				}
				if (!string.IsNullOrEmpty(this.Path))
				{
					registryKey.SetValue("Path", PathString.LimitLength(this.Path, 5120));
				}
				if (this.Arguments != null)
				{
					registryKey.SetStringArraySafe("Arguments", this.Arguments);
				}
				if (this.Verb != null)
				{
					registryKey.SetValue("Verb", PathString.LimitLength(this.Verb, 5120));
				}
				if (this.ResolutionTimeout != 200)
				{
					registryKey.SetValue("Timeout", this.ResolutionTimeout);
				}
				if (!string.IsNullOrEmpty(this.PluginID))
				{
					registryKey.SetValue("PluginID", this.PluginID);
				}
				if (this.GroupNames != null)
				{
					registryKey.SetStringArraySafe("GroupNames", this.GroupNames);
				}
				if (this.SkipResolution)
				{
					registryKey.SetValue("SkipResolution", 1);
				}
				if (this.KeyboardShortcut != 0)
				{
					registryKey.SetValue("KeyboardShortcut", this.KeyboardShortcut);
				}
				if (this.Fixation != 0)
				{
					registryKey.SetValue("Fixation", this.Fixation);
				}
				if (this.MaxWaitForReturnValue != 10000)
				{
					registryKey.SetValue("MaxReturnValueWait", this.MaxWaitForReturnValue);
				}
				registryKey.SetValue("Options", this.Options);
				if (this.SubItems != null)
				{
					int num = 1;
					foreach (CommandButtonInfo commandButtonInfo in this.SubItems)
					{
						commandButtonInfo.SerializeToRegistry(registryKey, num++);
					}
				}
			}
		}

		bool OptionIsDefault
		{
			get
			{
				byte[] options = this.Options;
				if (options != null && options.Length != 0)
				{
					for (int i = 0; i < options.Length; i++)
					{
						if (options[i] != 0)
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		public static CommandButtonInfo FromBuiltinID(BuiltinCommandID id)
		{
			if (id < BuiltinCommandID.Separator || BuiltinCommandID.FilterBox < id)
			{
				throw new InvalidEnumArgumentException("id", (int)id, typeof(BuiltinCommandID));
			}
			CommandButtonInfo commandButtonInfo = new CommandButtonInfo();
			commandButtonInfo.CommandID = (int)id;
			commandButtonInfo.Type = CommandType.BuiltIn;
			commandButtonInfo.DisplayText = StringResources.ButtonBar.Buttons[commandButtonInfo.CommandID];
			commandButtonInfo.TargetView = TargetView.None;
			return commandButtonInfo;
		}

		public static CommandButtonInfo FromPluginID(string pluginID, PluginInformation pi = null)
		{
			return new CommandButtonInfo
			{
				PluginID = pluginID,
				Type = CommandType.PlugIn,
				PluginInformation = pi
			};
		}

		public static CommandButtonInfo FromGroupName(string groupName)
		{
			return new CommandButtonInfo
			{
				GroupNames = groupName.AsArray<string>(),
				Type = CommandType.Group,
				TargetView = TargetView.None,
				SubType = CommandSubType.Split,
				ExpandTypeDependentMembers = true
			};
		}

		public static CommandButtonInfo FromIDL(ShellItem shellItem, string name = null, bool fTextLabel = false, bool fFixation = false)
		{
			if (PathString.CompareExtension(shellItem.Path, ".QTTabBarCommand"))
			{
				CommandButtonInfo commandButtonInfo = CommandButtonInfo.Load(shellItem.Path);
				if (commandButtonInfo != null)
				{
					commandButtonInfo.persistentID = 0;
					return commandButtonInfo;
				}
			}
			string text;
			if (PathString.IsDrive(shellItem.Path))
			{
				text = PathString.GetDefaultRemovableDriveDisplayName(shellItem.Path, shellItem.DisplayName);
			}
			else
			{
				text = shellItem.DisplayName;
			}
			CommandButtonInfo commandButtonInfo2 = new CommandButtonInfo();
			commandButtonInfo2.IDL = shellItem.IDL;
			commandButtonInfo2.Path = shellItem.Path;
			commandButtonInfo2.IsSlow = PathString.IsNetwork(shellItem.Path);
			commandButtonInfo2.IsFolder = shellItem.IsFolder;
			commandButtonInfo2.IsGroupFile = (!commandButtonInfo2.IsFolder && QGroupOpener.IsGroupFile(shellItem.Path));
			commandButtonInfo2.DisplayText = PathString.LimitLength(string.IsNullOrEmpty(name) ? text : name, 128);
			commandButtonInfo2.Type = CommandType.File;
			commandButtonInfo2.SubType = (shellItem.IsFolder ? CommandSubType.Split : CommandSubType.Normal);
			commandButtonInfo2.TextLabelEnabled = fTextLabel;
			commandButtonInfo2.ExpandTypeDependentMembers = true;
			commandButtonInfo2.TargetView = TargetView.None;
			commandButtonInfo2.Fixation = (fFixation ? 1 : 0);
			return commandButtonInfo2;
		}

		public static CommandButtonInfo FromAppLauncherRaw(string[] strs)
		{
			if (strs.Length == 0)
			{
				throw new ArgumentException("passed strs is empty.");
			}
			CommandButtonInfo commandButtonInfo = new CommandButtonInfo();
			commandButtonInfo.Type = CommandType.File;
			commandButtonInfo.Path = strs[0];
			commandButtonInfo.DisplayText = PathString.GetFileNameWithoutExtension(commandButtonInfo.Path);
			List<string> list = new List<string>();
			if (strs.Length > 1)
			{
				list.Add(strs[1]);
			}
			if (strs.Length > 2)
			{
				list.Add(strs[2]);
			}
			if (list.Count > 0)
			{
				commandButtonInfo.Arguments = list.ToArray();
			}
			if (strs.Length > 4)
			{
				commandButtonInfo.IconResource = strs[4];
			}
			return commandButtonInfo;
		}

		byte[] Options
		{
			get
			{
				List<byte> list = new List<byte>();
				list.Add((byte)(this.ExpandTypeDependentMembers ? 0 : 1));
				list.AddRange(BitConverter.GetBytes((int)this.StateEvent));
				list.Add((byte)(this.DropNotAllowed ? 1 : 0));
				list.Add((byte)(this.UseModifierKeys ? 1 : 0));
				list.AddRange(BitConverter.GetBytes((int)this.Event));
				list.Add((byte)(this.TargetView + 1));
				list.Add((byte)this.WindowSize);
				list.Add((byte)(this.NoWaitForReturnValue ? 1 : 0));
				return list.ToArray();
			}
			set
			{
				if (value != null)
				{
					try
					{
						if (value.Length != 0)
						{
							this.ExpandTypeDependentMembers = (value[0] == 0);
						}
						if (value.Length > 4)
						{
							this.StateEvent = EnumValidator.GetValueSafe<CommandButtonStateEvent>(BitConverter.ToInt32(value, 1), CommandButtonStateEvent.AlwaysEnabled);
						}
						if (value.Length > 5)
						{
							this.DropNotAllowed = (value[5] > 0);
						}
						if (value.Length > 6)
						{
							this.UseModifierKeys = (value[6] > 0);
						}
						if (value.Length > 10)
						{
							this.Event = EnumValidator.GetValueSafe<CommandEvent>(BitConverter.ToInt32(value, 7), CommandEvent.None);
						}
						if (value.Length > 11)
						{
							this.TargetView = (TargetView)(value[11] - 1);
						}
						if (value.Length > 12)
						{
							this.WindowSize = (int)value[12];
						}
						if (value.Length > 13)
						{
							this.NoWaitForReturnValue = (value[13] > 0);
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}

		public int PersistentID
		{
			get
			{
				if (this.persistentID == 0)
				{
					this.persistentID = CommandButtonManager.CreatePersistentID();
				}
				return this.persistentID;
			}
		}

		public CommandType Type { get; set; }

		public CommandSubType SubType { get; set; }

		public bool TextLabelEnabled { get; set; }

		public bool ImageDisabled { get; set; }

		public int CommandID { get; set; }

		public IList<CommandButtonInfo> SubItems { get; set; }

		public string DisplayText { get; set; }

		public string TooltipText { get; set; }

		public string StatusText { get; set; }

		public string IconResource { get; set; }

		public int KeyboardShortcut { get; set; }

		public bool ExpandTypeDependentMembers { get; set; }

		public bool UseModifierKeys { get; set; }

		public int Fixation { get; set; }

		public TargetView TargetView { get; set; }

		public CommandButtonStateEvent StateEvent { get; set; }

		public CommandEvent Event { get; set; }

		public string PluginID { get; set; }

		public PluginInformation PluginInformation { get; set; }

		public string[] Arguments { get; set; }

		public string Verb { get; set; }

		public int WindowSize { get; set; }

		public static SHOWWINDOW windowSizeFromOpton(int n)
		{
			switch (n)
			{
			case 1:
				return SHOWWINDOW.SHOWMAXIMIZED;
			case 2:
				return SHOWWINDOW.SHOWMINNOACTIVE;
			case 3:
				return SHOWWINDOW.HIDE;
			default:
				return SHOWWINDOW.SHOWNORMAL;
			}
		}

		public byte[] IDL
		{
			get
			{
				return this.idl;
			}
			set
			{
				this.fIsFolderRetrieved = false;
				this.idl = value;
			}
		}

		public string Path { get; set; }

		public CommandFileAction FileAction { get; set; }

		public int ResolutionTimeout { get; set; }

		public bool SkipResolution { get; set; }

		public bool DropNotAllowed { get; set; }

		public bool NoWaitForReturnValue { get; set; }

		public int MaxWaitForReturnValue { get; set; }

		public string[] GroupNames { get; set; }

		public CommandGroupAction GroupAction { get; set; }

		public GroupItemInfo FirstGroupItem
		{
			get
			{
				if (this.GroupNames != null)
				{
					string[] groupNames = this.GroupNames;
					for (int i = 0; i < groupNames.Length; i++)
					{
						GroupItemInfo groupItemInfo;
						if (GroupManager.TryGet(groupNames[i], out groupItemInfo) && groupItemInfo.Items.Count > 0)
						{
							return groupItemInfo;
						}
					}
				}
				return null;
			}
		}

		public int ID { get; set; }

		public BuiltinCommandID BuiltinCommand
		{
			get
			{
				return (BuiltinCommandID)this.CommandID;
			}
		}

		public ScriptingCommand ScriptingCommand
		{
			get
			{
				return (ScriptingCommand)this.CommandID;
			}
		}

		public bool IsFolder
		{
			get
			{
				if (this.Type == CommandType.File)
				{
					if (!this.fIsFolderRetrieved)
					{
						this.fIsFolderRetrieved = true;
						using (ShellItem shellItem = this.CreateShellItem(IntPtr.Zero, ResolveOption.Silent, 200, true, false))
						{
							this.fIsFolder = shellItem.IsFolder;
						}
					}
					return this.fIsFolder;
				}
				return false;
			}
			set
			{
				this.fIsFolderRetrieved = true;
				this.fIsFolder = value;
			}
		}

		public bool IsDrive
		{
			get
			{
				if (this.Type == CommandType.File)
				{
					this.EnsurePath();
					return PathString.IsDrive(this.Path);
				}
				return false;
			}
		}

		public bool IsSlow { get; set; }

		public bool IsGroupFile { get; set; }

		public bool Resolved { get; set; }

		public object IDObject { get; set; }

		public int TemporaryKeyboardShortcut { get; set; }

		public bool KeyChanged { get; set; }

		public int KeyboardShortcutWithoutFlags
		{
			get
			{
				return this.KeyboardShortcut & -3145729;
			}
		}

		public int TemporaryKeyboardShortcutWithoutFlags
		{
			get
			{
				return this.TemporaryKeyboardShortcut & -3145729;
			}
		}

		public bool HasDropDown
		{
			get
			{
				return this.Type != CommandType.BuiltIn && (this.SubType == CommandSubType.DropDown || this.SubType == CommandSubType.Split);
			}
		}

		public int DropDownType
		{
			get
			{
				switch (this.Type)
				{
				case CommandType.BuiltIn:
					if (this.BuiltinCommand != BuiltinCommandID.RecentTab && this.BuiltinCommand != BuiltinCommandID.AppLauncher)
					{
						return 0;
					}
					return 2;
				case CommandType.ScriptingCommand:
					if (!this.HasDropDown)
					{
						return 0;
					}
					return 2;
				case CommandType.PlugIn:
					return 0;
				case CommandType.File:
					return 1;
				case CommandType.Group:
					return 1;
				default:
					return 0;
				}
			}
		}

		public CommandButtonInfo Parent { get; set; }

		public ShellItem CreateShellItem(IntPtr hwnd, ResolveOption option = ResolveOption.Silent, int msecTimeOut = 3000, bool fResolvedFlag = true, bool fExplicit = false)
		{
			ShellItem result;
			try
			{
				if (!ShellMethods.IsIDLNullOrEmpty(this.IDL))
				{
					if (this.Resolved && fResolvedFlag && !fExplicit && PathString.IsNetwork(this.Path))
					{
						result = new ShellItem(this.IDL, hwnd, ResolveOption.Silent, 200, false);
					}
					else
					{
						result = new ShellItem(this.IDL, hwnd, option, msecTimeOut, false);
					}
				}
				else if (this.Resolved && fResolvedFlag && !fExplicit && PathString.IsNetwork(this.Path))
				{
					result = new ShellItem(PathString.ExpandEnvironmentVariables(this.Path), hwnd, ResolveOption.Silent, 200);
				}
				else
				{
					ShellItem shellItem = new ShellItem(PathString.ExpandEnvironmentVariables(this.Path), hwnd, option, msecTimeOut);
					if (shellItem.Available)
					{
						this.IDL = shellItem.IDL;
					}
					result = shellItem;
				}
			}
			finally
			{
				if (fResolvedFlag)
				{
					this.Resolved = true;
				}
			}
			return result;
		}

		public ShellItem CreateShellItemNoResolution()
		{
			if (!ShellMethods.IsIDLNullOrEmpty(this.IDL))
			{
				return new ShellItem(this.IDL, false);
			}
			return ShellItem.SimpleIDLIst(PathString.ExpandEnvironmentVariables(this.Path));
		}

		public ShellItem CreateShellItemSimpleOnFail(IntPtr hwnd, ResolveOption option = ResolveOption.Silent, int msecTimeOut = 3000)
		{
			if (this.SkipResolution)
			{
				return this.CreateShellItemNoResolution();
			}
			ShellItem shellItem = this.CreateShellItem(hwnd, option, msecTimeOut, true, false);
			if (!shellItem.Available)
			{
				shellItem = this.CreateShellItemNoResolution();
			}
			return shellItem;
		}

		public byte[] CreateIDL(IntPtr hwnd, ResolveOption option, int msecTimeOut)
		{
			if (!ShellMethods.IsIDLNullOrEmpty(this.IDL))
			{
				return this.IDL;
			}
			if (!string.IsNullOrEmpty(this.Path))
			{
				using (ShellItem shellItem = new ShellItem(this.Path, hwnd, option, msecTimeOut))
				{
					if (shellItem.Available)
					{
						this.IDL = shellItem.IDL;
						return shellItem.IDL;
					}
				}
				using (ShellItem shellItem2 = ShellItem.SimpleIDLIst(this.Path))
				{
					this.IDL = shellItem2.IDL;
					return shellItem2.IDL;
				}
			}
			return null;
		}

		void EnsurePath()
		{
			if (string.IsNullOrEmpty(this.Path) && !ShellMethods.IsIDLNullOrEmpty(this.IDL))
			{
				using (ShellItem shellItem = new ShellItem(this.IDL, false))
				{
					this.Path = shellItem.Path;
				}
			}
		}

		public bool CanDragDrop
		{
			get
			{
				return true;
			}
		}

		public bool UseCommandID
		{
			get
			{
				return this.Type == CommandType.BuiltIn || this.Type == CommandType.ScriptingCommand;
			}
		}

		public bool UseIconResource
		{
			get
			{
				return !string.IsNullOrEmpty(this.IconResource);
			}
		}

		public bool IgnoreClickEvent
		{
			get
			{
				return this.Type == CommandType.BuiltIn && this.CommandID == 22;
			}
		}

		public bool MatchWithBuiltinID(BuiltinCommandID id)
		{
			return this.Type == CommandType.BuiltIn && this.CommandID == (int)id;
		}

		public static int ExtractIDFromDataObject(IDataObject dataObject)
		{
			if (dataObject.QueryDataFormats(ClipboardFormats.CommandButtonInfo))
			{
				using (GlobalMemoryObject globalMemoryObject = dataObject.Extract(ClipboardFormats.CommandButtonInfo))
				{
					int result = 0;
					if (globalMemoryObject != null && globalMemoryObject.Pointer != IntPtr.Zero)
					{
						result = Marshal.ReadInt32(globalMemoryObject.Pointer);
					}
					return result;
				}
				return 0;
			}
			return 0;
		}

		public bool IsIdentical(CommandButtonInfo cbi)
		{
			return this == cbi || (this.IDObject != null && this.IDObject == cbi.IDObject);
		}

		public static bool BuiltInSubCommandHasMenu(BuiltinCommandID id)
		{
			if (id <= BuiltinCommandID.MiscTool)
			{
				if (id - BuiltinCommandID.Group > 2 && id != BuiltinCommandID.MiscTool)
				{
					return false;
				}
			}
			else if (id != BuiltinCommandID.RecentFile && id != BuiltinCommandID.StopPreview)
			{
				return false;
			}
			return true;
		}

		public void Save(string path)
		{
			try
			{
				using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read))
				{
					XElement xelement = new XElement("CommandButtonInfo");
					XElement xelement2 = new XElement("MetaData");
					xelement2.Add(new XElement("DateCreated", DateTime.Now));
					xelement2.Add(new XElement("Author", string.Empty));
					xelement2.Add(new XElement("Contact", string.Empty));
					xelement2.Add(new XElement("Description", string.Empty));
					xelement2.Add(new XElement("Version", string.Empty));
					XElement content = this.SerializeToXElement();
					xelement.Add(xelement2);
					xelement.Add(content);
					xelement.Save(fileStream);
				}
			}
			catch
			{
			}
		}

		public static CommandButtonInfo Load(string path)
		{
			try
			{
				using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					XElement xelement = XElement.Load(fileStream);
					if (xelement != null)
					{
						XElement xelement2 = xelement.Element("CommandButton");
						if (xelement2 != null)
						{
							return new CommandButtonInfo(xelement2, null, true);
						}
					}
				}
			}
			catch
			{
			}
			return null;
		}

		static volatile int serialNumber = 1;

		int persistentID;

		byte[] idl;

		bool fIsFolder;

		bool fIsFolderRetrieved;

		public static string FilterString = "Command Button file (*.QTTabBarCommand)|*.QTTabBarCommand";
	}
}
