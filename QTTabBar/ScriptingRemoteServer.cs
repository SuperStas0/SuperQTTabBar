using System;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ScriptingRemoteServer
	{
		public ScriptingRemoteServer()
		{
			try
			{
				ChannelServices.RegisterChannel(new IpcServerChannel("QTTabBarScriptingChannel", ScriptingHelper.MakePortName(PInvoke.GetCurrentProcessId())), true);
				this.provider = new RemoteObjectProvider();
				this.objRef = RemotingServices.Marshal(this.provider, "ScriptingProvider", typeof(RemoteObjectProvider));
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "Failed to create ScriptingServer. ShellProcess is " + QEnvironment.IsShellProcess.ToString());
			}
		}

		RemoteObjectProvider provider;

		ObjRef objRef;
	}
}
