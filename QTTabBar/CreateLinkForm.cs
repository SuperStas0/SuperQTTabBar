using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	partial class CreateLinkForm : DpiAwareForm
	{
		public CreateLinkForm(string pathLink, string pathTarget)
		{
			this.InitializeComponent();
			this.Font = Graphic.CreateDefaultFont();
			this.tbLink.Text = pathLink;
			this.tbTarget.Text = pathTarget;
			base.ScaleBeforeHandleIsCreated(base.Location);
		}

		public string LinkPath
		{
			get
			{
				return this.tbLink.Text;
			}
		}

		public string TargetPath
		{
			get
			{
				return this.tbTarget.Text;
			}
		}

		public LinkType LinkType
		{
			get
			{
				if (this.rbJunction.Checked)
				{
					return LinkType.Junction;
				}
				if (this.rbHard.Checked)
				{
					return LinkType.HardLink;
				}
				return LinkType.SymbolicLink;
			}
		}

		public IntPtr OwnerHandle { get; set; }

		public event EventHandler<PathValidatingEventArg> PathValidating;

		public event EventHandler OKClick;

		string TypeToName()
		{
			LinkType linkType = this.LinkType;
			if (linkType == LinkType.Junction)
			{
				return "junction";
			}
			if (linkType != LinkType.HardLink)
			{
				return "Symbolic link";
			}
			return "hard link";
		}

		void btnBrowseLink_Click(object sender, EventArgs e)
		{
			using (SaveFileDialog sfd = new SaveFileDialog())
			{
				sfd.FileOk += delegate(object s, CancelEventArgs ce)
				{
					if (File.Exists(sfd.FileName) || Directory.Exists(sfd.FileName))
					{
						MessageBox.Show(this, "Can't create symbolic link or junction with an existing file name.", "QTTabBar", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ce.Cancel = true;
					}
				};
				sfd.OverwritePrompt = false;
				sfd.Title = "Creating a " + this.TypeToName();
				if (DialogResult.OK == sfd.ShowDialog())
				{
					this.tbLink.Text = sfd.FileName;
				}
			}
		}

		void btnBrowseTarget_Click(object sender, EventArgs e)
		{
			string path = string.Empty;
			string fileName = string.Empty;
			try
			{
				path = Path.GetDirectoryName(this.tbTarget.Text);
				fileName = PathString.GetFileName(this.tbTarget.Text);
			}
			catch
			{
			}
			using (ShellItem shellItem = new ShellItem(path))
			{
				using (FileOpenDialogEx fileOpenDialogEx = new FileOpenDialogEx(false))
				{
					if (shellItem.Available)
					{
						fileOpenDialogEx.SetFolder(shellItem);
					}
					fileOpenDialogEx.SetFileName(fileName);
					if (DialogResult.OK == fileOpenDialogEx.ShowDialog(base.Handle))
					{
						IShellItemArray shellItemArray = fileOpenDialogEx.ShellItemArray;
						if (shellItemArray != null)
						{
							try
							{
								List<IntPtr> list = shellItemArray.ExtractToPidl();
								if (list.Count == 1 && list[0] != IntPtr.Zero)
								{
									using (ShellItem shellItem2 = new ShellItem(list[0], false))
									{
										string path2 = shellItem2.Path;
										bool flag = true;
										if (this.PathValidating != null)
										{
											PathValidatingEventArg pathValidatingEventArg = new PathValidatingEventArg(this.LinkPath, path2, this.LinkType);
											this.PathValidating(this, pathValidatingEventArg);
											flag = pathValidatingEventArg.OK;
										}
										if (flag)
										{
											this.tbTarget.Text = path2;
										}
										else
										{
											MessageBox.Show("The specified path is not valid to create a " + this.TypeToName() + ".");
										}
									}
								}
								list.FreePidls();
							}
							finally
							{
								Marshal.ReleaseComObject(shellItemArray);
							}
						}
					}
				}
			}
		}

		void btnOK_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.OKClick != null)
				{
					this.OKClick(this, EventArgs.Empty);
				}
			}
			catch (Exception ex)
			{
				MessageForm.Show(base.Handle, ex.Message, "QTTabBar", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			base.Close();
		}

		void btnCancel_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		void CreateLinkForm_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\u001b')
			{
				base.Close();
				return;
			}
			if (e.KeyChar == '\r')
			{
				this.btnOK.PerformClick();
			}
		}

		protected override void OnClosed(EventArgs e)
		{
			base.OnClosed(e);
			if (this.OwnerHandle != IntPtr.Zero)
			{
				WindowUtil.BringExplorerToFront(this.OwnerHandle);
			}
		}
	}
}
