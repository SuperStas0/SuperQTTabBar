using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib
{
	[ComVisible(true)]
	public class ShellExtensionManager
	{
		[ComRegisterFunction]
		static void Register(Type t)
		{
		}

		[ComUnregisterFunction]
		static void Unregister(Type t)
		{
			try
			{
				ShellExtHelper.InstallItemContextMenuHandler(false);
				ShellExtHelper.InstallBackgroundContextMenuHandler(false, true);
				ShellExtHelper.InstallFolderStaticVerbs(false);
				ShellExtHelper.DeleteAutoPlayHandler();
			}
			catch (Exception)
			{
			}
		}
	}
}
