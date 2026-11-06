using System;
using System.Runtime.Remoting.Lifetime;

namespace QTTabBarLib
{
	sealed class RemoteObjectProvider : MarshalByRefObject
	{
		public override object InitializeLifetimeService()
		{
			ILease lease = base.InitializeLifetimeService() as ILease;
			if (lease.CurrentState == LeaseState.Initial)
			{
				lease.InitialLeaseTime = TimeSpan.Zero;
			}
			return lease;
		}

		public ScriptingRemoteObject CreateRemoteObjectForProcess()
		{
			return new ScriptingRemoteObject();
		}
	}
}
