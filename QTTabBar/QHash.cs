using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class QHash
	{
		public static byte[] ComputeHashForStream(Stream stream, HashAlgorithms hashType)
		{
			byte[] result;
			using (HashAlgorithm hashAlgorithm = QHash.CreateHashAlgorithm(hashType))
			{
				result = hashAlgorithm.ComputeHash(stream);
			}
			return result;
		}

		public static IList<Tuple<string, string>> GetForPathAndReportSyncRecursive(string pathDirectory, string strTitle, string strMessage, int algorithm, long showFormThreashold)
		{
			List<Tuple<string, string>> hashes = new List<Tuple<string, string>>();
			DirectoryInfo directoryInfo = new DirectoryInfo(pathDirectory);
			if (directoryInfo.Exists)
			{
				IntPtr intPtr = IntPtr.Zero;
				ReporterToMessageForm reporter = new ReporterToMessageForm(1, IntPtr.Zero);
				using (HashAlgorithm hashAlgorithm = QHash.CreateHashAlgorithm(algorithm))
				{
					try
					{
						long direcotrySize = FileOperationHelper.GetDirecotrySize(directoryInfo);
						if (direcotrySize > showFormThreashold)
						{
							intPtr = MessageForm.ShowReport((IntPtr)(-1), strTitle, strMessage, MessageBoxIcon.None);
						}
						if (intPtr != IntPtr.Zero)
						{
							IntPtr intPtr2 = Marshal.AllocCoTaskMem(8);
							Marshal.WriteInt64(intPtr2, direcotrySize);
							PInvoke.SendMessage(intPtr, 32773, intPtr2, IntPtr.Zero);
							Marshal.FreeCoTaskMem(intPtr2);
							reporter.SetHwnd(intPtr);
							Application.DoEvents();
						}
						directoryInfo.EnumerateFiles("*", SearchOption.AllDirectories).ForEach(delegate(FileInfo fi)
						{
							string forPathAndReportSyncRecursiveCore = QHash.getForPathAndReportSyncRecursiveCore(fi.FullName, hashAlgorithm, reporter);
							if (!string.IsNullOrEmpty(forPathAndReportSyncRecursiveCore))
							{
								hashes.Add(Tuple.Create<string, string>(fi.FullName, forPathAndReportSyncRecursiveCore));
							}
						});
					}
					catch (Exception)
					{
					}
					finally
					{
						if (intPtr != IntPtr.Zero)
						{
							PInvoke.SendMessage(intPtr, 32771, IntPtr.Zero, IntPtr.Zero);
						}
					}
				}
			}
			return hashes;
		}

		public static string GetForPathAndReportSync(string path, string strTitle, string strMessage, int algorithm, long showFormThreashold)
		{
			IntPtr intPtr = IntPtr.Zero;
			using (HashAlgorithm hashAlgorithm = QHash.CreateHashAlgorithm(algorithm))
			{
				try
				{
					using (InterruptableFileStream interruptableFileStream = new InterruptableFileStream(path, new Func<IFileReadReporter, bool>(QHash.reportCallback_GetForPathAndReportSync), new ReporterToMessageForm(1, IntPtr.Zero)))
					{
						if (interruptableFileStream.Length > showFormThreashold)
						{
							intPtr = MessageForm.ShowReport((IntPtr)(-1), strTitle, strMessage, MessageBoxIcon.None);
						}
						if (intPtr != IntPtr.Zero)
						{
							IntPtr intPtr2 = Marshal.AllocCoTaskMem(8);
							Marshal.WriteInt64(intPtr2, interruptableFileStream.Length);
							PInvoke.SendMessage(intPtr, 32773, intPtr2, IntPtr.Zero);
							Marshal.FreeCoTaskMem(intPtr2);
							((ReporterToMessageForm)interruptableFileStream.Reporter).SetHwnd(intPtr);
							Application.DoEvents();
						}
						return QHash.MakeHashStringFrom(hashAlgorithm.ComputeHash(interruptableFileStream));
					}
				}
				catch (Exception)
				{
				}
				finally
				{
					if (intPtr != IntPtr.Zero)
					{
						PInvoke.SendMessage(intPtr, 32771, IntPtr.Zero, IntPtr.Zero);
					}
				}
			}
			return string.Empty;
		}

		public static string GetForPathSync(string path, int nHashMode)
		{
			string result;
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				using (HashAlgorithm hashAlgorithm = QHash.CreateHashAlgorithm(nHashMode))
				{
					result = QHash.MakeHashStringFrom(hashAlgorithm.ComputeHash(fileStream));
				}
			}
			return result;
		}

		public static string GetForBytes(byte[] data, HashAlgorithms nHashMode)
		{
			string result;
			using (HashAlgorithm hashAlgorithm = QHash.CreateHashAlgorithm(nHashMode))
			{
				result = QHash.MakeHashStringFrom(hashAlgorithm.ComputeHash(data));
			}
			return result;
		}

		static string getForPathAndReportSyncRecursiveCore(string path, HashAlgorithm hashAlgorithm, ReporterToMessageForm reporter)
		{
			try
			{
				using (InterruptableFileStream interruptableFileStream = new InterruptableFileStream(path, new Func<IFileReadReporter, bool>(QHash.reportCallback_GetForPathAndReportSync), reporter))
				{
					return QHash.MakeHashStringFrom(hashAlgorithm.ComputeHash(interruptableFileStream));
				}
			}
			catch (Exception)
			{
			}
			return null;
		}

		static bool reportCallback_GetForPathAndReportSync(IFileReadReporter reporter)
		{
			reporter.Progress(1, 1);
			Application.DoEvents();
			return false;
		}

		static string CreateHashAlgorithmName(int index)
		{
			switch (index)
			{
			case 1:
				return "SHA-1";
			case 2:
				return "SHA-256";
			case 3:
				return "SHA-384";
			case 4:
				return "SHA-512";
			case 5:
				return "XXHash32";
			case 6:
				return "XXHash64";
			default:
				return "MD5";
			}
		}

		public static string MakeHashStringFrom(byte[] hash)
		{
			StringBuilder stringBuilder = new StringBuilder(hash.Length);
			for (int i = 0; i < hash.Length; i++)
			{
				stringBuilder.Append(hash[i].ToString("X2"));
			}
			return stringBuilder.ToString();
		}

		static HashAlgorithm CreateHashAlgorithm(int index)
		{
			switch (index)
			{
			case 1:
				return new SHA1CryptoServiceProvider();
			case 2:
				return new SHA256Managed();
			case 3:
				return new SHA384Managed();
			case 4:
				return new SHA512Managed();
			case 5:
				return new XXHash32();
			case 6:
				return new XXHash64();
			default:
				return new MD5CryptoServiceProvider();
			}
		}

		static HashAlgorithm CreateHashAlgorithm(HashAlgorithms algorithms)
		{
			switch (algorithms)
			{
			case HashAlgorithms.SHA1:
				return new SHA1CryptoServiceProvider();
			case HashAlgorithms.SHA256:
				return new SHA256Managed();
			case HashAlgorithms.SHA384:
				return new SHA384Managed();
			case HashAlgorithms.SHA512:
				return new SHA512Managed();
			case HashAlgorithms.XXHash32:
				return new XXHash32();
			case HashAlgorithms.XXHash64:
				return new XXHash64();
			default:
				return new MD5CryptoServiceProvider();
			}
		}

		public static List<string> BuildPathsRecursively(IEnumerable<string> paths)
		{
			List<string> list = new List<string>();
			if (paths != null)
			{
				foreach (string text in paths)
				{
					try
					{
						if (File.Exists(text))
						{
							list.Add(text);
						}
						else if (Directory.Exists(text))
						{
							foreach (string item in Directory.EnumerateFiles(text))
							{
								list.Add(item);
								if (PInvoke.GetAsyncKeyState(Keys.Escape) < 0)
								{
									SystemSounds.Hand.Play2();
									return null;
								}
							}
						}
					}
					catch
					{
					}
				}
				return list;
			}
			return list;
		}

		public static void GetForPath(IEnumerable<string> paths, IntPtr hwnd)
		{
			List<string> list = QHash.BuildPathsRecursively(paths);
			if (list != null)
			{
				long num = 0L;
				List<string> list2 = new List<string>();
				foreach (string text in list)
				{
					try
					{
						FileInfo fileInfo = new FileInfo(text);
						if (fileInfo.Exists)
						{
							num += fileInfo.Length;
							list2.Add(text);
						}
					}
					catch
					{
					}
				}
				if (list2.Count > 0)
				{
					Thread thread = new Thread(new ParameterizedThreadStart(QHash.getForPathAndReportCore));
					thread.SetApartmentState(ApartmentState.STA);
					thread.IsBackground = true;
					thread.Start(new object[]
					{
						list2,
						num,
						hwnd,
						MessageForm.ShowReport((IntPtr)(-1), string.Empty, string.Empty, MessageBoxIcon.Asterisk)
					});
				}
			}
		}

		static void getForPathAndReportCore(object o)
		{
			object[] array = (object[])o;
			List<string> list = (List<string>)array[0];
			long val = (long)array[1];
			IntPtr hwndParent = (IntPtr)array[2];
			IntPtr intPtr = (IntPtr)array[3];
			string text = string.Empty;
			bool flag = false;
			bool flag2 = list.Count > 1;
			using (HashAlgorithm hashAlgorithm = QHash.CreateHashAlgorithm(Config.Get(Scts.HashWindowHashType)))
			{
				IntPtr intPtr2 = Marshal.AllocCoTaskMem(8);
				Marshal.WriteInt64(intPtr2, val);
				PInvoke.SendMessage(intPtr, 32773, intPtr2, IntPtr.Zero);
				Marshal.FreeCoTaskMem(intPtr2);
				int num = 1;
				foreach (string path in list)
				{
					try
					{
						using (InterruptableFileStream interruptableFileStream = new InterruptableFileStream(path, new Func<IFileReadReporter, bool>(QHash.reportCallback_GetForPathAndReport), new ReporterToMessageForm(list.Count, hwndParent)))
						{
							((ReporterToMessageForm)interruptableFileStream.Reporter).SetHwnd(intPtr, num++, PathString.GetFileName(interruptableFileStream.Path));
							byte[] hash = hashAlgorithm.ComputeHash(interruptableFileStream);
							if (interruptableFileStream.IsAborted)
							{
								flag = true;
								PInvoke.PostMessage(intPtr, 32770, IntPtr.Zero, IntPtr.Zero);
								break;
							}
							string text2 = QHash.MakeHashStringFrom(hash);
							if (flag2)
							{
								if (text.Length > 0)
								{
									text += "\r\n";
								}
								text = text + interruptableFileStream.Path + "\t" + text2;
							}
							else
							{
								text = text2;
							}
						}
					}
					catch (Exception)
					{
					}
				}
				if (flag2)
				{
					text = QHash.CreateHashAlgorithmName(Config.Get(Scts.HashWindowHashType)) + "\r\n" + text;
				}
			}
			if (text.Length > 0 && !flag)
			{
				try
				{
					Clipboard.SetDataObject(text, true);
					PInvoke.PostMessage(intPtr, 32769, Marshal.StringToCoTaskMemUni(flag2 ? StringResources.Dialogs.FileHashComputer[3] : (text + "\r\n" + StringResources.Dialogs.FileHashComputer[3])), IntPtr.Zero);
					SystemSounds.Asterisk.Play2();
				}
				catch
				{
				}
			}
		}

		static bool reportCallback_GetForPathAndReport(IFileReadReporter reporter)
		{
			reporter.Progress(1, 0);
			ReporterToMessageForm reporterToMessageForm = (ReporterToMessageForm)reporter;
			return PInvoke.GetAsyncKeyState(Keys.Escape) < 0 || !PInvoke.IsWindow(reporterToMessageForm.hwndMF) || !PInvoke.IsWindow(reporterToMessageForm.hwndParent);
		}
	}
}
