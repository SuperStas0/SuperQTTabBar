using System;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ScriptingRemoteObject : ScriptingObject
	{
		public override bool InvokeCommand(CommandInfoBase info)
		{
			try
			{
				IntPtr hwnd = info.Hwnd;
				base.ReturnInt32 = 0;
				base.ReturnBoolean = false;
				base.ReturnString = null;
				base.ReturnInt32Array = null;
				base.ReturnStringArray = null;
				base.ReturnByteArray = null;
				base.ReturnObject = null;
				base.ExceptionString = null;
				int currentProcessId = PInvoke.GetCurrentProcessId();
				int windowProcessId = PInvoke.GetWindowProcessId(hwnd);
				if (windowProcessId == 0)
				{
					Marshal.ThrowExceptionForHR(-2147483642);
				}
				else if (windowProcessId != currentProcessId)
				{
					ScriptingRemoteObject @object = ScriptingRedirectClient.GetObject(windowProcessId);
					bool result = @object.InvokeCommand(info);
					base.ReturnInt32 = @object.ReturnInt32;
					base.ReturnBoolean = @object.ReturnBoolean;
					base.ReturnString = @object.ReturnString;
					base.ReturnInt32Array = @object.ReturnInt32Array;
					base.ReturnStringArray = @object.ReturnStringArray;
					base.ReturnByteArray = @object.ReturnByteArray;
					base.ReturnObject = @object.ReturnObject;
					base.ExceptionString = @object.ExceptionString;
					return result;
				}
				ExplorerManager explorerManager = InstanceManager.ExplorerManagerFromHandle(hwnd);
				if (explorerManager != null && !explorerManager.IsClosing && !explorerManager.IsDisposed)
				{
					bool result2 = (bool)explorerManager.Invoke(new Func<bool>(() => explorerManager.InvokeCommand(info)), null);
					base.MakeReturnValues(info);
					return result2;
				}
			}
			catch (Exception ex)
			{
				base.ExceptionString = base.ExceptionString + ex.GetType().Name + ": " + ex.Message;
			}
			return false;
		}

		public override bool InvokeDesktopCommand(CommandInfoBase info)
		{
			try
			{
				base.ReturnInt32 = 0;
				base.ReturnBoolean = false;
				base.ReturnString = null;
				base.ReturnInt32Array = null;
				base.ReturnStringArray = null;
				base.ReturnByteArray = null;
				base.ReturnObject = null;
				base.ExceptionString = null;
				DesktopTool desktopTool = InstanceManager.DesktopTool;
				if (desktopTool != null && !desktopTool.IsDisposed && desktopTool.IsHandleCreated)
				{
					bool result = desktopTool.InvokeDesktopCommand(info);
					base.ReturnInt32 = info.ReturnInt32;
					base.ReturnBoolean = info.ReturnBoolean;
					base.ReturnString = info.ReturnString;
					base.ReturnInt32Array = info.ReturnInt32Array;
					base.ReturnStringArray = info.ReturnStringArray;
					base.ReturnByteArray = info.ReturnByteArray;
					base.ReturnObject = info.ReturnObject;
					return result;
				}
			}
			catch (Exception ex)
			{
				base.ExceptionString = base.ExceptionString + ex.GetType().Name + ": " + ex.Message;
			}
			return false;
		}
	}
}
