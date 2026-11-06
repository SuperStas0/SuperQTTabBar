using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class FileOperationHelper
	{
		public static bool CopyFolderSkelton(string pathSource, string pathDestin, Win32Window ownerErrorDialog, bool fCopyAttributes = false)
		{
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(pathSource);
				DirectoryInfo directoryInfo2 = new DirectoryInfo(pathDestin);
				if (directoryInfo.Exists && directoryInfo2.Exists)
				{
					int num = 2;
					string text = directoryInfo.Name;
					while (Directory.Exists(Path.Combine(pathDestin, text)))
					{
						text = directoryInfo.Name + " (" + num++.ToString() + ")";
					}
					DirectoryInfo diDestinRoot = directoryInfo2.CreateSubdirectory(text);
					FileOperationHelper.copyFolderSkeltonCore(directoryInfo, directoryInfo, diDestinRoot, fCopyAttributes);
					return true;
				}
			}
			catch (Exception ex)
			{
				IntPtr hwndOwner = IntPtr.Zero;
				if (ownerErrorDialog != null)
				{
					hwndOwner = ownerErrorDialog.Handle;
				}
				MessageForm.Show(hwndOwner, StringResources.Dialogs.Error[17] + "\n\n" + ex.Message, StringResources.Dialogs.Error[0], MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			return false;
		}

		static void copyFolderSkeltonCore(DirectoryInfo diParent, DirectoryInfo diSourceRoot, DirectoryInfo diDestinRoot, bool fCopyAttributes)
		{
			foreach (DirectoryInfo directoryInfo in diParent.EnumerateDirectories())
			{
				FileOperationHelper.createCorrespondentFolder(directoryInfo, diSourceRoot, diDestinRoot, fCopyAttributes);
				FileOperationHelper.copyFolderSkeltonCore(directoryInfo, diSourceRoot, diDestinRoot, fCopyAttributes);
			}
		}

		static void createCorrespondentFolder(DirectoryInfo diSource, DirectoryInfo diSourceRoot, DirectoryInfo diDestinRoot, bool fCopyAttributes)
		{
			string text = diSourceRoot.FullName;
			string fullName = diSource.FullName;
			text = text.TrimEnd(new char[]
			{
				Path.DirectorySeparatorChar
			});
			if (fullName.Length <= text.Length)
			{
				return;
			}
			string text2 = fullName.Substring(text.Length + 1);
			if (text2.Length == 0)
			{
				return;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(diDestinRoot.FullName, text2));
			if (!directoryInfo.Exists)
			{
				directoryInfo = diDestinRoot.CreateSubdirectory(text2);
			}
			if (fCopyAttributes)
			{
				try
				{
					directoryInfo.LastWriteTime = diSource.LastWriteTime;
					directoryInfo.CreationTime = diSource.CreationTime;
					directoryInfo.Attributes = diSource.Attributes;
				}
				catch
				{
				}
			}
		}

		public static void WriteText(string path, string text, ScriptingTextFileModes mode = ScriptingTextFileModes.Default, Encoding encoding = null, int codePage = 0)
		{
			try
			{
				if (Directory.Exists(path))
				{
					throw new IOException("Directory exists by the name.");
				}
				FileInfo fileInfo = new FileInfo(path);
				if (fileInfo.Exists)
				{
					if (mode.HasFlag(ScriptingTextFileModes.EnsureNew))
					{
						throw new IOException("File exists but overwriting is not allowed.");
					}
					if (fileInfo.Attributes.HasFlag(FileAttributes.ReadOnly))
					{
						throw new IOException("The file has Read-Only attribute.");
					}
				}
				else if (mode.HasFlag(ScriptingTextFileModes.NoCreate))
				{
					throw new IOException("File doesn't exist but creating is not allowed.");
				}
				if (encoding == null)
				{
					if (codePage == 65001)
					{
						encoding = new UTF8Encoding(!mode.HasFlag(ScriptingTextFileModes.NoBOM));
					}
					else if (codePage == 0)
					{
						encoding = Encoding.UTF8;
					}
					else
					{
						encoding = Encoding.GetEncoding(codePage);
					}
				}
				using (StreamWriter streamWriter = new StreamWriter(path, !mode.HasFlag(ScriptingTextFileModes.Overwrite), encoding))
				{
					if (mode.HasFlag(ScriptingTextFileModes.SingleLine))
					{
						streamWriter.Write(text);
					}
					else
					{
						streamWriter.WriteLine(text);
					}
				}
			}
			catch (Exception ex)
			{
				if (!mode.HasFlag(ScriptingTextFileModes.Silent))
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		public static string CreateNewFileFromPath(string parentFolder, string path, bool fNoOverwrite, bool fThrowOnFailed)
		{
			if (!string.IsNullOrEmpty(parentFolder))
			{
				path = parentFolder + Path.DirectorySeparatorChar.ToString() + path;
			}
			if (!fNoOverwrite || !File.Exists(path))
			{
				string directoryName = Path.GetDirectoryName(path);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				using (File.Create(path))
				{
				}
				return path;
			}
			if (fThrowOnFailed)
			{
				throw new IOException("Overwriting is not allowed.");
			}
			return null;
		}

		public static bool RenameMultiple(string[] paths, string[] names, bool fPreserveExt, FileOperationCollision collision, IntPtr hwnd, FileOperationProgressSink progressSink = null)
		{
			var enumerable = names.Select(delegate(string name, int i)
			{
				if (i < paths.Length)
				{
					string ext = null;
					if (fPreserveExt)
					{
						ext = PathString.GetExtension(paths[i]);
					}
					return new
					{
						Path = paths[i],
						Name = FileOperationHelper.BuildName(name, ext, true)
					};
				}
				return null;
			});
			IFileOperation fileOperation = null;
			List<ShellItem> list = new List<ShellItem>();
			int dwCookie = 0;
			FileOperationProgressSink fileOperationProgressSink = null;
			if (progressSink == null)
			{
				fileOperationProgressSink = new FileOperationProgressSink(true);
				progressSink = fileOperationProgressSink;
			}
			using (fileOperationProgressSink)
			{
				try
				{
					fileOperation = ShellMethods.CreateFileOperation();
					fileOperation.SetOwnerWindow(hwnd);
					fileOperation.SetOperationFlags(FileRenamer.MakeOperationFlags(collision));
					fileOperation.Advise(progressSink, out dwCookie);
					int num = 0;
					foreach (var __f__AnonymousType in enumerable)
					{
						if (__f__AnonymousType != null && PathString.IsValidFileName(__f__AnonymousType.Name))
						{
							ShellItem shellItem = new ShellItem(__f__AnonymousType.Path);
							list.Add(shellItem);
							IShellItem comObject = shellItem.ComObject;
							if (comObject != null && MCR.SUCCEEDED(fileOperation.RenameItem(comObject, __f__AnonymousType.Name, null)))
							{
								num++;
								continue;
							}
						}
						progressSink.IncrementFailure();
					}
					if (num > 0)
					{
						fileOperation.PerformOperations();
						bool flag;
						fileOperation.GetAnyOperationsAborted(out flag);
						return !flag;
					}
				}
				finally
				{
					if (fileOperation != null)
					{
						fileOperation.Unadvise(dwCookie);
						Marshal.ReleaseComObject(fileOperation);
					}
					foreach (ShellItem shellItem2 in list)
					{
						shellItem2.Dispose();
					}
				}
			}
			return false;
		}

		public static bool RenameMultipleClipboard(string[] paths, bool fPreserveExt, FileOperationCollision collision, IntPtr hwnd)
		{
			try
			{
				string text = Clipboard.GetText();
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(new string[]
					{
						"\r\n"
					}, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length != 0)
					{
						return FileOperationHelper.RenameMultiple(paths, array, fPreserveExt, collision, hwnd, null);
					}
				}
			}
			catch
			{
			}
			return false;
		}

		public static string BuildName(string name, string ext, bool fRemoveOldExt = true)
		{
			if (ext == null)
			{
				return name;
			}
			if (fRemoveOldExt)
			{
				return PathString.GetFileNameWithoutExtension(name) + ext;
			}
			return name + ext;
		}

		public static long GetDirecotrySize(DirectoryInfo di)
		{
			return di.EnumerateFiles("*", SearchOption.AllDirectories).Sum((FileInfo fi) => fi.Length);
		}
	}
}
