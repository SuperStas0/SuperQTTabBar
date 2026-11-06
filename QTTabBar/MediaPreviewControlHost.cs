using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Forms.VisualStyles;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class MediaPreviewControlHost : ElementHost, IPreviewContent
	{
		public event EventHandler<QMediaEventArgs> MediaOpening;

		public event CancelEventHandler MediaOpened;

		public event EventHandler MediaEnded;

		public event EventHandler PlayerDoubleClick;

		public event EventHandler ButtonClicked;

		public event System.Windows.Input.MouseEventHandler PlayerMouseMove;

		public event MouseButtonEventHandler PlayerMouseDown;

		public event MouseButtonEventHandler PlayerMouseUp;

		public MediaPreviewControlHost(IPreviewHost host, bool fFullscreenPlayer)
		{
			this.host = host;
			this.mediaPreviewControl = new MediaPreviewControl(fFullscreenPlayer);
			base.Child = this.mediaPreviewControl;
			this.mediaPreviewControl.MediaOpening += this.mediaPreviewControl_MediaOpening;
			this.mediaPreviewControl.MediaOpened += this.mediaPreviewControl_MediaOpened;
			this.mediaPreviewControl.MediaFailed += this.mediaPreviewControl_MediaFailed;
			this.mediaPreviewControl.MediaEnded += this.mediaPreviewControl_MediaEnded;
			this.mediaPreviewControl.MediaWaitElapsed += this.mediaPreviewControl_MediaWaitElapsed;
			if (fFullscreenPlayer)
			{
				this.HostedByFullscreenPlayer = true;
				this.mediaPreviewControl.FullscreenHost = this;
				this.mediaPreviewControl.MouseDown += this.mediaPreviewControl_MouseDown;
				this.mediaPreviewControl.MouseUp += this.mediaPreviewControl_MouseUp;
				this.mediaPreviewControl.MouseDoubleClick += this.mediaPreviewControl_MouseDoubleClick;
				this.mediaPreviewControl.MouseMove += this.mediaPreviewControl_MouseMove;
				this.mediaPreviewControl.ButtonClicked += this.mediaPreviewControl_ButtonClicked;
				return;
			}
			this.nMargin += this.nBorderSize;
		}

		public bool HostedByFullscreenPlayer { get; set; }

		public bool Moved { get; set; }

		public void Clear()
		{
			this.mediaPreviewControl.tbTitle.Text = null;
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			if (this.HostedByFullscreenPlayer)
			{
				base.OnPaintBackground(e);
				return;
			}
			if (Graphic.IsVisualStyleEnabled)
			{
				try
				{
					new VisualStyleRenderer(VisualStyleElement.ToolTip.Standard.Normal).DrawBackground(e.Graphics, new Rectangle(0, 0, base.Width, base.Height));
					return;
				}
				catch
				{
					base.OnPaintBackground(e);
					return;
				}
			}
			e.Graphics.FillRectangle(SystemBrushes.Info, new Rectangle(0, 0, base.Width, base.Height));
			e.Graphics.DrawRectangle(SystemPens.InfoText, new Rectangle(0, 0, base.Width - 1, base.Height - 1));
		}

		protected override void OnForeColorChanged(EventArgs e)
		{
			base.OnForeColorChanged(e);
			this.mediaPreviewControl.Foreground = PreviewHelper.SolidColorBrushFromColor(this.ForeColor);
			this.mediaPreviewControl.OnForeColorChanged();
		}

		public Rectangle Start(PreviewInfoBucket infoBucket)
		{
			if (!this.fShown)
			{
				this.fShown = true;
				this.ScalingNative = (this.mediaPreviewControl.StartUpScaling = (double)infoBucket.ScalingAbsolute);
			}
			this.infoBucket = infoBucket;
			this.ClearFlags();
			this.Volume = Config.PreviewSoundVolume;
			this.indexInPlayList = 0;
			this.mediaPreviewControl.FontSize = 12.0.WPFScaleBy((double)this.infoBucket.ScalingAbsolute) * this.FactorWorkAround;
			this.mediaPreviewControl.UpdateImageScalings((float)this.ScalingNative);
			if (!this.HostedByFullscreenPlayer)
			{
				if (QEnvironment.InNightMode)
				{
					this.mediaPreviewControl.lblNowLoading.Foreground = (this.mediaPreviewControl.Foreground = PreviewHelper.SolidColorBrushFromColor(ShellColors.Text));
					this.mediaPreviewControl.Background = PreviewHelper.SolidColorBrushFromColor(ShellColors.Default);
					if (!QEnvironment.IsWindows11)
					{
						this.mediaPreviewControl.BorderBrush = PreviewHelper.SolidColorBrushFromColor(ShellColors.Border);
					}
				}
				else
				{
					this.mediaPreviewControl.lblNowLoading.Foreground = (this.mediaPreviewControl.Foreground = System.Windows.Media.Brushes.Black);
					this.mediaPreviewControl.Background = System.Windows.Media.Brushes.White;
					if (!QEnvironment.IsWindows11)
					{
						this.mediaPreviewControl.BorderBrush = System.Windows.Media.Brushes.Black;
					}
				}
				this.mediaPreviewControl.stackPanelRoot.Margin = new Thickness(4.0);
				this.mediaPreviewControl.lblNowLoading.Height = (double)Graphic.ScaleBy(this.infoBucket.ScalingAbsolute, MediaPreviewControlHost.SizeWhileLoading.Height);
				base.Size = Graphic.ScaleBy(this.infoBucket.ScalingAbsolute, MediaPreviewControlHost.SizeWhileLoading);
				this.mediaPreviewControl.lblNowLoading.Visibility = Visibility.Visible;
			}
			else
			{
				this.mediaPreviewControl.stackPanelRoot.Margin = default(Thickness);
			}
			this.mediaPreviewControl.UpdateLayout();
			this.Refresh();
			if (this.infoBucket.IsPlayList)
			{
				Tuple<int, TimeSpan> tuple;
				string path;
				if (MediaPreviewControlHost.SavePosition && MediaPreviewControlHost.dicPlayListPosition.TryGetValue(this.infoBucket.Path, out tuple))
				{
					if (this.infoBucket.Paths.Length > tuple.Item1)
					{
						path = this.infoBucket.Paths[tuple.Item1];
						this.indexInPlayList = tuple.Item1;
					}
					else
					{
						MediaPreviewControlHost.dicPlayListPosition.Remove(this.infoBucket.Path);
						path = this.infoBucket.Paths[0];
					}
				}
				else
				{
					path = this.infoBucket.Paths[0];
				}
				if (!MediaPreviewControlHost.TryResolvePath(path))
				{
					this.UpdateOnError(path);
					return default(Rectangle);
				}
				this.StartCore(path);
				this.UpdatePlaylistInfo();
			}
			else
			{
				this.StartCore(this.infoBucket.Path);
			}
			this.IsMuted = this.infoBucket.IsMuted;
			this.fStartPaused = this.infoBucket.Paused;
			this.startSpeedRatio = this.infoBucket.SpeedRatio;
			return default(Rectangle);
		}

		void StartCore(string path)
		{
			this.infoBucket.IsH264 = MediaTypeDetector.IsH264(path);
			this.mediaPreviewControl.Source = path;
		}

		public void FullScreen()
		{
			Rectangle rectangle;
			if (this.Moved)
			{
				rectangle = base.Bounds;
			}
			else
			{
				bool primaryScreen;
				rectangle = PreviewHelper.GetFullscreenBounds(this.infoBucket, out primaryScreen);
				this.infoBucket.PrimaryScreen = primaryScreen;
			}
			this.Moved = false;
			this.mediaPreviewControl.SetHardwareRendered((this.infoBucket.PrimaryScreen || !this.infoBucket.IsH264 || !Config.Bool(Scts.PreviewSoftwareRenderingH264OnSubMonitor)) && !Config.Bool(Scts.PreviewSoftwareRendering));
			this.mediaPreviewControl.UpdateFullscreenPanels();
			this.FitToScreen(rectangle.Size);
		}

		public void FitToScreen(System.Drawing.Size sizeScreen)
		{
			base.Size = sizeScreen;
			System.Windows.Size size = this.mediaPreviewControl.mediaElement.HasVideo ? this.mediaPreviewControl.VideoSize : this.infoBucket.ImageSize;
			if (size.Width == 0.0 || size.Height == 0.0 || size.IsEmpty)
			{
				this.mediaPreviewControl.stackPanelRoot.Margin = default(Thickness);
				this.mediaPreviewControl.stackPanelInfo.Margin = new Thickness(4.0, (double)((float)sizeScreen.Height / DpiManager.SystemScaling) - this.mediaPreviewControl.MeasureInfoLogicalHeight((double)sizeScreen.Width, true), 0.0, 0.0);
				return;
			}
			double num = (double)sizeScreen.Width / (double)sizeScreen.Height;
			double num2 = size.Width / size.Height;
			if (num <= num2)
			{
				double num3 = (double)sizeScreen.Width / num2;
				double num4 = Math.Ceiling(((double)sizeScreen.Height - num3) / 2.0);
				this.mediaPreviewControl.stackPanelRoot.Margin = new Thickness(0.0, num4, 0.0, 0.0).ToLogical(DpiManager.SystemScaling);
				this.mediaPreviewControl.stackPanelInfo.Margin = new Thickness(4.0, num4 / (double)DpiManager.SystemScaling - this.mediaPreviewControl.MeasureInfoLogicalHeight((double)sizeScreen.Width, true), 0.0, 0.0);
				return;
			}
			double num5 = (double)sizeScreen.Height * num2;
			double num6 = Math.Ceiling(((double)sizeScreen.Width - num5) / 2.0);
			this.mediaPreviewControl.stackPanelRoot.Margin = new Thickness(num6, 0.0, num6, 0.0).ToLogical(DpiManager.SystemScaling);
			this.mediaPreviewControl.stackPanelInfo.Margin = new Thickness(-num6 / (double)DpiManager.SystemScaling, -this.mediaPreviewControl.MeasureInfoLogicalHeight((double)sizeScreen.Width, true), 0.0, 0.0);
		}

		void ClearFlags()
		{
			this.fPositionRestored = (this.fPaused = (this.fOpened = (this.fFullSized = (this.fResized = (this.fError = false)))));
		}

		void mediaPreviewControl_MediaOpening(object sender, QMediaEventArgs e)
		{
			if (this.MediaOpening != null)
			{
				this.MediaOpening(this, new QMediaEventArgs(e.Path));
			}
		}

		void mediaPreviewControl_MediaOpened(object sender, QMediaEventArgs e)
		{
			if (this.infoBucket.Token != PreviewTip.mediaToken)
			{
				return;
			}
			if (MediaPreviewControlHost.SavePosition)
			{
				TimeSpan position;
				if (this.infoBucket.IsPlayList)
				{
					Tuple<int, TimeSpan> tuple;
					if (MediaPreviewControlHost.dicPlayListPosition.TryGetValue(this.infoBucket.Path, out tuple))
					{
						this.mediaPreviewControl.Position = tuple.Item2;
					}
				}
				else if (MediaPreviewControlHost.dicPosition.TryGetValue(this.mediaPreviewControl.Source, out position))
				{
					this.mediaPreviewControl.Position = position;
				}
				this.fPositionRestored = true;
			}
			Rectangle rct = Rectangle.Empty;
			if (this.HostedByFullscreenPlayer)
			{
				this.infoBucket.ImageSize = System.Windows.Size.Empty;
				System.Drawing.Size size;
				if (!this.mediaPreviewControl.mediaElement.HasVideo && this.TryLoadMediaThumbnail(this.infoBucket.Path, out size))
				{
					this.infoBucket.ImageSize = new System.Windows.Size((double)size.Width, (double)size.Height);
				}
				this.FullScreen();
			}
			else if (this.mediaPreviewControl.mediaElement.HasVideo)
			{
				rct = PreviewHelper.AdjustBounds(this, this.infoBucket, this.CompoundBounds(this.mediaPreviewControl.VideoSize, false, false));
				this.mediaPreviewControl.UpdateTipWindowPanels(Config.Bool(Scts.PreviewShowImageDetails));
			}
			else
			{
				bool flag = true;
				System.Drawing.Size compoundSize;
				if (!this.TryLoadMediaThumbnail(this.infoBucket.Path, out compoundSize))
				{
					int num = Math.Max((int)this.mediaPreviewControl.MeasureInfoWidth(350.0) + this.nMargin, Graphic.ScaleBy(this.infoBucket.ScalingAbsolute, 160));
					compoundSize = this.CompoundBounds(new System.Windows.Size((double)(num + this.nMargin), 0.0), true, false);
					flag = false;
				}
				rct = PreviewHelper.AdjustBounds(this, this.infoBucket, compoundSize);
				this.infoBucket.PrimaryScreen = Screen.FromPoint(rct.Location).Primary;
				this.mediaPreviewControl.UpdateTipWindowPanels(!flag || Config.Bool(Scts.PreviewShowImageDetails));
			}
			CancelEventArgs cancelEventArgs = new CancelEventArgs();
			if (this.MediaOpened != null)
			{
				this.MediaOpened(this, cancelEventArgs);
			}
			if (!cancelEventArgs.Cancel)
			{
				this.fOpened = true;
				if (!this.HostedByFullscreenPlayer)
				{
					base.Size = rct.Size;
					this.host.ShowMe(rct, this);
				}
				if (this.fStartPaused)
				{
					this.Pause();
					e.Paused = true;
				}
				this.SpeedRatio = this.startSpeedRatio;
			}
			this.fStartPaused = false;
		}

		void mediaPreviewControl_MediaFailed(object sender, QMediaEventArgs e)
		{
			try
			{
				if (!this.fOpened)
				{
					if (this.HostedByFullscreenPlayer)
					{
						this.FullScreen();
					}
					else
					{
						this.mediaPreviewControl.olInformation.Visibility = Visibility.Collapsed;
						System.Drawing.Size compoundSize;
						if (!this.TryLoadMediaThumbnail(this.infoBucket.Path, out compoundSize))
						{
							int num = Math.Max((int)this.mediaPreviewControl.MeasureInfoWidth(350.0) + this.nMargin, 160);
							compoundSize = new System.Windows.Size((double)(num + this.nMargin), (double)((int)this.mediaPreviewControl.MeasureInfoHeight((double)num) + this.nMargin)).ToDrawingSize();
						}
						Rectangle rct = PreviewHelper.AdjustBounds(this, this.infoBucket, compoundSize);
						base.Size = rct.Size;
						this.host.ShowMe(rct, this);
					}
				}
				this.fStartPaused = false;
				this.startSpeedRatio = 1.0;
			}
			catch (Exception)
			{
			}
		}

		void mediaPreviewControl_MediaEnded(object sender, QMediaEventArgs e)
		{
			if (!this.PlayNext(true) && this.MediaEnded != null)
			{
				this.MediaEnded(this, EventArgs.Empty);
			}
		}

		void mediaPreviewControl_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (this.PlayerMouseDown != null)
			{
				this.PlayerMouseDown(this, e);
			}
		}

		void mediaPreviewControl_MouseUp(object sender, MouseButtonEventArgs e)
		{
			if (this.PlayerMouseUp != null)
			{
				this.PlayerMouseUp(this, e);
			}
		}

		void mediaPreviewControl_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (this.PlayerDoubleClick != null && e.OriginalSource != this.mediaPreviewControl.imgLock)
			{
				this.PlayerDoubleClick(this, EventArgs.Empty);
			}
		}

		void mediaPreviewControl_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
		{
			if (this.PlayerMouseMove != null)
			{
				this.PlayerMouseMove(this, e);
			}
		}

		void mediaPreviewControl_ButtonClicked(object sender, QMediaEventArgs e)
		{
			if (this.ButtonClicked != null)
			{
				this.ButtonClicked(this, EventArgs.Empty);
			}
		}

		void mediaPreviewControl_MediaWaitElapsed(object sender, EventArgs e)
		{
			if (!this.HostedByFullscreenPlayer)
			{
				this.mediaPreviewControl.SetHardwareRendered((this.infoBucket.PrimaryScreen || !this.infoBucket.IsH264 || !Config.Bool(Scts.PreviewSoftwareRenderingH264OnSubMonitor)) && !Config.Bool(Scts.PreviewSoftwareRendering));
			}
		}

		System.Drawing.Size CompoundBounds(System.Windows.Size sizeContent, bool fThumbnail, bool fResizing)
		{
			bool flag = sizeContent.Height == 0.0;
			System.Windows.Size size;
			if (Config.Bool(Scts.PreviewAlwaysMaxSized))
			{
				size = new System.Windows.Size((double)Config.PreviewMovieMaxWidth, (double)Config.PreviewMovieMaxHeight);
			}
			else
			{
				size = ((this.fFullSized || this.FullSizeMode) ? sizeContent : new System.Windows.Size(Math.Min(sizeContent.Width, (double)Config.PreviewMovieMaxWidth), Math.Min(sizeContent.Height, (double)Config.PreviewMovieMaxHeight)));
			}
			double num = flag ? 1.0 : (size.Width / size.Height);
			double num2 = flag ? 1.0 : (sizeContent.Width / sizeContent.Height);
			System.Windows.Size size2;
			if (flag)
			{
				size2 = new System.Windows.Size(size.Width, 0.0);
			}
			else if (fResizing || size == sizeContent)
			{
				size2 = sizeContent;
			}
			else if (num > num2)
			{
				size2 = new System.Windows.Size(size.Height * num2, size.Height);
			}
			else
			{
				size2 = new System.Windows.Size(size.Width, size.Width / num2);
			}
			if (fThumbnail)
			{
				this.mediaPreviewControl.image.MaxHeight = size2.Height / (double)DpiManager.SystemScaling;
			}
			int num3 = QMath.Round(size2.Width + (double)Graphic.ScaleBy(DpiManager.SystemScaling, this.nMargin));
			int num4 = base.Width = (fThumbnail ? Math.Max(num3, Graphic.ScaleBy(DpiManager.SystemScaling, 360)) : num3);
			this.mediaPreviewControl.stackPanelInfo.UpdateLayout();
			double num5 = Config.Bool(Scts.PreviewShowImageDetails) ? (this.mediaPreviewControl.stackPanelInfo.RenderSize.Height * (double)DpiManager.SystemScaling) : 0.0;
			double num6 = (this.mediaPreviewControl.stackPanelRoot.Margin.Top + this.mediaPreviewControl.stackPanelRoot.Margin.Bottom) * (double)DpiManager.SystemScaling;
			return new System.Windows.Size((double)num4, size2.Height + num5 + num6).ToDrawingSize();
		}

		public System.Drawing.Size RecalculateBounds(System.Drawing.Size parentClientSize)
		{
			System.Windows.Size videoSize;
			if (this.mediaPreviewControl.mediaElement.HasVideo)
			{
				videoSize = this.mediaPreviewControl.VideoSize;
			}
			else
			{
				videoSize = new System.Windows.Size(this.mediaPreviewControl.image.ActualWidth, this.mediaPreviewControl.image.ActualHeight);
			}
			double num = (double)parentClientSize.Width / (double)parentClientSize.Height;
			double num2 = videoSize.Width / videoSize.Height;
			int num3 = this.nMargin;
			if (num > num2)
			{
				int num4 = -1;
				int i;
				for (i = parentClientSize.Height - num3; i >= 0; i--)
				{
					int num5 = QMath.Round((double)i * num2);
					double num6 = this.mediaPreviewControl.MeasureInfoLogicalHeight((double)num5, false);
					int num7 = QMath.Round((double)(num3 + i) + num6);
					if (num7 <= parentClientSize.Height)
					{
						i = num7;
						num4 = num5 + this.nMargin;
						break;
					}
				}
				if (num4 < 1)
				{
					base.Size = new System.Drawing.Size((int)((double)(parentClientSize.Height - this.nMargin) * num2) + this.nMargin, parentClientSize.Height);
				}
				else
				{
					base.Size = new System.Drawing.Size(num4, i);
				}
			}
			else
			{
				int num8 = -1;
				int j;
				for (j = parentClientSize.Width - num3; j >= 0; j--)
				{
					int num9 = QMath.Round((double)j / num2);
					double num10 = this.mediaPreviewControl.MeasureInfoLogicalHeight((double)j, false);
					int num11 = QMath.Round((double)(num3 + num9) + num10);
					if (num11 <= parentClientSize.Height)
					{
						num8 = num11;
						break;
					}
				}
				if (num8 < 1)
				{
					System.Windows.Size size = new System.Windows.Size((double)(parentClientSize.Height - num3) * num2, (double)(parentClientSize.Height - num3));
					base.Size = new System.Drawing.Size(QMath.Round(size.Width) + num3, parentClientSize.Height);
				}
				else
				{
					base.Size = new System.Drawing.Size(j, num8);
				}
			}
			this.mediaPreviewControl.OnSizeChanged();
			return base.Size;
		}

		public void OnDpiChanged()
		{
			PreviewInfoBucket previewInfoBucket = this.infoBucket;
		}

		double FactorWorkAround
		{
			get
			{
				return (double)DpiManager.SystemScaling / this.ScalingNative;
			}
		}

		bool TryLoadMediaThumbnail(string path, out System.Drawing.Size contentSize)
		{
			contentSize = default(System.Drawing.Size);
			bool fullSize = Config.Bool(Scts.PreviewFullSizeMode);
			PreviewDataItem previewDataItem = PreviewTip.CreateImageCache(path, fullSize);
			if (previewDataItem == null || previewDataItem.Bitmap == null)
			{
				string text = MediaPreviewControlHost.TryGetFolderJpgPath(path);
				if (text != null)
				{
					previewDataItem = PreviewTip.CreateImageCache(text, fullSize);
				}
			}
			if (previewDataItem != null && previewDataItem.Bitmap != null)
			{
				IntPtr hbitmap = previewDataItem.Bitmap.GetHbitmap();
				BitmapSource bitmapSource = Imaging.CreateBitmapSourceFromHBitmap(hbitmap, IntPtr.Zero, new Int32Rect(0, 0, previewDataItem.Bitmap.Width, previewDataItem.Bitmap.Height), BitmapSizeOptions.FromEmptyOptions());
				this.mediaPreviewControl.image.Source = bitmapSource;
				this.mediaPreviewControl.image.Visibility = Visibility.Visible;
				PInvoke.DeleteObject(hbitmap);
				if (this.HostedByFullscreenPlayer)
				{
					contentSize = new System.Drawing.Size(bitmapSource.PixelWidth, bitmapSource.PixelHeight);
				}
				else
				{
					contentSize = this.CompoundBounds(new System.Windows.Size((double)bitmapSource.PixelWidth, (double)bitmapSource.PixelHeight), true, false);
				}
				return true;
			}
			return false;
		}

		static string TryGetFolderJpgPath(string path)
		{
			try
			{
				string directoryName = Path.GetDirectoryName(path);
				if (!string.IsNullOrEmpty(directoryName))
				{
					string text = directoryName + "\\folder.jpg";
					if (MediaPreviewControlHost.TryResolvePath(text) && File.Exists(text))
					{
						return text;
					}
					text = directoryName + "\\cover.jpg";
					if (MediaPreviewControlHost.TryResolvePath(text) && File.Exists(text))
					{
						return text;
					}
				}
			}
			catch
			{
			}
			return null;
		}

		static bool TryResolvePath(string path)
		{
			bool available;
			using (ShellItem shellItem = new ShellItem(path, IntPtr.Zero, ResolveOption.Silent, 200))
			{
				available = shellItem.Available;
			}
			return available;
		}

		public void Stop()
		{
			this.SaveCurrentPosition();
			this.mediaPreviewControl.Stop();
		}

		public void SaveCurrentPosition()
		{
			if (MediaPreviewControlHost.SavePosition && this.fPositionRestored)
			{
				if (this.infoBucket.IsPlayList)
				{
					if (!string.IsNullOrEmpty(this.infoBucket.Path))
					{
						TimeSpan position = this.mediaPreviewControl.Position;
						if (position == TimeSpan.Zero)
						{
							MediaPreviewControlHost.dicPlayListPosition.Remove(this.infoBucket.Path);
							return;
						}
						MediaPreviewControlHost.dicPlayListPosition[this.infoBucket.Path] = new Tuple<int, TimeSpan>(this.indexInPlayList, position);
						return;
					}
				}
				else
				{
					string source = this.mediaPreviewControl.Source;
					if (!string.IsNullOrEmpty(source))
					{
						TimeSpan position2 = this.mediaPreviewControl.Position;
						if (position2 == TimeSpan.Zero)
						{
							MediaPreviewControlHost.dicPosition.Remove(source);
							return;
						}
						MediaPreviewControlHost.dicPosition[source] = position2;
					}
				}
			}
		}

		public void ShowInfo()
		{
			this.mediaPreviewControl.ShowFullscreenInfo(false);
		}

		public bool FullscreenInfoVisibleWaitingForAutoHiding
		{
			get
			{
				return this.mediaPreviewControl.FullscreenInfoVisibleWaitingForAutoHiding;
			}
		}

		public void Pause()
		{
			if (this.mediaPreviewControl.mediaElement.CanPause)
			{
				if (this.fPaused)
				{
					this.mediaPreviewControl.mediaElement.Play();
					this.fPaused = false;
				}
				else
				{
					this.mediaPreviewControl.mediaElement.Pause();
					this.fPaused = true;
				}
				this.mediaPreviewControl.OnPaused(this.fPaused);
			}
		}

		public void Skip(int sec)
		{
			if (this.infoBucket.IsPlayList && this.mediaPreviewControl.mediaElement.NaturalDuration.HasTimeSpan)
			{
				if (sec > 0 && this.mediaPreviewControl.Position + new TimeSpan(0, 0, 0, sec + 5) > this.mediaPreviewControl.mediaElement.NaturalDuration.TimeSpan)
				{
					if (this.PlayNext(true))
					{
						return;
					}
				}
				else if (sec < 0 && (this.mediaPreviewControl.Position + new TimeSpan(0, 0, 0, sec - 5)).TotalSeconds < 0.0 && this.PlayNext(false))
				{
					return;
				}
			}
			this.mediaPreviewControl.Position += new TimeSpan(0, 0, 0, sec);
			this.mediaPreviewControl.OnSkipped(sec < 0);
		}

		[Browsable(false)]
		public double Volume
		{
			get
			{
				return this.mediaPreviewControl.mediaElement.Volume;
			}
			set
			{
				bool flag = this.mediaPreviewControl.mediaElement.Volume != value;
				this.mediaPreviewControl.mediaElement.Volume = value;
				if (flag)
				{
					this.mediaPreviewControl.OnVolumeChanged();
				}
			}
		}

		public void Mute()
		{
			this.mediaPreviewControl.mediaElement.IsMuted = !this.mediaPreviewControl.mediaElement.IsMuted;
			this.mediaPreviewControl.OnMuted();
		}

		public void Widen(int delta, bool fRepeat)
		{
			if (this.mediaPreviewControl.mediaElement.HasVideo && !this.HostedByFullscreenPlayer)
			{
				double num = this.mediaPreviewControl.VideoSize.Width / this.mediaPreviewControl.VideoSize.Height;
				System.Windows.Size sizeContent = new System.Windows.Size(this.mediaPreviewControl.ActualWidthDpiAware + (double)(delta * 8), this.mediaPreviewControl.ActualHeightDpiAware + (double)(delta * 8) / num);
				System.Windows.Size size = new System.Windows.Size(sizeContent.Width + (double)this.nMargin, this.mediaPreviewControl.MeasureInfoLogicalHeight(sizeContent.Width, false));
				if (size.Width > 160.0)
				{
					Rectangle rct = PreviewHelper.AdjustBounds(this, this.infoBucket, this.CompoundBounds(sizeContent, false, true));
					if (this.host.ResizableTo(rct.Size))
					{
						this.fResized = true;
						base.Size = rct.Size;
						this.host.ShowMe(rct, this);
						this.mediaPreviewControl.OnSizeChanged();
					}
				}
			}
		}

		public void FullSize()
		{
			if (this.mediaPreviewControl.mediaElement.HasVideo && !this.HostedByFullscreenPlayer)
			{
				System.Windows.Size videoSize = this.mediaPreviewControl.VideoSize;
				this.fFullSized = (!this.fFullSized && !this.fResized);
				if (this.fFullSized)
				{
					Rectangle rct = PreviewHelper.AdjustBounds(this, this.infoBucket, this.CompoundBounds(videoSize, false, false));
					base.Size = rct.Size;
					this.host.ShowMe(rct, this);
					this.mediaPreviewControl.OnSizeChanged();
					return;
				}
				PreviewHelper.AdjustBounds(this, this.infoBucket, this.CompoundBounds(videoSize, false, false));
				base.Size = this.infoBucket.RestoreBounds.Size;
				this.host.ShowMe(this.infoBucket.RestoreBounds, this);
				this.mediaPreviewControl.OnSizeChanged();
				this.fResized = false;
			}
		}

		[Browsable(false)]
		public bool FullSized
		{
			get
			{
				return this.fFullSized;
			}
		}

		[Browsable(false)]
		public double SpeedRatio
		{
			get
			{
				return this.mediaPreviewControl.mediaElement.SpeedRatio;
			}
			set
			{
				if (this.mediaPreviewControl.mediaElement.SpeedRatio != value)
				{
					this.mediaPreviewControl.mediaElement.SpeedRatio = value;
					this.mediaPreviewControl.OnSpeedChanged();
				}
			}
		}

		[Browsable(false)]
		public static bool SavePosition
		{
			get
			{
				return !Config.Bool(Scts.PreviewNoSaveMediaPosition);
			}
		}

		[Browsable(false)]
		public bool FullSizeMode
		{
			get
			{
				return Config.Bool(Scts.PreviewFullSizeMode);
			}
		}

		[Browsable(false)]
		public bool NowPlaying
		{
			get
			{
				return this.mediaPreviewControl.mediaElement.Source != null;
			}
		}

		[Browsable(false)]
		public bool Error
		{
			get
			{
				return this.fError;
			}
		}

		[Browsable(false)]
		public bool CanFullScreen
		{
			get
			{
				return true;
			}
		}

		public void SetHardwareRendered(bool value)
		{
			this.mediaPreviewControl.SetHardwareRendered(value);
		}

		public static BitmapSource CreateBitmapSource(Bitmap bitmap)
		{
			IntPtr hbitmap = bitmap.GetHbitmap();
			BitmapSource result = Imaging.CreateBitmapSourceFromHBitmap(hbitmap, IntPtr.Zero, new Int32Rect(0, 0, bitmap.Width, bitmap.Height), BitmapSizeOptions.FromEmptyOptions());
			PInvoke.DeleteObject(hbitmap);
			return result;
		}

		public bool Paused
		{
			get
			{
				return this.fPaused;
			}
		}

		public bool IsMuted
		{
			get
			{
				return this.mediaPreviewControl.mediaElement.IsMuted;
			}
			set
			{
				if (this.mediaPreviewControl.mediaElement.IsMuted ^ value)
				{
					this.mediaPreviewControl.mediaElement.IsMuted = value;
					this.mediaPreviewControl.OnMuted();
				}
			}
		}

		public PreviewSource PreviewSource
		{
			get
			{
				return this.infoBucket.PreviewSource;
			}
		}

		public void SetLocked(bool fLocked)
		{
			this.mediaPreviewControl.imgLock.Source = MediaPreviewControlHost.CreateBitmapSource(this.mediaPreviewControl.imageCache[fLocked ? BmpCacheKey.PreviewLock : BmpCacheKey.PreviewLockGrayed]);
			this.mediaPreviewControl.btnLock.BorderBrush = (fLocked ? System.Windows.Media.Brushes.DimGray : System.Windows.Media.Brushes.Transparent);
			this.mediaPreviewControl.OnLockedChanged();
		}

		public TimeSpan Duration
		{
			get
			{
				Duration naturalDuration = this.mediaPreviewControl.mediaElement.NaturalDuration;
				if (!naturalDuration.HasTimeSpan)
				{
					return TimeSpan.Zero;
				}
				return naturalDuration.TimeSpan;
			}
		}

		public bool PlayNext(bool fNext)
		{
			if (this.infoBucket.IsPlayList)
			{
				MediaPreviewControlHost.dicPlayListPosition.Remove(this.infoBucket.Path);
				int num = this.indexInPlayList;
				if (fNext)
				{
					this.indexInPlayList++;
					if (this.infoBucket.Paths.Length - 1 < this.indexInPlayList)
					{
						this.indexInPlayList = this.infoBucket.Paths.Length - 1;
					}
				}
				else
				{
					this.indexInPlayList--;
					if (this.indexInPlayList < 0)
					{
						this.indexInPlayList = 0;
					}
				}
				if (num != this.indexInPlayList)
				{
					this.ClearFlags();
					if (MediaPreviewControlHost.TryResolvePath(this.infoBucket.Paths[this.indexInPlayList]))
					{
						this.mediaPreviewControl.imageStatus.Visibility = Visibility.Collapsed;
						this.StartCore(this.infoBucket.Paths[this.indexInPlayList]);
						this.UpdatePlaylistInfo();
					}
					else
					{
						this.UpdateOnError(this.infoBucket.Paths[this.indexInPlayList]);
					}
					return true;
				}
			}
			return false;
		}

		void UpdatePlaylistInfo()
		{
			if (this.HostedByFullscreenPlayer)
			{
				this.mediaPreviewControl.olPlaylist.Text = (this.indexInPlayList + 1).ToString() + "/" + this.infoBucket.Paths.Length.ToString();
				this.mediaPreviewControl.olPlaylist.Visibility = Visibility.Visible;
			}
		}

		void UpdateOnError(string path)
		{
			this.fError = true;
			this.mediaPreviewControl.Source = null;
			this.UpdatePlaylistInfo();
			this.mediaPreviewControl.OnMediaFailed(path);
			if (this.HostedByFullscreenPlayer)
			{
				this.mediaPreviewControl.ShowFullscreenInfo(true);
			}
		}

		internal string OutputDebug()
		{
			float scalingAbsolute = this.infoBucket.ScalingAbsolute;
			return string.Concat(new string[]
			{
				"Actual size (",
				this.mediaPreviewControl.ActualWidth.ToString(),
				", ",
				this.mediaPreviewControl.ActualHeight.ToString(),
				"), render size (",
				(this.mediaPreviewControl.ActualWidth / (double)scalingAbsolute).ToString(),
				", ",
				(this.mediaPreviewControl.ActualHeight / (double)scalingAbsolute).ToString(),
				")"
			});
		}

		MediaPreviewControl mediaPreviewControl;

		bool fPositionRestored;

		bool fPaused;

		bool fOpened;

		bool fFullSized;

		bool fResized;

		bool fError;

		bool fStartPaused;

		double startSpeedRatio = 1.0;

		static Dictionary<string, TimeSpan> dicPosition = new Dictionary<string, TimeSpan>();

		static Dictionary<string, Tuple<int, TimeSpan>> dicPlayListPosition = new Dictionary<string, Tuple<int, TimeSpan>>();

		const int MaxMusicWidth_NoAlbumArt = 350;

		const int MinPlayerWidth = 160;

		const int MinPlayerWidth_AlbumArt = 360;

		int nMargin = 8;

		int nBorderSize = 2;

		public static readonly System.Drawing.Size SizeWhileLoading = new System.Drawing.Size(200, 64);

		bool fShown;

		double ScalingNative;

		IPreviewHost host;

		PreviewInfoBucket infoBucket;

		int indexInPlayList;
	}
}
