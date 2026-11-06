using System;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;

namespace QTTabBarLib
{
	static class ScriptingRedirectClient
	{
		public static ScriptingRemoteObject GetObject(int processID)
		{
			if (!ScriptingRedirectClient.fChannelRegistered)
			{
				try
				{
					ChannelServices.RegisterChannel(new IpcClientChannel("QTTabBarScriptingRedirectClient", null), true);
					ScriptingRedirectClient.fChannelRegistered = true;
				}
				catch (Exception ex)
				{
					DebugUtil.AppendToCriticalExceptionLog(ex, "Failed to create ScriptingRedirectClient.");
					throw ex;
				}
			}
			ScriptingRemoteObject result;
			try
			{
				RemoteObjectProvider remoteObjectProvider = (RemoteObjectProvider)Activator.GetObject(typeof(RemoteObjectProvider), "ipc://" + ScriptingHelper.MakePortName(processID) + "/ScriptingProvider");
				if (remoteObjectProvider == null)
				{
					throw new Exception();
				}
				result = remoteObjectProvider.CreateRemoteObjectForProcess();
			}
			catch (Exception ex2)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex2, "Failed to activate ScriptingRemoteObject, in the shell.");
				throw ex2;
			}
			return result;
		}

		static bool fChannelRegistered;
	}
}
