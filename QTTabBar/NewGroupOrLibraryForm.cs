using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class NewGroupOrLibraryForm : DpiAwareForm
	{
		NewGroupOrLibraryForm(QTabItem tab, QTabControl.QTabCollection tabs)
		{
			this.tab = tab;
			this.tabs = tabs;
			this.InitializeComponent();
			this.textBox1.Text = tab.Text;
			this.Text = StringResources.Dialogs.Group[0];
			this.label1.Text = StringResources.Dialogs.Group[1];
			this.cbAddAll.Text = StringResources.Dialogs.Group[2];
			this.buttonOK.Text = StringResources.Dialogs.Buttons[0];
			this.buttonCancel.Text = StringResources.Dialogs.Buttons[1];
			base.ActiveControl = this.textBox1;
			this.Font = Graphic.CreateDefaultFont();
			if (DpiManager.GetDpiForWindow(PInvoke.GetActiveWindow()) != 96)
			{
				base.ScaleBeforeHandleIsCreatedCore();
			}
		}

		public static NewGroupOrLibraryForm CreateNewGroupForm(QTabItem tab, QTabControl.QTabCollection tabs)
		{
			return new NewGroupOrLibraryForm(tab, tabs);
		}

		public static string Create(string strSuggestedName, QTabItem tabCurrent, IEnumerable<QTabItem> tabs)
		{
			GroupItemInfo groupItemInfo = new GroupItemInfo(strSuggestedName);
			if (tabCurrent != null)
			{
				groupItemInfo.Add(tabCurrent.CurrentIDL, tabCurrent.Locked);
			}
			if (tabs != null)
			{
				foreach (QTabItem qtabItem in tabs)
				{
					if (qtabItem != tabCurrent && !ShellMethods.IsIDLNullOrEmpty(qtabItem.CurrentIDL))
					{
						groupItemInfo.Add(qtabItem.CurrentIDL, qtabItem.Locked);
					}
				}
			}
			GroupManager.Add(groupItemInfo);
			return groupItemInfo.Name;
		}

		public static string Create(string strSuggestedName, IEnumerable<byte[]> lstIDL)
		{
			if (string.IsNullOrWhiteSpace(strSuggestedName))
			{
				strSuggestedName = "New Group";
			}
			GroupItemInfo groupItemInfo = new GroupItemInfo(strSuggestedName);
			foreach (byte[] array in lstIDL)
			{
				if (!ShellMethods.IsIDLNullOrEmpty(array))
				{
					groupItemInfo.Add(array, false);
				}
			}
			if (groupItemInfo.Items.Count > 0)
			{
				GroupManager.InitializeForScripting();
				GroupManager.Add(groupItemInfo);
				return groupItemInfo.Name;
			}
			return null;
		}

		public static string CreateNew(IntPtr hwndExplr)
		{
			using (ModalSetter.Activate(hwndExplr))
			{
				using (FolderBrowserDialogEx folderBrowserDialogEx = new FolderBrowserDialogEx())
				{
					if (DialogResult.OK == folderBrowserDialogEx.ShowDialog(hwndExplr) && !string.IsNullOrEmpty(folderBrowserDialogEx.DisplayName))
					{
						using (ShellItem shellItem = new ShellItem(folderBrowserDialogEx.PIDL, true))
						{
							if (shellItem.Available)
							{
								GroupItemInfo groupItemInfo = new GroupItemInfo(folderBrowserDialogEx.DisplayName);
								groupItemInfo.Add(shellItem.IDL, false);
								GroupManager.Add(groupItemInfo);
								return groupItemInfo.Name;
							}
						}
					}
				}
			}
			return null;
		}

		NewGroupOrLibraryForm(string initialName, bool fTab)
		{
			this.fCurrentModeIsLibrary = true;
			this.InitializeComponent();
			this.textBox1.Text = initialName;
			this.Text = StringResources.Dialogs.Library[0] + " - " + initialName;
			this.label1.Text = StringResources.Dialogs.Library[1];
			this.cbAddAll.Text = StringResources.Dialogs.Library[2];
			this.buttonOK.Text = StringResources.Dialogs.Buttons[0];
			this.buttonCancel.Text = StringResources.Dialogs.Buttons[1];
			this.cbAddAll.Visible = fTab;
			base.ActiveControl = this.textBox1;
			this.Font = Graphic.CreateDefaultFont();
			if (DpiManager.GetDpiForWindow(PInvoke.GetActiveWindow()) != 96)
			{
				base.ScaleBeforeHandleIsCreatedCore();
			}
		}

		public static NewGroupOrLibraryForm CreateNewLibraryForm(string initialName, bool fTab)
		{
			return new NewGroupOrLibraryForm(initialName, fTab);
		}

		public string LibraryName
		{
			get
			{
				string text = PathString.SanitizeNameString(PathString.LimitLength(this.textBox1.Text, 255));
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "New library";
				}
				return text;
			}
		}

		public bool AllTabs
		{
			get
			{
				return this.cbAddAll.Checked;
			}
		}

		void textBox1_TextChanged(object sender, EventArgs e)
		{
			this.buttonOK.Enabled = (this.textBox1.Text.Length != 0);
		}

		void buttonOK_Click(object sender, EventArgs e)
		{
			if (!this.fCurrentModeIsLibrary)
			{
				if (this.cbAddAll.Checked)
				{
					NewGroupOrLibraryForm.Create(this.textBox1.Text, this.tab, this.tabs);
					return;
				}
				NewGroupOrLibraryForm.Create(this.textBox1.Text, this.tab, null);
			}
		}

		bool fCurrentModeIsLibrary;

		QTabItem tab;

		QTabControl.QTabCollection tabs;
	}
}
