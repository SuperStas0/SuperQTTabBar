using System;
using System.Drawing;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class KeyResourceConverters
	{
		public static Bitmap ToBitmap(BmpCacheKey key)
		{
			switch (key)
			{
			case BmpCacheKey.MenuSelectionWin7:
				return Resources_Image.MenuSelection;
			case BmpCacheKey.MenuSelectionWin7Hot:
				return Resources_Image.MenuSelection_Hot;
			case BmpCacheKey.MenuSelectionWin7Disabled:
				return Resources_Image.MenuSelection_Disabled;
			case BmpCacheKey.MenuSelectionWin8:
				return Resources_Image.menuSelection8;
			case BmpCacheKey.MenuSelectionWin8Disabled:
				return Resources_Image.menuSelectionDisabled8;
			case BmpCacheKey.MenuSelectionWin8Hot:
				return Resources_Image.menuSelectionHot8;
			case BmpCacheKey.Unknown256:
				return Resources_Image.Unknown256;
			case BmpCacheKey.Unknown48:
				return Resources_Image.Unknown48;
			case BmpCacheKey.Unknown32:
				return Resources_Image.Unknown32;
			case BmpCacheKey.Unknown24:
				return Resources_Image.unknown24;
			case BmpCacheKey.Unknown16:
				return Resources_Image.unknown16;
			case BmpCacheKey.UnknownFolder256:
				return Resources_Image.UnknownFolder256;
			case BmpCacheKey.UnknownFolder48:
				return Resources_Image.UnknownFolder48;
			case BmpCacheKey.UnknownFolder32:
				return Resources_Image.UnknownFolder32;
			case BmpCacheKey.UnknownFolder24:
				return Resources_Image.UnknownFolder24;
			case BmpCacheKey.UnknownFolder16:
				return Resources_Image.UnknownFolder16;
			case BmpCacheKey.Qtg10:
				return Resources_Image.overlayQTG_10;
			case BmpCacheKey.Qtg16:
				return Resources_Image.overlayQTG_16;
			case BmpCacheKey.Qtg64:
				return Resources_Image.overlayQTG_64;
			case BmpCacheKey.NewTab16:
				return Resources_Image.menuNewTab;
			case BmpCacheKey.NewWindow16:
				return Resources_Image.menuNewWnd;
			case BmpCacheKey.Back16:
				return Resources_Image.menuBack;
			case BmpCacheKey.Fwrd16:
				return Resources_Image.menuForward;
			case BmpCacheKey.mediaPlay:
				return Resources_Image.mediaPlay11;
			case BmpCacheKey.mediaPlayInv:
				return Resources_Image.mediaPlay11Inv;
			case BmpCacheKey.mediaPause:
				return Resources_Image.mediaPause11;
			case BmpCacheKey.mediaPauseInv:
				return Resources_Image.mediaPause11Inv;
			case BmpCacheKey.mediaStop:
				return Resources_Image.mediaStop11;
			case BmpCacheKey.mediaStopInv:
				return Resources_Image.mediaStop11Inv;
			case BmpCacheKey.mediaBack:
				return Resources_Image.mediaBack11;
			case BmpCacheKey.mediaBackInv:
				return Resources_Image.mediaBack11Inv;
			case BmpCacheKey.mediaForward:
				return Resources_Image.mediaFwrd11;
			case BmpCacheKey.mediaForwardInv:
				return Resources_Image.mediaFwrd11Inv;
			case BmpCacheKey.mediaFaster:
				return Resources_Image.mediaFaster11;
			case BmpCacheKey.mediaFasterInv:
				return Resources_Image.mediaFaster11Inv;
			case BmpCacheKey.mediaSlower:
				return Resources_Image.mediaSlower11;
			case BmpCacheKey.mediaSlowerInv:
				return Resources_Image.mediaSlower11Inv;
			case BmpCacheKey.mediaMute:
				return Resources_Image.mediaMute15;
			case BmpCacheKey.mediaMuteInv:
				return Resources_Image.mediaMute15inv;
			case BmpCacheKey.mediaVolume:
				return Resources_Image.mediaVolume15;
			case BmpCacheKey.mediaVolumeInv:
				return Resources_Image.mediaVolume15inv;
			case BmpCacheKey.Watermark_General:
			case BmpCacheKey.Watermark_Document:
			case BmpCacheKey.Watermark_Picture:
			case BmpCacheKey.Watermark_Music:
			case BmpCacheKey.Watermark_Movie:
				return KeyResourceConverters.LoadWatermark(key);
			case BmpCacheKey.Shield16:
				return KeyResourceConverters.LoadShellIcon(BmpCacheKey.Shield16, true);
			case BmpCacheKey.PreviewLock:
				return Resources_Image.mediaLock11;
			case BmpCacheKey.PreviewLockGrayed:
				return Resources_Image.mediaLock11Gray;
			case BmpCacheKey.NewOption:
				return Resources_Image.newOption;
			case BmpCacheKey.GroupBackground:
				return Resources_Image.groupCircle;
			case BmpCacheKey.MenuCheckBackground7:
				return Resources_Image.menuCheckBackground7;
			case BmpCacheKey.MenuCheckBackground8:
				return Resources_Image.menuCheckBackground8;
			default:
				throw new ArgumentException("The key '" + key.ToString() + "' is not cached.");
			}
		}

		static Bitmap LoadWatermark(BmpCacheKey key)
		{
			string text = null;
			Bitmap bitmap = null;
			switch (key)
			{
			case BmpCacheKey.Watermark_General:
				text = Config.Path_Watermark_General;
				break;
			case BmpCacheKey.Watermark_Document:
				text = Config.Path_Watermark_Document;
				break;
			case BmpCacheKey.Watermark_Picture:
				text = Config.Path_Watermark_Picture;
				break;
			case BmpCacheKey.Watermark_Music:
				text = Config.Path_Watermark_Music;
				break;
			case BmpCacheKey.Watermark_Movie:
				text = Config.Path_Watermark_Movie;
				break;
			}
			if (!string.IsNullOrEmpty(text))
			{
				using (FreeBitmap freeBitmap = new FreeBitmap(text))
				{
					bitmap = freeBitmap.Clone();
				}
			}
			if (bitmap != null)
			{
				return bitmap;
			}
			switch (key)
			{
			case BmpCacheKey.Watermark_Picture:
				return Resources_Image.watermark_picture.Flip(QEnvironment.RightToLeft);
			case BmpCacheKey.Watermark_Music:
				return Resources_Image.watermark_music.Flip(QEnvironment.RightToLeft);
			case BmpCacheKey.Watermark_Movie:
				return Resources_Image.watermark_movie.Flip(QEnvironment.RightToLeft);
			default:
				return null;
			}
		}

		public static Icon ToIcon(IconCacheKey key, float scaling)
		{
			switch (key)
			{
			case IconCacheKey.Copy:
				return Graphic.SelectValueByScaling<Icon>(scaling, Resources_Image.dragDropCopy, Resources_Image.dragDropCopy120, Resources_Image.dragDropCopy144);
			case IconCacheKey.Move:
				return Graphic.SelectValueByScaling<Icon>(scaling, Resources_Image.dragDropMove, Resources_Image.dragDropMove120, Resources_Image.dragDropMove144);
			case IconCacheKey.Link:
				return Graphic.SelectValueByScaling<Icon>(scaling, Resources_Image.dragDropLink, Resources_Image.dragDropLink120, Resources_Image.dragDropLink144);
			case IconCacheKey.CreateNew:
				return Graphic.SelectValueByScaling<Icon>(scaling, Resources_Image.dragDropCreateNew, Resources_Image.dragDropCreateNew120, Resources_Image.dragDropCreateNew144);
			default:
				throw new ArgumentException("The key '" + key.ToString() + "' is not cached.");
			}
		}

		public static ImageStrip ToImageStrip(ImageStripKey key)
		{
			switch (key)
			{
			case ImageStripKey.BuiltInCommand16:
				return new ImageStrip(Resources_Image.ButtonStrip16, new Size(16, 16), false);
			case ImageStripKey.BuiltInCommand24:
				return new ImageStrip(Resources_Image.ButtonStrip24, new Size(24, 24), false);
			case ImageStripKey.MenuCheck7Small:
				return new ImageStrip(Resources_Image.menuCheck7_16, new Size(16, 16), true);
			case ImageStripKey.MenuCheck7Medium:
				return new ImageStrip(Resources_Image.menuCheck7_18, new Size(18, 18), true);
			case ImageStripKey.MenuCheck8Small:
				return new ImageStrip(Resources_Image.menuCheck8_16, new Size(16, 16), true);
			case ImageStripKey.MenuCheck8Medium:
				return new ImageStrip(Resources_Image.menuCheck8_18, new Size(18, 18), true);
			case ImageStripKey.MenuCheck8Large:
				return new ImageStrip(Resources_Image.menuCheck8_25, new Size(25, 25), true);
			case ImageStripKey.MenuCheck10Small:
				return new ImageStrip(Resources_Image.menuCheck10_16, new Size(16, 16), true);
			case ImageStripKey.MenuCheck10Medium:
				return new ImageStrip(Resources_Image.menuCheck10_18, new Size(18, 18), true);
			case ImageStripKey.MenuCheck10Large:
				return new ImageStrip(Resources_Image.menuCheck10_25, new Size(25, 25), true);
			case ImageStripKey.MenuCheck10SmallDark:
				return new ImageStrip(Resources_Image.menuCheck10_16_dark, new Size(16, 16), true);
			case ImageStripKey.MenuCheck10MediumDark:
				return new ImageStrip(Resources_Image.menuCheck10_18_dark, new Size(18, 18), true);
			case ImageStripKey.MenuCheck10LargeDark:
				return new ImageStrip(Resources_Image.menuCheck10_25_dark, new Size(25, 25), true);
			case ImageStripKey.FileOperations16:
				return new ImageStrip(Resources_Image.fileOperations16, new Size(16, 16), false);
			case ImageStripKey.FileOperations24:
				return new ImageStrip(Resources_Image.fileOperations24, new Size(24, 24), false);
			case ImageStripKey.Option16:
				return new ImageStrip(Resources_Image.optionImageStrip16, new Size(16, 16), false);
			case ImageStripKey.Option24:
				return new ImageStrip(Resources_Image.optionImageStrip24, new Size(24, 24), false);
			case ImageStripKey.Arrow96:
				return new ImageStrip(Resources_Image.arrows, new Size(12, 12), true);
			case ImageStripKey.Arrow120:
				return new ImageStrip(Resources_Image.arrows120, new Size(16, 16), true);
			case ImageStripKey.Arrow144:
				return new ImageStrip(Resources_Image.arrows144, new Size(24, 24), true);
			case ImageStripKey.TabCloseButton96:
				return new ImageStrip(Resources_Image.tabCloseButtons, new Size(17, 16), true);
			case ImageStripKey.TabCloseButton120:
				return new ImageStrip(Resources_Image.tabCloseButtons120, new Size(21, 20), true);
			case ImageStripKey.TabCloseButton144:
				return new ImageStrip(Resources_Image.tabCloseButtons144, new Size(26, 24), true);
			case ImageStripKey.Monotone16:
				return CommandBarImageHelper.CreateDefaultBuiltinImages(16, false);
			case ImageStripKey.Monotone24:
				return CommandBarImageHelper.CreateDefaultBuiltinImages(24, false);
			case ImageStripKey.MonotoneNightMode16:
				return CommandBarImageHelper.CreateDefaultBuiltinImages(16, true);
			case ImageStripKey.MonotoneNightMode24:
				return CommandBarImageHelper.CreateDefaultBuiltinImages(24, true);
			default:
				throw new ArgumentException("The key '" + key.ToString() + "' is not cached.");
			}
		}

		static Bitmap LoadShellIcon(BmpCacheKey bmpCacheKey, bool fSmall)
		{
			SHSTOCKICONINFO shstockiconinfo = default(SHSTOCKICONINFO);
			shstockiconinfo.cbSize = Marshal.SizeOf(typeof(SHSTOCKICONINFO));
			SHSTOCKICONID siid = SHSTOCKICONID.SIID_DOCNOASSOC;
			int num = 256;
			if (fSmall)
			{
				num |= 1;
			}
			if (bmpCacheKey == BmpCacheKey.Shield16)
			{
				siid = SHSTOCKICONID.SIID_SHIELD;
			}
			if (PInvoke.SHGetStockIconInfo(siid, num, ref shstockiconinfo) == 0 && shstockiconinfo.hIcon != IntPtr.Zero)
			{
				Bitmap result = Icon.FromHandle(shstockiconinfo.hIcon).ToBitmap();
				PInvoke.DestroyIcon(shstockiconinfo.hIcon);
				return result;
			}
			return null;
		}
	}
}
