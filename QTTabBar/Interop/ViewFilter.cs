using System;
using System.Linq;
using System.Media;
using System.Text.RegularExpressions;

namespace QTTabBarLib.Interop
{
	sealed class ViewFilter
	{
		public ViewFilter(ExplorerManager explorerManager)
		{
			this.explorerManager = explorerManager;
		}

		public void Filter(string str, TargetView targetView)
		{
			Regex regex = this.createRegex(str);
			if (regex != null)
			{
				Func<IShellFolder, IntPtr, bool> dlg = this.createDelegate(regex);
				if (targetView == TargetView.None || targetView == TargetView.Default)
				{
					this.explorerManager.View.Filter(dlg, str);
				}
				if (targetView == TargetView.None || targetView == TargetView.Second)
				{
					this.explorerManager.GetExtraViews(TargetView.Second).ForEach(delegate(ExtraView view)
					{
						view.Filter(dlg, str);
					});
				}
				if (targetView == TargetView.None || targetView == TargetView.Third)
				{
					this.explorerManager.GetExtraViews(TargetView.Third).ForEach(delegate(ExtraView view)
					{
						view.Filter(dlg, str);
					});
				}
			}
		}

		public static void Filter(ExplorerManager explorerManager, CustomViewBase view, string str)
		{
			ViewFilter viewFilter = new ViewFilter(explorerManager);
			Regex regex = viewFilter.createRegex(str);
			if (regex != null)
			{
				view.Filter(viewFilter.createDelegate(regex), str);
			}
		}

		public void Clear(bool fOnlyDefaultView)
		{
			this.explorerManager.View.ClearFilter();
			if (!fOnlyDefaultView)
			{
				this.explorerManager.GetExtraViews(TargetView.Second).ForEach(delegate(ExtraView view)
				{
					view.ClearFilter();
				});
				this.explorerManager.GetExtraViews(TargetView.Third).ForEach(delegate(ExtraView view)
				{
					view.ClearFilter();
				});
			}
		}

		public bool Filtered
		{
			get
			{
				if (this.explorerManager.View.Filtered)
				{
					return true;
				}
				if (this.explorerManager.GetExtraViews(TargetView.Second).Any((ExtraView view) => view.Filtered))
				{
					return true;
				}
				return this.explorerManager.GetExtraViews(TargetView.Third).Any((ExtraView view) => view.Filtered);
			}
		}

		Regex createRegex(string str)
		{
			if (str.StartsWith("/") && str.EndsWith("/"))
			{
				try
				{
					return new Regex(str.Substring(1, str.Length - 2), RegexOptions.IgnoreCase);
				}
				catch
				{
					SystemSounds.Asterisk.Play2();
					goto IL_8A;
				}
				goto IL_3F;
				IL_8A:
				return null;
			}
			IL_3F:
			Regex regex;
			if (this.explorerManager.PluginManager.IFilterQueryRegex(str, out regex) && regex != null)
			{
				return regex;
			}
			string text = Regex.Escape(str);
			text = ViewFilter.reAsterisc.Replace(text, ".*");
			text = ViewFilter.reQuestion.Replace(text, ".");
			return new Regex(text, RegexOptions.IgnoreCase);
		}

		Func<IShellFolder, IntPtr, bool> createDelegate(Regex re)
		{
			if (this.explorerManager.PluginManager.IFilterCoreAvailable)
			{
				return (IShellFolder sf, IntPtr pidl) => this.explorerManager.PluginManager.IFilterCoreIsMatch(sf, pidl, re);
			}
			return (IShellFolder sf, IntPtr pidl) => ViewFilter.displayNameIsMatch(sf, pidl, re);
		}

		static bool displayNameIsMatch(IShellFolder shellFolder, IntPtr pidl, Regex re)
		{
			if (pidl != IntPtr.Zero)
			{
				string displayName = ShellMethods.GetDisplayName(shellFolder, pidl, true);
				if (!string.IsNullOrEmpty(displayName))
				{
					return re.IsMatch(displayName);
				}
			}
			return false;
		}

		static Regex reAsterisc = new Regex("\\\\\\*");

		static Regex reQuestion = new Regex("\\\\\\?");

		ExplorerManager explorerManager;
	}
}
