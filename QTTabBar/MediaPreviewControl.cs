using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace QTTabBarLib
{
	class MediaPreviewControl : UserControl, IComponentConnector
	{
		public event EventHandler<QMediaEventArgs> MediaOpening;

		public event EventHandler<QMediaEventArgs> MediaOpened;

		public event EventHandler<QMediaEventArgs> MediaFailed;

		public event EventHandler<QMediaEventArgs> MediaEnded;

		public event EventHandler<QMediaEventArgs> ButtonClicked;

		public event EventHandler MediaWaitElapsed;

		public MediaPreviewControl(bool fFullscreen)
		{
			this.InitializeComponent();
			this.timer = new DispatcherTimer();
			this.timer.Interval = new TimeSpan(0, 0, 1);
			this.timer.Tick += this.timer_Tick;
			this.mediaElement.Volume = Config.PreviewSoundVolume;
			this.imageVolume.Source = MediaPreviewControlHost.CreateBitmapSource(this.imageCache[fFullscreen ? BmpCacheKey.mediaVolumeInv : BmpCacheKey.mediaVolume]);
			if (fFullscreen)
			{
				this.FullScreen = true;
				base.Foreground = System.Windows.Media.Brushes.White;
				base.Background = System.Windows.Media.Brushes.Black;
				this.lblNowLoading.Visibility = Visibility.Collapsed;
				this.tbTitle.Visibility = Visibility.Collapsed;
				this.olTitleFullScreen.Visibility = Visibility.Visible;
				this.olTitleFullScreen.DrawShadow = true;
				this.olTimeAndDim.DrawShadow = true;
				this.olInformation.DrawShadow = true;
				this.olVolume.DrawShadow = true;
				this.olElapsed.DrawShadow = true;
				this.olPlaylist.DrawShadow = true;
				this.gridTextArea.ColumnDefinitions[1].Width = new GridLength(1.0, GridUnitType.Auto);
				this.imgLock.Source = MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.PreviewLockGrayed]);
				return;
			}
			if (!QEnvironment.IsWindows11)
			{
				base.BorderThickness = new Thickness(1.0);
			}
		}

		public MediaPreviewControlHost FullscreenHost { get; set; }

		PreviewSource PreviewSource
		{
			get
			{
				if (this.FullscreenHost != null)
				{
					return this.FullscreenHost.PreviewSource;
				}
				return PreviewSource.None;
			}
		}

		void mediaElement_MediaOpened(object sender, RoutedEventArgs e)
		{
			try
			{
				if (!Config.Bool(Scts.PreviewSoftwareRendering) && Config.Bool(Scts.PreviewSoftwareRenderingH264OnSubMonitor))
				{
					this.StartTimerHardwareSupport();
				}
				string source = this.Source;
				this.lblNowLoading.Visibility = Visibility.Collapsed;
				this.tbTitle.Text = (PathString.IsInternetPath(source) ? source : PathString.GetFileName(source));
				this.olTitleFullScreen.Text = this.tbTitle.Text;
				string text = MediaPreviewControl.DurationToStr(this.mediaElement.NaturalDuration);
				if (this.mediaElement.IsMuted)
				{
					this.OnMuted();
				}
				if (this.mediaElement.HasVideo)
				{
					text = string.Concat(new string[]
					{
						text,
						" (",
						this.mediaElement.NaturalVideoWidth.ToString(),
						"x",
						this.mediaElement.NaturalVideoHeight.ToString(),
						")"
					});
				}
				this.olTimeAndDim.Text = text;
				bool flag = false;
				this.RefreshElapsed();
				if (this.PreviewSource != PreviewSource.Picture)
				{
					this.imageStatus.Visibility = Visibility.Visible;
				}
				if (this.MediaOpened != null)
				{
					QMediaEventArgs qmediaEventArgs = new QMediaEventArgs(source);
					this.MediaOpened(this, qmediaEventArgs);
					flag = qmediaEventArgs.Paused;
				}
				if (this.PreviewSource != PreviewSource.Picture)
				{
					this.timer.Start();
				}
				this.ShowPlayerStatus(flag ? MediaPreviewControl.PlayerAction.PausedStart : MediaPreviewControl.PlayerAction.Start);
				if (this.FullScreen)
				{
					this.btnLock.Visibility = Visibility.Visible;
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.Busy = false;
			}
		}

		void mediaElement_MediaFailed(object sender, ExceptionRoutedEventArgs e)
		{
			try
			{
				string source = this.Source;
				this.lblNowLoading.Visibility = Visibility.Collapsed;
				this.imageVolume.Visibility = Visibility.Collapsed;
				this.olVolume.Visibility = Visibility.Collapsed;
				if (e != null)
				{
					this.tbTitle.Text = (PathString.IsInternetPath(source) ? source : PathString.GetFileName(source));
				}
				this.olTitleFullScreen.Text = this.tbTitle.Text;
				this.StopTimerHardwareSupport();
				if (e == null)
				{
					this.tbError.Text = "Failed to load media file.";
					this.tbError.Visibility = Visibility.Visible;
					base.UpdateLayout();
				}
				else if (e.ErrorException != null)
				{
					if (e.ErrorException is SecurityException)
					{
						this.tbError.Text = "Access denied.";
					}
					else if (e.ErrorException is FileNotFoundException)
					{
						this.tbError.Text = "Failed to load media file.";
					}
					else if (e.ErrorException is FileFormatException)
					{
						this.tbError.Text = "The format is not supported.";
					}
					else if (e.ErrorException is NotSupportedException)
					{
						this.tbError.Text = "Not supported.";
					}
					else if (e.ErrorException is COMException)
					{
						this.tbError.Text = "Error. Code is 0x" + ((COMException)e.ErrorException).ErrorCode.ToString("X");
					}
					else
					{
						this.tbError.Text = "Error. " + e.ErrorException.Message;
					}
					this.tbError.Visibility = Visibility.Visible;
				}
				if (this.MediaFailed != null)
				{
					this.MediaFailed(this, new QMediaEventArgs(source, (e == null) ? new FileNotFoundException() : (e.ErrorException ?? new Exception())));
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.Busy = false;
			}
		}

		void mediaElement_MediaEnded(object sender, RoutedEventArgs e)
		{
			try
			{
				this.StopTimerHardwareSupport();
				if (this.MediaEnded != null)
				{
					this.MediaEnded(this, new QMediaEventArgs(this.Source));
				}
				this.ShowPlayerStatus(MediaPreviewControl.PlayerAction.Stop);
			}
			catch (Exception)
			{
			}
			finally
			{
				this.Busy = false;
			}
		}

		void tbError_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (this.tbError.Visibility == Visibility.Visible)
			{
				this.olTimeAndDim.Visibility = Visibility.Collapsed;
				return;
			}
			this.olTimeAndDim.Visibility = Visibility.Visible;
		}

		void timer_Tick(object sender, EventArgs e)
		{
			if (this.cInfoVisible > 0)
			{
				this.cInfoVisible--;
			}
			else
			{
				this.playerStatus &= ~(MediaPreviewControl.PlayerStatus.VolumeChanged | MediaPreviewControl.PlayerStatus.SizeChanged | MediaPreviewControl.PlayerStatus.Faster | MediaPreviewControl.PlayerStatus.Slower);
				if (this.olVolume.Visibility != Visibility.Collapsed)
				{
					this.BeginInfoBlockAnimation(false);
				}
				if (this.olInformation.Visibility != Visibility.Collapsed)
				{
					this.BeginInfoBlockAnimation(true);
				}
				if (this.tbError.Visibility != Visibility.Collapsed)
				{
					this.tbError.Visibility = Visibility.Collapsed;
				}
			}
			this.RefreshElapsed();
		}

		void buttons_Click(object sender, RoutedEventArgs e)
		{
			if (this.ButtonClicked != null)
			{
				this.ButtonClicked(this, new QMediaEventArgs(null));
			}
		}

		void timerIdle_Tick(object sender, EventArgs e)
		{
			this.timerIdle.Stop();
			if (!this.Busy)
			{
				this.mediaElement.Close();
			}
		}

		public string Source
		{
			get
			{
				if (this.mediaElement.Source == null)
				{
					return string.Empty;
				}
				return this.mediaElement.Source.OriginalString;
			}
			set
			{
				if (this.MediaOpening != null)
				{
					this.MediaOpening(this, new QMediaEventArgs(value));
				}
				if (!this.FullScreen && (Config.Bool(Scts.PreviewSoftwareRendering) || Config.Bool(Scts.PreviewSoftwareRenderingH264OnSubMonitor)))
				{
					this.SetHardwareRendered(false);
				}
				if (this.timerIdle != null)
				{
					this.timerIdle.Stop();
				}
				this.Busy = true;
				this.playerStatus = MediaPreviewControl.PlayerStatus.Stopped;
				this.ClearText();
				this.timer.Stop();
				this.timer.Interval = new TimeSpan(0, 0, 1);
				this.image.Visibility = Visibility.Collapsed;
				this.olPlaylist.Visibility = Visibility.Collapsed;
				this.stackPanelInfo.BeginAnimation(UIElement.OpacityProperty, null);
				this.imageVolume.Visibility = Visibility.Collapsed;
				this.imageStatus.Visibility = Visibility.Collapsed;
				this.btnLock.Visibility = Visibility.Collapsed;
				this.mediaElement.InvalidateVisual();
				this.mediaElement.SpeedRatio = 1.0;
				this.mediaElement.ScrubbingEnabled = false;
				this.mediaElement.Source = ((value == null) ? null : new Uri(value, true));
				this.mediaElement.Play();
			}
		}

		public void Stop()
		{
			if (this.Busy)
			{
				this.mediaElement.Stop();
				this.StartIdleTimer();
			}
			else
			{
				this.mediaElement.Close();
				this.mediaElement.Source = null;
			}
			this.timer.Stop();
			if (!this.FullScreen)
			{
				this.lblNowLoading.Visibility = Visibility.Visible;
			}
			this.olInformation.Visibility = Visibility.Collapsed;
			this.image.Visibility = Visibility.Collapsed;
			this.imageStatus.Visibility = Visibility.Collapsed;
			this.imageVolume.Visibility = Visibility.Collapsed;
			this.olVolume.Visibility = Visibility.Collapsed;
		}

		public System.Windows.Size VideoSize
		{
			get
			{
				return new System.Windows.Size((double)this.mediaElement.NaturalVideoWidth, (double)this.mediaElement.NaturalVideoHeight);
			}
		}

		public TimeSpan Position
		{
			get
			{
				return this.mediaElement.Position;
			}
			set
			{
				try
				{
					if (this.mediaElement.NaturalDuration.HasTimeSpan && this.mediaElement.NaturalDuration.TimeSpan - value < new TimeSpan(0, 0, 3))
					{
						this.mediaElement.Position = TimeSpan.Zero;
					}
					else
					{
						this.mediaElement.Position = value;
					}
				}
				catch (Exception)
				{
				}
			}
		}

		public void OnPaused(bool fPaused)
		{
			if (fPaused)
			{
				if (this.mediaElement.HasVideo)
				{
					this.mediaElement.ScrubbingEnabled = true;
				}
				this.ShowPlayerStatus(MediaPreviewControl.PlayerAction.Pause);
				return;
			}
			if (this.mediaElement.HasVideo)
			{
				this.mediaElement.ScrubbingEnabled = false;
			}
			if (this.mediaElement.Volume < 0.015 && this.mediaElement.Volume != 0.0)
			{
				double vol = this.mediaElement.Volume;
				this.mediaElement.Volume = 0.015;
				Task.Factory.StartNew(delegate()
				{
					Thread.Sleep(200);
				}).ContinueWith(delegate(Task t)
				{
					try
					{
						this.mediaElement.Volume = vol;
					}
					catch
					{
					}
				}, TaskScheduler.FromCurrentSynchronizationContext());
			}
			this.ShowPlayerStatus(this.playerStatus.HasFlag(MediaPreviewControl.PlayerStatus.Playing) ? MediaPreviewControl.PlayerAction.Play : MediaPreviewControl.PlayerAction.Stop);
		}

		public void OnMuted()
		{
			if (this.mediaElement.IsMuted)
			{
				this.playerStatus &= ~MediaPreviewControl.PlayerStatus.VolumeChanged;
				this.imageVolume.Source = MediaPreviewControlHost.CreateBitmapSource(this.imageCache[this.FullScreen ? BmpCacheKey.mediaMuteInv : BmpCacheKey.mediaMute]);
				this.imageVolume.Visibility = Visibility.Visible;
				this.olVolume.Visibility = Visibility.Collapsed;
				this.UpdateInfoBlock();
			}
			else
			{
				this.imageVolume.Visibility = Visibility.Collapsed;
				this.imageVolume.Source = MediaPreviewControlHost.CreateBitmapSource(this.imageCache[this.FullScreen ? BmpCacheKey.mediaVolumeInv : BmpCacheKey.mediaVolume]);
			}
			this.BeginFullScreenAnimation(false);
		}

		public void OnVolumeChanged()
		{
			this.playerStatus |= MediaPreviewControl.PlayerStatus.VolumeChanged;
			this.UpdateInfoBlock();
			this.BeginFullScreenAnimation(false);
		}

		public void OnSkipped(bool fBack)
		{
			this.RefreshElapsed();
			this.ShowPlayerStatus(fBack ? MediaPreviewControl.PlayerAction.Back : MediaPreviewControl.PlayerAction.Forward);
		}

		public void OnSpeedChanged()
		{
			this.timer.Interval = new TimeSpan(0, 0, 0, 0, QMath.Round(1000.0 / this.mediaElement.SpeedRatio));
			this.ShowPlayerStatus(this.playerStatus.HasFlag(MediaPreviewControl.PlayerStatus.Playing) ? MediaPreviewControl.PlayerAction.Play : MediaPreviewControl.PlayerAction.Stop);
			this.UpdateInfoBlock();
			this.BeginFullScreenAnimation(false);
		}

		public void OnSizeChanged()
		{
			this.playerStatus |= MediaPreviewControl.PlayerStatus.SizeChanged;
			this.UpdateInfoBlock();
		}

		public void OnLockedChanged()
		{
			this.BeginFullScreenAnimation(false);
		}

		public void OnMediaFailed(string pathFailed)
		{
			this.tbTitle.Text = (PathString.IsInternetPath(pathFailed) ? pathFailed : PathString.GetFileName(pathFailed));
			this.mediaElement_MediaFailed(this.mediaElement, null);
			if (this.FullScreen)
			{
				this.btnLock.Visibility = Visibility.Visible;
			}
		}

		bool Busy { get; set; }

		void StartTimerHardwareSupport()
		{
			if (!this.FullScreen)
			{
				if (this.timerHardwareAcceleration == null)
				{
					this.timerHardwareAcceleration = new DispatcherTimer();
					this.timerHardwareAcceleration.Interval = new TimeSpan(0, 0, 2);
					this.timerHardwareAcceleration.Tick += this.timerHardwareAcceleration_Tick;
				}
				this.timerHardwareAcceleration.Stop();
				this.timerHardwareAcceleration.Start();
			}
		}

		void StopTimerHardwareSupport()
		{
			if (!this.FullScreen)
			{
				if (this.timerHardwareAcceleration != null)
				{
					this.timerHardwareAcceleration.Stop();
				}
				if (Config.Bool(Scts.PreviewSoftwareRenderingH264OnSubMonitor))
				{
					this.SetHardwareRendered(false);
				}
			}
		}

		void timerHardwareAcceleration_Tick(object sender, EventArgs e)
		{
			this.timerHardwareAcceleration.Stop();
			if (this.MediaWaitElapsed != null)
			{
				this.MediaWaitElapsed(this, EventArgs.Empty);
			}
		}

		public void SetHardwareRendered(bool fOn)
		{
			if (this.timerHardwareAcceleration != null)
			{
				this.timerHardwareAcceleration.Stop();
			}
			HwndSource hwndSource = PresentationSource.FromVisual(this.mediaElement) as HwndSource;
			if (hwndSource != null)
			{
				HwndTarget compositionTarget = hwndSource.CompositionTarget;
				if (compositionTarget.RenderMode != (fOn ? RenderMode.Default : RenderMode.SoftwareOnly))
				{
					compositionTarget.RenderMode = (fOn ? RenderMode.Default : RenderMode.SoftwareOnly);
				}
			}
		}

		public bool FullScreen { get; set; }

		void StartIdleTimer()
		{
			if (this.timerIdle == null)
			{
				this.timerIdle = new DispatcherTimer();
				this.timerIdle.Interval = new TimeSpan(0, 0, 10);
				this.timerIdle.Tick += this.timerIdle_Tick;
			}
			this.timerIdle.Start();
		}

		void ShowPlayerStatus(MediaPreviewControl.PlayerAction playerAction)
		{
			if (this.PreviewSource == PreviewSource.Picture)
			{
				this.playerStatus = MediaPreviewControl.PlayerStatus.Stopped;
				this.BeginFullScreenAnimation(false);
				return;
			}
			this.imageStatus.Visibility = Visibility.Visible;
			bool fNoOut = false;
			if (playerAction == MediaPreviewControl.PlayerAction.Start)
			{
				fNoOut = true;
				playerAction = MediaPreviewControl.PlayerAction.Play;
			}
			switch (playerAction)
			{
			case MediaPreviewControl.PlayerAction.None:
				this.playerStatus = MediaPreviewControl.PlayerStatus.Stopped;
				this.imageStatus.Source = null;
				return;
			case MediaPreviewControl.PlayerAction.Play:
			{
				this.playerStatus |= MediaPreviewControl.PlayerStatus.Playing;
				this.playerStatus &= ~MediaPreviewControl.PlayerStatus.Paused;
				double speedRatio = this.mediaElement.SpeedRatio;
				if (speedRatio > 1.0)
				{
					this.playerStatus |= MediaPreviewControl.PlayerStatus.Faster;
					this.playerStatus &= ~MediaPreviewControl.PlayerStatus.Slower;
				}
				else if (speedRatio < 1.0)
				{
					this.playerStatus &= ~MediaPreviewControl.PlayerStatus.Faster;
					this.playerStatus |= MediaPreviewControl.PlayerStatus.Slower;
				}
				else
				{
					this.playerStatus &= ~(MediaPreviewControl.PlayerStatus.Faster | MediaPreviewControl.PlayerStatus.Slower);
				}
				this.BeginFullScreenAnimation(false);
				this.BeginStatusTransition(MediaPreviewControl.PlayerAction.Play, fNoOut, false, 0);
				return;
			}
			case MediaPreviewControl.PlayerAction.Start:
			case MediaPreviewControl.PlayerAction.Mute:
			case MediaPreviewControl.PlayerAction.Slow:
			case MediaPreviewControl.PlayerAction.Fast:
				break;
			case MediaPreviewControl.PlayerAction.Stop:
				this.playerStatus &= ~(MediaPreviewControl.PlayerStatus.Playing | MediaPreviewControl.PlayerStatus.Paused);
				this.BeginFullScreenAnimation(true);
				this.BeginStatusTransition(MediaPreviewControl.PlayerAction.Stop, false, false, 0);
				return;
			case MediaPreviewControl.PlayerAction.Pause:
				this.playerStatus |= MediaPreviewControl.PlayerStatus.Paused;
				this.BeginFullScreenAnimation(true);
				this.BeginStatusTransition(MediaPreviewControl.PlayerAction.Pause, false, false, 0);
				return;
			case MediaPreviewControl.PlayerAction.Back:
				this.playerStatus |= MediaPreviewControl.PlayerStatus.Playing;
				this.BeginFullScreenAnimation(false);
				this.BeginStatusTransition(MediaPreviewControl.PlayerAction.Back, false, true, 0);
				return;
			case MediaPreviewControl.PlayerAction.Forward:
				this.playerStatus |= MediaPreviewControl.PlayerStatus.Playing;
				this.BeginFullScreenAnimation(false);
				this.BeginStatusTransition(MediaPreviewControl.PlayerAction.Forward, false, true, 0);
				break;
			case MediaPreviewControl.PlayerAction.PausedStart:
				this.playerStatus |= (MediaPreviewControl.PlayerStatus.Playing | MediaPreviewControl.PlayerStatus.Paused);
				this.BeginFullScreenAnimation(true);
				this.BeginStatusTransition(MediaPreviewControl.PlayerAction.Pause, true, false, 0);
				return;
			default:
				return;
			}
		}

		public void UpdateFullscreenPanels()
		{
			int num = Config.Get(Scts.PreviewFullscreenInfo);
			if (num < 2)
			{
				this.stackPanelInfo.Visibility = Visibility.Visible;
				if (num == 0)
				{
					this.stackPanelInfo.Opacity = 0.0;
					return;
				}
			}
			else
			{
				this.stackPanelInfo.Visibility = Visibility.Collapsed;
			}
		}

		public void UpdateTipWindowPanels(bool fShow)
		{
			this.stackPanelInfo.Visibility = (fShow ? Visibility.Visible : Visibility.Collapsed);
		}

		void UpdateInfoBlock()
		{
			this.olInformation.Text = string.Empty;
			this.olVolume.Text = string.Empty;
			if (this.playerStatus != MediaPreviewControl.PlayerStatus.Stopped)
			{
				this.cInfoVisible = this.InfoVisibleSpanToCount();
				if (this.playerStatus.HasFlag(MediaPreviewControl.PlayerStatus.VolumeChanged))
				{
					this.olVolume.Text = ((int)Math.Floor(this.mediaElement.Volume * 100.0)).ToString() + "% ";
					this.imageVolume.Visibility = Visibility.Visible;
					this.olVolume.Visibility = Visibility.Visible;
				}
				if (base.ActualWidth > 256.0)
				{
					string text = string.Empty;
					if ((this.playerStatus & MediaPreviewControl.PlayerStatus.SpeedChanged) != MediaPreviewControl.PlayerStatus.Stopped)
					{
						text = string.Concat(new string[]
						{
							text,
							this.FullScreen ? "  " : string.Empty,
							"x ",
							(this.mediaElement.SpeedRatio * 100.0).ToString("G3"),
							"% "
						});
						this.olInformation.Visibility = Visibility.Visible;
					}
					if (this.playerStatus.HasFlag(MediaPreviewControl.PlayerStatus.SizeChanged))
					{
						text = string.Concat(new string[]
						{
							text,
							"(",
							((int)this.ActualWidthDpiAware).ToString(),
							"x",
							((int)this.ActualHeightDpiAware).ToString(),
							")"
						});
						this.olInformation.Visibility = Visibility.Visible;
					}
					this.olInformation.Text = text;
				}
				if (this.playerStatus.HasFlag(MediaPreviewControl.PlayerStatus.SizeChanged))
				{
					this.imageStatus.Visibility = ((base.ActualWidth > 192.0) ? Visibility.Visible : Visibility.Collapsed);
					return;
				}
			}
			else
			{
				this.olInformation.Visibility = Visibility.Collapsed;
			}
		}

		public double MeasureInfoWidth(double maxWidth)
		{
			return new FormattedText(this.tbTitle.Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(this.tbTitle.FontFamily, this.tbTitle.FontStyle, this.tbTitle.FontWeight, this.tbTitle.FontStretch), 12.0, System.Windows.Media.Brushes.Black)
			{
				MaxTextWidth = maxWidth
			}.Width / (double)(this.FullScreen ? FullscreenPlayer.WindowScaling : PreviewTip.WindowScaling);
		}

		public double MeasureInfoHeight(double width)
		{
			return new FormattedText(this.tbTitle.Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(this.tbTitle.FontFamily, this.tbTitle.FontStyle, this.tbTitle.FontWeight, this.tbTitle.FontStretch), 12.0, System.Windows.Media.Brushes.Black)
			{
				MaxTextWidth = width
			}.Height / (double)(this.FullScreen ? FullscreenPlayer.WindowScaling : PreviewTip.WindowScaling) + this.gridTextArea.ActualHeight;
		}

		public double MeasureInfoLogicalHeight(double width, bool noWrapping = false)
		{
			FormattedText formattedText = new FormattedText(this.tbTitle.Text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface(this.tbTitle.FontFamily, this.tbTitle.FontStyle, this.tbTitle.FontWeight, this.tbTitle.FontStretch), 12.0, System.Windows.Media.Brushes.Black);
			if (!noWrapping)
			{
				formattedText.MaxTextWidth = width;
			}
			return formattedText.Height + this.gridTextArea.ActualHeight;
		}

		void RefreshElapsed()
		{
			if (this.PreviewSource != PreviewSource.Picture)
			{
				this.olElapsed.Text = MediaPreviewControl.DurationToStr(this.mediaElement.Position.Duration());
			}
		}

		void ClearText()
		{
			this.tbError.Visibility = Visibility.Collapsed;
			this.olElapsed.Text = string.Empty;
			this.tbTitle.Text = string.Empty;
			this.olTimeAndDim.Text = string.Empty;
			this.olTitleFullScreen.Text = string.Empty;
			this.UpdateInfoBlock();
		}

		static string DurationToStr(Duration duration)
		{
			string text = string.Empty;
			if (duration.HasTimeSpan)
			{
				TimeSpan timeSpan = duration.TimeSpan;
				if (timeSpan.Hours > 0)
				{
					text = text + timeSpan.Hours.ToString() + ":";
				}
				text = text + timeSpan.Minutes.ToString("D2") + ":" + timeSpan.Seconds.ToString("D2");
			}
			return text;
		}

		int InfoVisibleSpanToCount()
		{
			return QMath.Round(5.0 * this.mediaElement.SpeedRatio);
		}

		public void OnForeColorChanged()
		{
			this.tbTitle.Foreground = (this.olTimeAndDim.Foreground = (this.olInformation.Foreground = (this.olVolume.Foreground = (this.olElapsed.Foreground = (this.olPlaylist.Foreground = base.Foreground)))));
		}

		public double ActualWidthDpiAware
		{
			get
			{
				return this.mediaElement.ActualWidth * (double)DpiManager.SystemScaling;
			}
		}

		public double ActualHeightDpiAware
		{
			get
			{
				return this.mediaElement.ActualHeight * (double)DpiManager.SystemScaling;
			}
		}

		public double StartUpScaling { get; set; } = 1.0;

		public void UpdateImageScalings(float scaling)
		{
			this.imageStatus.Height = Graphic.ScaleBy(scaling, 11.0);
			this.imageVolume.Height = Graphic.ScaleBy(scaling, 15.0);
		}

		void BeginInfoBlockAnimation(bool fInfo)
		{
			DoubleAnimation doubleAnimation = new DoubleAnimation(1.0, 0.0, new Duration(new TimeSpan(7000000L)));
			if (fInfo)
			{
				if (!this.olInformation.HasAnimatedProperties)
				{
					doubleAnimation.Completed += this.animation_Info_Completed;
					this.olInformation.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
					return;
				}
			}
			else if (!this.gridVolume.HasAnimatedProperties)
			{
				doubleAnimation.Completed += this.animation_Volume_Completed;
				this.gridVolume.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
			}
		}

		void BeginStatusTransition(MediaPreviewControl.PlayerAction actionTo, bool fNoOut, bool fReturnToPlaying, int beginTime)
		{
			if (this.storyBoard == null)
			{
				this.storyBoard = new Storyboard();
			}
			else
			{
				this.storyBoard.Stop(this);
				this.imageStatus.BeginAnimation(UIElement.OpacityProperty, null);
			}
			Duration duration = new Duration(TimeSpan.FromMilliseconds(150.0));
			DoubleAnimation doubleAnimation = new DoubleAnimation((double)(fNoOut ? 0 : 1), 0.0, duration);
			doubleAnimation.BeginTime = new TimeSpan?(TimeSpan.FromMilliseconds((double)beginTime));
			EventHandler __9__1 = null;
			doubleAnimation.Completed += delegate(object s, EventArgs e)
			{
				if (actionTo == MediaPreviewControl.PlayerAction.Play)
				{
					double speedRatio = this.mediaElement.SpeedRatio;
					if (speedRatio > 1.0)
					{
						actionTo = MediaPreviewControl.PlayerAction.Fast;
					}
					else if (speedRatio < 1.0)
					{
						actionTo = MediaPreviewControl.PlayerAction.Slow;
					}
				}
				this.imageStatus.Source = this.MakeBitmapSourceFrom(actionTo);
				DoubleAnimation doubleAnimation2 = new DoubleAnimation(0.0, 1.0, duration);
				if (fReturnToPlaying)
				{
					Timeline timeline = doubleAnimation2;
					EventHandler value;
					if ((value = __9__1) == null)
					{
						value = (__9__1 = delegate(object s2, EventArgs e2)
						{
							this.BeginStatusTransition(this.playerStatus.HasFlag(MediaPreviewControl.PlayerStatus.Paused) ? MediaPreviewControl.PlayerAction.Pause : MediaPreviewControl.PlayerAction.Play, false, false, 3000);
						});
					}
					timeline.Completed += value;
				}
				Storyboard.SetTargetProperty(doubleAnimation2, new PropertyPath(UIElement.OpacityProperty));
				Storyboard.SetTargetName(doubleAnimation2, this.imageStatus.Name);
				this.storyBoard.Children.Clear();
				this.storyBoard.Children.Add(doubleAnimation2);
				this.storyBoard.Begin(this, true);
			};
			Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(UIElement.OpacityProperty));
			Storyboard.SetTargetName(doubleAnimation, this.imageStatus.Name);
			this.storyBoard.Children.Clear();
			this.storyBoard.Children.Add(doubleAnimation);
			this.storyBoard.Begin(this, true);
		}

		void animation_Volume_Completed(object sender, EventArgs e)
		{
			this.olVolume.Visibility = Visibility.Collapsed;
			if (!this.mediaElement.IsMuted)
			{
				this.imageVolume.Visibility = Visibility.Collapsed;
			}
			this.gridVolume.BeginAnimation(UIElement.OpacityProperty, null);
		}

		void animation_Info_Completed(object sender, EventArgs e)
		{
			this.olInformation.Visibility = Visibility.Collapsed;
			this.olInformation.BeginAnimation(UIElement.OpacityProperty, null);
		}

		BitmapSource MakeBitmapSourceFrom(MediaPreviewControl.PlayerAction action)
		{
			if ((this.FullScreen && Config.Get(Scts.PreviewFullscreenInfo) != 3) || (!this.FullScreen && QEnvironment.InNightMode))
			{
				switch (action)
				{
				case MediaPreviewControl.PlayerAction.Play:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaPlayInv]);
				case MediaPreviewControl.PlayerAction.Stop:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaStopInv]);
				case MediaPreviewControl.PlayerAction.Pause:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaPauseInv]);
				case MediaPreviewControl.PlayerAction.Back:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaBackInv]);
				case MediaPreviewControl.PlayerAction.Forward:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaForwardInv]);
				case MediaPreviewControl.PlayerAction.Slow:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaSlowerInv]);
				case MediaPreviewControl.PlayerAction.Fast:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaFasterInv]);
				}
			}
			else
			{
				switch (action)
				{
				case MediaPreviewControl.PlayerAction.Play:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaPlay]);
				case MediaPreviewControl.PlayerAction.Stop:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaStop]);
				case MediaPreviewControl.PlayerAction.Pause:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaPause]);
				case MediaPreviewControl.PlayerAction.Back:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaBack]);
				case MediaPreviewControl.PlayerAction.Forward:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaForward]);
				case MediaPreviewControl.PlayerAction.Slow:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaSlower]);
				case MediaPreviewControl.PlayerAction.Fast:
					return MediaPreviewControlHost.CreateBitmapSource(this.imageCache[BmpCacheKey.mediaFaster]);
				}
			}
			return null;
		}

		void BeginFullScreenAnimation(bool fNoFadeOut)
		{
			if (this.FullScreen)
			{
				int num = Config.Get(Scts.PreviewFullscreenInfo);
				base.Foreground = ((num < 2) ? System.Windows.Media.Brushes.White : System.Windows.Media.Brushes.Black);
				if (num == 1)
				{
					this.stackPanelInfo.Opacity = 1.0;
					return;
				}
				if (num == 0)
				{
					if (this.storyBoardFullScreen == null)
					{
						this.storyBoardFullScreen = new Storyboard();
					}
					else
					{
						this.storyBoardFullScreen.Stop(this);
					}
					DoubleAnimation doubleAnimation = new DoubleAnimation(this.stackPanelInfo.Opacity, 1.0, new Duration(TimeSpan.FromMilliseconds(300.0)));
					if (!fNoFadeOut)
					{
						doubleAnimation.Completed += delegate(object s, EventArgs e)
						{
							DoubleAnimation doubleAnimation2 = new DoubleAnimation(1.0, 0.0, new Duration(TimeSpan.FromMilliseconds(700.0)));
							doubleAnimation2.BeginTime = new TimeSpan?(TimeSpan.FromMilliseconds(7000.0));
							Storyboard.SetTargetProperty(doubleAnimation2, new PropertyPath(UIElement.OpacityProperty));
							Storyboard.SetTargetName(doubleAnimation2, this.stackPanelInfo.Name);
							this.storyBoardFullScreen.Children.Clear();
							this.storyBoardFullScreen.Children.Add(doubleAnimation2);
							this.storyBoardFullScreen.Begin(this, true);
						};
					}
					Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(UIElement.OpacityProperty));
					Storyboard.SetTargetName(doubleAnimation, this.stackPanelInfo.Name);
					this.storyBoardFullScreen.Children.Clear();
					this.storyBoardFullScreen.Children.Add(doubleAnimation);
					this.storyBoardFullScreen.Begin(this, true);
				}
			}
		}

		public void ShowFullscreenInfo(bool fNoFadeOut)
		{
			this.BeginFullScreenAnimation(fNoFadeOut);
		}

		public bool FullscreenInfoVisibleWaitingForAutoHiding
		{
			get
			{
				return Config.Get(Scts.PreviewFullscreenInfo) != 0 || this.stackPanelInfo.Opacity != 0.0;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (this._contentLoaded)
			{
				return;
			}
			this._contentLoaded = true;
			Uri resourceLocator = new Uri("/QTTabBar;component/preview/mediapreviewcontrol.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		internal Delegate _CreateDelegate(Type delegateType, string handler)
		{
			return Delegate.CreateDelegate(delegateType, this, handler);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 1:
				this.stackPanelRoot = (StackPanel)target;
				return;
			case 2:
				this.image = (System.Windows.Controls.Image)target;
				return;
			case 3:
				this.mediaElement = (MediaElement)target;
				this.mediaElement.MediaOpened += this.mediaElement_MediaOpened;
				this.mediaElement.MediaFailed += this.mediaElement_MediaFailed;
				this.mediaElement.MediaEnded += this.mediaElement_MediaEnded;
				return;
			case 4:
				this.lblNowLoading = (Label)target;
				return;
			case 5:
				this.stackPanelInfo = (StackPanel)target;
				return;
			case 6:
				this.tbTitle = (TextBlock)target;
				return;
			case 7:
				this.olTitleFullScreen = (OutlinedLabel)target;
				return;
			case 8:
				this.gridTextArea = (Grid)target;
				return;
			case 9:
				this.tbError = (TextBlock)target;
				this.tbError.IsVisibleChanged += this.tbError_IsVisibleChanged;
				return;
			case 10:
				this.olTimeAndDim = (OutlinedLabel)target;
				return;
			case 11:
				this.olInformation = (OutlinedLabel)target;
				return;
			case 12:
				this.gridVolume = (Grid)target;
				return;
			case 13:
				this.imageVolume = (System.Windows.Controls.Image)target;
				return;
			case 14:
				this.olVolume = (OutlinedLabel)target;
				return;
			case 15:
				this.imageStatus = (System.Windows.Controls.Image)target;
				return;
			case 16:
				this.olElapsed = (OutlinedLabel)target;
				return;
			case 17:
				this.olPlaylist = (OutlinedLabel)target;
				return;
			case 18:
				this.btnLock = (Button)target;
				this.btnLock.Click += this.buttons_Click;
				return;
			case 19:
				this.imgLock = (System.Windows.Controls.Image)target;
				return;
			case 20:
				this.tbDummy = (TextBlock)target;
				return;
			default:
				this._contentLoaded = true;
				return;
			}
		}

		DispatcherTimer timer;

		DispatcherTimer timerIdle;

		DispatcherTimer timerHardwareAcceleration;

		int cInfoVisible;

		MediaPreviewControl.PlayerStatus playerStatus;

		internal ResourceCache<BmpCacheKey, Bitmap> imageCache = new ResourceCache<BmpCacheKey, Bitmap>(new Func<BmpCacheKey, Bitmap>(KeyResourceConverters.ToBitmap), true);

		const int FullScreenAutoHideDelay = 7000;

		const int WAIT_IDLE = 10;

		const int WAIT_HARDWAREACCELERATION = 2;

		public const double UNSCALED_FONTSIZE = 12.0;

		Storyboard storyBoard;

		Storyboard storyBoardFullScreen;

		internal StackPanel stackPanelRoot;

		internal System.Windows.Controls.Image image;

		internal MediaElement mediaElement;

		internal Label lblNowLoading;

		internal StackPanel stackPanelInfo;

		internal TextBlock tbTitle;

		internal OutlinedLabel olTitleFullScreen;

		internal Grid gridTextArea;

		internal TextBlock tbError;

		internal OutlinedLabel olTimeAndDim;

		internal OutlinedLabel olInformation;

		internal Grid gridVolume;

		internal System.Windows.Controls.Image imageVolume;

		internal OutlinedLabel olVolume;

		internal System.Windows.Controls.Image imageStatus;

		internal OutlinedLabel olElapsed;

		internal OutlinedLabel olPlaylist;

		internal Button btnLock;

		internal System.Windows.Controls.Image imgLock;

		internal TextBlock tbDummy;

		bool _contentLoaded;

		[Flags]
		enum PlayerStatus
		{
			Stopped = 0,
			Playing = 1,
			Paused = 2,
			Muted = 4,
			VolumeChanged = 16,
			SizeChanged = 32,
			Faster = 64,
			Slower = 128,
			SpeedChanged = 192
		}

		enum PlayerAction
		{
			None,
			Play,
			Start,
			Stop,
			Pause,
			Back,
			Forward,
			Mute,
			Slow,
			Fast,
			PausedStart
		}
	}
}
