using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class FolderLocationTextBox : TextBox
	{
		public Button BuddyButton
		{
			get
			{
				return this.buddyButton;
			}
			set
			{
				if (this.buddyButton != null)
				{
					this.buddyButton.Click -= this.buddyButton_Click;
				}
				this.buddyButton = value;
				if (this.buddyButton != null)
				{
					this.buddyButton.Click += this.buddyButton_Click;
				}
			}
		}

		protected override void OnTextChanged(EventArgs e)
		{
			if (this.TextLength == 0)
			{
				this.ItemIDList = null;
			}
			base.OnTextChanged(e);
		}

		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			this.ValidateLocation();
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == Keys.Return)
			{
				this.ValidateLocation();
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		void ValidateLocation()
		{
			this.ItemIDList = null;
			if (this.TextLength > 0)
			{
				using (ShellItem shellItem = new ShellItem(this.Text, base.Handle, ResolveOption.Silent, 200))
				{
					if (shellItem.Available)
					{
						this.ItemIDList = shellItem;
						if (PathString.IsNamespace(shellItem.Path))
						{
							this.Text = shellItem.DisplayName;
						}
					}
					else
					{
						using (ShellItem shellItem2 = ShellItem.SimpleIDLIst(this.Text))
						{
							if (shellItem2.Available)
							{
								this.ItemIDList = shellItem2;
							}
						}
					}
				}
			}
		}

		public void InitializeLocation(ItemIDList idl)
		{
			base.Clear();
			this.ItemIDList = idl;
			using (ShellItem shellItem = new ShellItem(this.ItemIDList, false))
			{
				if (shellItem.Available)
				{
					if (PathString.IsNamespace(shellItem.Path))
					{
						this.Text = shellItem.DisplayName;
					}
					else
					{
						this.Text = shellItem.Path;
					}
				}
			}
		}

		public ItemIDList ItemIDList { get; set; }

		void buddyButton_Click(object sender, EventArgs e)
		{
			using (ShellItem shellItem = new ShellItem(this.ItemIDList, false))
			{
				using (FolderBrowserDialogEx folderBrowserDialogEx = new FolderBrowserDialogEx())
				{
					if (shellItem.Available)
					{
						folderBrowserDialogEx.InitialFolder = shellItem;
					}
					if (DialogResult.OK == folderBrowserDialogEx.ShowDialog(base.Handle))
					{
						using (ShellItem shellItem2 = new ShellItem(folderBrowserDialogEx.PIDL, true))
						{
							if (shellItem2.Available)
							{
								this.ItemIDList = shellItem2;
								if (PathString.IsNamespace(shellItem2.Path))
								{
									this.Text = shellItem2.DisplayName;
								}
								else
								{
									this.Text = shellItem2.Path;
								}
							}
						}
					}
				}
			}
		}

		Button buddyButton;
	}
}
