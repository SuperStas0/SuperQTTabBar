using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Media;
using System.Xml;

namespace QTTabBarLib
{
	static class PreviewHelper
	{
		public static Rectangle AdjustBounds(IPreviewContent content, PreviewInfoBucket infoBucket, Size compoundSize)
		{
			Point mousePosition = Control.MousePosition;
			Rectangle rectangle = new Rectangle(QEnvironment.RightToLeft ? new Point(infoBucket.Point.X - compoundSize.Width, infoBucket.Point.Y) : infoBucket.Point, compoundSize);
			Rectangle workingArea = Screen.FromPoint(infoBucket.AnchorPoint).WorkingArea;
			if (Config.Bool(Scts.PreviewOnScreenCorner))
			{
				rectangle.Location = new Point(QEnvironment.RightToLeft ? workingArea.Left : (workingArea.Right - rectangle.Width), workingArea.Bottom - rectangle.Height);
				if (!infoBucket.ByKey && rectangle.Contains(mousePosition))
				{
					if (infoBucket.PreviewSource == PreviewSource.Text)
					{
						rectangle = (QEnvironment.RightToLeft ? new Rectangle(workingArea.Left, mousePosition.Y + 8, mousePosition.X - workingArea.Left - 8, workingArea.Bottom - workingArea.Y - 8) : new Rectangle(mousePosition.X + 8, mousePosition.Y + 8, workingArea.Right - mousePosition.X - 8, workingArea.Bottom - workingArea.Y - 8));
					}
					else
					{
						rectangle.Location = new Point(QEnvironment.RightToLeft ? (mousePosition.X - compoundSize.Width - 8) : (mousePosition.X + 8), mousePosition.Y + 8);
					}
				}
			}
			else
			{
				PreviewHelper.MoveRectangle(infoBucket, workingArea, ref rectangle);
				if (!infoBucket.ByKey && rectangle.Contains(mousePosition))
				{
					infoBucket.Point = mousePosition;
					PreviewHelper.MoveRectangle(infoBucket, workingArea, ref rectangle);
				}
			}
			if (!workingArea.Contains(rectangle))
			{
				bool flag = QEnvironment.RightToLeft ? (rectangle.Right > workingArea.Right) : (rectangle.Left < workingArea.Left);
				workingArea.Inflate(-2, -2);
				rectangle.Intersect(workingArea);
				if (content != null)
				{
					Size size = content.RecalculateBounds(rectangle.Size);
					if (flag)
					{
						if (QEnvironment.RightToLeft)
						{
							rectangle.X -= rectangle.Width - size.Width;
						}
						else
						{
							rectangle.X += rectangle.Width - size.Width;
						}
					}
					rectangle.Size = size;
				}
			}
			infoBucket.RestoreBounds = rectangle;
			infoBucket.PrimaryScreen = Screen.FromPoint(rectangle.Location).Primary;
			return rectangle;
		}

