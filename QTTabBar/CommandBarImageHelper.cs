using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class CommandBarImageHelper
	{
		public static ImageStrip CreateDefaultBuiltinImages(int size, bool fForNightMode)
		{
			return CommandBarImageHelper.CreateMonotoneImageStrip(fForNightMode, size);
		}

		public static ImageStrip CreateBuiltInImagesFromFile(string path, int size, bool fForNightMode)
		{
			if (!string.IsNullOrEmpty(path) && File.Exists(path))
			{
				try
				{
					using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						using (Bitmap bitmap = (Bitmap)Image.FromStream(fileStream, false, false))
						{
							Color colorTransparent = string.Equals(PathString.GetExtension(path), ".bmp", StringComparison.OrdinalIgnoreCase) ? Color.Magenta : Color.Empty;
							Size size2 = bitmap.Size;
							Rectangle rect;
							float factor;
							bool flag;
							if (CommandBarImageHelper.TryGetClipSizeBuiltinCommands(size2, size, out rect, out factor, out flag))
							{
								if (flag)
								{
									return new ImageStrip(bitmap, size, factor, colorTransparent);
								}
								if (size2.Width >= 528)
								{
									using (Bitmap bitmap2 = bitmap.Clone(rect, PixelFormat.Format32bppArgb))
									{
										return new ImageStrip(bitmap2, size, factor, colorTransparent);
									}
								}
								using (Bitmap bitmap3 = new Bitmap(528, 40))
								{
									using (Graphics graphics = Graphics.FromImage(bitmap3))
									{
										int num;
										int num2;
										if (size2.Width >= 480)
										{
											num = 480;
											num2 = 320;
										}
										else
										{
											num = 432;
											num2 = 288;
										}
										Rectangle rectangle = new Rectangle(0, 0, num, 24);
										Rectangle rectangle2 = new Rectangle(0, 24, num2, 16);
										graphics.DrawImage(bitmap, rectangle, rectangle, GraphicsUnit.Pixel);
										graphics.DrawImage(bitmap, rectangle2, rectangle2, GraphicsUnit.Pixel);
										using (Bitmap buttonStrip = Resources_Image.ButtonStrip24)
										{
											Rectangle rectangle3 = new Rectangle(num, 0, 528 - num, 24);
											graphics.DrawImage(buttonStrip, rectangle3, rectangle3, GraphicsUnit.Pixel);
										}
										using (Bitmap buttonStrip2 = Resources_Image.ButtonStrip16)
										{
											Rectangle rectangle4 = new Rectangle(num2, 24, 352 - num2, 16);
											graphics.DrawImage(buttonStrip2, rectangle4, rectangle4, GraphicsUnit.Pixel);
										}
									}
									return new ImageStrip(bitmap3, size, factor, colorTransparent);
								}
							}
						}
					}
				}
				catch (Exception)
				{
				}
			}
			return CommandBarImageHelper.CreateDefaultBuiltinImages(size, fForNightMode);
		}

		static bool TryGetClipSizeBuiltinCommands(Size sizeBitmap, int preferredSize, out Rectangle rctClip, out float factor, out bool fSingleLine)
		{
			rctClip = Rectangle.Empty;
			factor = 1f;
			fSingleLine = false;
			if (sizeBitmap.Height == 32 || sizeBitmap.Height == 48 || sizeBitmap.Height == 96 || sizeBitmap.Height == 128 || sizeBitmap.Height == 256)
			{
				if (sizeBitmap.Width == sizeBitmap.Height * 22 || sizeBitmap.Width == sizeBitmap.Height * 21)
				{
					rctClip = new Rectangle(Point.Empty, sizeBitmap);
					factor = (float)preferredSize / (float)sizeBitmap.Height;
					fSingleLine = true;
					return true;
				}
			}
			else if (sizeBitmap.Height == 40 && sizeBitmap.Width >= 432)
			{
				if (preferredSize == 16)
				{
					rctClip = new Rectangle(0, 24, sizeBitmap.Width, 16);
					factor = 1f;
				}
				else
				{
					rctClip = new Rectangle(0, 0, sizeBitmap.Width, 24);
					factor = (float)preferredSize / 24f;
				}
				return true;
			}
			return false;
		}

		public static Bitmap LoadImageFromIconResource(string strIconResource, int preferredSize)
		{
			if (!string.IsNullOrEmpty(strIconResource))
			{
				string extension = PathString.GetExtension(strIconResource.Trim(new char[]
				{
					'"'
				}));
				if (extension != null && Graphic.GetImagesSupportedByGDIPlus().Contains(extension.ToLower()))
				{
					try
					{
						using (Bitmap bitmap = new Bitmap(strIconResource.Trim(new char[]
						{
							'"'
						})))
						{
							return Graphic.CreateScaledBitmap(bitmap, preferredSize, preferredSize, InterpolationMode.HighQualityBicubic);
						}
					}
					catch (Exception)
					{
					}
				}
				IntPtr intPtr = Graphic.LoadIconFromResource(strIconResource, preferredSize);
				if (intPtr != IntPtr.Zero)
				{
					try
					{
						return Icon.FromHandle(intPtr).ToBitmap();
					}
					catch (Exception)
					{
					}
					finally
					{
						PInvoke.DestroyIcon(intPtr);
					}
				}
			}
			return null;
		}

		public static Bitmap LoadImageFromPath(CommandButtonInfo cbi, int preferredSize)
		{
			try
			{
				return Graphic.LoadIconFromPath(cbi.CreateIDL(IntPtr.Zero, ResolveOption.Silent, 200), preferredSize, false, false);
			}
			catch (Exception)
			{
			}
			return null;
		}

		public static Bitmap LoadImageFromGroup(CommandButtonInfo cbi, int preferredSize)
		{
			GroupItemInfo firstGroupItem = cbi.FirstGroupItem;
			Bitmap bitmap;
			if (!cbi.IsSlow && firstGroupItem != null)
			{
				bitmap = Graphic.LoadIconFromPath(firstGroupItem.Items[0], preferredSize, true, false);
			}
			else
			{
				bitmap = Graphic.LoadIconFromPath(null, preferredSize, true, false);
			}
			if (bitmap != null)
			{
				try
				{
					CommandBarImageHelper.DrawIconOverlay(bitmap);
					return bitmap;
				}
				catch (Exception)
				{
				}
			}
			return null;
		}

		public static int MakeBuiltinImageIndex(int id)
		{
			int num = id - 1;
			if (id == 22)
			{
				num--;
			}
			if (QEnvironment.RightToLeft)
			{
				if (id <= 2)
				{
					if (id != 1)
					{
						if (id == 2)
						{
							num = 0;
						}
					}
					else
					{
						num = 1;
					}
				}
				else if (id != 14)
				{
					if (id == 15)
					{
						num = 13;
					}
				}
				else
				{
					num = 14;
				}
			}
			return num;
		}

		public static bool BuiltinCommandHasImage(BuiltinCommandID id)
		{
			return id != BuiltinCommandID.Separator && id != BuiltinCommandID.WindowOpacity && id != BuiltinCommandID.FilterBox;
		}

		static void DrawIconOverlay(Bitmap bmp)
		{
			using (Graphics graphics = Graphics.FromImage(bmp))
			{
				using (ResourceCache<BmpCacheKey, Bitmap> resourceCache = new ResourceCache<BmpCacheKey, Bitmap>(new Func<BmpCacheKey, Bitmap>(KeyResourceConverters.ToBitmap), true))
				{
					int width = bmp.Width;
					if (width >= 10)
					{
						if (width <= 32)
						{
							graphics.DrawImage(resourceCache[BmpCacheKey.Qtg10], 0, width - 10, 10, 10);
						}
						else if (width <= 72)
						{
							graphics.DrawImage(resourceCache[BmpCacheKey.Qtg16], 0, width - 16, 16, 16);
						}
						else
						{
							graphics.DrawImage(resourceCache[BmpCacheKey.Qtg64], 0, width * 3 / 4, width / 4, width / 4);
						}
					}
				}
			}
		}

		static ImageStrip CreateMonotoneImageStrip(bool fForNightmode, int size)
		{
			try
			{
				return new ImageStrip(fForNightmode ? CommandBarImageCache.NightmodeImages : CommandBarImageCache.MonotoneImages, size);
			}
			catch (Exception)
			{
			}
			return null;
		}

		public static string MakeItemDefaultDisplayText(CommandButtonInfo cbi)
		{
			switch (cbi.Type)
			{
			case CommandType.BuiltIn:
				return StringResources.ButtonBar.Buttons[cbi.CommandID];
			case CommandType.ScriptingCommand:
				return CommandBarImageHelper.MakeScriptingCommandDisplayText(cbi.CommandID);
			case CommandType.PlugIn:
			{
				PluginInformation pluginInformation;
				if (PluginManager.TryGetPluginInformation(cbi.PluginID, out pluginInformation))
				{
					return pluginInformation.Name;
				}
				return "unknown plugin";
			}
			case CommandType.Group:
				if (cbi.GroupNames != null && cbi.GroupNames.Length != 0)
				{
					return cbi.GroupNames[0];
				}
				return "unknown group";
			}
			return "blablabl";
		}

		public static string MakeBuiltinTooltipStr(int index)
		{
			if (Config.Bool(Scts.DetailTooltip))
			{
				if (index <= 5)
				{
					if (index - 1 <= 1)
					{
						return StringResources.ButtonBar.Buttons[index];
					}
					if (index - 3 > 2)
					{
						goto IL_4D;
					}
				}
				else if (index != 20 && index != 23)
				{
					goto IL_4D;
				}
				return StringResources.ButtonBar.Buttons[index] + "\r\n" + StringResources.ButtonBar.Tooltip[index];
				IL_4D:
				return StringResources.ButtonBar.Tooltip[index];
			}
			return StringResources.ButtonBar.Buttons[index];
		}

		public static string MakeBuiltinDetailedTooltipStr(int id)
		{
			if (2 < id && id <= 23)
			{
				return StringResources.ButtonBar.Tooltip[id];
			}
			return null;
		}

		public static string MakeScriptingCommandDisplayText(int id)
		{
			return "Command ID :" + id.ToString();
		}
	}
}
