using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("D2BF470E-ED1C-487F-A300-2BD8835EB6CE")]
	public sealed class QManagementBar : BandObject
	{
		public QManagementBar()
		{
			Initializer.DoIt();
			base.Size = (base.MinSize = (base.MaxSize = Size.Empty));
		}

		protected override void OnExplorerAttached()
		{
			try
			{
				this.explorerManager = InstanceManager.Register(this, this.bandObjectSite);
				this.explorerManager.Initialize(this.hwndRebar);
				base.OnExplorerAttached();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public override int ShowDW(bool fShow)
		{
			try
			{
				if (fShow ^ this.fShownDW)
				{
					if (fShow)
					{
						if (this.explorerManager.ExplorerIsComplete)
						{
							this.explorerManager.InitializeNavigationStatus(false);
						}
						this.NowUserHidManagementBar = false;
						this.explorerManager.Toolbars.NowHidingManagementBarByCode = false;
					}
					else if (!this.explorerManager.Toolbars.NowHidingManagementBarByCode)
					{
						this.NowUserHidManagementBar = true;
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return base.ShowDW(fShow);
		}

		public override int CloseDW(uint dwReserved)
		{
			if (BandObject.HostedNotByExplorer)
			{
				return base.CloseDW(dwReserved);
			}
			try
			{
				this.explorerManager.Toolbars.ManagementBar = null;
				this.explorerManager = null;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return base.CloseDW(dwReserved);
		}

		public override int GetBandInfo(int dwBandID, uint dwViewMode, ref DESKBANDINFO dbi)
		{
			base.GetBandInfo(dwBandID, dwViewMode, ref dbi);
			try
			{
				if (dbi.dwMask.HasFlag(DBIM.MODEFLAGS))
				{
					dbi.dwModeFlags |= DBIMF.FIXED;
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 0;
		}

		public bool NowUserHidManagementBar { get; set; }

		[ComRegisterFunction]
		static void Register(Type t)
		{
			string text = t.GUID.ToString("B");
			string value = QEnvironment.IsJapanese ? "QT 基本機能バー" : "QT Base Toolbar";
			string value2 = QEnvironment.IsJapanese ? "他のツールバーが表示されていないときに基本機能を提供します。" : "Provides base functionality when other toolbars are not enabled.";
			using (RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey("CLSID\\" + text))
			{
				registryKey.SetValue(null, value);
				registryKey.SetValue("MenuText", value);
				registryKey.SetValue("HelpText", value2);
			}
			using (RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Internet Explorer\\Toolbar"))
			{
				registryKey2.SetValue(text, "QManagementBar");
			}
		}

		[ComUnregisterFunction]
		static void Unregister(Type t)
		{
			string text = t.GUID.ToString("B");
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Internet Explorer\\Toolbar"))
				{
					registryKey.DeleteValue(text, false);
				}
			}
			catch
			{
			}
			try
			{
				using (RegistryKey registryKey2 = Registry.ClassesRoot.OpenSubKey("CLSID", true))
				{
					registryKey2.DeleteSubKeyTree(text, false);
				}
			}
			catch
			{
			}
		}

		ExplorerManager explorerManager;
	}
}
