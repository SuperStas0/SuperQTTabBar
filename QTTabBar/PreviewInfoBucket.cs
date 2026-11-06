using System;
using System.Drawing;
using System.Windows;

namespace QTTabBarLib
{
	sealed class PreviewInfoBucket
	{
		public System.Drawing.Point Point { get; set; }

		public System.Drawing.Point AnchorPoint { get; set; }

		public float ScalingAbsolute { get; set; } = DpiManager.SystemScaling;

		public string Path { get; set; }

		public bool PrimaryScreen { get; set; }

		public Rectangle ForbiddenRegion { get; set; }

		public Rectangle RestoreBounds { get; set; }

		public bool ByKey { get; set; }

		public PreviewSource PreviewSource { get; set; }

		public bool FromMenu { get; set; }

		public string Text { get; set; }

		public Bitmap Image { get; set; }

		public bool IsH264 { get; set; }

		public long Length { get; set; }

		public bool Replacing { get; set; }

		public bool Paused { get; set; }

		public bool IsMuted { get; set; }

		public double SpeedRatio { get; set; }

		public System.Windows.Size ImageSize { get; set; }

		public bool IsPlayList { get; set; }

		public string[] Paths { get; set; }

		public ExifOrientaion Orientation { get; set; }

		public IPreviewSourceWindow SourceWindow { get; set; }

		public PreviewInfoBucket(string path, System.Drawing.Point pntStart, System.Drawing.Point pntAnchor, bool fByKey, bool fFromMenu, Rectangle forbiddenRegion)
		{
			this.Path = path;
			this.Point = pntStart;
			this.AnchorPoint = pntAnchor;
			this.ByKey = fByKey;
			this.FromMenu = fFromMenu;
			this.ForbiddenRegion = forbiddenRegion;
			this.SpeedRatio = 1.0;
			string[] paths;
			if (PreviewHelper.TryParsePlayList(path, out paths))
			{
				this.Paths = paths;
				this.IsPlayList = true;
			}
		}

		public PreviewInfoBucket Clone(MediaPreviewControlHost media)
		{
			PreviewInfoBucket previewInfoBucket = (PreviewInfoBucket)base.MemberwiseClone();
			if (media != null)
			{
				previewInfoBucket.Paused = media.Paused;
				previewInfoBucket.IsMuted = media.IsMuted;
				previewInfoBucket.SpeedRatio = media.SpeedRatio;
			}
			else
			{
				previewInfoBucket.SpeedRatio = 1.0;
			}
			return previewInfoBucket;
		}

		public PreviewInfoBucket Clone(string path)
		{
			PreviewInfoBucket previewInfoBucket = (PreviewInfoBucket)base.MemberwiseClone();
			previewInfoBucket.Path = path;
			string[] paths;
			if (PreviewHelper.TryParsePlayList(path, out paths))
			{
				previewInfoBucket.Paths = paths;
				previewInfoBucket.IsPlayList = true;
			}
			else
			{
				previewInfoBucket.Paths = null;
				previewInfoBucket.IsPlayList = false;
			}
			previewInfoBucket.Paused = false;
			previewInfoBucket.IsMuted = false;
			previewInfoBucket.SpeedRatio = 1.0;
			return previewInfoBucket;
		}

		public void ClearFlags()
		{
			this.Paused = false;
			this.IsMuted = false;
			this.SpeedRatio = 1.0;
			this.Replacing = false;
		}

		public int Token { get; set; }

		public long ReadSize;
	}
}
