using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	partial class FullscreenPlayer : DpiAwareForm
	{
		public event EventHandler PlayerClosing;

		public FullscreenPlayer()
		{
			this.InitializeComponent();
			this.Font = Graphic.CreateDefaultFont();
			FullscreenPlayer.WindowScaling = DpiManager.SystemScaling;
		}

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}

		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 16)
			{
				if (msg == 793)
				{
					int num = MCR.GET_APPCOMMAND_LPARAM(m.LParam);
					if (num != 1)
					{
						if (num != 2)
						{
							if (num == 31)
							{
								this.HidePlayer();
							}
						}
						else
						{
							PreviewTip.InvokePreviewCommand(PreviewAction.NextTrack, new PreviewCommandBucket(PreviewCommandTarget.Fullscreen));
						}
					}
					else
					{
						PreviewTip.InvokePreviewCommand(PreviewAction.PreviousTrack, new PreviewCommandBucket(PreviewCommandTarget.Fullscreen));
					}
				}
				base.WndProc(ref m);
				return;
			}
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (msg.Msg == 256)
			{
				bool fRepeat = ((long)msg.LParam & 1073741824L) == 1073741824L;
				if (PreviewTip.HandleKeyDown((int)keyData, fRepeat) || PreviewTip.HandleCursorKey((int)keyData, fRepeat, PreviewCommandTarget.NotSpecified))
				{
					return true;
				}
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		protected override void OnMouseWheel(System.Windows.Forms.MouseEventArgs e)
		{
			if (Control.MouseButtons.HasFlag(MouseButtons.Right))
			{
				PreviewTip.InvokePreviewCommand(PreviewAction.Skip, new PreviewCommandBucket(e.Delta > 0));
			}
			else
			{
				PreviewTip.InvokePreviewCommand(PreviewAction.Volume, new PreviewCommandBucket((e.Delta > 0) ? 0 : 1, false));
			}
			base.OnMouseWheel(e);
		}

		protected override void OnMouseMove(System.Windows.Forms.MouseEventArgs e)
		{
			if (this.timerHideCursor == null)
			{
				this.timerHideCursor = new Timer();
				this.timerHideCursor.Interval = 4000;
				this.timerHideCursor.Tick += this.timerHideCursor_Tick;
			}
			this.timerHideCursor.Restart();
			if (this.fMouseCursorHidden)
			{
				this.fMouseCursorHidden = false;
				System.Windows.Forms.Cursor.Show();
			}
			base.OnMouseMove(e);
			if (!this.mediaPreviewControlHost.FullscreenInfoVisibleWaitingForAutoHiding)
			{
				this.mediaPreviewControlHost.ShowInfo();
			}
		}

		void timerHideCursor_Tick(object sender, EventArgs e)
		{
			this.timerHideCursor.Enabled = false;
			this.fMouseCursorHidden = true;
			System.Windows.Forms.Cursor.Hide();
		}

		void mediaPreviewControlHost_PlayerMouseDown(object sender, MouseButtonEventArgs e)
		{
			if (e.ChangedButton == MouseButton.Left)
			{
				this.mediaPreviewControlHost.ShowInfo();
				return;
			}
			if (e.ChangedButton == MouseButton.Middle)
			{
				this.Pause();
			}
		}

		void mediaPreviewControlHost_PlayerMouseUp(object sender, MouseButtonEventArgs e)
		{
			if (e.ChangedButton == MouseButton.Left)
			{
				this.Pause();
			}
		}

		void mediaPreviewControlHost_DoubleClick(object sender, EventArgs e)
		{
			this.HidePlayer();
		}

		void mediaPreviewControlHost_PlayerMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
		{
			this.OnMouseMove(new System.Windows.Forms.MouseEventArgs(MouseButtons.None, 0, 0, 0, 0));
		}

		void mediaPreviewControlHost_LockButtonClicked(object sender, EventArgs e)
		{
			this.Locked = !this.Locked;
			PreviewTip.ScreenMode = (this.Locked ? FullScreenMode.Locked : FullScreenMode.Fullscreen);
		}

		void pictureInfoPanel_MouseClick(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				if (Config.Get(Scts.PreviewFullscreenInfo) == 0)
				{
					this.pictureInfoPanel.InfoText = this.infoBucket.Text;
					this.StartInfoAutoHide();
					return;
				}
			}
			else if (e.Button == MouseButtons.Middle)
			{
				this.Pause();
			}
		}

		void pictureInfoPanel_DoubleClick(object sender, EventArgs e)
		{
			this.HidePlayer();
		}

		void pictureInfoPanel_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			if (this.pntPrevMouseMoveOnPict != e.Location)
			{
				this.pntPrevMouseMoveOnPict = e.Location;
				this.OnMouseMove(new System.Windows.Forms.MouseEventArgs(MouseButtons.None, 0, 0, 0, 0));
			}
		}

		void mediaPreviewControlHost_MediaOpening(object sender, QMediaEventArgs e)
		{
			this.OnMediaOpening();
		}

		void mediaPreviewControlHost_MediaOpened(object sender, CancelEventArgs e)
		{
			this.OnMediaOpened();
		}

		void mediaPreviewControlHost_MediaEnded(object sender, EventArgs e)
		{
			this.OnMediaEnded();
		}

		void timerSlideShow_Tick(object sender, EventArgs e)
		{
			this.timerSlideShow.Enabled = false;
			if (base.Visible)
			{
				PreviewTip.InvokePreviewCommand(PreviewAction.NextTrack, new PreviewCommandBucket(PreviewCommandTarget.Fullscreen));
			}
		}

		void OnMediaOpening()
		{
			if (this.timerSlideShow != null)
			{
				this.timerSlideShow.Enabled = false;
			}
		}

		void OnMediaOpened()
		{
			if (Config.Bool(Scts.PreviewPlayNextOnEnd) && (this.NowDisplayingImage || this.mediaPreviewControlHost.Duration == TimeSpan.Zero))
			{
				if (this.timerSlideShow == null)
				{
					this.timerSlideShow = new Timer();
					this.timerSlideShow.Tick += this.timerSlideShow_Tick;
				}
				this.timerSlideShow.Enabled = false;
				this.timerSlideShow.Interval = Math.Max(Config.PreviewSlideShowInterval, (int)Math.Ceiling(this.ImageDuration.TotalMilliseconds));
				this.timerSlideShow.Enabled = true;
				return;
			}
		}

		void OnMediaEnded()
		{
			if (this.timerSlideShow != null)
			{
				this.timerSlideShow.Enabled = false;
			}
			if (this.mediaPreviewControlHost.Duration != TimeSpan.Zero)
			{
				if (Config.Bool(Scts.PreviewPlayNextOnEnd))
				{
					PreviewTip.InvokePreviewCommand(PreviewAction.NextTrack, new PreviewCommandBucket(PreviewCommandTarget.Fullscreen));
					return;
				}
				if (!this.Locked)
				{
					this.HidePlayer();
				}
			}
		}

		public IntPtr Start(PreviewInfoBucket infoBucket, bool fLocked)
		{
			this.infoBucket = infoBucket;
			this.NowDisplayingImage = false;
			this.ImageDuration = TimeSpan.Zero;
			this.CurrentSource = this.infoBucket.Path;
			this.StopAutoHideTimer();
			bool primaryScreen;
			base.Bounds = PreviewHelper.GetFullscreenBounds(this.infoBucket, out primaryScreen);
			this.infoBucket.PrimaryScreen = primaryScreen;
			if (!this.infoBucket.IsPlayList && this.infoBucket.PreviewSource == PreviewSource.Picture && this.infoBucket.Image != null)
			{
				this.NowDisplayingImage = true;
				this.OnMediaOpening();
				this.mediaPreviewControlHost.Stop();
				int num = Config.Get(Scts.PreviewFullscreenInfo);
				this.pictureInfoPanel.Dock = DockStyle.Fill;
				this.pictureInfoPanel.Paused = false;
				this.pictureInfoPanel.BringToFront();
				this.pictureInfoPanel.DisposeImage();
				this.pictureInfoPanel.Image = this.infoBucket.Image;
				this.pictureInfoPanel.Font = new Font(this.Font.FontFamily, Graphic.ScaleBy((float)DpiManager.GetDpiFromPoint(base.Location) / 96f, 9f));
				this.pictureInfoPanel.Orientation = this.infoBucket.Orientation;
				if (num < 2)
				{
					this.pictureInfoPanel.InfoText = this.infoBucket.Text;
					if (num == 0)
					{
						this.StartInfoAutoHide();
					}
				}
				else
				{
					this.pictureInfoPanel.InfoText = string.Empty;
				}
				this.ImageDuration = Graphic.GetGifDurationTime(this.infoBucket.Image);
				this.OnMediaOpened();
			}
			else
			{
				this.pictureInfoPanel.Dock = DockStyle.None;
				this.mediaPreviewControlHost.Dock = DockStyle.Fill;
				this.mediaPreviewControlHost.BringToFront();
				this.mediaPreviewControlHost.Start(this.infoBucket);
				this.mediaPreviewControlHost.SetLocked(fLocked);
			}
			PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
			base.Show();
			return base.Handle;
		}

		public void HidePlayer()
		{
			base.Visible = false;
			if (this.mediaPreviewControlHost.NowPlaying)
			{
				this.mediaPreviewControlHost.Stop();
			}
			this.Locked = false;
			if (this.PlayerClosing != null)
			{
				this.PlayerClosing(this, EventArgs.Empty);
			}
			this.mediaPreviewControlHost.Moved = false;
		}

		public void Pause()
		{
			this.mediaPreviewControlHost.Pause();
			if (this.NowDisplayingImage && Config.Bool(Scts.PreviewPlayNextOnEnd) && this.timerSlideShow != null)
			{
				this.timerSlideShow.Enabled = !this.timerSlideShow.Enabled;
				this.pictureInfoPanel.Paused = !this.timerSlideShow.Enabled;
			}
		}

		public void MoveToScreen(bool fNext)
		{
			base.SuspendLayout();
			this.mediaPreviewControlHost.Moved = true;
			bool flag;
			Rectangle nextFullscreenBounds = PreviewHelper.GetNextFullscreenBounds(base.Location, fNext, out flag);
			this.infoBucket.PrimaryScreen = flag;
			this.infoBucket.Point = nextFullscreenBounds.Location;
			this.infoBucket.ScalingAbsolute = DpiManager.GetScalingFromPoint(nextFullscreenBounds.Location);
			if (this.infoBucket.PreviewSource == PreviewSource.AudioVideo && this.infoBucket.IsH264 && !flag && Config.Bool(Scts.PreviewSoftwareRenderingH264OnSubMonitor))
			{
				this.mediaPreviewControlHost.SetHardwareRendered(false);
				RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
			}
			base.Visible = false;
			base.SuspendLayout();
			base.Bounds = nextFullscreenBounds;
			if (this.infoBucket.PreviewSource == PreviewSource.AudioVideo)
			{
				this.mediaPreviewControlHost.FitToScreen(nextFullscreenBounds.Size);
			}
			else
			{
				this.pictureInfoPanel.Font = new Font(this.Font.FontFamily, Graphic.ScaleBy((float)DpiManager.GetDpiFromPoint(base.Location) / (float)DpiManager.DefaultDpi, 9f));
				if (Config.Get(Scts.PreviewFullscreenInfo) == 0)
				{
					this.pictureInfoPanel.InfoText = this.infoBucket.Text;
					this.StartInfoAutoHide();
				}
			}
			base.ResumeLayout();
			base.Visible = true;
			PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
			this.mediaPreviewControlHost.ShowInfo();
			if (this.infoBucket.IsH264 && flag && !Config.Bool(Scts.PreviewSoftwareRendering) && Config.Bool(Scts.PreviewSoftwareRenderingH264OnSubMonitor))
			{
				this.mediaPreviewControlHost.SetHardwareRendered(true);
			}
			RenderOptions.ProcessRenderMode = RenderMode.Default;
			base.ResumeLayout();
		}

		public bool Locked
		{
			get
			{
				return this.fLocked;
			}
			set
			{
				if (this.fLocked ^ value)
				{
					this.fLocked = value;
					this.mediaPreviewControlHost.SetLocked(value);
					this.pictureInfoPanel.Locked = value;
				}
			}
		}

		public string CurrentSource { get; set; }

		bool NowDisplayingImage { get; set; }

		TimeSpan ImageDuration { get; set; }

		void StartInfoAutoHide()
		{
			if (this.timerInfoAutoHide == null)
			{
				this.timerInfoAutoHide = new Timer();
				this.timerInfoAutoHide.Interval = 7000;
				this.timerInfoAutoHide.Tick += this.timerInfoAutoHide_Tick;
			}
			this.timerInfoAutoHide.Restart();
		}

		void StopAutoHideTimer()
		{
			if (this.timerInfoAutoHide != null)
			{
				this.timerInfoAutoHide.Stop();
			}
		}

		void timerInfoAutoHide_Tick(object sender, EventArgs e)
		{
			this.timerInfoAutoHide.Stop();
			this.pictureInfoPanel.InfoText = string.Empty;
		}

		protected override void OnDpiChanged(DpiChangedEventArgs e)
		{
			FullscreenPlayer.WindowScaling = (float)e.NewDpi / 96f;
			if (this.infoBucket != null)
			{
				this.infoBucket.ScalingAbsolute = FullscreenPlayer.WindowScaling;
				this.mediaPreviewControlHost.OnDpiChanged();
			}
			this.pictureInfoPanel.Font = new Font(this.Font.FontFamily, Graphic.ScaleBy(FullscreenPlayer.WindowScaling, 9f));
		}

		PreviewInfoBucket infoBucket;

		bool fLocked;

		Timer timerSlideShow;

		Timer timerHideCursor;

		Timer timerInfoAutoHide;

		const int DELAY_HIDECURSOR = 4000;

		bool fMouseCursorHidden;

		Point pntPrevMouseMoveOnPict;

		const float UNSCALED_FONTSIZE = 9f;

		[ThreadStatic]
		public static float WindowScaling;
	}
}