		static void MoveRectangle(PreviewInfoBucket infoBucket, Rectangle rctScreen, ref Rectangle rctThumbnail)
		{
			Rectangle forbiddenRegion = infoBucket.ForbiddenRegion;
			int num = infoBucket.FromMenu ? 8 : 0;
			if (QEnvironment.RightToLeft)
			{
				if (rctScreen.Left > rctThumbnail.Left || rctScreen.Bottom < rctThumbnail.Bottom || rctThumbnail.IntersectsWith(forbiddenRegion))
				{
					if (new Size(forbiddenRegion.Left - rctScreen.Left - num, rctScreen.Height).Contains(rctThumbnail))
					{
						rctThumbnail.Location = new Point(forbiddenRegion.Left - rctThumbnail.Width - num, rctScreen.Bottom - rctThumbnail.Height);
						return;
					}
					Size size = new Size(rctScreen.Width, rctScreen.Bottom - forbiddenRegion.Bottom - num);
					if (!infoBucket.FromMenu && size.Contains(rctThumbnail))
					{
						rctThumbnail.Location = new Point(rctScreen.Left + num, forbiddenRegion.Bottom + num);
						return;
					}
					if (new Size(rctScreen.Right - forbiddenRegion.Right - num, rctScreen.Height).Contains(rctThumbnail))
					{
						rctThumbnail.Location = new Point(forbiddenRegion.Right + num, Math.Min(infoBucket.Point.Y, rctScreen.Bottom - rctThumbnail.Height));
						return;
					}
					Size size2 = new Size(rctScreen.Width, forbiddenRegion.Y - rctScreen.Y - num);
					if (!infoBucket.FromMenu && size2.Contains(rctThumbnail))
					{
						rctThumbnail.Location = new Point(rctScreen.Left, forbiddenRegion.Y - rctThumbnail.Height - num);
						return;
					}
					bool flag = rctScreen.Right - forbiddenRegion.Right < forbiddenRegion.X - rctScreen.X;
					bool flag2 = rctScreen.Bottom - forbiddenRegion.Bottom < forbiddenRegion.Y - rctScreen.Y;
					if (rctThumbnail.Width <= (flag ? (forbiddenRegion.X - rctScreen.X - num) : (rctScreen.Right - forbiddenRegion.Right - num)))
					{
						rctThumbnail.X = (flag ? (forbiddenRegion.X - rctThumbnail.Width - num) : (forbiddenRegion.Right + num));
						rctThumbnail.Y = rctScreen.Y;
						return;
					}
					if (!infoBucket.FromMenu && rctThumbnail.Height <= (flag2 ? (forbiddenRegion.Y - rctScreen.Y - num) : (rctScreen.Bottom - forbiddenRegion.Bottom - num)))
					{
						rctThumbnail.X = rctScreen.X;
						rctThumbnail.Y = (flag2 ? (forbiddenRegion.Y - rctThumbnail.Height - num) : (forbiddenRegion.Bottom + num));
						return;
					}
					rctThumbnail.X = (flag ? (forbiddenRegion.X - rctThumbnail.Width - num) : (forbiddenRegion.Right + num));
					if (forbiddenRegion.Bottom + rctThumbnail.Height < rctScreen.Bottom)
					{
						rctThumbnail.Y = forbiddenRegion.Bottom;
						return;
					}
					if (rctThumbnail.Height < rctScreen.Height)
					{
						rctThumbnail.Y = rctScreen.Y + (rctScreen.Height - rctThumbnail.Height) / 2;
						return;
					}
					rctThumbnail.Y = rctScreen.Y;
					return;
				}
			}
			else if (rctScreen.Right < rctThumbnail.Right || rctScreen.Bottom < rctThumbnail.Bottom || rctThumbnail.IntersectsWith(forbiddenRegion))
			{
				if (new Size(rctScreen.Right - forbiddenRegion.Right - num, rctScreen.Height).Contains(rctThumbnail))
				{
					rctThumbnail.Location = new Point(forbiddenRegion.Right + num, rctScreen.Bottom - rctThumbnail.Height);
					return;
				}
				Size size3 = new Size(rctScreen.Width, rctScreen.Bottom - forbiddenRegion.Bottom - num);
				if (!infoBucket.FromMenu && size3.Contains(rctThumbnail))
				{
					rctThumbnail.Location = new Point(rctScreen.Right - rctThumbnail.Width, forbiddenRegion.Bottom + num);
					return;
				}
				if (new Size(forbiddenRegion.X - rctScreen.X - num, rctScreen.Height).Contains(rctThumbnail))
				{
					rctThumbnail.Location = new Point(forbiddenRegion.X - rctThumbnail.Width - num, Math.Min(infoBucket.Point.Y, rctScreen.Bottom - rctThumbnail.Height));
					return;
				}
				Size size4 = new Size(rctScreen.Width, forbiddenRegion.Y - rctScreen.Y - num);
				if (!infoBucket.FromMenu && size4.Contains(rctThumbnail))
				{
					rctThumbnail.Location = new Point(rctScreen.Right - rctThumbnail.Width, forbiddenRegion.Y - rctThumbnail.Height - num);
					return;
				}
				bool flag3 = rctScreen.Right - forbiddenRegion.Right < forbiddenRegion.X - rctScreen.X;
				bool flag4 = rctScreen.Bottom - forbiddenRegion.Bottom < forbiddenRegion.Y - rctScreen.Y;
				if (rctThumbnail.Width <= (flag3 ? (forbiddenRegion.X - rctScreen.X - num) : (rctScreen.Right - forbiddenRegion.Right - num)))
				{
					rctThumbnail.X = (flag3 ? (forbiddenRegion.X - rctThumbnail.Width - num) : (forbiddenRegion.Right + num));
					rctThumbnail.Y = rctScreen.Y;
					return;
				}
				if (!infoBucket.FromMenu && rctThumbnail.Height <= (flag4 ? (forbiddenRegion.Y - rctScreen.Y - num) : (rctScreen.Bottom - forbiddenRegion.Bottom - num)))
				{
					rctThumbnail.X = rctScreen.X;
					rctThumbnail.Y = (flag4 ? (forbiddenRegion.Y - rctThumbnail.Height - num) : (forbiddenRegion.Bottom + num));
					return;
				}
				rctThumbnail.X = (flag3 ? (forbiddenRegion.X - rctThumbnail.Width - num) : (forbiddenRegion.Right + num));
				if (forbiddenRegion.Bottom + rctThumbnail.Height < rctScreen.Bottom)
				{
					rctThumbnail.Y = forbiddenRegion.Bottom;
					return;
				}
				if (rctThumbnail.Height < rctScreen.Height)
				{
					rctThumbnail.Y = rctScreen.Y + (rctScreen.Height - rctThumbnail.Height) / 2;
					return;
				}
				rctThumbnail.Y = rctScreen.Y;
			}
		}

