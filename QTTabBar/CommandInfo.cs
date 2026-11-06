using System;
using System.Collections.Generic;

namespace QTTabBarLib
{
	sealed class CommandInfo : CommandInfoBase
	{
		public CommandInfo(CommandInfoBase infoBase)
		{
			base.Command = infoBase.Command;
			base.ScriptingCommand = infoBase.ScriptingCommand;
			base.Options = infoBase.Options;
			base.Scripting = infoBase.Scripting;
			base.ReturnType = infoBase.ReturnType;
			base.Hwnd = infoBase.Hwnd;
			base.Int = infoBase.Int;
			base.Ints = infoBase.Ints;
			base.Str = infoBase.Str;
			base.Strs = infoBase.Strs;
			base.IDL = infoBase.IDL;
			base.IDLs = infoBase.IDLs;
			base.Bool = infoBase.Bool;
			base.Object = infoBase.Object;
			base.TargetView = infoBase.TargetView;
		}

		public CommandInfo(BarCommand command)
		{
			base.Command = command;
		}

		public CommandInfo(BarCommand command, MenuItemArguments mia)
		{
			base.Command = command;
			this.Mia = mia;
		}

		public CommandInfo(BarCommand command, string str, BarCommandOptions options = (BarCommandOptions)0)
		{
			base.Command = command;
			base.Str = str;
			base.Options = options;
		}

		public CommandInfo(BarCommand command, string[] strs, BarCommandOptions options = (BarCommandOptions)0)
		{
			base.Command = command;
			base.Strs = strs;
			base.Options = options;
		}

		public CommandInfo(BarCommand command, byte[] idl, BarCommandOptions options = (BarCommandOptions)0, int index = 0, CommandReturnType returnType = CommandReturnType.None)
		{
			base.Command = command;
			base.IDL = idl;
			base.Options = options;
			base.Int = index;
			base.ReturnType = returnType;
		}

		public CommandInfo(BarCommand command, IList<byte[]> idls, BarCommandOptions options)
		{
			base.Command = command;
			base.IDLs = new List<byte[]>(idls);
			base.Options = options;
		}

		public CommandInfo(BarCommand command, int index, BarCommandOptions options = (BarCommandOptions)0)
		{
			base.Command = command;
			base.Int = index;
			base.Options = options;
		}

		public CommandInfo(BarCommand command, TargetView targetView)
		{
			base.Command = command;
			base.TargetView = targetView;
		}

		public CommandInfo(BarCommand command, BarCommandArg arg, BarCommandOptions options = (BarCommandOptions)0)
		{
			base.Command = command;
			base.Int = (int)arg;
			base.Options = options;
		}

		public CommandInfo(BarCommand command, QTabItem tab)
		{
			base.Command = command;
			this.Tab = tab;
		}

		public void CopyDataToBase(CommandInfoBase infoBase)
		{
			infoBase.ReturnInt32 = base.ReturnInt32;
			infoBase.ReturnBoolean = base.ReturnBoolean;
			infoBase.ReturnString = base.ReturnString;
			infoBase.ReturnInt32Array = base.ReturnInt32Array;
			infoBase.ReturnStringArray = base.ReturnStringArray;
			infoBase.ReturnByteArray = base.ReturnByteArray;
			infoBase.ReturnObject = base.ReturnObject;
		}

		public List<ShellItem> ShellItems { get; set; }

		public QTabItem Tab;

		public MenuItemArguments Mia;
	}
}
