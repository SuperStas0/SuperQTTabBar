using System;
using System.Runtime.Remoting.Lifetime;

namespace QTTabBarLib
{
	abstract class ScriptingObject : MarshalByRefObject
	{
		public abstract bool InvokeCommand(CommandInfoBase info);

		public abstract bool InvokeDesktopCommand(CommandInfoBase info);

		public override object InitializeLifetimeService()
		{
			ILease lease = (ILease)base.InitializeLifetimeService();
			if (lease.CurrentState == LeaseState.Initial)
			{
				lease.InitialLeaseTime = (lease.RenewOnCallTime = TimeSpan.Zero);
			}
			return lease;
		}

		protected void MakeReturnValues(CommandInfoBase info)
		{
			this.ReturnInt32 = info.ReturnInt32;
			this.ReturnBoolean = info.ReturnBoolean;
			this.ReturnString = info.ReturnString;
			this.ReturnInt32Array = info.ReturnInt32Array;
			this.ReturnStringArray = info.ReturnStringArray;
			this.ReturnByteArray = info.ReturnByteArray;
			this.ReturnObject = info.ReturnObject;
		}

		public int ReturnInt32 { get; set; }

		public bool ReturnBoolean { get; set; }

		public string ReturnString { get; set; }

		public int[] ReturnInt32Array { get; set; }

		public string[] ReturnStringArray { get; set; }

		public byte[] ReturnByteArray { get; set; }

		public object ReturnObject { get; set; }

		public string ExceptionString { get; protected set; }
	}
}
