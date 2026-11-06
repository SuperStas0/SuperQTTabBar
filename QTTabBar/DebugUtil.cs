using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace QTTabBarLib
{
	static class DebugUtil
	{
		public static string LogFilePath
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\qttabbar_debug.txt";
			}
		}

		public static void AppendToCriticalExceptionLog(Exception ex, string optional = null)
		{
			try
			{
				object obj = DebugUtil.objectLock;
				lock (obj)
				{
					string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\QTTabBarException.log";
					bool flag2 = File.Exists(path);
					using (StreamWriter streamWriter = new StreamWriter(path, true))
					{
						if (!flag2)
						{
							streamWriter.WriteLine("This file was created by QTTabBar for debugging. Sorry for inconvenients. You can delete this without any harm.");
							streamWriter.WriteLine("--------------");
							streamWriter.WriteLine();
						}
						streamWriter.WriteLine(DateTime.Now.ToString("yyyy'/'MM'/'dd' 'HH':'mm':'ss'.'ffff"));
						streamWriter.WriteLine("OS ver: " + Environment.OSVersion.Version.ToString());
						streamWriter.WriteLine("QT ver: " + QEnvironment.CurrentVersion.ToString() + ((QEnvironment.BetaRevision > 0) ? ("Beta " + QEnvironment.BetaRevision.ToString()) : "") + ((QEnvironment.Revision > 0) ? ("rev " + QEnvironment.Revision.ToString()) : string.Empty));
						streamWriter.WriteLine((ex == null) ? "Exception : N/A" : ex.ToString());
						if (!string.IsNullOrEmpty(optional))
						{
							streamWriter.WriteLine("Optional information : " + optional);
						}
						streamWriter.WriteLine("--------------");
						streamWriter.WriteLine();
					}
					SystemSounds.Exclamation.Play();
				}
			}
			catch
			{
			}
		}

		[Conditional("DEBUG")]
		public static void AppendToExceptionLog(Exception ex, string optional = null)
		{
			DebugUtil.AppendToCriticalExceptionLog(ex, optional);
		}

		[Conditional("DEBUG")]
		public static void WriteImageListInfo(ImageList imageList, string strImageListName, bool fAppend)
		{
			DateTime now = DateTime.Now;
			string text = string.Empty;
			int num = 0;
			long num2 = 0L;
			foreach (string text2 in imageList.Images.Keys)
			{
				try
				{
					text = text + text2 + "\r\n";
					num++;
					Image image = imageList.Images[text2];
					if (image != null)
					{
						using (MemoryStream memoryStream = new MemoryStream())
						{
							image.Save(memoryStream, ImageFormat.Bmp);
							num2 += memoryStream.Length;
						}
					}
				}
				catch
				{
				}
			}
			using (StreamWriter streamWriter = new StreamWriter(Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\" + strImageListName + ".txt", fAppend))
			{
				streamWriter.WriteLine(now.ToString());
				streamWriter.WriteLine("OS ver: " + Environment.OSVersion.Version.ToString());
				streamWriter.WriteLine("QT ver: " + QEnvironment.CurrentVersion.ToString() + ((QEnvironment.Revision > 0) ? QEnvironment.Revision.ToString() : string.Empty));
				streamWriter.WriteLine(num.ToString() + " images in '" + strImageListName + "'");
				streamWriter.WriteLine("Total size : " + num2.ToString() + " bytes.");
				streamWriter.WriteLine();
				streamWriter.WriteLine("*******Image keys start");
				streamWriter.WriteLine(text);
				streamWriter.WriteLine("*******Image keys end");
				streamWriter.WriteLine();
				streamWriter.WriteLine((DateTime.Now - now).ToString());
				streamWriter.WriteLine("--------------");
				streamWriter.WriteLine();
			}
		}

		[Conditional("DEBUG")]
		public static void WriteLine(object obj, DebugLevel level = DebugLevel.Deep, DebugOutputRestriction restriction = DebugOutputRestriction.No)
		{
			if (level >= DebugLevel.Normal && ((DebugOutputRestriction)4294967295U).HasFlag(restriction))
			{
				try
				{
				}
				catch
				{
				}
			}
		}

		[Conditional("DEBUG")]
		public static void WriteLine(object obj, DebugOutputRestriction restriction)
		{
		}

		[Conditional("DEBUG")]
		public static void WriteLine(object obj, string category, DebugLevel level = DebugLevel.Deep)
		{
			if (level >= DebugLevel.Normal)
			{
				try
				{
				}
				catch
				{
				}
			}
		}

		[Conditional("DEBUG")]
		public static void codePieces()
		{
			string text = "";
			foreach (string str in Directory.GetFiles("\\\\.\\pipe\\"))
			{
				text = text + str + "\n";
			}
			MessageBox.Show(text);
		}

		[Conditional("DEBUG")]
		public static void Assert(bool condition, string str = null)
		{
		}

		[Conditional("DEBUG")]
		public static void WriteStackTrace()
		{
			try
			{
				object obj = DebugUtil.objectLock;
				lock (obj)
				{
					string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\QTTabBarStackTrace.log";
					bool flag2 = File.Exists(path);
					using (StreamWriter streamWriter = new StreamWriter(path, true))
					{
						if (!flag2)
						{
							streamWriter.WriteLine("This file was created by QTTabBar for debugging. Sorry for inconvenients. You can delete this without any harm.");
							streamWriter.WriteLine("--------------");
							streamWriter.WriteLine();
						}
						streamWriter.WriteLine(DateTime.Now.ToString("yyyy'/'MM'/'dd' 'HH':'mm':'ss'.'ffff"));
						streamWriter.WriteLine("OS ver: " + Environment.OSVersion.Version.ToString());
						streamWriter.WriteLine("QT ver: " + QEnvironment.CurrentVersion.ToString() + ((QEnvironment.BetaRevision > 0) ? ("Beta " + QEnvironment.BetaRevision.ToString()) : "") + ((QEnvironment.Revision > 0) ? ("rev " + QEnvironment.Revision.ToString()) : string.Empty));
						streamWriter.WriteLine("Stacktrace starts :");
						streamWriter.WriteLine(Environment.StackTrace);
						streamWriter.WriteLine("Stacktrace ends.");
						streamWriter.WriteLine("--------------");
						streamWriter.WriteLine();
					}
					SystemSounds.Exclamation.Play();
				}
			}
			catch
			{
			}
		}

		static object objectLock = new object();

		const string LogFileName = "qttabbar_debug.txt";

		const DebugLevel CurrentDebugLevel = DebugLevel.Normal;

		const DebugOutputRestriction Restriction = DebugOutputRestriction.No;

		static long DebugCount;
	}
}
