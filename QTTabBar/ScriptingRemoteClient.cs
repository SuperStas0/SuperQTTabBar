using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class ScriptingRemoteClient
	{
		public static ScriptingRemoteObject GetObject(bool fShell)
		{
			if (!ScriptingRemoteClient.fChannelRegistered)
			{
				try
				{
					ChannelServices.RegisterChannel(new IpcClientChannel("QTTabBarScriptingClient", null), true);
					ScriptingRemoteClient.fChannelRegistered = true;
				}
				catch (Exception ex)
				{
					DebugUtil.AppendToCriticalExceptionLog(ex, "Failed to create ScriptingRemoteClient.");
					throw ex;
				}
			}
			ScriptingRemoteObject result;
			try
			{
				string text = ScriptingRemoteClient.SearchListeningPort(fShell);
				if (text != ScriptingRemoteClient.previousPortName || ScriptingRemoteClient.remoteObject == null)
				{
					ScriptingRemoteClient.previousPortName = text;
					RemoteObjectProvider remoteObjectProvider = (RemoteObjectProvider)Activator.GetObject(typeof(RemoteObjectProvider), "ipc://" + text + "/ScriptingProvider");
					if (remoteObjectProvider == null)
					{
						throw new Exception();
					}
					ScriptingRemoteClient.remoteObject = remoteObjectProvider.CreateRemoteObjectForProcess();
					result = ScriptingRemoteClient.remoteObject;
				}
				else
				{
					result = ScriptingRemoteClient.remoteObject;
				}
			}
			catch (Exception ex2)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex2, "Failed to create ScriptingRemoteClient.");
				throw ex2;
			}
			return result;
		}

		static string SearchListeningPort(bool fThrowIfNotShell)
		{
			string portNameShell = ScriptingHelper.MakePortName(WindowUtil.GetShellProcessID());
			string[] pipes = ScriptingRemoteClient.getPipes();
			if (pipes.FirstOrDefault((string p) => p == portNameShell) != null)
			{
				return portNameShell;
			}
			if (fThrowIfNotShell)
			{
				throw new Exception("IPC port to connect with the Shell process was not found.");
			}
			string text = pipes.FirstOrDefault((string p) => p.StartsWith(Scripting.RemotingPortName));
			if (text != null)
			{
				return text;
			}
			throw new Exception("No IPC port found.");
		}

		static string[] getPipes()
		{
			WIN32_FIND_DATA win32_FIND_DATA = default(WIN32_FIND_DATA);
			IntPtr intPtr = PInvoke.FindFirstFile("\\\\.\\pipe\\*", ref win32_FIND_DATA);
			if (W32.INVALID_HANDLE_VALUE != intPtr)
			{
				List<string> list = new List<string>();
				try
				{
					do
					{
						list.Add(win32_FIND_DATA.cFileName);
					}
					while (PInvoke.FindNextFile(intPtr, ref win32_FIND_DATA) != 0);
					return list.ToArray();
				}
				finally
				{
					PInvoke.FindClose(intPtr);
				}
			}
			return new string[0];
		}

		static ScriptingRemoteObject remoteObject;

		static bool fChannelRegistered;

		static string previousPortName;
	}
}
