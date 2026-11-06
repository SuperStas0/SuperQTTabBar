using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace QTTabBarLib
{
	sealed class CommandBarImageCache
	{
		public CommandBarImageCache()
		{
			this.resourceCache = new ResourceCache<Tuple<CommandButtonInfo, CommandBarBitmapResourceSize>, Bitmap>(new Func<Tuple<CommandButtonInfo, CommandBarBitmapResourceSize>, Bitmap>(this.ResolvePath), true);
			this.iconResourceCache = new ResourceCache<Tuple<CommandButtonInfo, string, CommandBarBitmapResourceSize>, Bitmap>(new Func<Tuple<CommandButtonInfo, string, CommandBarBitmapResourceSize>, Bitmap>(this.ResolveIcon), false);
			this.imageStripCache = new ResourceCache<Tuple<string, CommandBarBitmapResourceSize, bool>, ImageStrip>(new Func<Tuple<string, CommandBarBitmapResourceSize, bool>, ImageStrip>(CommandBarImageCache.CreateImageStrip), true);
			this.unknownImageCache = new ResourceCache<BmpCacheKey, Bitmap>(new Func<BmpCacheKey, Bitmap>(KeyResourceConverters.ToBitmap), true);
		}

		public Bitmap CreateImageForInfo(CommandButtonInfo cbi, int iconSize, IList<Image> trash = null, bool fRefresh = false)
		{
			if (fRefresh)
			{
				this.Refresh(cbi);
			}
			int num = iconSize;
			iconSize = CommandBarImageCache.ValidateIconSize(iconSize);
			if (EnumValidator.IsValid<CommandBarBitmapResourceSize>(iconSize))
			{
				object obj = this.syncObject;
				lock (obj)
				{
					CommandBarBitmapResourceSize commandBarBitmapResourceSize = (CommandBarBitmapResourceSize)iconSize;
					Bitmap bitmap = this.iconResourceCache[Tuple.Create<CommandButtonInfo, string, CommandBarBitmapResourceSize>(cbi, cbi.IconResource, commandBarBitmapResourceSize)];
					if (bitmap != null)
					{
						if (num != iconSize)
						{
							bitmap = Graphic.CreateScaledBitmap(bitmap, num, num, InterpolationMode.HighQualityBicubic);
						}
						else
						{
							bitmap = (Bitmap)bitmap.Clone();
						}
					}
					else
					{
						if (cbi.Type == CommandType.BuiltIn)
						{
							if (!CommandBarImageHelper.BuiltinCommandHasImage(cbi.BuiltinCommand))
							{
								return null;
							}
							if (this.pathPreviousStrip != null && this.pathPreviousStrip != Config.Path_ButtonBarIamge)
							{
								ResourceCache<Tuple<string, CommandBarBitmapResourceSize, bool>, ImageStrip> resourceCache = this.imageStripCache;
								if (resourceCache != null)
								{
									resourceCache.Dispose();
								}
								this.imageStripCache = new ResourceCache<Tuple<string, CommandBarBitmapResourceSize, bool>, ImageStrip>(new Func<Tuple<string, CommandBarBitmapResourceSize, bool>, ImageStrip>(CommandBarImageCache.CreateImageStrip), true);
							}
							this.pathPreviousStrip = Config.Path_ButtonBarIamge;
							Tuple<string, CommandBarBitmapResourceSize, bool> key = Tuple.Create<string, CommandBarBitmapResourceSize, bool>(Config.Path_ButtonBarIamge, commandBarBitmapResourceSize, string.IsNullOrEmpty(Config.Path_ButtonBarIamge) && QEnvironment.InNightMode);
							bitmap = this.imageStripCache[key][CommandBarImageHelper.MakeBuiltinImageIndex(cbi.CommandID)];
						}
						else
						{
							bitmap = this.resourceCache[Tuple.Create<CommandButtonInfo, CommandBarBitmapResourceSize>(cbi, commandBarBitmapResourceSize)];
						}
						if (bitmap != null)
						{
							if (num != iconSize)
							{
								bitmap = Graphic.CreateScaledBitmap(bitmap, num, num, InterpolationMode.HighQualityBicubic);
							}
							else
							{
								bitmap = (Bitmap)bitmap.Clone();
							}
						}
						else if (cbi.Type != CommandType.PlugIn)
						{
							Bitmap unknownIconCore = this.GetUnknownIconCore(iconSize, cbi.IsFolder);
							if (num != iconSize)
							{
								bitmap = Graphic.CreateScaledBitmap(unknownIconCore, num, num, InterpolationMode.HighQualityBicubic);
							}
							else
							{
								bitmap = (Bitmap)unknownIconCore.Clone();
							}
						}
					}
					if (trash != null && bitmap != null)
					{
						trash.Add(bitmap);
					}
					return bitmap;
				}
			}
			throw new ArgumentException("iconSize is not valid.");
		}

		public Bitmap GetUnknownIcon(int iconSize, IList<Image> trash = null, bool fFolder = false)
		{
			int num = iconSize;
			if (iconSize > 48)
			{
				iconSize = 256;
			}
			if (EnumValidator.IsValid<CommandBarBitmapResourceSize>(iconSize))
			{
				object obj = this.syncObject;
				lock (obj)
				{
					Bitmap bitmap = this.GetUnknownIconCore(iconSize, fFolder);
					if (iconSize != num)
					{
						bitmap = Graphic.CreateScaledBitmap(bitmap, num, num, InterpolationMode.HighQualityBicubic);
					}
					else
					{
						bitmap = (Bitmap)bitmap.Clone();
					}
					if (trash != null && bitmap != null)
					{
						trash.Add(bitmap);
					}
					return bitmap;
				}
			}
			throw new ArgumentException("iconSize is not valid.");
		}

		public void Refresh(CommandButtonInfo cbi)
		{
			this.iconResourceCache.RemoveByKey((Tuple<CommandButtonInfo, string, CommandBarBitmapResourceSize> key) => key.Item1 == cbi);
			if (cbi.Type != CommandType.BuiltIn && cbi.Type != CommandType.PlugIn)
			{
				this.resourceCache.RemoveByKey((Tuple<CommandButtonInfo, CommandBarBitmapResourceSize> key) => key.Item1 == cbi);
			}
		}

		Bitmap ResolvePath(Tuple<CommandButtonInfo, CommandBarBitmapResourceSize> key)
		{
			CommandButtonInfo item = key.Item1;
			int item2 = (int)key.Item2;
			if (item.Type == CommandType.File)
			{
				return CommandBarImageHelper.LoadImageFromPath(item, item2);
			}
			if (item.Type == CommandType.Group)
			{
				return CommandBarImageHelper.LoadImageFromGroup(item, item2);
			}
			return null;
		}

		Bitmap ResolveIcon(Tuple<CommandButtonInfo, string, CommandBarBitmapResourceSize> key)
		{
			CommandButtonInfo item = key.Item1;
			int item2 = (int)key.Item3;
			return CommandBarImageHelper.LoadImageFromIconResource(item.IconResource, item2);
		}

		Bitmap GetUnknownIconCore(int iconSize, bool fFolder = false)
		{
			if (fFolder)
			{
				if (iconSize <= 24)
				{
					if (iconSize == 16)
					{
						return this.unknownImageCache[BmpCacheKey.UnknownFolder16];
					}
					if (iconSize == 24)
					{
						return this.unknownImageCache[BmpCacheKey.UnknownFolder24];
					}
				}
				else
				{
					if (iconSize == 32)
					{
						return this.unknownImageCache[BmpCacheKey.UnknownFolder32];
					}
					if (iconSize != 48)
					{
						if (iconSize == 256)
						{
							return this.unknownImageCache[BmpCacheKey.UnknownFolder256];
						}
					}
				}
				return this.unknownImageCache[BmpCacheKey.UnknownFolder48];
			}
			if (iconSize <= 24)
			{
				if (iconSize == 16)
				{
					return this.unknownImageCache[BmpCacheKey.Unknown16];
				}
				if (iconSize == 24)
				{
					return this.unknownImageCache[BmpCacheKey.Unknown24];
				}
			}
			else
			{
				if (iconSize == 32)
				{
					return this.unknownImageCache[BmpCacheKey.Unknown32];
				}
				if (iconSize != 48)
				{
					if (iconSize == 256)
					{
						return this.unknownImageCache[BmpCacheKey.Unknown256];
					}
				}
			}
			return this.unknownImageCache[BmpCacheKey.Unknown48];
		}

		static ImageStrip CreateImageStrip(Tuple<string, CommandBarBitmapResourceSize, bool> key)
		{
			return CommandBarImageHelper.CreateBuiltInImagesFromFile(key.Item1, (int)key.Item2, key.Item3);
		}

		static int ValidateIconSize(int iconSize)
		{
			if (iconSize <= 16)
			{
				return 16;
			}
			if (iconSize <= 24)
			{
				return 24;
			}
			if (iconSize <= 32)
			{
				return 32;
			}
			if (iconSize <= 48)
			{
				return 48;
			}
			return 256;
		}

		public static IEnumerable<Bitmap> MonotoneImages
		{
			get
			{
				if (CommandBarImageCache.cachedMonotone == null)
				{
					CommandBarImageCache.LoadMonotoneImages();
				}
				return CommandBarImageCache.cachedMonotone;
			}
		}

		public static IEnumerable<Bitmap> NightmodeImages
		{
			get
			{
				if (CommandBarImageCache.cachedNightmode == null)
				{
					CommandBarImageCache.LoadMonotoneImages();
				}
				return CommandBarImageCache.cachedNightmode;
			}
		}

		static void LoadMonotoneImages()
		{
			string str = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\QTTabBar\\Resources\\CommandBar\\";
			string str2 = str + "Monotone";
			string str3 = str + "Nightmode";
			string[] array = new string[]
			{
				"goback.png",
				"goforward.png",
				"group.png",
				"recenttabs.png",
				"applications.png",
				"openwindow.png",
				"clonetab.png",
				"lock.png",
				"copytools.png",
				"alwaysontop.png",
				"closetab.png",
				"closetabbut.png",
				"closewindow.png",
				"closeleft.png",
				"closeright.png",
				"goup.png",
				"reload.png",
				"search.png",
				"option.png",
				"recentfile.png",
				"stoppreview.png"
			};
			object obj = CommandBarImageCache.syncObjectS;
			lock (obj)
			{
				List<Bitmap> list = new List<Bitmap>();
				for (int i = 0; i < array.Length; i++)
				{
					try
					{
						using (FileStream fileStream = new FileStream(str2 + "\\" + array[i], FileMode.Open, FileAccess.Read, FileShare.Read))
						{
							list.Add((Bitmap)Image.FromStream(fileStream, false, false));
						}
					}
					catch
					{
						list.Add(Resources_Image.unknown16);
					}
				}
				CommandBarImageCache.cachedMonotone = list;
				List<Bitmap> list2 = new List<Bitmap>();
				for (int j = 0; j < array.Length; j++)
				{
					try
					{
						using (FileStream fileStream2 = new FileStream(str3 + "\\" + array[j], FileMode.Open, FileAccess.Read, FileShare.Read))
						{
							list2.Add((Bitmap)Image.FromStream(fileStream2, false, false));
						}
					}
					catch
					{
						list2.Add(Resources_Image.unknown16);
					}
				}
				CommandBarImageCache.cachedNightmode = list2;
			}
		}

		ResourceCache<Tuple<CommandButtonInfo, CommandBarBitmapResourceSize>, Bitmap> resourceCache;

		ResourceCache<Tuple<CommandButtonInfo, string, CommandBarBitmapResourceSize>, Bitmap> iconResourceCache;

		ResourceCache<Tuple<string, CommandBarBitmapResourceSize, bool>, ImageStrip> imageStripCache;

		ResourceCache<BmpCacheKey, Bitmap> unknownImageCache;

		string pathPreviousStrip;

		object syncObject = new object();

		static object syncObjectS = new object();

		static IEnumerable<Bitmap> cachedMonotone;

		static IEnumerable<Bitmap> cachedNightmode;
	}
}
