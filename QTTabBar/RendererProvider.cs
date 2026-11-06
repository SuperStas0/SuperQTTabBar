using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	static class RendererProvider
	{
		public static event EventHandler RendererChanged;

		static RendererProvider()
		{
			RendererProvider.Initialize();
		}

		public static MenuRenderingMode Mode
		{
			get
			{
				int num = Config.Get(Scts.MenuRendererEx);
				if (num == 0)
				{
					return (MenuRenderingMode)Config.Get(Scts.MenuRenderer);
				}
				return num + MenuRenderingMode.Windows8;
			}
		}

		public static bool ModeCanBeDark
		{
			get
			{
				MenuRenderingMode mode = RendererProvider.Mode;
				return mode == MenuRenderingMode.Windows10 || mode == MenuRenderingMode.Windows11;
			}
		}

		public static bool Initialize()
		{
			bool flag = false;
			switch (RendererProvider.Mode)
			{
			case MenuRenderingMode.Windows7:
				if (RendererProvider.renderer == null || RendererProvider.previousRenderer != 0)
				{
					RendererProvider.renderer = new Win7MenuRenderer();
					RendererProvider.previousRenderer = 0;
					flag = true;
				}
				break;
			case MenuRenderingMode.WindowsXP:
				if (RendererProvider.renderer == null || RendererProvider.previousRenderer != 1)
				{
					RendererProvider.renderer = new XPMenuRenderer();
					RendererProvider.previousRenderer = 1;
					flag = true;
				}
				break;
			default:
				if (RendererProvider.renderer == null || RendererProvider.previousRenderer != 2)
				{
					RendererProvider.renderer = new DefaultMenuRenderer();
					RendererProvider.previousRenderer = 2;
					flag = true;
				}
				break;
			case MenuRenderingMode.Windows8:
				if (RendererProvider.renderer == null || RendererProvider.previousRenderer != 3)
				{
					RendererProvider.renderer = new Win8MenuRenderer();
					RendererProvider.previousRenderer = 3;
					flag = true;
				}
				break;
			case MenuRenderingMode.Windows10:
				if (RendererProvider.renderer == null || RendererProvider.previousRenderer != 4)
				{
					RendererProvider.renderer = new Win10MenuRenderer();
					RendererProvider.previousRenderer = 4;
					flag = true;
				}
				break;
			case MenuRenderingMode.Windows11:
				if (RendererProvider.renderer == null || RendererProvider.previousRenderer != 5)
				{
					RendererProvider.renderer = new Win11MenuRenderer();
					RendererProvider.previousRenderer = 5;
					flag = true;
				}
				break;
			}
			if (flag && RendererProvider.RendererChanged != null)
			{
				try
				{
					RendererProvider.RendererChanged(null, EventArgs.Empty);
				}
				catch
				{
				}
			}
			return flag;
		}

		public static ToolStripRenderer Renderer
		{
			get
			{
				return RendererProvider.renderer;
			}
		}

		public static bool RequiresCheckMargin
		{
			get
			{
				return RendererProvider.renderer is Win7MenuRenderer;
			}
		}

		public static bool VerticalPaddingRequired
		{
			get
			{
				return RendererProvider.renderer is Win11MenuRenderer;
			}
		}

		static ToolStripRenderer renderer;

		static int previousRenderer = -1;
	}
}