		public static Rectangle GetFullscreenBounds(PreviewInfoBucket infoBucket, out bool fPrimary)
		{
			Point point = infoBucket.Point;
			int num = Config.Get(Scts.PreviewFullscreenMonitor);
			Rectangle nextFullscreenBounds;
			if (num - 1 > 1)
			{
				if (num == 3)
				{
					if (!string.IsNullOrEmpty(Config.PreviewFullScreenMonitorID) && DisplayMonitor.GetRectangleFromDeviceID(Config.PreviewFullScreenMonitorID, out nextFullscreenBounds, out fPrimary))
					{
						int dpiFromPoint = DpiManager.GetDpiFromPoint(nextFullscreenBounds.Location);
						infoBucket.ScalingAbsolute = (float)dpiFromPoint / 96f;
						return nextFullscreenBounds;
					}
				}
				Screen screen = Screen.FromPoint(point);
				fPrimary = screen.Primary;
				return screen.Bounds;
			}
			nextFullscreenBounds = PreviewHelper.GetNextFullscreenBounds(point, Config.Get(Scts.PreviewFullscreenMonitor) == 1, out fPrimary);
			int dpiFromPoint2 = DpiManager.GetDpiFromPoint(nextFullscreenBounds.Location);
			infoBucket.ScalingAbsolute = (float)dpiFromPoint2 / 96f;
			return nextFullscreenBounds;
		}

