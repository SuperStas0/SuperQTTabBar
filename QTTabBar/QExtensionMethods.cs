using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Media;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Forms;
using Microsoft.Win32;
using QTPlugin;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class QExtensionMethods
	{
		public static T[] AsArray<T>(this T obj)
		{
			return new T[]
			{
				obj
			};
		}

		public static List<T> AsList<T>(this T obj)
		{
			return new List<T>
			{
				obj
			};
		}

		public static string GetMD5Hash(this string str)
		{
			string result;
			using (MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				byte[] array = md5CryptoServiceProvider.ComputeHash(Encoding.Unicode.GetBytes(str));
				StringBuilder stringBuilder = new StringBuilder(array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					stringBuilder.Append(array[i].ToString("X2"));
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		public static void ForEach<T>(this IEnumerable<T> enumerable, Action<T> action)
		{
			foreach (T obj in enumerable)
			{
				action(obj);
			}
		}

		public static void StableSort<T>(this IList<T> list)
		{
			List<T> list2 = (from t in list
			orderby t
			select t).ToList<T>();
			for (int i = 0; i < list.Count; i++)
			{
				list[i] = list2[i];
			}
		}

		public static TValue GetValueOrDefault<TKey, TValue>(this Dictionary<TKey, TValue> dic, TKey key)
		{
			TValue result;
			if (dic.TryGetValue(key, out result))
			{
				return result;
			}
			return default(TValue);
		}

		public static void RemoveByValue<TKey, TValue>(this Dictionary<TKey, TValue> dic, Func<TValue, bool> predicate)
		{
			foreach (TKey key in dic.Keys.ToArray<TKey>())
			{
				if (predicate(dic[key]))
				{
					dic.Remove(key);
				}
			}
		}

		public static bool TryGetValue<TKey, TValue>(this Dictionary<TKey, TValue> dic, Func<KeyValuePair<TKey, TValue>, bool> predicate, out KeyValuePair<TKey, TValue> pair)
		{
			foreach (KeyValuePair<TKey, TValue> keyValuePair in dic)
			{
				if (predicate(keyValuePair))
				{
					pair = keyValuePair;
					return true;
				}
			}
			pair = default(KeyValuePair<TKey, TValue>);
			return false;
		}

		public static IntPtr ToIntPtr(this bool value)
		{
			return (IntPtr)(value ? 1 : 0);
		}

		public static bool ToBoolean(this IntPtr value)
		{
			return value != IntPtr.Zero;
		}

		public static T[] Trim<T>(this T[] array, int size)
		{
			if (array == null)
			{
				throw new NullReferenceException();
			}
			if (array.Length <= size)
			{
				return array;
			}
			T[] array2 = new T[size];
			Array.Copy(array, array2, size);
			return array2;
		}

		public static byte[][] ToByteArray(this IList<ItemIDList> idlists)
		{
			return (from idl in idlists
			select (byte[])idl).ToArray<byte[]>();
		}

		public static IList<ItemIDList> ToItemIDList(this IList<byte[]> idls)
		{
			return (from idl in idls
			select (ItemIDList)idl).ToList<ItemIDList>();
		}

		public static bool IsValidIndex<T>(this IList<T> list, int index)
		{
			return list != null && -1 < index && index < list.Count;
		}

		public static string Ensure(this string str)
		{
			return str ?? string.Empty;
		}

		public static string ToHexString(this IntPtr p)
		{
			return "0x" + p.ToString("X8");
		}

		public static string ToHexString(this int i)
		{
			return "0x" + i.ToString("X8");
		}

		public static string ToHexString(this byte b)
		{
			return "0x" + b.ToString("X2");
		}

		public static string ToHexString(this byte[] arr, bool fPrefix = true, bool fNoComma = false)
		{
			if (arr == null)
			{
				return "null";
			}
			string text = "";
			foreach (byte b in arr)
			{
				text = text + (fPrefix ? "0x" : string.Empty) + b.ToString("X2") + (fNoComma ? string.Empty : ", ");
			}
			return text;
		}

		public static void SetSelectedIndexSafe(this ComboBox comboBox, int index)
		{
			if (0 < comboBox.Items.Count)
			{
				if (-1 < index && index < comboBox.Items.Count)
				{
					comboBox.SelectedIndex = index;
					return;
				}
				comboBox.SelectedIndex = 0;
			}
		}

		public static void SetSelectedIndexSafe(this LabeledComboBox comboBox, int index)
		{
			if (0 < comboBox.Items.Count)
			{
				if (-1 < index && index < comboBox.Items.Count)
				{
					comboBox.SelectedIndex = index;
					return;
				}
				comboBox.SelectedIndex = 0;
			}
		}

		public static void SetSelectedIndexSafeWithEvents(this LabeledComboBox comboBox, int index)
		{
			comboBox.UserEventValue = -2;
			if (0 < comboBox.Items.Count)
			{
				if (-1 < index && index < comboBox.Items.Count)
				{
					comboBox.SelectedIndex = index;
					return;
				}
				if (index == -2)
				{
					comboBox.SelectedIndex = comboBox.Items.Count - 2;
					return;
				}
				if (index == -1)
				{
					comboBox.SelectedIndex = comboBox.Items.Count - 1;
					return;
				}
				if (comboBox.Items.Count > 1)
				{
					comboBox.UserEventValue = index;
					comboBox.SelectedIndex = comboBox.Items.Count - 2;
					return;
				}
				comboBox.SelectedIndex = 0;
			}
		}

		public static int GetSelectedIndexSafeWithEvents(this LabeledComboBox comboBox, bool fUseUserEvent)
		{
			if (fUseUserEvent && comboBox.SelectedIndex == comboBox.Items.Count - 2)
			{
				if (comboBox.UserEventValue == 0)
				{
					return -2;
				}
				return comboBox.UserEventValue;
			}
			else
			{
				if (comboBox.SelectedIndex == comboBox.Items.Count - 1)
				{
					return -1;
				}
				return comboBox.SelectedIndex;
			}
		}

		public static void Restart(this Timer timer)
		{
			timer.Enabled = false;
			timer.Enabled = true;
		}

		public static System.Drawing.Point TranslateScreenToItemCoords(this ToolStripItem tsi, System.Drawing.Point pntScreen)
		{
			if (tsi.Owner != null)
			{
				System.Drawing.Point result = tsi.Owner.PointToClient(pntScreen);
				result.X -= tsi.Bounds.X;
				result.Y -= tsi.Bounds.Y;
				return result;
			}
			return System.Drawing.Point.Empty;
		}

		public static System.Drawing.Point TranslateClientToItemCoords(this ToolStripItem tsi, System.Drawing.Point pntClient)
		{
			pntClient.X -= tsi.Bounds.X;
			pntClient.Y -= tsi.Bounds.Y;
			return pntClient;
		}

		public static void ClearAllDropDownItems(this ToolStripDropDownItem dropDownItem)
		{
			while (dropDownItem.DropDown.Items.Count > 0)
			{
				dropDownItem.DropDown.Items[0].Dispose();
			}
		}

		public static Padding GetItemPadding(this ToolStrip toolStrip)
		{
			if (toolStrip.Orientation != Orientation.Horizontal)
			{
				return CommandBarConstants.ItemPaddingV;
			}
			return CommandBarConstants.ItemPadding;
		}

		public static int GetPropping(this ToolStrip toolStrip)
		{
			if (toolStrip.Orientation != Orientation.Horizontal)
			{
				return 13;
			}
			return 11;
		}

		public static ToolStripDropDown GetRootDropDown(this ToolStripItem tsi)
		{
			ToolStripDropDown toolStripDropDown2;
			for (ToolStripDropDown toolStripDropDown = tsi.Owner as ToolStripDropDown; toolStripDropDown != null; toolStripDropDown = toolStripDropDown2)
			{
				ToolStripItem ownerItem = toolStripDropDown.OwnerItem;
				if (ownerItem == null)
				{
					return toolStripDropDown;
				}
				toolStripDropDown2 = (ownerItem.Owner as ToolStripDropDown);
				if (toolStripDropDown2 == null)
				{
					return toolStripDropDown;
				}
			}
			return null;
		}

		public static void RemoveItemAndSelectNext(this ListView lv, ListViewItem lvi)
		{
			lv.BeginUpdate();
			int num = lv.Items.IndexOf(lvi);
			if (-1 < num && num < lv.Items.Count)
			{
				lv.Items.RemoveAt(num);
				if (lv.Items.Count > 0)
				{
					if (num < lv.Items.Count)
					{
						lv.Items[num].Selected = true;
						lv.EnsureVisible(num);
					}
					else
					{
						num--;
						if (-1 < num && num < lv.Items.Count)
						{
							lv.Items[num].Selected = true;
							lv.EnsureVisible(num);
						}
					}
				}
			}
			lv.EndUpdate();
		}

		public static void MoveSelectedItemUpAndDown(this ListView lv, bool fUp)
		{
			if (lv.SelectedItems.Count == 1)
			{
				int num = lv.SelectedIndices[0];
				ListViewItem item = lv.SelectedItems[0];
				lv.BeginUpdate();
				if (fUp)
				{
					if (num != 0)
					{
						lv.Items.Remove(item);
						lv.Items.Insert(num - 1, item);
					}
				}
				else if (num != lv.Items.Count - 1)
				{
					lv.Items.Remove(item);
					lv.Items.Insert(num + 1, item);
				}
				lv.EndUpdate();
			}
		}

		public static void Insert(this TextBox tb, string str)
		{
			int selectionStart = tb.SelectionStart;
			tb.SelectedText = str;
			tb.SelectionStart = selectionStart;
			tb.SelectionLength = ((str == null) ? 0 : str.Length);
			tb.Focus();
		}

		public static Image GetImageEnsureSize(this IBarButton barButton, int size)
		{
			Image image = barButton.GetImage(size > 16 || DpiManager.SystemScaling >= 1.5f);
			if (image != null)
			{
				return Graphic.CreateScaledBitmap(image, size, size, InterpolationMode.HighQualityBicubic);
			}
			return null;
		}

		public static void DeleteAllValues(this RegistryKey rk)
		{
			try
			{
				foreach (string name in rk.GetValueNames())
				{
					rk.DeleteValue(name, false);
				}
			}
			catch (IOException)
			{
			}
		}

		public static void DeleteAllSubKeyTrees(this RegistryKey rk)
		{
			try
			{
				foreach (string subkey in rk.GetSubKeyNames())
				{
					rk.DeleteSubKeyTree(subkey, false);
				}
			}
			catch (IOException)
			{
			}
		}

		public static bool HasValue(this RegistryKey rk, string subKeyName)
		{
			bool result;
			using (RegistryKey registryKey = rk.OpenSubKey(subKeyName, false))
			{
				if (registryKey != null)
				{
					if (registryKey.ValueCount > 0)
					{
						return true;
					}
					foreach (string subKeyName2 in registryKey.GetSubKeyNames())
					{
						if (registryKey.HasValue(subKeyName2))
						{
							return true;
						}
					}
				}
				result = false;
			}
			return result;
		}

		public static void SetValueSafe(this RegistryKey rk, string name, object value)
		{
			name = PathString.LimitLength(name, 2560);
			string text = value as string;
			if (text != null)
			{
				rk.SetValue(name, PathString.LimitLength(text, 5120));
				return;
			}
			string[] array = value as string[];
			if (array != null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == null)
					{
						array[i] = string.Empty;
					}
					else
					{
						array[i] = PathString.LimitLength(array[i], 2560);
					}
				}
				rk.SetValue(name, array);
				return;
			}
			rk.SetValue(name, value);
		}

		public static void SetStringArraySafe(this RegistryKey rk, string valName, string[] value)
		{
			if (value != null)
			{
				rk.SetValue(valName, (from s in value
				select s ?? string.Empty).ToArray<string>());
			}
		}

		public static RegistryKey OpenParent(this RegistryKey rk, bool writable = false)
		{
			if (rk != null)
			{
				return Registry.CurrentUser.OpenSubKey(Regex.Replace(Path.GetDirectoryName(rk.Name), "^HKEY_[^\\\\]+\\\\", string.Empty), writable);
			}
			return null;
		}

		public static Rectangle InflateBy(this Rectangle rct, int l, int t, int r, int b)
		{
			rct.X -= l;
			rct.Width += l + r;
			rct.Y -= t;
			rct.Height += t + b;
			return rct;
		}

		public static Rectangle TranslateClient(this Rectangle rct, int widthParent, bool fRtl)
		{
			if (fRtl)
			{
				return Graphic.TranslateClientRectangleRTL(rct, widthParent);
			}
			return rct;
		}

		public static Rectangle TranslateWorld(this Rectangle rct, Rectangle rctWorld, bool fRtl)
		{
			if (fRtl)
			{
				return Graphic.TranslateRectangleRTL(rct, rctWorld);
			}
			return rct;
		}

		public static RectangleF TranslateWorld(this RectangleF rct, RectangleF rctWorld, bool fRtl)
		{
			if (fRtl)
			{
				return Graphic.TranslateRectangleRTL(rct, rctWorld);
			}
			return rct;
		}

		public static Rectangle ClipBy(this Rectangle rct, Direction direction, int size, bool fRTLAware = true)
		{
			if (direction != Direction.Left)
			{
				if (direction != Direction.Right)
				{
					return rct;
				}
				if (fRTLAware && QEnvironment.RightToLeft)
				{
					return new Rectangle(rct.X, rct.Y, size, rct.Height);
				}
				return new Rectangle(rct.Right - size, rct.Y, size, rct.Height);
			}
			else
			{
				if (fRTLAware && QEnvironment.RightToLeft)
				{
					return new Rectangle(rct.Right - size, rct.Y, size, rct.Height);
				}
				return new Rectangle(rct.X, rct.Y, size, rct.Height);
			}
		}

		public static System.Drawing.Size ToDrawingSize(this System.Windows.Size size)
		{
			return new System.Drawing.Size(QMath.Round(size.Width), QMath.Round(size.Height));
		}

		public static bool Contains(this System.Drawing.Size size1, System.Drawing.Size size2)
		{
			return size1.Width >= size2.Width && size1.Height >= size2.Height;
		}

		public static bool Contains(this System.Drawing.Size size1, Rectangle rct)
		{
			return size1.Width >= rct.Width && size1.Height >= rct.Height;
		}

		public static Thickness ToLogical(this Thickness t, float scaling)
		{
			return new Thickness(t.Left / (double)scaling, t.Top / (double)scaling, t.Right / (double)scaling, t.Bottom / (double)scaling);
		}

		public static Bitmap Flip(this Bitmap bmp, bool fRtf)
		{
			if (fRtf)
			{
				bmp.RotateFlip(RotateFlipType.RotateNoneFlipX);
			}
			return bmp;
		}

		public static Bitmap RotateByExif(this Bitmap bmp, out ExifOrientaion orientation)
		{
			orientation = Graphic.GetOrientation(bmp);
			ExifOrientaion exifOrientaion = orientation;
			if (exifOrientaion != ExifOrientaion.Rotate180)
			{
				if (exifOrientaion != ExifOrientaion.Rotate90)
				{
					if (exifOrientaion == ExifOrientaion.Rotate270)
					{
						bmp.RotateFlip(RotateFlipType.Rotate270FlipNone);
					}
				}
				else
				{
					bmp.RotateFlip(RotateFlipType.Rotate90FlipNone);
				}
			}
			else
			{
				bmp.RotateFlip(RotateFlipType.Rotate180FlipNone);
			}
			return bmp;
		}

		public static Bitmap Scale(this Image img, bool fDispose = true, float scaling = 1f)
		{
			if (scaling > 1f)
			{
				using (fDispose ? img : null)
				{
					System.Drawing.Size size = Graphic.ScaleBy(scaling, img.Size);
					Bitmap bitmap = new Bitmap(size.Width, size.Height);
					using (Graphics graphics = Graphics.FromImage(bitmap))
					{
						graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
						graphics.DrawImage(img, new Rectangle(System.Drawing.Point.Empty, size), new Rectangle(System.Drawing.Point.Empty, img.Size), GraphicsUnit.Pixel);
					}
					return bitmap;
				}
			}
			Bitmap bitmap2 = img as Bitmap;
			if (bitmap2 != null)
			{
				return bitmap2;
			}
			return new Bitmap(img);
		}

		public static Bitmap EnsureSize(this Bitmap bmp, int size)
		{
			System.Drawing.Size size2 = new System.Drawing.Size(size, size);
			if (bmp != null && bmp.Size != size2)
			{
				try
				{
					return new Bitmap(bmp, size2);
				}
				finally
				{
					if (bmp != null)
					{
						((IDisposable)bmp).Dispose();
					}
				}
				return bmp;
			}
			return bmp;
		}

		public static Bitmap CloneEx(this Bitmap bmpSource, Rectangle rct, PixelFormat pixelFormat = PixelFormat.Format32bppArgb)
		{
			System.Drawing.Size size = bmpSource.Size;
			Bitmap bitmap = new Bitmap(rct.Width, rct.Height, pixelFormat);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.DrawImage(bmpSource, new Rectangle(System.Drawing.Point.Empty, rct.Size), rct, GraphicsUnit.Pixel);
			}
			return bitmap;
		}

		public static int ToColoref(this Color color)
		{
			return ColorTranslator.ToWin32(color);
		}

		public static double WPFScaleBy(this double value, double scaling)
		{
			return value * scaling / (double)DpiManager.SystemScaling;
		}

		public static double WPFScaleBy(this int value, double scaling)
		{
			return (double)value * scaling / (double)DpiManager.SystemScaling;
		}

		public static Rectangle Round(this RectangleF rct)
		{
			return QMath.RectangleRound(rct);
		}

		public static void Play2(this SystemSound systemSound)
		{
			if (Config.Bool(Scts.PlaySoundForError))
			{
				if (Config.Bool(Scts.PlaySoundsInAppVolume))
				{
					string text = string.Empty;
					if (systemSound == SystemSounds.Asterisk)
					{
						text = "SystemAsterisk";
					}
					else if (systemSound == SystemSounds.Beep)
					{
						text = "SystemDefault";
					}
					else if (systemSound == SystemSounds.Exclamation)
					{
						text = "SystemExclamation";
					}
					else if (systemSound == SystemSounds.Hand)
					{
						text = "SystemHand";
					}
					else if (systemSound == SystemSounds.Question)
					{
						text = "SystemQuestion";
					}
					if (text.Length > 0)
					{
						PInvoke.PlaySound(text, IntPtr.Zero, SND.ASYNC | SND.ALIAS);
						return;
					}
				}
				else
				{
					systemSound.Play();
				}
			}
		}

		public static IntPtr[] AllocatePidls(this IEnumerable<byte[]> idls)
		{
			List<IntPtr> list = new List<IntPtr>();
			foreach (byte[] idl in idls)
			{
				if (!ShellMethods.IsIDLNullOrEmpty(idl))
				{
					IntPtr intPtr = ShellMethods.CreateIDL(idl);
					if (intPtr != IntPtr.Zero)
					{
						list.Add(intPtr);
					}
				}
			}
			return list.ToArray();
		}

		public static IntPtr[] AllocatePidls(this IEnumerable<string> paths)
		{
			List<IntPtr> list = new List<IntPtr>();
			foreach (string path in paths)
			{
				IntPtr intPtr = PInvoke.SHParseDisplayName(path);
				if (intPtr != IntPtr.Zero)
				{
					list.Add(intPtr);
				}
			}
			return list.ToArray();
		}

		public static void FreePidls(this IEnumerable<IntPtr> pidls)
		{
			foreach (IntPtr intPtr in pidls)
			{
				if (intPtr != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(intPtr);
				}
			}
		}

		public static string ReplaceEx(this Regex re, string input, string replacement, out bool fReplaced)
		{
			string text = re.Replace(input, replacement);
			fReplaced = (text != input);
			return text;
		}
	}
}
