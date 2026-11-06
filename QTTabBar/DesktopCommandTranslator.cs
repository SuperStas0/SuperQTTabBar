using System;

namespace QTTabBarLib
{
	sealed class DesktopCommandTranslator : DefaultCommandTranslator
	{
		public DesktopCommandTranslator(ScriptingObject scriptingObject, CommandSite site) : base(scriptingObject, site)
		{
		}

		protected override void InvokeCore(CommandInfoBase info)
		{
			info.Handled = true;
			if (!base.RemoteObject.InvokeDesktopCommand(info) && base.RemoteObject.ExceptionString != null)
			{
				throw new Exception(base.RemoteObject.ExceptionString);
			}
		}
	}
}
