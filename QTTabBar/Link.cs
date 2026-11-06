using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QTTabBarLib
{
	static class Link
	{
		public static void Create(string pathLink, string pathTarget, LinkType type = LinkType.SymbolicLink)
		{
			if (string.IsNullOrEmpty(pathLink) || string.IsNullOrEmpty(pathTarget))
			{
				throw new ArgumentException("Invalid arguments.");
			}
			if (File.Exists(pathLink) || Directory.Exists(pathLink))
			{
				throw new LinkException("Specified path already exists.");
			}
			pathLink = PathString.Unquote(pathLink);
			pathTarget = PathString.Unquote(pathTarget);
			string text;
			Link.ValidateLink(pathLink, pathTarget, type, out text, true);
			string arguments = string.Concat(new string[]
			{
				"/c mklink ",
				text,
				" \"",
				pathLink,
				"\" \"",
				pathTarget,
				"\""
			});
			Process.Start("cmd.exe", arguments);
		}

		static bool ValidateLink(string pathLink, string pathTarget, LinkType type, out string option, bool fThrow)
		{
			option = string.Empty;
			if (ReparsePoint.PathIsAllowed(pathLink))
			{
				if (type != LinkType.Junction)
				{
					if (type != LinkType.HardLink)
					{
						if (Directory.Exists(pathTarget))
						{
							option = "/d";
						}
					}
					else if (PathString.IsNetwork(pathTarget) || Directory.Exists(pathTarget) || !File.Exists(pathTarget))
					{
						if (fThrow)
						{
							throw new LinkException("Can't create a junction to a directory, file that does not exist, or in the network.");
						}
						return false;
					}
					else if (pathLink.Length < 3 || pathTarget.Length < 3 || !string.Equals(Directory.GetDirectoryRoot(pathLink), Directory.GetDirectoryRoot(pathTarget), StringComparison.OrdinalIgnoreCase))
					{
						if (fThrow)
						{
							throw new LinkException("Can't create a hard link between different volumes.");
						}
						return false;
					}
					else
					{
						option = "/h";
					}
				}
				else if (PathString.IsNetwork(pathTarget) || File.Exists(pathTarget))
				{
					if (fThrow)
					{
						throw new LinkException("Can't create a junction to a file, or in the network.");
					}
					return false;
				}
				else
				{
					option = "/j";
				}
				return true;
			}
			if (fThrow)
			{
				throw new LinkException("Path to link file must be on the NTFS.");
			}
			return false;
		}

		public static void CreateFromPath(string pathTarget, IWin32Window window, Point pntLocation)
		{
			CreateLinkForm createLinkForm = new CreateLinkForm(null, pathTarget);
			createLinkForm.OKClick += Link.Clf_OKClick;
			createLinkForm.PathValidating += Link.Clf_PathValidating;
			createLinkForm.OwnerHandle = window.Handle;
			if (pntLocation != Point.Empty)
			{
				createLinkForm.Location = WindowsFormsUtils.GetLocationFromOwnerRect(Screen.FromPoint(pntLocation).Bounds, createLinkForm.Size);
			}
			else if (window != null)
			{
				createLinkForm.Location = WindowsFormsUtils.GetLocationFromOwner(window, createLinkForm.Size);
			}
			createLinkForm.Show(window);
		}

		public static void CreateFromPath(string pathTarget, IWin32Window window)
		{
			Link.CreateFromPath(pathTarget, window, Point.Empty);
		}

		static void Clf_OKClick(object sender, EventArgs e)
		{
			CreateLinkForm createLinkForm = (CreateLinkForm)sender;
			Link.Create(createLinkForm.LinkPath, createLinkForm.TargetPath, createLinkForm.LinkType);
		}

		static void Clf_PathValidating(object sender, PathValidatingEventArg e)
		{
			string text;
			e.OK = Link.ValidateLink(e.LinkPath, e.TargetPath, e.LinkType, out text, false);
		}
	}
}
