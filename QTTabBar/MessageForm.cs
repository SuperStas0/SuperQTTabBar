using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class MessageForm : DpiAwareForm
	{
		MessageForm(string strMessage, string strTitle, MessageBoxIcon icon, MessageBoxButtons buttons, int msecDuration, MessageForm.MessageFormInformation info)
		{
			this.InitializeComponent();
			WindowsFormsUtils.DisableCompatibleTextRenderings(this);
			base.SuspendLayout();
			this.Text = strTitle;
			this.labelMessage.Text = strMessage;
			this.duration = msecDuration;
			this.info = info;
			this.labelCounter.Text = (this.duration / 1000).ToString();
			if (this.info.SafeMode)
			{
				string[] array = Resources_String.ResourceManager.GetString("DialogButtons").Split(new char[]
				{
					';'
				});
				this.btnOk.Text = array[0];
				this.btnCancel.Text = array[1];
				this.resHash = Resources_String.ResourceManager.GetString("DialogFileHashComputer").Split(new char[]
				{
					';'
				});
				this.Font = new Font("Segoe UI", 9f);
			}
			else
			{
				this.btnOk.Text = StringResources.Dialogs.Buttons[0];
				this.btnCancel.Text = StringResources.Dialogs.Buttons[1];
				this.resHash = StringResources.Dialogs.FileHashComputer;
				this.resItems = StringResources.Global._Global[0];
				this.Font = Graphic.CreateDefaultFont();
			}
			int num = this.labelMessage.Height - this.labelMessage.MinimumSize.Height;
			if (this.info.ShowCheckbox)
			{
				num += 16;
				this.checkBoxNoShowAnymore.Text = ((icon == MessageBoxIcon.Question) ? StringResources.Dialogs._Dialog[0] : StringResources.Dialogs.Error[12]);
				this.checkBoxNoShowAnymore.Visible = true;
			}
			this.panel.Height += num;
			base.ClientSize = new Size(base.ClientSize.Width, base.ClientSize.Height + num);
			this.pictureBoxIcon.Size = new Size(32, 32);
			if (this.info.IsReporter)
			{
				this.btnOk.Visible = (this.btnDiagnostics.Visible = false);
				this.btnCancel.Visible = true;
			}
			else if (this.info.Diagnostics && !string.IsNullOrEmpty(this.info.ShareName) && PathString.IsNetwork(this.info.ShareName))
			{
				this.btnDiagnostics.Text = StringResources.Dialogs.Buttons[11];
				this.btnOk.Visible = (this.btnDiagnostics.Visible = true);
			}
			else if (buttons == MessageBoxButtons.OKCancel || buttons == MessageBoxButtons.YesNo || buttons == MessageBoxButtons.RetryCancel)
			{
				this.btnDiagnostics.Visible = false;
				this.btnOk.Visible = (this.btnCancel.Visible = true);
				base.AcceptButton = this.btnOk;
				base.CancelButton = this.btnCancel;
				if (buttons == MessageBoxButtons.YesNo)
				{
					this.btnOk.Text = StringResources.Dialogs.Buttons[4];
					this.btnCancel.Text = StringResources.Dialogs.Buttons[5];
					this.btnOk.DialogResult = DialogResult.Yes;
					this.btnCancel.DialogResult = DialogResult.No;
				}
				else if (buttons == MessageBoxButtons.RetryCancel)
				{
					this.btnOk.Text = "Retry";
					this.btnOk.DialogResult = DialogResult.Retry;
					this.btnCancel.DialogResult = DialogResult.Cancel;
				}
			}
			else
			{
				this.btnOk.Visible = true;
			}
			Icon icon2;
			if (icon <= MessageBoxIcon.Hand)
			{
				if (icon == MessageBoxIcon.None)
				{
					icon2 = null;
					this.sound = null;
					this.labelMessage.Left -= 32;
					this.labelMessage.Width += 32;
					goto IL_3EA;
				}
				if (icon == MessageBoxIcon.Hand)
				{
					icon2 = SystemIcons.Error;
					this.sound = SystemSounds.Hand;
					goto IL_3EA;
				}
			}
			else
			{
				if (icon == MessageBoxIcon.Question)
				{
					icon2 = SystemIcons.Question;
					this.sound = SystemSounds.Question;
					goto IL_3EA;
				}
				if (icon == MessageBoxIcon.Exclamation)
				{
					icon2 = SystemIcons.Exclamation;
					this.sound = SystemSounds.Exclamation;
					goto IL_3EA;
				}
			}
			icon2 = SystemIcons.Asterisk;
			this.sound = SystemSounds.Asterisk;
			IL_3EA:
			if (icon2 != null)
			{
				this.pictureBoxIcon.Image = icon2.ToBitmap();
			}
			base.ResumeLayout();
		}

		void CloseMessageForm()
		{
			this.timerClose.Enabled = false;
			this.OnClosing();
			base.Dispose();
		}

		void OnClosing()
		{
			if (this.checkBoxNoShowAnymore.Checked)
			{
				Config.Set(this.info.Section, true);
				Config.Save();
				this.NotifyOptionWindow();
			}
		}

		void NotifyOptionWindow()
		{
			IntPtr currentWindowHandle = OptionDialog.CurrentWindowHandle;
			if (currentWindowHandle != IntPtr.Zero)
			{
				PInvoke.PostMessage(currentWindowHandle, 32770, 0, 0);
			}
		}

		void CompoundBounds()
		{
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.KeyData == (Keys)131139)
			{
				ShellMethods.SetStringClipboard(this.Text + Environment.NewLine + Environment.NewLine + this.labelMessage.Text, true);
				return;
			}
			if (e.KeyData == Keys.Escape)
			{
				this.CloseMessageForm();
			}
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == Keys.Escape)
			{
				base.DialogResult = DialogResult.Cancel;
				return true;
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			List<IntPtr> obj = MessageForm.lstWindows;
			lock (obj)
			{
				MessageForm.lstWindows.Add(base.Handle);
			}
			this.hwndThis = base.Handle;
			base.OnHandleCreated(e);
		}

		protected override void OnHandleDestroyed(EventArgs e)
		{
			List<IntPtr> obj = MessageForm.lstWindows;
			lock (obj)
			{
				MessageForm.lstWindows.Remove(this.hwndThis);
			}
			base.OnHandleDestroyed(e);
		}

		protected override void WndProc(ref Message m)
		{
			switch (m.Msg)
			{
			case 32768:
				this.currentSize += 409600L;
				if (this.currentSize <= this.totalSize)
				{
					double num = (double)this.currentSize / (double)this.totalSize;
					this.progressBar.Value = (int)(num * 100.0);
					this.progressBar.Value = Math.Max(this.progressBar.Minimum, this.progressBar.Value - 1);
					this.labelMessage.Text = ((m.LParam == IntPtr.Zero) ? (string.Format(this.resHash[2], this.fileIndex, this.fileCount) + "\r\n") : string.Empty) + ((int)(num * 100.0)).ToString() + "% " + this.resHash[0];
				}
				break;
			case 32769:
				this.progressBar.Value = this.progressBar.Maximum;
				this.progressBar.Value = this.progressBar.Maximum - 1;
				this.progressBar.Value = this.progressBar.Maximum;
				this.Text = ((this.fileCount > 1) ? (this.resHash[0] + " : " + StringResources.PluralizeWithFormat(this.resItems, this.fileCount)) : (this.resHash[0] + " : " + this.Text));
				this.labelMessage.Text = Marshal.PtrToStringUni(m.WParam);
				Marshal.FreeCoTaskMem(m.WParam);
				this.elapsed = 0;
				this.duration = 5000;
				this.labelCounter.Text = (this.duration / 1000).ToString();
				this.labelCounter.Visible = true;
				this.timerClose.Start();
				break;
			case 32770:
			{
				this.labelMessage.Text = this.resHash[1];
				this.elapsed = 0;
				this.duration = 5000;
				this.labelCounter.Text = (this.duration / 1000).ToString();
				this.labelCounter.Visible = true;
				Image image = this.pictureBoxIcon.Image;
				this.pictureBoxIcon.Image = SystemIcons.Exclamation.ToBitmap();
				if (image != null)
				{
					image.Dispose();
				}
				PInvoke.SendMessage(this.progressBar.Handle, 1040, (IntPtr)2, IntPtr.Zero);
				this.timerClose.Start();
				break;
			}
			case 32771:
				this.CloseMessageForm();
				break;
			case 32772:
				this.fileIndex = (int)m.WParam;
				this.fileCount = (int)m.LParam;
				this.labelMessage.Text = string.Format(this.resHash[2], this.fileIndex, this.fileCount);
				break;
			case 32773:
				this.totalSize = Marshal.ReadInt64(m.WParam);
				break;
			case 32774:
				this.Text = Marshal.PtrToStringUni(m.WParam);
				break;
			}
			base.WndProc(ref m);
		}

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}

		void MessageForm_Shown(object sender, EventArgs e)
		{
			if (this.fGettingFocus)
			{
				this.fGettingFocus = false;
				base.Activate();
			}
			if (this.sound != null && !this.info.IsReporter)
			{
				this.sound.Play2();
			}
			if (this.duration == 0)
			{
				base.ControlBox = (this.labelCounter.Visible = (this.btnOk.Visible = false));
			}
			else if (this.duration == -1)
			{
				this.labelCounter.Visible = false;
				return;
			}
			if (!this.info.IsReporter)
			{
				this.timerClose.Start();
			}
		}

		void MessageForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			this.OnClosing();
		}

		void timerClose_Tick(object sender, EventArgs e)
		{
			this.elapsed += 1000;
			this.labelCounter.Text = ((this.duration - this.elapsed) / 1000).ToString();
			this.labelCounter.Refresh();
			if (this.elapsed >= this.duration)
			{
				this.timerClose.Stop();
				this.OnClosing();
				base.Dispose();
			}
		}

		void btnOk_Click(object sender, EventArgs e)
		{
			this.CloseMessageForm();
		}

		void btnCancel_Click(object sender, EventArgs e)
		{
			this.CloseMessageForm();
		}

		void btnDiagnostics_Click(object sender, EventArgs e)
		{
			IntPtr handle;
			if (!string.IsNullOrEmpty(this.info.ShareName) && PathString.IsNetwork(this.info.ShareName) && MCR.SUCCEEDED(PInvoke.NdfCreateSharingIncident(this.info.ShareName, out handle)))
			{
				PInvoke.NdfExecuteDiagnosis(handle, IntPtr.Zero);
				PInvoke.NdfCloseIncident(handle);
			}
			this.CloseMessageForm();
		}

		static IntPtr ShowInternal(IntPtr hwndOwner, string strMessage, string strTitle, MessageBoxIcon icon, MessageBoxButtons buttons, int msecDuration, MessageForm.MessageFormInformation info, out MessageForm mf)
		{
			mf = new MessageForm(strMessage, strTitle, icon, buttons, msecDuration, info);
			if (info.SafeMode)
			{
				mf.TopMost = true;
			}
			if (hwndOwner == (IntPtr)(-1))
			{
				Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
				float scalingFromPoint = DpiManager.GetScalingFromPoint(workingArea.Location);
				mf.Location = new Point(workingArea.X + workingArea.Width - Graphic.ScaleBy(scalingFromPoint, mf.Width), workingArea.Y + workingArea.Height - Graphic.ScaleBy(scalingFromPoint, mf.Height));
				mf.ScaleBeforeHandleIsCreated(mf.Location);
			}
			else if (hwndOwner != IntPtr.Zero)
			{
				mf.hwndParent = hwndOwner;
				if (PInvoke.IsIconic(hwndOwner))
				{
					PInvoke.ShowWindow(hwndOwner, SHOWWINDOW.RESTORE);
				}
				RECT rect;
				PInvoke.GetWindowRect(hwndOwner, out rect);
				mf.Location = new Point(rect.left + (rect.Width - mf.Width) / 2, rect.top + (rect.Height - mf.Height) / 2);
			}
			else
			{
				mf.StartPosition = FormStartPosition.CenterScreen;
				mf.Location = Control.MousePosition;
				mf.TopMost = true;
			}
			if (info.Modal)
			{
				if (hwndOwner != IntPtr.Zero)
				{
					return (IntPtr)((int)mf.ShowDialogInternal(new Win32Window(hwndOwner)));
				}
				return (IntPtr)((int)mf.ShowDialogInternal(null));
			}
			else
			{
				if (hwndOwner == (IntPtr)(-1) || hwndOwner == IntPtr.Zero)
				{
					mf.Show();
				}
				else
				{
					mf.Show(new Win32Window(hwndOwner));
				}
				if (!mf.IsHandleCreated)
				{
					return IntPtr.Zero;
				}
				return mf.Handle;
			}
		}

		DialogResult ShowDialogInternal(IWin32Window owner = null)
		{
			this.fGettingFocus = true;
			return base.ShowDialog(owner);
		}

		public static IntPtr Show(IntPtr hwndOwner, string strMessage, string strTitle, MessageBoxButtons buttons, MessageBoxIcon icon, int msecDuration, bool fModal, bool fDiagnostics, string sharename)
		{
			MessageForm messageForm;
			return MessageForm.ShowInternal(hwndOwner, strMessage, strTitle, icon, buttons, msecDuration, new MessageForm.MessageFormInformation(fModal, false, false)
			{
				Diagnostics = fDiagnostics,
				ShareName = sharename
			}, out messageForm);
		}

		public static IntPtr Show(IntPtr hwndOwner, string strMessage, string strTitle, MessageBoxIcon icon, int msecDuration, bool fModal, bool fDiagnostics, string sharename)
		{
			MessageForm messageForm;
			return MessageForm.ShowInternal(hwndOwner, strMessage, strTitle, icon, MessageBoxButtons.OK, msecDuration, new MessageForm.MessageFormInformation(fModal, false, false)
			{
				Diagnostics = fDiagnostics,
				ShareName = sharename
			}, out messageForm);
		}

		public static IntPtr Show(IntPtr hwndOwner, string strMessage, string strTitle, MessageBoxIcon icon, int msecDuration)
		{
			MessageForm.MessageFormInformation messageFormInformation = new MessageForm.MessageFormInformation(false, false, false);
			MessageForm messageForm;
			return MessageForm.ShowInternal(hwndOwner, strMessage, strTitle, icon, MessageBoxButtons.OK, msecDuration, messageFormInformation, out messageForm);
		}

		public static IntPtr ShowReport(IntPtr hwndOwner, string strMessage, string strTitle, MessageBoxIcon icon)
		{
			MessageForm.MessageFormInformation messageFormInformation = new MessageForm.MessageFormInformation(false, true, false);
			MessageForm messageForm;
			IntPtr result = MessageForm.ShowInternal(hwndOwner, strMessage, strTitle, icon, MessageBoxButtons.OK, int.MaxValue, messageFormInformation, out messageForm);
			messageForm.labelCounter.Visible = false;
			messageForm.progressBar.Visible = true;
			return result;
		}

		public static IntPtr Show(IntPtr hwndOwner, string strMessage, string strTitle, MessageBoxIcon icon, int msecDuration, BitVectorArray.Section section)
		{
			MessageForm.MessageFormInformation messageFormInformation = new MessageForm.MessageFormInformation(icon == MessageBoxIcon.Question, false, true);
			messageFormInformation.Section = section;
			MessageForm messageForm;
			return MessageForm.ShowInternal(hwndOwner, strMessage, strTitle, icon, (icon == MessageBoxIcon.Question) ? MessageBoxButtons.YesNo : MessageBoxButtons.OK, msecDuration, messageFormInformation, out messageForm);
		}

		public static DialogResult Show(IntPtr hwndOwner, string strMessage, string strTitle, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			MessageForm.MessageFormInformation messageFormInformation = new MessageForm.MessageFormInformation(true, false, false);
			MessageForm messageForm;
			return (DialogResult)((int)MessageForm.ShowInternal(hwndOwner, strMessage, strTitle, icon, buttons, -1, messageFormInformation, out messageForm));
		}

		public static IntPtr ShowWithoutStringResource(IntPtr hwndOwner, string strMessage, string strTitle, MessageBoxIcon icon, int msecDuration, bool fModal = false, bool fScript = false)
		{
			MessageForm messageForm;
			return MessageForm.ShowInternal(hwndOwner, strMessage, strTitle, icon, MessageBoxButtons.OK, msecDuration, new MessageForm.MessageFormInformation(fModal, false, false)
			{
				SafeMode = true,
				Script = fScript
			}, out messageForm);
		}

		public static void CloseOne()
		{
			List<IntPtr> obj = MessageForm.lstWindows;
			lock (obj)
			{
				while (MessageForm.lstWindows.Count > 0)
				{
					if (PInvoke.IsWindow(MessageForm.lstWindows[MessageForm.lstWindows.Count - 1]))
					{
						PInvoke.PostMessage(MessageForm.lstWindows[MessageForm.lstWindows.Count - 1], 32771, IntPtr.Zero, IntPtr.Zero);
						break;
					}
					MessageForm.lstWindows.RemoveAt(MessageForm.lstWindows.Count - 1);
				}
			}
		}

		int duration;

		int elapsed;

		SystemSound sound;

		long totalSize;

		long currentSize;

		int fileCount;

		int fileIndex;

		string[] resHash;

		string resItems = "{0} item[[|s]]";

		MessageForm.MessageFormInformation info;

		IntPtr hwndThis;

		static List<IntPtr> lstWindows = new List<IntPtr>();

		const long lCallbackInterval = 409600L;

		IntPtr hwndParent;

		bool fGettingFocus;

		sealed class MessageFormInformation
		{
			public MessageFormInformation(bool fModal, bool fReporter, bool fChbNoShow)
			{
				this.fModal = fModal;
				this.fReporter = fReporter;
				this.fChbNoShow = fChbNoShow;
			}

			public bool Modal
			{
				get
				{
					return this.fModal;
				}
			}

			public bool IsReporter
			{
				get
				{
					return this.fReporter;
				}
			}

			public bool ShowCheckbox
			{
				get
				{
					return this.fChbNoShow;
				}
			}

			public bool Diagnostics { get; set; }

			public string ShareName { get; set; }

			public BitVectorArray.Section Section
			{
				get
				{
					return this.section;
				}
				set
				{
					this.section = value;
				}
			}

			public bool SafeMode { get; set; }

			public bool Script { get; set; }

			bool fModal;

			bool fReporter;

			bool fChbNoShow;

			BitVectorArray.Section section;
		}
	}
}