		public static Rectangle GetNextFullscreenBounds(Point pntCurrent, bool fNext, out bool fPrimary)
		{
			Screen[] allScreens = Screen.AllScreens;
			if (allScreens.Length == 1)
			{
				fPrimary = true;
				return allScreens[0].Bounds;
			}
			Screen screen = Screen.FromPoint(pntCurrent);
			int num = -1;
			for (int i = 0; i < allScreens.Length; i++)
			{
				if (allScreens[i].Bounds == screen.Bounds)
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				fPrimary = true;
				return Screen.PrimaryScreen.Bounds;
			}
			if (fNext)
			{
				if (num == allScreens.Length - 1)
				{
					fPrimary = allScreens[0].Primary;
					return allScreens[0].Bounds;
				}
				fPrimary = allScreens[num + 1].Primary;
				return allScreens[num + 1].Bounds;
			}
			else
			{
				if (num == 0)
				{
					fPrimary = allScreens[allScreens.Length - 1].Primary;
					return allScreens[allScreens.Length - 1].Bounds;
				}
				fPrimary = allScreens[num - 1].Primary;
				return allScreens[num - 1].Bounds;
			}
		}

		public static bool IsResizingRequired(Size size, Size sizeMax, out Size sizeResized)
		{
			int num = size.Width;
			int num2 = size.Height;
			if (num2 > sizeMax.Height || num > sizeMax.Width)
			{
				if (num2 > sizeMax.Height)
				{
					num = (int)((double)sizeMax.Height / (double)num2 * (double)num);
					num2 = sizeMax.Height;
					if (num > sizeMax.Width)
					{
						num2 = (int)((double)sizeMax.Width / (double)num * (double)num2);
						num = sizeMax.Width;
					}
				}
				else
				{
					num2 = (int)((double)sizeMax.Width / (double)num * (double)num2);
					num = sizeMax.Width;
				}
				sizeResized = new Size(num, num2);
				return true;
			}
			sizeResized = size;
			return false;
		}

		public static Size Resize(Size size, Size sizeMax)
		{
			Size result;
			PreviewHelper.IsResizingRequired(size, sizeMax, out result);
			return result;
		}

		public static string SizeToString(Size size)
		{
			return string.Concat(new string[]
			{
				"( ",
				size.Width.ToString(),
				" × ",
				size.Height.ToString(),
				" )"
			});
		}

		public static bool TryParsePlayList(string path, out string[] paths)
		{
			paths = PreviewHelper.ParsePlaylist(path, null);
			return paths != null && paths.Length != 0;
		}

		static string[] ParsePlaylist(string path, List<string> lstPlaylists)
		{
			string extension = PathString.GetExtension(path);
			if (string.Equals(extension, ".m3u", StringComparison.OrdinalIgnoreCase))
			{
				return PreviewHelper.ParseM3u(path, false, lstPlaylists);
			}
			if (string.Equals(extension, ".m3u8", StringComparison.OrdinalIgnoreCase))
			{
				return PreviewHelper.ParseM3u(path, true, lstPlaylists);
			}
			if (string.Equals(extension, ".wpl", StringComparison.OrdinalIgnoreCase))
			{
				return PreviewHelper.ParseWpl(path, lstPlaylists);
			}
			if (string.Equals(extension, ".pls", StringComparison.OrdinalIgnoreCase))
			{
				return PreviewHelper.ParsePls(path, lstPlaylists);
			}
			return null;
		}

		static string[] ParseM3u(string path, bool fUTF8, List<string> lstPlaylists)
		{
			if (lstPlaylists == null)
			{
				lstPlaylists = new List<string>();
				lstPlaylists.Add(path);
			}
			else
			{
				if (lstPlaylists.Contains(path, StringComparer.CurrentCultureIgnoreCase))
				{
					return new string[0];
				}
				lstPlaylists.Add(path);
			}
			try
			{
				if (File.Exists(path))
				{
					using (StreamReader streamReader = new StreamReader(path, fUTF8 ? Encoding.UTF8 : Encoding.Default))
					{
						string directoryName = Path.GetDirectoryName(path);
						List<string> list = new List<string>();
						string text;
						while ((text = streamReader.ReadLine()) != null)
						{
							if (!string.IsNullOrWhiteSpace(text) && !text.StartsWith("#"))
							{
								PreviewHelper.addToList(list, directoryName, text, lstPlaylists);
							}
						}
						return list.ToArray();
					}
				}
			}
			catch
			{
			}
			return null;
		}

