using System;
using System.Drawing;
using Microsoft.Win32;

namespace QTTabBarLib
{
	sealed class ExtraViewResizer
	{
		public ExtraViewResizer(ExplorerManager explorerManager)
		{
			this.ExplorerManager = explorerManager;
		}

		public void OnExplorerResizing(Size sizeNew, Size sizeOld, bool fAllowInvisible, bool fInit)
		{
			if (!Config.Bool(Scts.ExtraViewNoKeepViewRatio))
			{
				if (((fAllowInvisible || fInit) ? this.ExplorerManager.Toolbars.IsSecondViewBarAvailable : this.ExplorerManager.Toolbars.IsSecondViewBarVisible) && sizeOld.Height != 0)
				{
					if (fInit)
					{
						using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
						{
							if (registryKey != null)
							{
								float num = Config.StringToSingle(registryKey.GetValue("ExtraViewWidthRatio2nd") as string, 0.3f);
								this.ExplorerManager.Toolbars.SecondViewBar.BaseBarPreferredSize = QMath.Round((float)sizeNew.Height * num);
								goto IL_EB;
							}
						}
					}
					this.ExplorerManager.Toolbars.SecondViewBar.BaseBarPreferredSize = QMath.Round((float)this.ExplorerManager.Toolbars.SecondViewBar.BaseBarSize * ((float)sizeNew.Height / (float)sizeOld.Height));
				}
				IL_EB:
				if (((fAllowInvisible || fInit) ? this.ExplorerManager.Toolbars.IsThirdViewBarAvailable : this.ExplorerManager.Toolbars.IsThirdViewBarVisible) && sizeOld.Width != 0)
				{
					if (fInit)
					{
						using (RegistryKey registryKey2 = RegistryUtil.OpenUserRoot("Volatile", false, false))
						{
							if (registryKey2 != null)
							{
								float num2 = Config.StringToSingle(registryKey2.GetValue("ExtraViewWidthRatio3rd") as string, 0.3f);
								this.ExplorerManager.Toolbars.ThirdViewBar.BaseBarPreferredSize = QMath.Round((float)sizeNew.Width * num2);
								return;
							}
						}
					}
					this.ExplorerManager.Toolbars.ThirdViewBar.BaseBarPreferredSize = QMath.Round((float)this.ExplorerManager.Toolbars.ThirdViewBar.BaseBarSize * ((float)sizeNew.Width / (float)sizeOld.Width));
				}
			}
		}

		ExplorerManager ExplorerManager { get; set; }
	}
}
