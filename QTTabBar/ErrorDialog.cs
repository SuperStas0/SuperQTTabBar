using System;
using System.IO;
using System.Windows.Forms;

namespace QTTabBarLib
{
	static class ErrorDialog
	{
		public static IntPtr Show(ErrorKind errorType, IntPtr hwndOwner, string str, string strTitle = null, string strOptinal = null)
		{
			Config.Initialize(false);
			if (string.IsNullOrEmpty(strTitle))
			{
				strTitle = StringResources.Dialogs.Error[0];
			}
			switch (errorType)
			{
			case ErrorKind.UnknownGroupName:
				if (!Config.Bool(Scts.NoDialogForUnknownGroup))
				{
					return MessageForm.Show(hwndOwner, StringResources.Dialogs.Error[4] + "\n\n" + str, strTitle, MessageBoxIcon.Hand, 10000, Scts.NoDialogForUnknownGroup);
				}
				goto IL_254;
			case ErrorKind.InvalidGroupMember:
				if (!Config.Bool(Scts.NoDialogForInvalidGroupMember))
				{
					return MessageForm.Show(hwndOwner, StringResources.Dialogs.Error[5] + "\n\n" + str, strTitle, MessageBoxIcon.Hand, 10000, Scts.NoDialogForInvalidGroupMember);
				}
				goto IL_254;
			case ErrorKind.EmptyGroup:
				if (!Config.Bool(Scts.NoDialogForEmptyGroup))
				{
					return MessageForm.Show(hwndOwner, StringResources.Dialogs.Error[6] + "\n\n" + str, strTitle, MessageBoxIcon.Hand, 10000, Scts.NoDialogForEmptyGroup);
				}
				goto IL_254;
			case ErrorKind.EmptyGroupFile:
				if (!Config.Bool(Scts.NoDialogForEmptyGroupFile))
				{
					return MessageForm.Show(hwndOwner, str, strTitle, MessageBoxIcon.Hand, 10000, Scts.NoDialogForEmptyGroupFile);
				}
				goto IL_254;
			case ErrorKind.GroupNotProcessed:
				MessageForm.Show(hwndOwner, StringResources.Dialogs.Error[11], strTitle, MessageBoxIcon.Hand, 10000);
				goto IL_254;
			case ErrorKind.DeadLink:
				MessageForm.Show(hwndOwner, string.Format(StringResources.Dialogs.Error[2], str), strTitle, MessageBoxIcon.Hand, 10000, false, PathString.IsNetwork(strOptinal), strOptinal);
				goto IL_254;
			case ErrorKind.FileNotFound:
				MessageForm.Show(hwndOwner, string.Format(StringResources.Dialogs.Error[3], str), strTitle, MessageBoxIcon.Hand, 10000, false, PathString.IsNetwork(strOptinal), strOptinal);
				goto IL_254;
			case ErrorKind.PluginException:
				if (!Config.Bool(Scts.NoDialogForPluginException))
				{
					return MessageForm.Show(hwndOwner, str, strTitle, MessageBoxIcon.Hand, 30000, Scts.NoDialogForPluginException);
				}
				goto IL_254;
			case ErrorKind.InvalidLanguageXMLFile:
				MessageForm.ShowWithoutStringResource(hwndOwner, str, strTitle, MessageBoxIcon.Hand, 30000, false, false);
				goto IL_254;
			case ErrorKind.InvalidButtonSkinImage:
				MessageForm.Show(hwndOwner, str, strTitle, MessageBoxIcon.Hand, -1, true, false, null);
				goto IL_254;
			case ErrorKind.AppTokensNotReplaced:
				MessageForm.Show(hwndOwner, str, strTitle, MessageBoxIcon.Hand, 10000);
				goto IL_254;
			case ErrorKind.EnableShellExecuteHooksNotFound:
				MessageForm.Show(hwndOwner, "EnableShellExecuteHook.exe was not found.\r\n\r\nThe file must be at \"Program Files\\QTTabBar\\ShellExt\\ShellExecuteHook\"", "QTTabBar", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				goto IL_254;
			case ErrorKind.CreatingCommandButtonTakesTooMuchTime:
				if (!Config.Bool(Scts.NoDialogForCommandButtonCreationTime))
				{
					return MessageForm.Show(hwndOwner, str, strTitle, MessageBoxIcon.Asterisk, 10000, Scts.NoDialogForCommandButtonCreationTime);
				}
				goto IL_254;
			}
			MessageForm.Show(hwndOwner, str, strTitle, MessageBoxIcon.Hand, -1, true, false, null);
			IL_254:
			return IntPtr.Zero;
		}

		public static IntPtr Show(ErrorKind errorType, Exception ex)
		{
			string strMessage = "";
			if (errorType != ErrorKind.ConfigSerialization)
			{
				if (errorType - ErrorKind.ConfigDeserialization <= 7)
				{
					strMessage = "Error when trying to restore settings from file.\r\nException message: " + ex.Message + "\r\n\r\n" + errorType.ToString();
				}
			}
			else
			{
				strMessage = "Error when saving settings to file.\r\nException message: " + ex.Message + "\r\n\r\n" + errorType.ToString();
			}
			return MessageForm.Show(IntPtr.Zero, strMessage, "Error", MessageBoxIcon.Hand, -1, true, false, null);
		}

		public static void ShowOnDriveError(string path, IntPtr hwnd)
		{
			try
			{
				if (new DriveInfo(path).DriveType == DriveType.CDRom)
				{
					string str = string.Format(StringResources.Dialogs.Error[1], "'" + path + "'");
					if (ExplorerManager.CurrentExplorerIsRooted)
					{
						str = str + "\n\n" + StringResources.Dialogs.Error[20];
					}
					if ((int)MessageForm.Show(hwnd, str + "\n\n" + StringResources.Dialogs.Error[19], string.Empty, MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk, 10000, true, PathString.IsNetwork(path), path) == 6)
					{
						DeviceHelper.OpenTray(path);
					}
				}
				else
				{
					ErrorDialog.ShowOnNavigationCanceled(path, true, hwnd);
				}
			}
			catch
			{
			}
		}

		public static void ShowOnNavigationCanceled(string path, bool fModal, IntPtr hwnd)
		{
			string text = string.Format(StringResources.Dialogs.Error[1], "'" + (path ?? "unknown path") + "'");
			if (ExplorerManager.CurrentExplorerIsRooted)
			{
				text = text + "\n\n" + StringResources.Dialogs.Error[20];
			}
			MessageForm.Show(hwnd, text, string.Empty, MessageBoxIcon.Asterisk, 10000, fModal, PathString.IsNetwork(path), path);
		}
	}
}