		static string[] ParsePls(string path, List<string> lstPlaylists)
		{
			if (lstPlaylists == null)
			{
				lstPlaylists = new List<string>();
				lstPlaylists.Add(path);
			}
			else
			{
				if (lstPlaylists.Contains(path, StringComparer.CurrentCultureIgnoreCase))
				{
					return new string[0];
				}
				lstPlaylists.Add(path);
			}
			try
			{
				if (File.Exists(path))
				{
					using (StreamReader streamReader = new StreamReader(path, Encoding.Default))
					{
						string directoryName = Path.GetDirectoryName(path);
						Regex regex = new Regex("File\\d+\\s*=\\s*(.+)", RegexOptions.IgnoreCase);
						List<string> list = new List<string>();
						string text;
						while ((text = streamReader.ReadLine()) != null)
						{
							if (!string.IsNullOrWhiteSpace(text))
							{
								Match match = regex.Match(text);
								if (match.Success && match.Groups.Count > 1)
								{
									PreviewHelper.addToList(list, directoryName, match.Groups[1].Value, lstPlaylists);
								}
							}
						}
						return list.ToArray();
					}
				}
			}
			catch
			{
			}
			return null;
		}

		static string[] ParseWpl(string path, List<string> lstPlaylists)
		{
			if (lstPlaylists == null)
			{
				lstPlaylists = new List<string>();
				lstPlaylists.Add(path);
			}
			else
			{
				if (lstPlaylists.Contains(path, StringComparer.CurrentCultureIgnoreCase))
				{
					return new string[0];
				}
				lstPlaylists.Add(path);
			}
			try
			{
				if (File.Exists(path))
				{
					string directoryName = Path.GetDirectoryName(path);
					List<string> list = new List<string>();
					using (XmlTextReader xmlTextReader = new XmlTextReader(path))
					{
						while (xmlTextReader.Read())
						{
							if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName.Equals("media"))
							{
								PreviewHelper.addToList(list, directoryName, xmlTextReader.GetAttribute("src"), lstPlaylists);
							}
						}
					}
					return list.ToArray();
				}
			}
			catch
			{
			}
			return null;
		}

		static void addToList(List<string> lst, string folder, string path, List<string> lstPlaylists)
		{
			try
			{
				if (!string.IsNullOrWhiteSpace(path))
				{
					if (!Path.IsPathRooted(path) && !PathString.IsInternetPath(path))
					{
						path = PathString.GetFullPath(folder, path);
					}
					string[] array = PreviewHelper.ParsePlaylist(path, lstPlaylists);
					if (array != null)
					{
						lst.AddRange(array);
					}
					else
					{
						lst.Add(path);
					}
				}
			}
			catch
			{
			}
		}

		public static bool ExtIsImage(string ext)
		{
			return ext.Length != 0 && Config.PreviewImageExtensions.Contains(ext.ToLower());
		}

		public static bool ExtIsPlayable(string ext)
		{
			return ext.Length > 0 && Config.PreviewMovieExtensions.Contains(ext.ToLower());
		}

		public static bool ExtIsText(string ext)
		{
			return ext.Length != 0 && Config.PreviewTextExtensions.Contains(ext.ToLower());
		}

		public static bool ExtIsFlac(string ext)
		{
			return ext == ".flac" || ext == ".fla";
		}

		public static bool ExtIsDefaultImage(string ext)
		{
			return Graphic.GetImagesSupportedByGDIPlus().Contains(ext.ToLower());
		}

		public static bool ExtCanHaveExif(string ext)
		{
			return PreviewHelper.exifImages.Contains(ext.ToLower());
		}

		public static SolidColorBrush SolidColorBrushFromColor(System.Drawing.Color color)
		{
			return new SolidColorBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B));
		}

		static string exifImages = ".jpg.jpe.jpeg.tif.tiff.hdp.wdp.jxr";
	}
}
