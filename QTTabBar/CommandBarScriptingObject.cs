using System;

namespace QTTabBarLib
{
	sealed class CommandBarScriptingObject : ScriptingObject
	{
		public CommandBarScriptingObject(ExplorerManager explorerManager, bool fIgnoreModKeys = false)
		{
			this.explorerManager = explorerManager;
			this.fIgnoreModKeys = fIgnoreModKeys;
		}

		public override bool InvokeCommand(CommandInfoBase info)
		{
			try
			{
				if (!this.explorerManager.IsClosing && !this.explorerManager.IsDisposed)
				{
					if (this.fIgnoreModKeys)
					{
						info.Options |= BarCommandOptions.IgnoreModKeys;
					}
					bool result = this.explorerManager.InvokeCommand(info);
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

		public override bool InvokeDesktopCommand(CommandInfoBase info)
		{
			throw new NotImplementedException();
		}

		ExplorerManager explorerManager;

		bool fIgnoreModKeys;
	}
}
