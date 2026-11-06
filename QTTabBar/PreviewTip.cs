using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class PreviewTip : DpiAwareForm, IPreviewHost
	{
		PreviewTip()
		{
			this.DoubleBuffered = true;
			this.InitializeComponent();
			this.Font = Graphic.CreateDefaultFont();
			this.fullscreenPlayer = new FullscreenPlayer();
			this.fullscreenPlayer.PlayerClosing += this.fullscreenPlayer_PlayerClosing;
			if (Graphic.IsVisualStyleEnabled)
			{
				base.SizeChanged += this.previewTip_SizeChanged;
			}
			PreviewTip.WindowScaling = DpiManager.SystemScaling;
		}

		public static bool IsEnabled
		{
			get
			{
				return Config.Get(Scts.Preview) > 0;
			}
		}

		public static bool IsVisible
		{
			get
			{
				return (PreviewTip.hwndThumbnail != IntPtr.Zero && PInvoke.IsWindowVisible(PreviewTip.hwndThumbnail)) || PreviewTip.IsFullscreenVisible;
			}
		}

		static bool IsFullscreenVisible
		{
			get
			{
				return PreviewTip.hwndFullscreen != IntPtr.Zero && PInvoke.IsWindowVisible(PreviewTip.hwndFullscreen);
			}
		}

		public static bool IsBusyFor(IntPtr hwndSource)
		{
			return PreviewTip.hwndCurrentSourceWindow == hwndSource && (PreviewTip.fBusy || PreviewTip.fWaitingFirstPaint);
		}

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 33)
			{
				m.Result = (IntPtr)4;
				PreviewTip.fCurrentSourceByKey = false;
				this.HideTip();
				return;
			}
			base.WndProc(ref m);
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			if (QEnvironment.IsWindows11)
			{
				using (SolidBrush solidBrush = new SolidBrush(ShellColors.Border))
				{
					e.Graphics.FillRectangle(solidBrush, new Rectangle(0, 0, base.Width, base.Height));
				}
				using (SafeGDIHandle safeGDIHandle = new SafeGDIHandle(PInvoke.CreateRoundRectRgn(1, 1, base.Width - 1, base.Height - 1, 14, 14)))
				{
					using (Region region = Region.FromHrgn(safeGDIHandle))
					{
						using (SolidBrush solidBrush2 = new SolidBrush(ShellColors.Default))
						{
							e.Graphics.FillRegion(solidBrush2, region);
							goto IL_151;
						}
					}
				}
			}
			if (QEnvironment.InNightMode)
			{
				using (Pen pen = new Pen(ShellColors.Border, 2f))
				{
					using (SolidBrush solidBrush3 = new SolidBrush(ShellColors.Default))
					{
						Graphic.DrawRectangleWithBorder(e.Graphics, solidBrush3, pen, base.Size);
						goto IL_151;
					}
				}
			}
			if (Graphic.IsVisualStyleEnabled)
			{
				try
				{
					new VisualStyleRenderer(VisualStyleElement.ToolTip.Standard.Normal).DrawBackground(e.Graphics, new Rectangle(0, 0, base.Width, base.Height));
					goto IL_151;
				}
				catch
				{
					base.OnPaintBackground(e);
					goto IL_151;
				}
			}
			Graphic.DrawRectangleWithBorder(e.Graphics, SystemBrushes.Info, SystemPens.InfoText, base.Size);
			IL_151:
			PreviewTip.fWaitingFirstPaint = false;
		}

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassStyle |= 131072;
				return createParams;
			}
		}

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}

		void previewTip_SizeChanged(object sender, EventArgs e)
		{
			if (QEnvironment.IsWindows11)
			{
				using (SafeGDIHandle safeGDIHandle = new SafeGDIHandle(PInvoke.CreateRoundRectRgn(0, 0, base.Width + 1, base.Height + 1, 14, 14)))
				{
					base.Region = Region.FromHrgn(safeGDIHandle);
					return;
				}
			}
			PInvoke.SetWindowRgn(base.Handle, PInvoke.CreateRoundRectRgn(0, 0, base.Width + 1, base.Height + 1, 3, 3), true);
		}

		void previewContent_MouseMove(object sender, MouseEventArgs e)
		{
			if (!PreviewTip.fCurrentSourceByKey)
			{
				this.HideTip();
			}
			if (PreviewTip.hwndEventListener != IntPtr.Zero)
			{
				PInvoke.PostMessage(PreviewTip.hwndEventListener, RegisteredMessage.NotifyPreviewTipEvent, (IntPtr)1, IntPtr.Zero);
			}
		}

		void mediaPreviewControlHost_MediaOpened(object sender, CancelEventArgs e)
		{
			if (this.currentInfoBucket != null && !PreviewTip.fCurrentSourceByKey && !this.currentInfoBucket.ForbiddenRegion.Contains(Control.MousePosition))
			{
				this.HideTip();
				e.Cancel = true;
			}
		}

		void mediaPreviewControlHost_MediaEnded(object sender, EventArgs e)
		{
		}

		void fullscreenPlayer_PlayerClosing(object sender, EventArgs e)
		{
			PreviewTip.ScreenMode = FullScreenMode.Normal;
		}

		bool Show(PreviewCommandBucket pb)
		{
			this.picturePanel.ImageData = null;
			this.textPanel.Error = (this.textPanel.Disabled = false);
			this.currentInfoBucket = new PreviewInfoBucket(pb.Path, pb.Point, pb.AnchorPoint, PreviewTip.fCurrentSourceByKey, PreviewTip.fCurrentSourceIsMenu, pb.Rectangle)
			{
				SourceWindow = pb.Windows.SourceWindow
			};
			PreviewTip.SetInfoBacketScalings(pb.Point, this.currentInfoBucket);
			return this.ShowForInfoBucket(this.currentInfoBucket, false);
		}

		bool ShowForInfoBucket(PreviewInfoBucket infoBucket, bool fNoCloseWindow)
		{
			bool result;
			try
			{
				if ((PreviewTip.ScreenMode == FullScreenMode.Fullscreen || (PreviewTip.ScreenMode == FullScreenMode.Locked && infoBucket.Replacing)) && this.fullscreenPlayer.mediaPreviewControlHost.NowPlaying)
				{
					this.fullscreenPlayer.mediaPreviewControlHost.SaveCurrentPosition();
				}
				if (!fNoCloseWindow && (this.mediaPreviewControlHost.NowPlaying || this.mediaPreviewControlHost.Error))
				{
					this.mediaPreviewControlHost.Stop();
				}
				if (this.OnPreviewRequired(infoBucket) && PreviewTip.CurrentPreviewMode != PreviewWaitingMode.Suppressed && (infoBucket.SourceWindow == null || infoBucket.SourceWindow.StillWantPreview))
				{
					if (infoBucket == this.currentInfoBucket)
					{
						IPreviewContent currentContent = this.GetCurrentContent(PreviewTip.ScreenMode > FullScreenMode.Normal);
						if (infoBucket.PreviewSource == PreviewSource.Text && PreviewTip.ScreenMode != FullScreenMode.Locked)
						{
							PreviewTip.ScreenMode = FullScreenMode.Normal;
						}
						if (infoBucket.PreviewSource != PreviewSource.AudioVideo)
						{
							if (infoBucket.PreviewSource == PreviewSource.Picture)
							{
								if (PreviewTip.ScreenMode != FullScreenMode.Fullscreen)
								{
									this.ShowMe(currentContent.Start(infoBucket), currentContent);
								}
							}
							else
							{
								this.ShowMe(currentContent.Start(infoBucket), currentContent);
							}
						}
						if (PreviewTip.ScreenMode != FullScreenMode.Fullscreen)
						{
							PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
							base.Show();
							base.PerformLayout();
							this.Refresh();
						}
					}
					result = true;
				}
				else
				{
					result = false;
				}
			}
			finally
			{
				infoBucket.ClearFlags();
			}
			return result;
		}

		bool HideTip()
		{
			if (PreviewTip.fCurrentSourceByKey)
			{
				PreviewTip.fCurrentSourceByKey = false;
				return false;
			}
			base.Visible = false;
			this.picturePanel.ImageData = null;
			this.currentInfoBucket = null;
			this.mediaPreviewControlHost.Stop();
			PreviewTip.hwndSourceFocusingWindow = IntPtr.Zero;
			PreviewTip.hwndCurrentSourceWindow = IntPtr.Zero;
			PreviewTip.hwndTopLevelOwnerWindow = IntPtr.Zero;
			PreviewTip.hwndEventListener = IntPtr.Zero;
			return true;
		}

		public void ShowMe(Rectangle rct, IPreviewContent content)
		{
			base.SuspendLayout();
			this.SetTransparency();
			base.Bounds = rct;
			base.ResumeLayout();
		}

		void ToggleFullScreen()
		{
			IPreviewContent currentContent = this.GetCurrentContent(true);
			switch (PreviewTip.ScreenMode)
			{
			case FullScreenMode.Normal:
				if (currentContent != null && currentContent.CanFullScreen)
				{
					base.Visible = false;
					PreviewTip.ScreenMode = FullScreenMode.Fullscreen;
					this.fullscreenInfoBucket = this.currentInfoBucket.Clone(this.mediaPreviewControlHost);
					this.ShowForInfoBucket(this.fullscreenInfoBucket, false);
					return;
				}
				break;
			case FullScreenMode.Fullscreen:
				this.fullscreenPlayer.HidePlayer();
				PreviewTip.ScreenMode = FullScreenMode.Normal;
				if (this.fullscreenInfoBucket.ForbiddenRegion.Contains(Control.MousePosition) && this.currentInfoBucket != null)
				{
					Point point = this.currentInfoBucket.Point;
					Point anchorPoint = this.currentInfoBucket.AnchorPoint;
					Rectangle forbiddenRegion = this.currentInfoBucket.ForbiddenRegion;
					Rectangle restoreBounds = this.currentInfoBucket.RestoreBounds;
					this.currentInfoBucket = this.fullscreenInfoBucket.Clone(this.fullscreenPlayer.mediaPreviewControlHost);
					this.currentInfoBucket.Point = point;
					this.currentInfoBucket.AnchorPoint = anchorPoint;
					this.currentInfoBucket.ForbiddenRegion = forbiddenRegion;
					this.currentInfoBucket.RestoreBounds = restoreBounds;
					PreviewTip.SetInfoBacketScalings(point, this.currentInfoBucket);
					this.ShowForInfoBucket(this.currentInfoBucket, false);
					return;
				}
				break;
			case FullScreenMode.Locked:
				if (base.Visible && currentContent != null && currentContent.CanFullScreen)
				{
					this.fullscreenInfoBucket = this.currentInfoBucket.Clone(this.mediaPreviewControlHost);
					this.fullscreenInfoBucket.Replacing = true;
					this.ShowForInfoBucket(this.fullscreenInfoBucket, false);
					currentContent.Stop();
					base.Visible = false;
				}
				break;
			default:
				return;
			}
		}

		void ToggleLock()
		{
			if (PreviewTip.ScreenMode == FullScreenMode.Locked)
			{
				if (base.Visible)
				{
					IPreviewContent currentContent = this.GetCurrentContent(true);
					if (currentContent != null && currentContent.CanFullScreen)
					{
						this.ToggleFullScreen();
					}
					return;
				}
				if (this.fullscreenPlayer.Visible)
				{
					PreviewTip.ScreenMode = FullScreenMode.Fullscreen;
				}
				else
				{
					PreviewTip.ScreenMode = FullScreenMode.Normal;
				}
				this.fullscreenPlayer.Locked = false;
				return;
			}
			else
			{
				if (PreviewTip.ScreenMode == FullScreenMode.Fullscreen)
				{
					PreviewTip.ScreenMode = FullScreenMode.Locked;
					this.fullscreenPlayer.Locked = true;
					return;
				}
				if (base.Visible)
				{
					IPreviewContent currentContent2 = this.GetCurrentContent(true);
					if (currentContent2 != null && currentContent2.CanFullScreen)
					{
						PreviewTip.ScreenMode = FullScreenMode.Locked;
						this.fullscreenPlayer.Locked = true;
						this.ToggleFullScreen();
						return;
					}
					SystemSounds.Beep.Play2();
				}
				return;
			}
		}

		public bool ResizableTo(Size contentSize)
		{
			return contentSize != base.Size;
		}

		void SetTransparency()
		{
			if (this.alpha != Config.PreviewOpacity)
			{
				this.alpha = Config.PreviewOpacity;
				if (this.alpha < 255)
				{
					if (524288 != (int)PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(base.Handle, GWL.EXSTYLE), 524288U))
					{
						PInvoke.SetWindowLongPtr(base.Handle, GWL.EXSTYLE, PInvoke.Ptr_OP_OR(PInvoke.GetWindowLongPtr(base.Handle, GWL.EXSTYLE), 524288U));
					}
					PInvoke.SetLayeredWindowAttributes(base.Handle, 0, this.alpha, 2);
					return;
				}
				PInvoke.SetWindowLongPtr(base.Handle, GWL.EXSTYLE, PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(base.Handle, GWL.EXSTYLE), 4294443007U));
			}
		}

		IPreviewContent GetCurrentContent(bool fRequireFullSize)
		{
			switch (this.Source)
			{
			case PreviewSource.Picture:
				if (!fRequireFullSize || this.EnsureFullSizeImage())
				{
					return this.picturePanel;
				}
				break;
			case PreviewSource.AudioVideo:
				return this.mediaPreviewControlHost;
			case PreviewSource.Text:
				return this.textPanel;
			}
			return null;
		}

		bool EnsureFullSizeImage()
		{
			PreviewDataItem imageData = this.picturePanel.ImageData;
			return imageData != null && (imageData.FullSize || this.CreateFullSizeCache(imageData.Path));
		}

		bool CreateFullSizeCache(string path)
		{
			PreviewDataItem previewDataItem = PreviewTip.CreateImageCache(path, true);
			if (previewDataItem != null)
			{
				this.picturePanel.ImageData = previewDataItem;
				return true;
			}
			return false;
		}

		public static bool IsFullScreen
		{
			get
			{
				return PreviewTip.ScreenMode > FullScreenMode.Normal;
			}
		}

		public static Rectangle FullScreenBounds
		{
			get
			{
				if (PreviewTip.IsFullScreen && PreviewTip.instance != null && PreviewTip.instance.fullscreenPlayer.Visible)
				{
					return PreviewTip.instance.fullscreenPlayer.Bounds;
				}
				return Rectangle.Empty;
			}
		}

		public static FullScreenMode ScreenMode { get; set; }

		PreviewSource Source
		{
			get
			{
				if (this.currentInfoBucket != null)
				{
					return this.currentInfoBucket.PreviewSource;
				}
				return PreviewSource.None;
			}
		}

		PreviewSource FullscreenSource
		{
			get
			{
				return this.fullscreenInfoBucket.PreviewSource;
			}
		}

		public void PlayNext(bool fNext, PreviewCommandTarget target)
		{
			if (target != PreviewCommandTarget.Fullscreen && base.Visible && this.Source == PreviewSource.AudioVideo && this.currentInfoBucket.IsPlayList)
			{
				this.mediaPreviewControlHost.SaveCurrentPosition();
				this.mediaPreviewControlHost.PlayNext(fNext);
				return;
			}
			if (this.fullscreenPlayer.Visible)
			{
				if (this.fullscreenInfoBucket.IsPlayList)
				{
					this.fullscreenPlayer.mediaPreviewControlHost.SaveCurrentPosition();
					if (this.fullscreenPlayer.mediaPreviewControlHost.PlayNext(fNext))
					{
						return;
					}
				}
				try
				{
					string directoryName = Path.GetDirectoryName(this.fullscreenInfoBucket.Path);
					string text = null;
					string text2 = null;
					bool flag = false;
					foreach (string text3 in Directory.EnumerateFiles(directoryName))
					{
						string extension = PathString.GetExtension(text3);
						if (PreviewHelper.ExtIsImage(extension) || PreviewHelper.ExtIsPlayable(extension))
						{
							if (text2 == null)
							{
								text2 = text3;
							}
							if (string.Equals(this.fullscreenInfoBucket.Path, text3, StringComparison.CurrentCultureIgnoreCase))
							{
								if (fNext)
								{
									text = text3;
								}
								else
								{
									if (text != null)
									{
										this.PlayNextCore(text);
										flag = true;
										break;
									}
									break;
								}
							}
							else if (fNext)
							{
								if (text != null)
								{
									this.PlayNextCore(text3);
									flag = true;
									break;
								}
							}
							else
							{
								text = text3;
							}
						}
					}
					if (!flag && text2 != null)
					{
						if (fNext)
						{
							if (!string.Equals(this.fullscreenInfoBucket.Path, text2, StringComparison.CurrentCultureIgnoreCase))
							{
								this.PlayNextCore(text2);
							}
						}
						else
						{
							foreach (string text4 in Directory.EnumerateFiles(directoryName).Reverse<string>())
							{
								string extension2 = PathString.GetExtension(text4);
								if ((PreviewHelper.ExtIsImage(extension2) || PreviewHelper.ExtIsPlayable(extension2)) && !string.Equals(this.fullscreenInfoBucket.Path, text4, StringComparison.CurrentCultureIgnoreCase))
								{
									this.PlayNextCore(text4);
									break;
								}
							}
						}
					}
				}
				catch
				{
				}
			}
		}

		void PlayNextCore(string path)
		{
			this.fullscreenInfoBucket = this.fullscreenInfoBucket.Clone(path);
			if (PreviewTip.ScreenMode == FullScreenMode.Locked)
			{
				this.fullscreenInfoBucket.Replacing = true;
			}
			this.ShowForInfoBucket(this.fullscreenInfoBucket, true);
		}

		static void SetInfoBacketScalings(Point pnt, PreviewInfoBucket infoBucket)
		{
			infoBucket.ScalingAbsolute = DpiManager.GetScalingFromPoint(pnt);
		}

		bool OnPreviewRequired(PreviewInfoBucket infoBucket)
		{
			infoBucket.Token = ++PreviewTip.mediaToken;
			string ext = PathString.GetExtension(infoBucket.Path).ToLower();
			if (!Config.Bool(Scts.PreviewStop))
			{
				bool flag = PreviewTip.ScreenMode == FullScreenMode.Fullscreen || (PreviewTip.ScreenMode == FullScreenMode.Locked && infoBucket.Replacing);
				if (!flag)
				{
					if (QEnvironment.InNightMode)
					{
						this.BackColor = ShellColors.Default;
						this.ForeColor = ShellColors.Text;
					}
					else
					{
						this.BackColor = SystemColors.Info;
						this.ForeColor = SystemColors.InfoText;
					}
				}
				if (PreviewHelper.ExtIsPlayable(ext))
				{
					if (!Config.Bool(Scts.PreviewStopMedia))
					{
						return this.OnMovieRequired(infoBucket);
					}
				}
				else
				{
					if (flag && this.fullscreenPlayer.mediaPreviewControlHost.NowPlaying)
					{
						this.fullscreenPlayer.mediaPreviewControlHost.Stop();
					}
					if (PreviewHelper.ExtIsImage(ext))
					{
						if (!Config.Bool(Scts.PreviewStopPicture))
						{
							return this.OnPicturePreviewRequired(infoBucket);
						}
					}
					else if (PreviewHelper.ExtIsText(ext) && !Config.Bool(Scts.PreviewStopText))
					{
						if (PreviewTip.ScreenMode == FullScreenMode.Fullscreen)
						{
							this.fullscreenPlayer.HidePlayer();
						}
						infoBucket.Replacing = false;
						return this.OnTextPreviewRequired(infoBucket, ext);
					}
				}
			}
			return false;
		}

		bool OnMovieRequired(PreviewInfoBucket infoBucket)
		{
			infoBucket.PreviewSource = PreviewSource.AudioVideo;
			if (PreviewTip.ScreenMode == FullScreenMode.Fullscreen || (PreviewTip.ScreenMode == FullScreenMode.Locked && infoBucket.Replacing))
			{
				if (!this.fullscreenPlayer.mediaPreviewControlHost.NowPlaying || this.fullscreenPlayer.CurrentSource != infoBucket.Path)
				{
					if (this.fullscreenInfoBucket != infoBucket)
					{
						this.fullscreenInfoBucket = infoBucket.Clone(this.mediaPreviewControlHost);
					}
					PreviewTip.hwndFullscreen = this.fullscreenPlayer.Start(this.fullscreenInfoBucket, PreviewTip.ScreenMode == FullScreenMode.Locked);
				}
			}
			else
			{
				this.SetTransparency();
				base.SuspendLayout();
				base.Bounds = new Rectangle(infoBucket.Point, Graphic.ScaleBy(infoBucket.ScalingAbsolute, MediaPreviewControlHost.SizeWhileLoading));
				this.mediaPreviewControlHost.ForeColor = (QEnvironment.InNightMode ? ShellColors.Text : SystemColors.InfoText);
				this.mediaPreviewControlHost.BackColor = (QEnvironment.InNightMode ? ShellColors.Default : SystemColors.Info);
				this.mediaPreviewControlHost.Start(infoBucket);
				this.mediaPreviewControlHost.BringToFront();
				base.ResumeLayout();
				base.Show();
			}
			return true;
		}

		bool OnPicturePreviewRequired(PreviewInfoBucket infoBucket)
		{
			infoBucket.PreviewSource = PreviewSource.Picture;
			if (PreviewTip.maxWidth != Config.PreviewMaxWidth || PreviewTip.maxHeight != Config.PreviewMaxHeight)
			{
				PreviewTip.maxWidth = Config.PreviewMaxWidth;
				PreviewTip.maxHeight = Config.PreviewMaxHeight;
				PreviewTip.imageCacheStore.Clear();
				PreviewTip.PreviousFailedPath = null;
			}
			bool flag = PreviewTip.ScreenMode == FullScreenMode.Fullscreen || (PreviewTip.ScreenMode == FullScreenMode.Locked && infoBucket.Replacing);
			PreviewDataItem previewDataItem = PreviewTip.CreateImageCache(infoBucket.Path, flag || Config.Bool(Scts.PreviewFullSizeMode));
			if (previewDataItem != null)
			{
				string text = string.Empty;
				if (flag ? (Config.Get(Scts.PreviewFullscreenInfo) < 2) : Config.Bool(Scts.PreviewShowImageDetails))
				{
					text = PathString.GetFileName(infoBucket.Path) + "\r\n";
					if (previewDataItem.Thumbnail && previewDataItem.TooltipText != null)
					{
						text += previewDataItem.TooltipText;
					}
					else
					{
						text += ShellMethods.StrFormatByteSize(previewDataItem.FileSize);
						if (!previewDataItem.Thumbnail)
						{
							text = string.Concat(new string[]
							{
								text,
								"    ( ",
								previewDataItem.NaturalSize.Width.ToString(),
								" × ",
								previewDataItem.NaturalSize.Height.ToString(),
								" )"
							});
						}
						if (!previewDataItem.Compressed)
						{
							text = text + "\r\n" + previewDataItem.ModifiedDate.ToString();
						}
					}
				}
				if (flag)
				{
					infoBucket.Text = text;
					infoBucket.Image = (Bitmap)previewDataItem.Bitmap.Clone();
					infoBucket.Orientation = previewDataItem.Orientation;
					this.fullscreenInfoBucket = infoBucket;
					PreviewTip.hwndFullscreen = this.fullscreenPlayer.Start(infoBucket, PreviewTip.ScreenMode == FullScreenMode.Locked);
				}
				else
				{
					this.picturePanel.ImageData = previewDataItem;
					this.picturePanel.InfoText = text;
				}
				return true;
			}
			return false;
		}

		bool OnTextPreviewRequired(PreviewInfoBucket infoBucket, string ext)
		{
			infoBucket.PreviewSource = PreviewSource.Text;
			try
			{
				bool disabled = false;
				bool error = false;
				string text = string.Empty;
				DateTime lastWriteTime;
				if (Config.Bool(Scts.PreviewForCompressed) && PreviewTip.PathIsInCompressedFolder(infoBucket.Path, ext, out lastWriteTime))
				{
					text = PreviewProvider.LoadTextFileFromStream(infoBucket);
					if (text == null)
					{
						return false;
					}
					if (text.Length == 0)
					{
						disabled = true;
						text = "   " + StringResources.Dialogs.Error[8];
					}
				}
				else
				{
					FileInfo fileInfo = new FileInfo(infoBucket.Path);
					if (!fileInfo.Exists)
					{
						return false;
					}
					lastWriteTime = fileInfo.LastWriteTime;
					infoBucket.Length = fileInfo.Length;
					if (infoBucket.Length > 0L || fileInfo.Attributes.HasFlag(FileAttributes.ReparsePoint))
					{
						text = PreviewProvider.LoadTextFile(infoBucket.Path, out error, out infoBucket.ReadSize);
					}
					else
					{
						disabled = true;
						text = "   " + StringResources.Dialogs.Error[8];
					}
				}
				infoBucket.Text = text;
				this.textPanel.Error = error;
				this.textPanel.Disabled = disabled;
				if (!Graphic.IsTransParentColor(Config.PreviewTextForeColor))
				{
					this.textPanel.TextForeColor = Config.PreviewTextForeColor;
					this.textPanel.ForeColorAssigned = true;
				}
				else if (QEnvironment.InNightMode)
				{
					this.textPanel.TextForeColor = ShellColors.Text;
					this.textPanel.ForeColorAssigned = true;
				}
				else
				{
					this.textPanel.TextForeColor = this.ForeColor;
					this.textPanel.ForeColorAssigned = false;
				}
				this.textPanel.BackColor = ((!Graphic.IsTransParentColor(Config.PreviewTextBackColor)) ? Config.PreviewTextBackColor : Color.Transparent);
				float fontPixelSize = Graphic.GetFontPixelSize((Config.PreviewFontSize <= 0f) ? 9f : Config.PreviewFontSize, infoBucket.ScalingAbsolute);
				FontStyle style = FontStyle.Regular;
				Enum.TryParse<FontStyle>(Config.PreviewFontStyle.ToString(), out style);
				try
				{
					this.textPanel.SetFont(new Font(Config.PreviewFontName ?? this.Font.Name, fontPixelSize, style, GraphicsUnit.Pixel));
				}
				catch
				{
				}
				return true;
			}
			catch (Exception)
			{
			}
			return false;
		}

		public static PreviewDataItem CreateImageCache(string path, bool fullSize)
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			long fileSize = 0L;
			bool flag = false;
			DateTime dateTime = DateTime.MinValue;
			string extension = PathString.GetExtension(path);
			if (Config.Bool(Scts.PreviewForCompressed) && PreviewTip.PathIsInCompressedFolder(path, extension, out dateTime))
			{
				flag = true;
			}
			else
			{
				try
				{
					FileInfo fileInfo = new FileInfo(path);
					if (!fileInfo.Exists || (fileInfo.Length == 0L && !fileInfo.Attributes.HasFlag(FileAttributes.ReparsePoint)))
					{
						return null;
					}
					dateTime = fileInfo.LastWriteTime;
					fileSize = fileInfo.Length;
				}
				catch (Exception)
				{
					return null;
				}
			}
			PreviewDataItem previewDataItem = null;
			PreviewDataItem previewDataItem2 = null;
			object syncObject = PreviewTip.imageCacheStore.SyncObject;
			lock (syncObject)
			{
				foreach (PreviewDataItem previewDataItem3 in PreviewTip.imageCacheStore)
				{
					if (string.Equals(previewDataItem3.Path, path, StringComparison.OrdinalIgnoreCase))
					{
						if (!(previewDataItem3.ModifiedDate == dateTime))
						{
							previewDataItem2 = previewDataItem3;
							break;
						}
						if (fullSize && !previewDataItem3.FullSize)
						{
							previewDataItem2 = previewDataItem3;
							break;
						}
						previewDataItem = previewDataItem3;
						break;
					}
				}
				if (previewDataItem2 != null)
				{
					PreviewTip.imageCacheStore.Remove(previewDataItem2);
				}
			}
			if (previewDataItem == null)
			{
				if (string.Equals(path, PreviewTip.PreviousFailedPath, StringComparison.CurrentCultureIgnoreCase))
				{
					return null;
				}
				try
				{
					if (flag)
					{
						byte[] array;
						MemoryStream stream;
						long num;
						if (PreviewProvider.CreateStreamOrBuffer(path, true, out array, out stream, out num))
						{
							previewDataItem = PreviewProvider.LoadImageFromStream(stream, path, extension, fullSize);
							if (previewDataItem != null)
							{
								previewDataItem.ModifiedDate = dateTime;
								previewDataItem.Compressed = true;
							}
						}
					}
					else if (PreviewHelper.ExtIsDefaultImage(extension) || PreviewHelper.ExtIsFlac(extension))
					{
						previewDataItem = PreviewProvider.LoadImageFromStream(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read), path, extension, fullSize);
						if (previewDataItem != null)
						{
							previewDataItem.ModifiedDate = dateTime;
						}
					}
					else if (PathString.CompareExtension(path, ".ico"))
					{
						previewDataItem = PreviewProvider.LoadIcon(path, fullSize);
						if (previewDataItem != null)
						{
							previewDataItem.ModifiedDate = dateTime;
							previewDataItem.FileSize = fileSize;
						}
					}
					else
					{
						previewDataItem = PreviewProvider.LoadShellThumbnail(path, fullSize);
						if (previewDataItem != null)
						{
							previewDataItem.ModifiedDate = dateTime;
							previewDataItem.FileSize = fileSize;
						}
					}
				}
				catch
				{
				}
				if (previewDataItem == null)
				{
					PreviewTip.PreviousFailedPath = path;
				}
				else
				{
					PreviewTip.imageCacheStore.Add(previewDataItem);
				}
			}
			return previewDataItem;
		}

		public static bool ExtIsSupportedAndEnabled(string ext)
		{
			if (PreviewHelper.ExtIsPlayable(ext))
			{
				return !Config.Bool(Scts.PreviewStopMedia);
			}
			if (PreviewHelper.ExtIsImage(ext))
			{
				return !Config.Bool(Scts.PreviewStopPicture);
			}
			return PreviewHelper.ExtIsText(ext) && !Config.Bool(Scts.PreviewStopText);
		}

		public static bool PathIsInCompressedFolder(string path, string ext, out DateTime dtLastWriteTime)
		{
			dtLastWriteTime = DateTime.MinValue;
			if (PreviewHelper.ExtIsDefaultImage(ext) || PreviewHelper.ExtIsText(ext) || PreviewHelper.ExtIsFlac(ext))
			{
				int num = -1;
				int num2 = 0;
				foreach (string text in PathString.CompressedFolderExts)
				{
					num = path.IndexOf(text + "\\", StringComparison.OrdinalIgnoreCase);
					if (num != -1)
					{
						num2 = text.Length;
						break;
					}
				}
				if (num != -1)
				{
					try
					{
						FileInfo fileInfo = new FileInfo(path.Substring(0, num + num2));
						if (fileInfo.Exists)
						{
							dtLastWriteTime = fileInfo.LastWriteTime;
							return true;
						}
					}
					catch
					{
					}
					return false;
				}
			}
			return false;
		}

		public static List<string> MakeDefaultTxtExts()
		{
			return new List<string>(PreviewTip.defaultTextExts);
		}

		public static List<string> MakeDefaultImgExts()
		{
			return new List<string>((Graphic.GetImagesSupportedByGDIPlus() + ".wdp;.doc;.docx;.ico").Trim(PreviewTip.SEPARATOR_CHAR).Split(PreviewTip.SEPARATOR_CHAR));
		}

		public static List<string> MakeDefaultMovExts()
		{
			return new List<string>(PreviewTip.defaultMediaExts);
		}

		public static void Show(string path, Point pntToShow, Point pntAnchor, Rectangle rctExclude, PreviewOptions previewOptions, PreviewWindowBucket windows)
		{
			if (PreviewTip.fHidePending)
			{
				PreviewTip.fHidePending = false;
				return;
			}
			QConcurrent.InvokePreview(PreviewAction.Show, new PreviewCommandBucket(path, pntToShow, pntAnchor, rctExclude, previewOptions, windows));
		}

		public static bool Hide(IntPtr hwndSource, bool fForcibly = false)
		{
			if (fForcibly || PreviewTip.IsVisibleFor(hwndSource) || PreviewTip.IsBusyFor(hwndSource))
			{
				if (fForcibly)
				{
					PreviewTip.fCurrentSourceByKey = false;
				}
				PreviewTip.fHidePending = true;
				QConcurrent.InvokePreview(PreviewAction.Hide, null);
				return true;
			}
			return false;
		}

		public static void HideAll(PreviewSource source)
		{
			QConcurrent.InvokePreview(PreviewAction.HideAll, new PreviewCommandBucket(source));
		}

		public static void InvokePreviewCommand(PreviewAction action, PreviewCommandBucket pb)
		{
			switch (action)
			{
			case PreviewAction.Show:
				PreviewTip.fBusy = true;
				try
				{
					PreviewTip.hwndCurrentSourceWindow = pb.Windows.Identifier;
					PreviewTip.hwndSourceFocusingWindow = pb.Windows.Focus;
					PreviewTip.hwndTopLevelOwnerWindow = pb.Windows.ToplevelOwner;
					PreviewTip.hwndEventListener = pb.Windows.EventListener;
					PreviewTip.fCurrentSourceByKey = ((pb.PreviewOptions & PreviewOptions.ByKey) > PreviewOptions.None);
					PreviewTip.fCurrentSourceIsMenu = ((pb.PreviewOptions & PreviewOptions.ForMenu) > PreviewOptions.None);
					if (PreviewTip.instance == null)
					{
						PreviewTip.instance = new PreviewTip();
						PreviewTip.hwndThumbnail = PreviewTip.instance.Handle;
						PreviewTip.timerThumbnailMode = new System.Threading.Timer(delegate(object o)
						{
							PreviewTip.CurrentPreviewMode = PreviewWaitingMode.None;
							PreviewTip.PreviousFailedPath = null;
						}, null, -1, -1);
					}
					if (PreviewTip.CurrentPreviewMode != PreviewWaitingMode.Suppressed && (pb.Windows.SourceWindow == null || pb.Windows.SourceWindow.StillWantPreview))
					{
						if (PreviewTip.instance.Show(pb))
						{
							PreviewTip.CurrentPreviewMode = PreviewWaitingMode.None;
							PreviewTip.fWaitingFirstPaint = true;
						}
						else
						{
							PreviewTip.InvokePreviewCommand(PreviewAction.Hide, null);
						}
					}
					return;
				}
				catch (Exception ex)
				{
					DebugUtil.AppendToCriticalExceptionLog(ex, null);
					return;
				}
				finally
				{
					PreviewTip.fBusy = false;
				}
				break;
			case PreviewAction.Hide:
				break;
			case PreviewAction.Pause:
				if (PreviewTip.instance == null)
				{
					return;
				}
				if (PreviewTip.instance.Visible && PreviewTip.instance.Source == PreviewSource.AudioVideo)
				{
					PreviewTip.instance.mediaPreviewControlHost.Pause();
					return;
				}
				if (PreviewTip.instance.fullscreenPlayer.Visible)
				{
					PreviewTip.instance.fullscreenPlayer.Pause();
					return;
				}
				return;
			case PreviewAction.Volume:
			{
				if (PreviewTip.instance == null)
				{
					return;
				}
				bool fUp = (pb.Int & 1) == 0;
				bool fRepeat = (pb.Int & 2) != 0;
				if (PreviewTip.instance.Visible && PreviewTip.instance.Source == PreviewSource.AudioVideo)
				{
					PreviewTip.SetVolume(fRepeat, fUp);
					PreviewTip.instance.mediaPreviewControlHost.Volume = Config.PreviewSoundVolume;
					return;
				}
				if (PreviewTip.instance.fullscreenPlayer.Visible && PreviewTip.instance.FullscreenSource == PreviewSource.AudioVideo)
				{
					PreviewTip.SetVolume(fRepeat, fUp);
					PreviewTip.instance.fullscreenPlayer.mediaPreviewControlHost.Volume = Config.PreviewSoundVolume;
					return;
				}
				return;
			}
			case PreviewAction.Mute:
				if (PreviewTip.instance == null)
				{
					return;
				}
				if (PreviewTip.instance.Visible && PreviewTip.instance.Source == PreviewSource.AudioVideo)
				{
					PreviewTip.instance.mediaPreviewControlHost.Mute();
					return;
				}
				if (PreviewTip.instance.fullscreenPlayer.Visible && PreviewTip.instance.FullscreenSource == PreviewSource.AudioVideo)
				{
					PreviewTip.instance.fullscreenPlayer.mediaPreviewControlHost.Mute();
					return;
				}
				return;
			case PreviewAction.Skip:
				if (PreviewTip.instance != null)
				{
					if (PreviewTip.instance.Visible)
					{
						if (PreviewTip.instance.Source == PreviewSource.AudioVideo)
						{
							PreviewTip.instance.mediaPreviewControlHost.Skip(pb.Bool ? 10 : -10);
						}
						else if (PreviewTip.instance.Source == PreviewSource.Text)
						{
							PreviewTip.instance.textPanel.ScrollText(pb.Bool);
						}
					}
					else if (PreviewTip.instance.fullscreenPlayer.Visible && PreviewTip.instance.FullscreenSource == PreviewSource.AudioVideo)
					{
						PreviewTip.instance.fullscreenPlayer.mediaPreviewControlHost.Skip(pb.Bool ? 10 : -10);
					}
				}
				PreviewTip.fCurrentlySkipping = false;
				return;
			case PreviewAction.Speed:
				if (PreviewTip.instance == null)
				{
					return;
				}
				if (PreviewTip.instance.Visible && PreviewTip.instance.Source == PreviewSource.AudioVideo)
				{
					double num = PreviewTip.instance.mediaPreviewControlHost.SpeedRatio;
					num = ((pb.Int == -1) ? (num * 0.9) : ((pb.Int == 0) ? 1.0 : (num * 1.1)));
					if (num > 0.0)
					{
						PreviewTip.instance.mediaPreviewControlHost.SpeedRatio = num;
						return;
					}
					return;
				}
				else
				{
					if (!PreviewTip.instance.fullscreenPlayer.Visible || PreviewTip.instance.FullscreenSource != PreviewSource.AudioVideo)
					{
						return;
					}
					double num2 = PreviewTip.instance.fullscreenPlayer.mediaPreviewControlHost.SpeedRatio;
					num2 = ((pb.Int == -1) ? (num2 * 0.9) : ((pb.Int == 0) ? 1.0 : (num2 * 1.1)));
					if (num2 > 0.0)
					{
						PreviewTip.instance.fullscreenPlayer.mediaPreviewControlHost.SpeedRatio = num2;
						return;
					}
					return;
				}
				break;
			case PreviewAction.Resize:
				if (PreviewTip.instance != null && PreviewTip.instance.Visible && PreviewTip.instance.Source != PreviewSource.Text && PreviewTip.ScreenMode != FullScreenMode.Fullscreen)
				{
					PreviewTip.instance.GetCurrentContent(true).Widen(pb.Int, pb.Bool);
					PreviewTip.instance.Refresh();
				}
				PreviewTip.fCurrentlyResizing = false;
				return;
			case PreviewAction.FullSize:
				goto IL_28B;
			case PreviewAction.FullSizeMode:
			{
				if (PreviewTip.instance == null || !PreviewTip.instance.Visible || PreviewTip.instance.Source == PreviewSource.Text)
				{
					return;
				}
				if (PreviewTip.ScreenMode == FullScreenMode.Fullscreen)
				{
					SystemSounds.Asterisk.Play2();
					return;
				}
				bool flag = Config.Bool(Scts.PreviewFullSizeMode);
				Config.Set(Scts.PreviewFullSizeMode, !flag);
				Config.Save();
				IPreviewContent currentContent = PreviewTip.instance.GetCurrentContent(false);
				if (!flag ^ currentContent.FullSized)
				{
					PreviewTip.instance.Visible = false;
					PreviewTip.instance.SuspendLayout();
					PreviewTip.instance.GetCurrentContent(true).FullSize();
					PreviewTip.instance.ResumeLayout();
					PreviewTip.instance.Visible = true;
					return;
				}
				return;
			}
			case PreviewAction.ClearCache:
				if (PreviewTip.instance != null)
				{
					object syncObject = PreviewTip.imageCacheStore.SyncObject;
					lock (syncObject)
					{
						PreviewTip.fCurrentSourceByKey = false;
						PreviewTip.instance.HideTip();
						PreviewTip.instance.fullscreenPlayer.HidePlayer();
						PreviewTip.imageCacheStore.Clear();
						PreviewTip.PreviousFailedPath = null;
						return;
					}
					goto IL_887;
				}
				return;
			case PreviewAction.SendToCornerMode:
			{
				if (PreviewTip.instance == null || !PreviewTip.instance.Visible || PreviewTip.ScreenMode == FullScreenMode.Fullscreen)
				{
					return;
				}
				bool flag3 = Config.Bool(Scts.PreviewOnScreenCorner);
				Config.Set(Scts.PreviewOnScreenCorner, !flag3);
				Config.Save();
				if (flag3)
				{
					PreviewTip.instance.Location = PreviewTip.instance.currentInfoBucket.RestoreBounds.Location;
					return;
				}
				return;
			}
			case PreviewAction.FullScreen:
				if (PreviewTip.instance != null)
				{
					PreviewTip.instance.ToggleFullScreen();
					return;
				}
				return;
			case PreviewAction.Escape:
				goto IL_887;
			case PreviewAction.Lock:
				if (PreviewTip.instance != null)
				{
					PreviewTip.instance.ToggleLock();
					return;
				}
				return;
			case PreviewAction.PreviousTrack:
			case PreviewAction.NextTrack:
				if (PreviewTip.instance != null)
				{
					PreviewTip.instance.PlayNext(action == PreviewAction.NextTrack, pb.Target);
					return;
				}
				return;
			case PreviewAction.HideAll:
				goto IL_1E1;
			case PreviewAction.PreviousScreen:
			case PreviewAction.NextScreen:
				if (PreviewTip.instance != null && PreviewTip.instance.fullscreenPlayer.Visible)
				{
					PreviewTip.instance.fullscreenPlayer.MoveToScreen(action == PreviewAction.NextScreen);
					return;
				}
				return;
			default:
				return;
			}
			PreviewTip.fBusy = true;
			try
			{
				if (PreviewTip.instance != null && PreviewTip.IsVisible && PreviewTip.ScreenMode != FullScreenMode.Fullscreen)
				{
					if (PreviewTip.CurrentPreviewMode != PreviewWaitingMode.Suppressed)
					{
						PreviewTip.CurrentPreviewMode = PreviewWaitingMode.Waiting;
						PreviewTip.timerThumbnailMode.Change(1500, -1);
					}
					PreviewTip.instance.HideTip();
				}
				return;
			}
			finally
			{
				PreviewTip.fBusy = false;
				PreviewTip.fHidePending = false;
			}
			IL_1E1:
			PreviewTip.fBusy = true;
			try
			{
				if (PreviewTip.instance != null)
				{
					PreviewTip.instance.mediaPreviewControlHost.Stop();
					if (PreviewTip.instance.Visible && (pb.Source == PreviewSource.None || pb.Source == PreviewTip.instance.Source))
					{
						PreviewTip.fCurrentSourceByKey = false;
						PreviewTip.instance.HideTip();
					}
					if (PreviewTip.instance.fullscreenPlayer.Visible && (pb.Source == PreviewSource.None || pb.Source == PreviewTip.instance.FullscreenSource))
					{
						PreviewTip.instance.fullscreenPlayer.HidePlayer();
					}
				}
				return;
			}
			finally
			{
				PreviewTip.fBusy = false;
				PreviewTip.fHidePending = false;
			}
			IL_28B:
			if (PreviewTip.instance == null || !PreviewTip.instance.Visible || PreviewTip.instance.Source == PreviewSource.Text)
			{
				return;
			}
			if (PreviewTip.ScreenMode != FullScreenMode.Fullscreen && !Config.Bool(Scts.PreviewFullSizeMode))
			{
				PreviewTip.instance.Visible = false;
				PreviewTip.instance.SuspendLayout();
				PreviewTip.instance.GetCurrentContent(true).FullSize();
				PreviewTip.instance.ResumeLayout();
				PreviewTip.instance.Visible = true;
				return;
			}
			SystemSounds.Asterisk.Play2();
			return;
			IL_887:
			if (PreviewTip.instance != null)
			{
				if (PreviewTip.ScreenMode == FullScreenMode.Fullscreen)
				{
					PreviewTip.instance.ToggleFullScreen();
					return;
				}
				PreviewTip.instance.HideTip();
				return;
			}
		}

		static void SetVolume(bool fRepeat, bool fUp)
		{
			double num = fRepeat ? 0.008 : 0.004;
			Config.PreviewSoundVolume += num * (double)(fUp ? 1 : -1);
			if (Config.PreviewSoundVolume > 1.0)
			{
				Config.PreviewSoundVolume = 1.0;
			}
			else if (Config.PreviewSoundVolume <= 0.0)
			{
				Config.PreviewSoundVolume = 0.0;
			}
			else if (Config.PreviewSoundVolume < 0.01)
			{
				if (fUp)
				{
					Config.PreviewSoundVolume = 0.01;
				}
				else
				{
					Config.PreviewSoundVolume = 0.0;
				}
			}
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
			{
				registryKey.SetValue("PreviewSoundVolume", Config.PreviewSoundVolume.ToString());
			}
		}

		public static bool HandleKeyDown(int key, bool fRepeat)
		{
			return PreviewTip.IsVisible && (PreviewTip.HandleBuiltinKeyDown(key, fRepeat) || PreviewTip.HandleUserKeyDown(key, fRepeat));
		}

		public static bool HandleBuiltinKeyDown(int key, bool fRepeat)
		{
			if (key != 27)
			{
				switch (key)
				{
				case 96:
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.Mute, null);
					}
					return true;
				case 97:
				case 98:
				case 99:
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.Speed, new PreviewCommandBucket((key == 97) ? -1 : ((key == 98) ? 0 : 1), false));
					}
					return true;
				case 100:
				case 102:
					if (!PreviewTip.fCurrentlySkipping)
					{
						PreviewTip.fCurrentlySkipping = true;
						QConcurrent.InvokePreview(PreviewAction.Skip, new PreviewCommandBucket(key == 102));
					}
					return true;
				case 101:
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.Pause, null);
					}
					return true;
				case 103:
				case 105:
					if ((PreviewTip.instance.Source == PreviewSource.AudioVideo || PreviewTip.instance.Source == PreviewSource.Picture) && !PreviewTip.fCurrentlyResizing)
					{
						PreviewTip.fCurrentlyResizing = true;
						QConcurrent.InvokePreview(PreviewAction.Resize, new PreviewCommandBucket((fRepeat ? 4 : 1) * ((key == 103) ? -1 : 1), fRepeat));
					}
					return true;
				case 104:
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.FullSize, null);
					}
					return true;
				case 106:
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.SendToCornerMode, null);
					}
					return true;
				case 107:
				case 109:
					QConcurrent.InvokePreview(PreviewAction.Volume, new PreviewCommandBucket(((key == 107) ? 0 : 1) | (fRepeat ? 2 : 0), false));
					return true;
				case 110:
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.FullScreen, null);
					}
					return true;
				case 111:
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.FullSizeMode, null);
					}
					return true;
				}
				return false;
			}
			if (PreviewTip.ScreenMode != FullScreenMode.Locked)
			{
				if (!fRepeat)
				{
					QConcurrent.InvokePreview(PreviewAction.Escape, null);
				}
				return true;
			}
			return false;
		}

		public static bool HandleUserKeyDown(int key, bool fRepeat)
		{
			if ((key & 65535) != key || Config.Bool(Scts.AllowShortcutsWithoutModKeys))
			{
				key |= 1048576;
				if (key == Config.ShortcutKeys[84])
				{
					return PreviewTip.HandleBuiltinKeyDown(107, fRepeat);
				}
				if (key == Config.ShortcutKeys[85])
				{
					return PreviewTip.HandleBuiltinKeyDown(109, fRepeat);
				}
				if (key == Config.ShortcutKeys[86])
				{
					return PreviewTip.HandleBuiltinKeyDown(96, fRepeat);
				}
				if (key == Config.ShortcutKeys[87])
				{
					return PreviewTip.HandleBuiltinKeyDown(97, fRepeat);
				}
				if (key == Config.ShortcutKeys[88])
				{
					return PreviewTip.HandleBuiltinKeyDown(98, fRepeat);
				}
				if (key == Config.ShortcutKeys[89])
				{
					return PreviewTip.HandleBuiltinKeyDown(99, fRepeat);
				}
				if (key == Config.ShortcutKeys[90])
				{
					return PreviewTip.HandleBuiltinKeyDown(100, fRepeat);
				}
				if (key == Config.ShortcutKeys[91])
				{
					return PreviewTip.HandleBuiltinKeyDown(101, fRepeat);
				}
				if (key == Config.ShortcutKeys[92])
				{
					return PreviewTip.HandleBuiltinKeyDown(102, fRepeat);
				}
				if (key == Config.ShortcutKeys[93])
				{
					return PreviewTip.HandleBuiltinKeyDown(103, fRepeat);
				}
				if (key == Config.ShortcutKeys[94])
				{
					return PreviewTip.HandleBuiltinKeyDown(104, fRepeat);
				}
				if (key == Config.ShortcutKeys[95])
				{
					return PreviewTip.HandleBuiltinKeyDown(105, fRepeat);
				}
				if (key == Config.ShortcutKeys[96])
				{
					return PreviewTip.HandleBuiltinKeyDown(111, fRepeat);
				}
				if (key == Config.ShortcutKeys[97])
				{
					return PreviewTip.HandleBuiltinKeyDown(106, fRepeat);
				}
				if (key == Config.ShortcutKeys[98])
				{
					return PreviewTip.HandleBuiltinKeyDown(110, fRepeat);
				}
				if (key == Config.ShortcutKeys[119])
				{
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.Lock, null);
					}
					return true;
				}
				if (key == Config.ShortcutKeys[120])
				{
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.PreviousTrack, new PreviewCommandBucket(PreviewCommandTarget.NotSpecified));
					}
					return true;
				}
				if (key == Config.ShortcutKeys[121])
				{
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.NextTrack, new PreviewCommandBucket(PreviewCommandTarget.NotSpecified));
					}
					return true;
				}
				if (key == Config.ShortcutKeys[122])
				{
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.PreviousScreen, null);
					}
					return true;
				}
				if (key == Config.ShortcutKeys[123])
				{
					if (!fRepeat)
					{
						QConcurrent.InvokePreview(PreviewAction.NextScreen, null);
					}
					return true;
				}
			}
			return false;
		}

		public static bool HandleCursorKey(int key, bool fRepeat, PreviewCommandTarget target = PreviewCommandTarget.NotSpecified)
		{
			if (key - 37 <= 1)
			{
				if (!fRepeat)
				{
					QConcurrent.InvokePreview(PreviewAction.PreviousTrack, new PreviewCommandBucket(target));
				}
				return true;
			}
			if (key - 39 > 1)
			{
				return false;
			}
			if (!fRepeat)
			{
				QConcurrent.InvokePreview(PreviewAction.NextTrack, new PreviewCommandBucket(target));
			}
			return true;
		}

		public static KeyProcResult HandleFullScreenPreviewKeys(int key, bool fRepeat, bool fDesktop = false)
		{
			if (!QEnvironment.MultiMonitor)
			{
				if (!PreviewTip.HandleKeyDown(key, fRepeat))
				{
					PreviewTip.HandleCursorKey(key, fRepeat, PreviewCommandTarget.Fullscreen);
				}
				return KeyProcResult.Handled;
			}
			IntPtr focus = PInvoke.GetFocus();
			if (!fDesktop && PInvoke.GetWindowRect(focus).IntersectsWith(PreviewTip.FullScreenBounds))
			{
				if (!PreviewTip.HandleKeyDown(key, fRepeat))
				{
					PreviewTip.HandleCursorKey(key, fRepeat, PreviewCommandTarget.Fullscreen);
				}
				return KeyProcResult.Handled;
			}
			if (!WindowUtil.EditHasFocus() && PreviewTip.HandleKeyDown(key, fRepeat))
			{
				return KeyProcResult.Handled;
			}
			return KeyProcResult.PassThrough;
		}

		public static void Suppress()
		{
			if (PreviewTip.timerThumbnailMode != null)
			{
				PreviewTip.CurrentPreviewMode = PreviewWaitingMode.Suppressed;
				PreviewTip.timerThumbnailMode.Change(1000, -1);
			}
		}

		public static IntPtr CurrentSourceWindow
		{
			get
			{
				return PreviewTip.hwndCurrentSourceWindow;
			}
		}

		public static IntPtr WindowToBeFocused
		{
			get
			{
				return PreviewTip.hwndSourceFocusingWindow;
			}
		}

		public static IntPtr TopLevelOwnerWindow
		{
			get
			{
				return PreviewTip.hwndTopLevelOwnerWindow;
			}
		}

		public static bool IsVisibleFor(IntPtr hwndSource)
		{
			return PreviewTip.hwndCurrentSourceWindow == hwndSource && PreviewTip.IsVisible;
		}

		public static bool IsByKey(IntPtr hwndSource)
		{
			return PreviewTip.hwndCurrentSourceWindow == hwndSource && PreviewTip.fCurrentSourceByKey;
		}

		public static void ClearChache()
		{
			QConcurrent.InvokePreview(PreviewAction.ClearCache, null);
		}

		public static long GetCurrentCacheSize()
		{
			return PreviewTip.imageCacheStore.GetTotalSize();
		}

		public static int GetCurrentCacheCount()
		{
			return PreviewTip.imageCacheStore.Count;
		}

		protected override void OnDpiChanged(DpiChangedEventArgs e)
		{
			PreviewTip.WindowScaling = (float)e.NewDpi / 96f;
		}

		protected override bool ScaleChildren
		{
			get
			{
				return false;
			}
		}

		const int INTERVAL_WAITING = 1500;

		const int INTERVAL_SUPPRESS = 1000;

		public const int INTERNAVL_SHOWBYSELECTIONCHANGE = 100;

		public const int INTERNAVL_SHOWBYSELECTIONCHANGE_FULLSCREEN = 100;

		public const int MAX_SHOW_DELAY = 150;

		public const int MAX_SHOW_DELAY_EXPLICIT = 3000;

		static readonly string[] defaultMediaExts = new string[]
		{
			".3gp",
			".3g2",
			".aac",
			".asf",
			".asx",
			".au",
			".avi",
			".dvr-ms",
			".fla",
			".flac",
			".flv",
			".m1v",
			".m3u",
			".m3u8",
			".m4a",
			".m4v",
			".mid",
			".midi",
			".mka",
			".mkv",
			".mov",
			".mp2",
			".mp3",
			".mp4",
			".mpeg",
			".mpg",
			".oga",
			".ogg",
			".ogv",
			".ogx",
			".pls",
			".rm",
			".snd",
			".spx",
			".vob",
			".wav",
			".webm",
			".wma",
			".wmv",
			".wpl"
		};

		static readonly string[] defaultTextExts = new string[]
		{
			".aspx",
			".bat",
			".c",
			".cpp",
			".cs",
			".css",
			".h",
			".htm",
			".html",
			".inf",
			".ini",
			".js",
			".log",
			".ps1",
			".reg",
			".txt",
			".vb",
			".vbs",
			".xaml",
			".xml"
		};

		public const string defaultImageExts = ".wdp;.doc;.docx;.ico";

		static readonly char[] SEPARATOR_CHAR = new char[]
		{
			';'
		};

		static PreviewTip.ImageCacheStore imageCacheStore = new PreviewTip.ImageCacheStore();

		static int maxWidth = Config.PreviewMaxWidth;

		static int maxHeight = Config.PreviewMaxHeight;

		static volatile string PreviousFailedPath;

		byte alpha = byte.MaxValue;

		FullscreenPlayer fullscreenPlayer;

		[ThreadStatic]
		public static int mediaToken;

		PreviewInfoBucket currentInfoBucket;

		PreviewInfoBucket fullscreenInfoBucket;

		static PreviewTip instance;

		static IntPtr hwndThumbnail;

		static IntPtr hwndFullscreen;

		static volatile IntPtr hwndCurrentSourceWindow;

		static volatile IntPtr hwndSourceFocusingWindow;

		static volatile IntPtr hwndTopLevelOwnerWindow;

		static volatile IntPtr hwndEventListener;

		public static volatile bool fCurrentSourceByKey;

		public static volatile bool fCurrentSourceIsMenu;

		public static volatile bool fBusy;

		public static volatile bool fHidePending;

		public static volatile bool fWaitingFirstPaint;

		static volatile bool fCurrentlyResizing;

		static volatile bool fCurrentlySkipping;

		public static volatile PreviewWaitingMode CurrentPreviewMode;

		static System.Threading.Timer timerThumbnailMode;

		[ThreadStatic]
		public static float WindowScaling;

		sealed class ImageCacheStore : Collection<PreviewDataItem>
		{
			public ImageCacheStore()
			{
				this.syncObject = new object();
			}

			protected override void InsertItem(int index, PreviewDataItem item)
			{
				object obj = this.syncObject;
				lock (obj)
				{
					long num = this.GetTotalSize() + item.DataSize;
					long num2 = (long)(Config.PreviewCacheSize * 1024 * 1024);
					while (base.Count > 0 && num > num2)
					{
						num -= base[0].DataSize;
						base[0].Dispose();
						base.RemoveItem(0);
						index--;
					}
					base.InsertItem(index, item);
				}
			}

			protected override void RemoveItem(int index)
			{
				object obj = this.syncObject;
				lock (obj)
				{
					base[index].Dispose();
					base.RemoveItem(index);
				}
			}

			protected override void SetItem(int index, PreviewDataItem item)
			{
				object obj = this.syncObject;
				lock (obj)
				{
					base.SetItem(index, item);
				}
			}

			protected override void ClearItems()
			{
				object obj = this.syncObject;
				lock (obj)
				{
					foreach (PreviewDataItem previewDataItem in this)
					{
						previewDataItem.Dispose();
					}
					base.ClearItems();
				}
			}

			public object SyncObject
			{
				get
				{
					return this.syncObject;
				}
			}

			public long GetTotalSize()
			{
				long num = 0L;
				foreach (PreviewDataItem previewDataItem in this)
				{
					num += previewDataItem.DataSize;
				}
				return num;
			}

			object syncObject;
		}

		sealed class FileInfoLabel : Control
		{
			int PADDING_X
			{
				get
				{
					return Graphic.ScaleBy(this.scalingAbs, 6);
				}
			}

			int PADDING_Y
			{
				get
				{
					return Graphic.ScaleBy(this.scalingAbs, 3);
				}
			}

			public FileInfoLabel(bool fText)
			{
				base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
				base.SetStyle(ControlStyles.Selectable, false);
				this.ForeColor = (QEnvironment.InNightMode ? ShellColors.Text : SystemColors.InfoText);
				this.BackColor = Color.Transparent;
				base.TabStop = false;
				base.Margin = Padding.Empty;
				this.fText = fText;
				this.formatFlags = (TextFormatFlags.ExpandTabs | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
				if (QEnvironment.RightToLeft)
				{
					this.formatFlags |= (TextFormatFlags.Right | TextFormatFlags.RightToLeft);
				}
				if (!fText)
				{
					this.Font = (this.fnt = SystemFonts.SmallCaptionFont);
					this.bmpRotate90 = Resources_Image.rotate90;
					this.bmpRotate270 = Resources_Image.rotate270;
					this.bmpRotate180 = Resources_Image.rotate180;
				}
			}

			public int MeasureHeight(int width)
			{
				if (string.IsNullOrEmpty(this.Text))
				{
					return 0;
				}
				return this.MeasureSizeInternal(this.Text, new Size(width - this.PADDING_X * 2, int.MaxValue), this.formatFlags).Height + this.PADDING_Y * 2;
			}

			public int MeasureWidth(string text, int maxWidth)
			{
				return Math.Min(maxWidth, this.MeasureSizeInternal(text, new Size(maxWidth, int.MaxValue), this.formatFlags).Width);
			}

			Size MeasureSizeInternal(string text, Size proposedSize, TextFormatFlags textFormatFlags)
			{
				if (string.IsNullOrEmpty(text))
				{
					return Size.Empty;
				}
				Size result = TextRenderer.MeasureText(text, this.Font, proposedSize, textFormatFlags);
				result.Width += this.PADDING_X * 4;
				return result;
			}

			public int GetLineHeight()
			{
				TextFormatFlags textFormatFlags = TextFormatFlags.ExpandTabs | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
				return this.MeasureSizeInternal("fyjkapl.", new Size(512, int.MaxValue), textFormatFlags).Height;
			}

			protected override void OnPaint(PaintEventArgs e)
			{
				using (SolidBrush solidBrush = new SolidBrush(this.BackColor))
				{
					e.Graphics.FillRectangle(solidBrush, e.ClipRectangle);
				}
				if (this.fText && this.DisplayedPercentage < 1.0 && !this.fError && !this.fDisabled && !double.IsNaN(this.ScrollPercentage) && !double.IsInfinity(this.ScrollPercentage))
				{
					int x = base.Width - 3 - 1;
					int num = base.Height - this.PADDING_Y * 2;
					int num2 = Math.Max(2, (int)((double)num * this.DisplayedPercentage));
					int num3 = (int)((double)num * this.ScrollPercentage);
					int num4 = (int)((double)num * this.ReadPercentage);
					using (Pen pen = new Pen(Color.Gray, 3f))
					{
						using (Pen pen2 = new Pen(Color.Silver, 3f))
						{
							e.Graphics.DrawLine(pen2, new Point(x, this.PADDING_Y), new Point(x, this.PADDING_Y + num4 - 1));
							e.Graphics.DrawLine(pen, new Point(x, this.PADDING_Y + num3), new Point(x, this.PADDING_Y + num3 + num2));
						}
					}
				}
				Rectangle bounds = new Rectangle(this.PADDING_X, this.PADDING_Y + this.Position, base.Width - this.PADDING_X * 2, (this.fError || this.fDisabled || !this.fText) ? (base.Height - this.PADDING_Y * 2) : (-this.Position + base.Height - this.PADDING_Y));
				TextRenderer.DrawText(e.Graphics, this.Text, this.Font, bounds, this.fError ? Color.Red : (this.fDisabled ? SystemColors.GrayText : this.ForeColor), this.formatFlags);
				if (!this.fText && this.Orientation != ExifOrientaion.Horizontal)
				{
					e.Graphics.DrawImage((this.Orientation == ExifOrientaion.Rotate90) ? this.bmpRotate90 : ((this.Orientation == ExifOrientaion.Rotate180) ? this.bmpRotate180 : this.bmpRotate270), base.Width - 24, 0, 24, 24);
				}
			}

			protected override void Dispose(bool disposing)
			{
				if (this.fnt != null)
				{
					this.Font = null;
					this.fnt.Dispose();
					this.fnt = null;
				}
				if (this.bmpRotate90 != null)
				{
					this.bmpRotate90.Dispose();
					this.bmpRotate90 = null;
				}
				if (this.bmpRotate270 != null)
				{
					this.bmpRotate270.Dispose();
					this.bmpRotate270 = null;
				}
				if (this.bmpRotate180 != null)
				{
					this.bmpRotate180.Dispose();
					this.bmpRotate180 = null;
				}
				base.Dispose(disposing);
			}

			public bool Disabled
			{
				get
				{
					return this.fDisabled;
				}
				set
				{
					this.fDisabled = value;
				}
			}

			public bool Error
			{
				get
				{
					return this.fError;
				}
				set
				{
					this.fError = value;
				}
			}

			public bool ForeColorAssigned { get; set; }

			public override string Text
			{
				get
				{
					return base.Text;
				}
				set
				{
					this.Position = 0;
					this.LoadedTextHeight = 0;
					this.ScrollPercentage = 0.0;
					this.DisplayedPercentage = 1.0;
					this.ReadPercentage = 1.0;
					base.Text = value;
				}
			}

			public string SubText { get; set; }

			public int Position { get; set; }

			public ExifOrientaion Orientation { get; set; }

			public double DisplayedPercentage { get; set; }

			public double ScrollPercentage { get; set; }

			public double ReadPercentage { get; set; }

			public int LoadedTextHeight { get; set; }

			public void SetScaling(float scalingAbs)
			{
				this.scalingAbs = scalingAbs;
			}

			TextFormatFlags formatFlags;

			Font fnt;

			bool fDisabled;

			bool fError;

			bool fText;

			Bitmap bmpRotate90;

			Bitmap bmpRotate270;

			Bitmap bmpRotate180;

			float scalingAbs = 1f;
		}

		sealed class TextPanel : Panel, IPreviewContent
		{
			public TextPanel(IPreviewHost host)
			{
				this.InitializeComponent();
			}

			void InitializeComponent()
			{
				this.lblText = new PreviewTip.FileInfoLabel(true);
				this.lblText.Dock = DockStyle.Fill;
				base.SuspendLayout();
				this.BackColor = Color.Transparent;
				base.Controls.Add(this.lblText);
				base.Size = new Size(256, 128);
				base.ResumeLayout(false);
			}

			public bool Error
			{
				get
				{
					return this.lblText.Error;
				}
				set
				{
					this.lblText.Error = value;
				}
			}

			public bool Disabled
			{
				get
				{
					return this.lblText.Disabled;
				}
				set
				{
					this.lblText.Disabled = value;
				}
			}

			public bool ForeColorAssigned
			{
				get
				{
					return this.lblText.ForeColorAssigned;
				}
				set
				{
					this.lblText.ForeColorAssigned = value;
				}
			}

			public Color TextForeColor
			{
				get
				{
					return this.lblText.ForeColor;
				}
				set
				{
					this.lblText.ForeColor = value;
				}
			}

			public void ScrollText(bool fForward)
			{
				if (!this.lblText.Error && !this.lblText.Disabled)
				{
					if (fForward)
					{
						int position = this.lblText.Position;
						if (this.lblText.Position - this.scrollHeight > this.lblText.Height - this.lblText.LoadedTextHeight)
						{
							this.lblText.Position -= this.scrollHeight;
						}
						else
						{
							this.lblText.Position = this.lblText.Height - this.lblText.LoadedTextHeight;
						}
						if (position != this.lblText.Position)
						{
							this.lblText.ScrollPercentage = this.makeScollPercentage();
							this.lblText.Invalidate();
							return;
						}
					}
					else
					{
						int position2 = this.lblText.Position;
						if (this.lblText.Position + this.scrollHeight < 0)
						{
							this.lblText.Position += this.scrollHeight;
						}
						else
						{
							this.lblText.Position = 0;
						}
						if (position2 != this.lblText.Position)
						{
							this.lblText.ScrollPercentage = this.makeScollPercentage();
							this.lblText.Invalidate();
						}
					}
				}
			}

			public void SetFont(Font font)
			{
				this.lblText.Font = font;
			}

			Size CompoundBounds()
			{
				this.lblText.Text = this.infoBucket.Text;
				int num = Graphic.ScaleBy(this.infoBucket.ScalingAbsolute, Config.TextPreviewMaxWidth);
				int num2 = Graphic.ScaleBy(this.infoBucket.ScalingAbsolute, Config.TextPreviewMaxHeight);
				if (num == 0 || this.Disabled || this.Error)
				{
					num = int.MaxValue;
				}
				if (num2 == 0)
				{
					num2 = int.MaxValue;
				}
				num = this.lblText.MeasureWidth(this.infoBucket.Text, Math.Min(num, 1920));
				int num3 = this.lblText.MeasureHeight(num);
				num2 = Math.Min(num2, num3);
				this.lblText.LoadedTextHeight = num3;
				this.lblText.ReadPercentage = (double)this.infoBucket.ReadSize / (double)this.infoBucket.Length;
				return new Size(num, num2);
			}

			void SetScrollHeight()
			{
				this.scrollHeight = this.lblText.GetLineHeight() * 3;
				this.lblText.DisplayedPercentage = (double)this.lblText.Height / (double)this.lblText.LoadedTextHeight * (double)this.infoBucket.ReadSize / (double)this.infoBucket.Length;
			}

			double makeScollPercentage()
			{
				return (double)Math.Abs(this.lblText.Position) * (double)this.infoBucket.ReadSize / (double)this.lblText.LoadedTextHeight / (double)this.infoBucket.Length;
			}

			public Rectangle Start(PreviewInfoBucket infoBucket)
			{
				this.infoBucket = infoBucket;
				this.lblText.SetScaling(infoBucket.ScalingAbsolute);
				base.BringToFront();
				Rectangle result = PreviewHelper.AdjustBounds(this, infoBucket, this.CompoundBounds());
				base.Size = result.Size;
				this.SetScrollHeight();
				return result;
			}

			public void Stop()
			{
			}

			public Size RecalculateBounds(Size size)
			{
				return size;
			}

			public void Widen(int delta, bool fRepeat)
			{
			}

			public void FullSize()
			{
			}

			public bool FullSized
			{
				get
				{
					return false;
				}
			}

			public bool CanFullScreen
			{
				get
				{
					return false;
				}
			}

			PreviewTip.FileInfoLabel lblText;

			PreviewInfoBucket infoBucket;

			const int MIN_WIDTH = 64;

			int scrollHeight = 32;
		}

		sealed class PicturePanel : Panel, IPreviewContent
		{
			public PicturePanel(IPreviewHost host)
			{
				this.DoubleBuffered = true;
				this.host = host;
				this.InitializeComponent();
			}

			void InitializeComponent()
			{
				this.pictureBoxEx = new PreviewTip.PicturePanel.PictureBoxEx();
				this.lblInfo = new PreviewTip.FileInfoLabel(false);
				((ISupportInitialize)this.pictureBoxEx).BeginInit();
				base.SuspendLayout();
				this.pictureBoxEx.Dock = DockStyle.Fill;
				this.pictureBoxEx.BackColor = Color.Transparent;
				this.pictureBoxEx.Size = new Size(256, 128);
				this.pictureBoxEx.SizeMode = PictureBoxSizeMode.Zoom;
				this.pictureBoxEx.TabStop = false;
				this.pictureBoxEx.MouseMove += this.controls_MouseMove;
				this.lblInfo.Dock = DockStyle.Bottom;
				this.lblInfo.Location = new Point(4, 4);
				this.lblInfo.MouseMove += this.controls_MouseMove;
				this.BackColor = Color.Transparent;
				base.Controls.Add(this.pictureBoxEx);
				base.Controls.Add(this.lblInfo);
				base.Padding = new Padding(4);
				base.Size = new Size(256, 128);
				((ISupportInitialize)this.pictureBoxEx).EndInit();
				base.ResumeLayout(false);
			}

			void controls_MouseMove(object sender, MouseEventArgs e)
			{
				this.OnMouseMove(e);
			}

			double Ratio
			{
				get
				{
					return (double)this.imageData.NaturalSize.Width / (double)this.imageData.NaturalSize.Height;
				}
			}

			public PreviewDataItem ImageData
			{
				get
				{
					return this.imageData;
				}
				set
				{
					this.imageData = value;
					if (this.imageData != null)
					{
						this.pictureBoxEx.Image = this.imageData.Bitmap;
						this.lblInfo.Orientation = this.imageData.Orientation;
						return;
					}
					this.pictureBoxEx.Image = null;
					this.lblInfo.Orientation = ExifOrientaion.Horizontal;
				}
			}

			public string InfoText
			{
				get
				{
					return this.lblInfo.Text;
				}
				set
				{
					this.lblInfo.Text = value;
					if (QEnvironment.InNightMode)
					{
						this.lblInfo.ForeColor = ShellColors.Text;
						this.lblInfo.ForeColorAssigned = true;
						return;
					}
					this.lblInfo.ForeColor = this.ForeColor;
					this.lblInfo.ForeColorAssigned = false;
				}
			}

			public Rectangle Start(PreviewInfoBucket infoBucket)
			{
				this.infoBucket = infoBucket;
				this.FullSized = false;
				base.Padding = new Padding(Graphic.ScaleBy(this.infoBucket.ScalingAbsolute, 4));
				using (Font smallCaptionFont = SystemFonts.SmallCaptionFont)
				{
					this.lblInfo.Font = new Font(smallCaptionFont.Name, Graphic.GetFontPixelSize(smallCaptionFont.SizeInPoints, this.infoBucket.ScalingAbsolute), GraphicsUnit.Pixel);
				}
				Rectangle result = PreviewHelper.AdjustBounds(this, this.infoBucket, this.CompoundBounds(this.imageData.NaturalSize, 0));
				this.lblInfo.Height = this.lblInfo.MeasureHeight(result.Width - 8);
				base.Size = result.Size;
				base.BringToFront();
				return result;
			}

			public void Stop()
			{
			}

			Size CompoundBounds(Size sizeImage, int delta)
			{
				Size size;
				if (delta == 0 && !this.fNowRecalculating && !this.FullSized && Config.Bool(Scts.PreviewAlwaysMaxSized))
				{
					size = new Size(Config.PreviewMaxWidth, Config.PreviewMaxHeight);
					if ((double)size.Width / (double)size.Height > this.Ratio)
					{
						size = new Size((int)((double)size.Height * this.Ratio), size.Height);
					}
					else
					{
						size = new Size(size.Width, (int)((double)size.Width / this.Ratio));
					}
				}
				else
				{
					size = ((this.FullSized || this.fNowRecalculating || delta != 0 || Config.Bool(Scts.PreviewFullSizeMode)) ? sizeImage : PreviewHelper.Resize(sizeImage, new Size(Config.PreviewMaxWidth, Config.PreviewMaxHeight)));
					if (delta != 0)
					{
						size = new Size(size.Width + delta * 8, (int)((double)(size.Width + delta * 8) / this.Ratio));
					}
				}
				if (string.IsNullOrEmpty(this.InfoText))
				{
					return new Size(size.Width + 8, size.Height + 8);
				}
				string text = string.Format(this.InfoText.Replace("{", "{{").Replace("}", "}}") + "\t ( {0} )", PreviewHelper.SizeToString(size));
				int num = this.lblInfo.MeasureWidth(text, 1920);
				this.lblInfo.SubText = PreviewHelper.SizeToString(size);
				if (size.Width < num)
				{
					size.Width = Math.Min(num, Graphic.ScaleBy(this.infoBucket.ScalingAbsolute, 350));
				}
				return new Size(size.Width + 8, size.Height + this.lblInfo.MeasureHeight(size.Width) + 8);
			}

			static Size DeflateWithAspectRatio(Size size, double ratio)
			{
				return new Size(size.Width - 1, (int)((double)(size.Width - 1) / ratio));
			}

			public Size RecalculateBounds(Size parentClientSize)
			{
				this.fNowRecalculating = true;
				Size size = new Size(parentClientSize.Width - 8, (int)((double)(parentClientSize.Width - 8) / this.Ratio));
				Size size2 = new Size(parentClientSize.Width, parentClientSize.Height);
				while (!size2.Contains(this.CompoundBounds(size, 0)))
				{
					size = PreviewTip.PicturePanel.DeflateWithAspectRatio(size, this.Ratio);
				}
				Size result = this.CompoundBounds(size, 0);
				this.fNowRecalculating = false;
				return result;
			}

			public void Widen(int delta, bool fRepeat)
			{
				int num = Graphic.ScaleBy(this.infoBucket.ScalingAbsolute, 128);
				if (base.Width + delta * 8 > num && (delta > 0 || (double)this.pictureBoxEx.Height * this.Ratio > (double)num))
				{
					Rectangle rct = PreviewHelper.AdjustBounds(this, this.infoBucket, this.CompoundBounds(this.GetCurrentImageDisplaySize(this.pictureBoxEx.Size), delta));
					if (this.host.ResizableTo(rct.Size))
					{
						base.SuspendLayout();
						base.Size = rct.Size;
						this.host.ShowMe(rct, this);
						base.ResumeLayout();
					}
				}
			}

			public void FullSize()
			{
				this.FullSized = !this.FullSized;
				if (this.FullSized)
				{
					Rectangle rct = PreviewHelper.AdjustBounds(this, this.infoBucket, this.CompoundBounds(this.ImageData.NaturalSize, 0));
					base.Size = rct.Size;
					this.host.ShowMe(rct, this);
					return;
				}
				PreviewHelper.AdjustBounds(this, this.infoBucket, this.CompoundBounds(this.ImageData.NaturalSize, 0));
				base.Size = this.infoBucket.RestoreBounds.Size;
				this.host.ShowMe(this.infoBucket.RestoreBounds, this);
			}

			public bool FullSized { get; set; }

			public bool CanFullScreen
			{
				get
				{
					return true;
				}
			}

			Size GetCurrentImageDisplaySize(Size contentSize)
			{
				if ((double)contentSize.Width / (double)contentSize.Height > this.Ratio)
				{
					return new Size((int)((double)contentSize.Height * this.Ratio), contentSize.Height);
				}
				return new Size(contentSize.Width, (int)((double)contentSize.Height / this.Ratio));
			}

			PreviewTip.PicturePanel.PictureBoxEx pictureBoxEx;

			PreviewTip.FileInfoLabel lblInfo;

			PreviewDataItem imageData;

			bool fNowRecalculating;

			IPreviewHost host;

			PreviewInfoBucket infoBucket;

			const int MIN_WINDOW_WIDTH = 128;

			const int nMargin = 8;

			sealed class PictureBoxEx : PictureBox
			{
				protected override void OnPaint(PaintEventArgs pe)
				{
					try
					{
						base.OnPaint(pe);
					}
					catch
					{
						pe.Graphics.FillRectangle(SystemBrushes.Control, pe.ClipRectangle);
						using (Font iconTitleFont = SystemFonts.IconTitleFont)
						{
							pe.Graphics.DrawString("Drawing Error", iconTitleFont, Brushes.Red, new PointF(16f, 16f));
						}
					}
				}
			}
		}
	}
}
