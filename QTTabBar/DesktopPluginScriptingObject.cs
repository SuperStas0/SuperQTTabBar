using System;

namespace QTTabBarLib
{
	sealed class DesktopPluginScriptingObject : ScriptingObject
	{
		public DesktopPluginScriptingObject(DesktopTool desktopTool)
		{
			this._desktopTool = desktopTool;
		}

		public override bool InvokeCommand(CommandInfoBase info)
		{
			throw new NotImplementedException();
		}

		public override bool InvokeDesktopCommand(CommandInfoBase info)
		{
			try
			{
				if (this._desktopTool.IsHandleCreated)
				{
					bool result = this._desktopTool.InvokeDesktopCommand(info);
					base.MakeReturnValues(info);
					return result;
				}
			}
			catch (Exception ex)
			{
				base.ExceptionString = base.ExceptionString + ex.GetType().Name + ": " + ex.Message;
			}
			return false;
		}

		DesktopTool _desktopTool;
	}
}
