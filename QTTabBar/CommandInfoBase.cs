using System;
using System.Collections.Generic;

namespace QTTabBarLib
{
	[Serializable]
	class CommandInfoBase
	{
		public CommandInfoBase()
		{
		}

		public CommandInfoBase(BarCommand command)
		{
			this.Command = command;
		}

		public CommandInfoBase(BarCommand command, IntPtr hwnd, ScriptingCommand scriptingCommand)
		{
			this.Command = command;
			this.Hwnd = hwnd;
			this.ScriptingCommand = scriptingCommand;
		}

		public BarCommand Command { get; set; }

		public ScriptingCommand ScriptingCommand { get; set; }

		public BarCommandOptions Options { get; set; }

		public int Int { get; set; }

		public int[] Ints { get; set; }

		public string Str { get; set; }

		public string[] Strs { get; set; }

		public byte[] IDL { get; set; }

		public List<byte[]> IDLs { get; set; }

		public bool Bool { get; set; }

		public object Object { get; set; }

		public TargetView TargetView { get; set; }

		public IntPtr Hwnd { get; set; }

		public bool Scripting { get; set; }

		public bool Handled { get; set; }

		public CommandReturnType ReturnType { get; set; }

		public object MakeReturnValue()
		{
			switch (this.ReturnType)
			{
			case CommandReturnType.Int:
				return this.ReturnInt32;
			case CommandReturnType.Ints:
				return this.ReturnInt32Array;
			case CommandReturnType.Str:
				return this.ReturnString;
			case CommandReturnType.Strs:
				return this.ReturnStringArray;
			case CommandReturnType.Bytes:
				return this.ReturnByteArray;
			case CommandReturnType.Bool:
				return this.ReturnBoolean;
			case CommandReturnType.Object:
				return this.ReturnObject;
			default:
				return null;
			}
		}

		public ItemIDList ItemIDList
		{
			get
			{
				return (ItemIDList)this.IDL;
			}
		}

		public int ReturnInt32 { get; set; }

		public int[] ReturnInt32Array { get; set; }

		public string ReturnString { get; set; }

		public string[] ReturnStringArray { get; set; }

		public bool ReturnBoolean { get; set; }

		public byte[] ReturnByteArray { get; set; }

		public object ReturnObject { get; set; }
	}
}
