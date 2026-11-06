using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Breadcrumbs;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	class BreadcrumbsAddressBar : DpiAwareUserControl
	{
		internal event EventHandler<BreadcrumbsEventArgs> Navigating;

		internal event EventHandler<BreadcrumbsEventArgs> MenuOpening;

		internal event EventHandler MenuClosing;

		internal event EventHandler<BreadcrumbsEventArgs> IconDragStart;

		internal event EventHandler<BreadcrumbsEventArgs> NodeClick;

		public BreadcrumbsAddressBar(bool fWindows7)
		{
			this.dimensions = new BreadcrumbsAddressBar.Dimensions();
			this.fWindows7 = fWindows7;
			this.InitializeComponent();
			this.ScaleBar(ExplorerManager.WindowScaling);
			this.InitializeComponentsAfterDesigner();
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			IShellFolder shellFolder;
			PInvoke.SHGetDesktopFolder(out shellFolder);
			this.ShellFolder = shellFolder;
			this.imageResource = new BreadcrumbsAddressBar.BreadcrumbsImagesManager();
			this.RefreshThemeColors();
		}

		public void Initialize(ItemIDList idl, string iconImageKey)
		{
			IntPtr intPtr = ShellMethods.CreateIDL(idl);
			if (intPtr != IntPtr.Zero)
			{
				if (this.PIDL != intPtr)
				{
					this.CurrentIDL = idl;
					base.Enabled = true;
					this.ClearNodes();
					this.InitializeState();
					this.PIDL = intPtr;
					this.IconKey = iconImageKey;
					this.Nodes = this.CreateNodes();
					if (this.Nodes.Count > 0)
					{
						this.fLastHasChild = this.Nodes[this.Nodes.Count - 1].HasChild;
						using (Graphics graphics = base.CreateGraphics())
						{
							for (int i = 0; i < this.Nodes.Count; i++)
							{
								if (this.Nodes.Count > 25)
								{
									this.Nodes[i].Text = this.Nodes[i].Text.Substring(0, 22) + "...";
								}
								Size size = TextRenderer.MeasureText(graphics, this.Nodes[i].Text, this.Font, new Size(1024, this.HEIGHT), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoClipping | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
								this.Nodes[i].Width = size.Width + 9;
							}
						}
					}
					this.ActivateThis(false);
					return;
				}
			}
			else
			{
				this.Clear();
			}
		}

		public void Clear()
		{
			this.IconKey = null;
			this.ClearNodes();
			this.textBoxAddress.Clear();
			this.ActivateThis(false);
			base.Enabled = false;
			this.PIDL = IntPtr.Zero;
		}

		void ClearNodes()
		{
			if (this.Nodes != null)
			{
				foreach (BreadcrumbsAddressBar.Node node in this.Nodes)
				{
					node.Dispose();
				}
				this.Nodes.Clear();
			}
		}

		void ScaleBar(float scaling)
		{
			this.WIDTH_ICONAREA = Graphic.ScaleBy(scaling, 22);
			this.WIDTH_SEPARATOR = Graphic.ScaleBy(scaling, 17);
			this.WIDTH_COMBOBOX = Graphic.ScaleBy(scaling, 20);
			this.WIDTH_REFRESH = Graphic.ScaleBy(scaling, this.fWindows7 ? 25 : 20);
			this.HEIGHT = Graphic.ScaleBy(scaling, this.fWindows7 ? 24 : 22);
			this.HEIGHT_TEXT = Graphic.ScaleBy(scaling, this.fWindows7 ? 22 : 20);
			this.NODETEXT_PADDING_TOP = Graphic.ScaleBy(scaling, 3);
			this.OFFSET_MENUXPOS = Graphic.ScaleBy(scaling, 17);
			this.dimensions.WIDTH_ICONAREA = this.WIDTH_ICONAREA;
			this.dimensions.WIDTH_SEPARATOR = this.WIDTH_SEPARATOR;
			this.dimensions.WIDTH_COMBOBOX = this.WIDTH_COMBOBOX;
			this.dimensions.WIDTH_REFRESH = this.WIDTH_REFRESH;
			this.Font = BreadcrumbsAddressBar.CreateDefaultFont();
			base.Height = Graphic.ScaleBy(scaling, QEnvironment.IsWindows7 ? 24 : 22);
			this.panelTextBoxes.Padding = new Padding(0, Graphic.ScaleBy(scaling, QEnvironment.IsWindows7 ? 2 : 3), 0, 0);
			if (this.CurrentIDL != null)
			{
				this.Initialize(this.CurrentIDL, this.IconKey);
				this.imageResource.Refresh();
			}
		}

		void InitializeComponentsAfterDesigner()
		{
			this.textBoxAddress.LostFocus += this.textBoxAddress_LostFocus;
			this.breadcrumbsComboBox.ItemHeight = this.HEIGHT_TEXT;
			this.breadcrumbsComboBox.Windows7 = this.fWindows7;
			this.breadcrumbsComboBox.LostFocus += this.breadcrumbsComboBox_LostFocus;
			if (BreadcrumbsAddressBar.contextMenuStringCache == null)
			{
				try
				{
					string[] array = StringResources.LoadMenuString(Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\explorerframe.dll", 272, 0);
					if (array != null && array.Length > 3)
					{
						BreadcrumbsAddressBar.contextMenuStringCache = new string[3];
						Array.Copy(array, BreadcrumbsAddressBar.contextMenuStringCache, 3);
					}
				}
				catch
				{
				}
				if (BreadcrumbsAddressBar.contextMenuStringCache == null)
				{
					BreadcrumbsAddressBar.contextMenuStringCache = new string[]
					{
						"&Copy address",
						"C&opy address as text",
						"&Edit address"
					};
				}
			}
			this.ContextMenuStrip = ContextMenuStripEx.Create(this.components, new ToolStripMenuItem[]
			{
				new ToolStripMenuItem(BreadcrumbsAddressBar.contextMenuStringCache[0]),
				new ToolStripMenuItem(BreadcrumbsAddressBar.contextMenuStringCache[1]),
				new ToolStripMenuItem(BreadcrumbsAddressBar.contextMenuStringCache[2])
			});
			this.ContextMenuStrip.ItemClicked += this.ContextMenuStrip_ItemClicked;
		}

		IList<BreadcrumbsAddressBar.Node> CreateNodes()
		{
			if (this.PIDL != IntPtr.Zero)
			{
				List<BreadcrumbsAddressBar.Node> list = new List<BreadcrumbsAddressBar.Node>();
				BreadcrumbsAddressBar.Node node = BreadcrumbsAddressBar.Node.FromPidl(this.PIDL, this.ShellFolder);
				node.IsBottom = true;
				while (!node.IsDesktop)
				{
					list.Add(node);
					node = BreadcrumbsAddressBar.GetParentNode(node, this.ShellFolder);
				}
				if (list.Count == 0 && node.IsDesktop)
				{
					list.Add(node);
				}
				list.Reverse();
				return list;
			}
			throw new Exception();
		}

		void InitializeState()
		{
			this.fButtonPressing = false;
			this.ActiveElement = BreadcrumbsAddressBar.Element.Empty;
			this.fAllLevelDisplayed = false;
			this.hoveredNodeIndex = -6;
			this.activeSeparatorIndex = -1;
			this.activeNodeIndex = -1;
			this.separatorClickCount = 0;
		}

		static BreadcrumbsAddressBar.Node GetParentNode(BreadcrumbsAddressBar.Node node, IShellFolder shellFolder)
		{
			if (node.PIDL == IntPtr.Zero)
			{
				throw new InvalidOperationException();
			}
			return BreadcrumbsAddressBar.Node.FromPidl(ShellMethods.GetParentIDL(node.PIDL), shellFolder);
		}

		BreadcrumbsAddressBar.HitTestInfo HitTest(Point pnt)
		{
			if (pnt.X < this.WIDTH_ICONAREA)
			{
				return new BreadcrumbsAddressBar.HitTestInfo(BreadcrumbsAddressBar.Element.Icon, 0);
			}
			if (this.WIDTH_ICONAREA <= pnt.X && pnt.X < this.WIDTH_ICONAREA + this.WIDTH_SEPARATOR)
			{
				return new BreadcrumbsAddressBar.HitTestInfo(BreadcrumbsAddressBar.Element.RootButton, 0);
			}
			if (base.Width - (this.WIDTH_COMBOBOX + this.WIDTH_REFRESH) <= pnt.X && pnt.X < base.Width - this.WIDTH_REFRESH)
			{
				return new BreadcrumbsAddressBar.HitTestInfo(BreadcrumbsAddressBar.Element.ComboBoxDropButton, 0);
			}
			if (base.Width - this.WIDTH_REFRESH <= pnt.X && pnt.X < base.Width)
			{
				return new BreadcrumbsAddressBar.HitTestInfo(BreadcrumbsAddressBar.Element.RefreshButton, 0);
			}
			if (this.Nodes != null)
			{
				for (int i = this.Nodes.Count - 1; i > -1; i--)
				{
					if (this.Nodes[i].X <= pnt.X && pnt.X < this.Nodes[i].X + this.Nodes[i].Width)
					{
						return new BreadcrumbsAddressBar.HitTestInfo(BreadcrumbsAddressBar.Element.Node, i);
					}
					if ((!this.Nodes[i].IsBottom || this.Nodes[i].HasChild) && this.Nodes[i].BuddySeparatorX <= pnt.X && pnt.X < this.Nodes[i].BuddySeparatorX + this.WIDTH_SEPARATOR)
					{
						return new BreadcrumbsAddressBar.HitTestInfo(BreadcrumbsAddressBar.Element.Separator, i);
					}
				}
			}
			return new BreadcrumbsAddressBar.HitTestInfo(BreadcrumbsAddressBar.Element.Empty, 0);
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IntPtr PIDL { get; set; }

		public string Path
		{
			get
			{
				string text;
				this.ShellFolder.GetDisplayNameOf(this.PIDL, SHGDNF.FORPARSING, out text);
				if (PathString.IsNamespace(text))
				{
					this.ShellFolder.GetDisplayNameOf(this.PIDL, SHGDNF.FORADDRESSBAR, out text);
				}
				return text ?? "(unknown path)";
			}
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ImageList ImageList { get; set; }

		string IconKey { get; set; }

		BreadcrumbsAddressBar.Element ActiveElement { get; set; }

		IList<BreadcrumbsAddressBar.Node> Nodes { get; set; }

		IShellFolder ShellFolder { get; set; }

		public bool Initialized
		{
			get
			{
				return this.PIDL != IntPtr.Zero;
			}
		}

		public bool Searching
		{
			get
			{
				return this.fNowSearching;
			}
			set
			{
				if (this.fNowSearching != value)
				{
					this.fNowSearching = value;
					base.Invalidate();
				}
			}
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			this.breadcrumbsComboBox.BreadcrumbsHandle = base.Handle;
			base.OnHandleCreated(e);
		}

		protected override void OnHandleDestroyed(EventArgs e)
		{
			this.breadcrumbsComboBox.BreadcrumbsHandle = IntPtr.Zero;
			base.OnHandleDestroyed(e);
		}

		protected override void OnLostFocus(EventArgs e)
		{
			this.fButtonPressing = false;
			this.ActiveElement = BreadcrumbsAddressBar.Element.Empty;
			this.activeSeparatorIndex = -1;
			this.activeNodeIndex = -1;
			this.CloseMenu();
			base.Invalidate();
			base.OnLostFocus(e);
		}

		protected override void OnMouseEnter(EventArgs e)
		{
			this.fMouseEnter = true;
			base.Invalidate();
			base.OnMouseEnter(e);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			if (!MenuUtility.InMenuMode)
			{
				this.ActiveElement = BreadcrumbsAddressBar.Element.Empty;
				this.activeSeparatorIndex = -1;
				this.activeNodeIndex = -1;
				this.hoveredNodeIndex = -6;
				this.fMouseEnter = false;
				this.fMouseDownOnIcon = false;
				this.pntMouseDownOnIcon = Point.Empty;
				base.Invalidate();
			}
			base.OnMouseLeave(e);
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (base.DesignMode)
			{
				base.OnMouseMove(e);
				return;
			}
			int num = this.activeNodeIndex;
			int num2 = this.activeSeparatorIndex;
			this.ActiveElement = BreadcrumbsAddressBar.Element.Empty;
			this.activeSeparatorIndex = -1;
			this.activeNodeIndex = -1;
			BreadcrumbsAddressBar.HitTestInfo hitTestInfo = this.HitTest(e.Location);
			switch (hitTestInfo.Element)
			{
			case BreadcrumbsAddressBar.Element.Empty:
				if (!this.fButtonPressing && (this.activeNodeIndex != num || this.activeSeparatorIndex != num2))
				{
					this.hoveredNodeIndex = -6;
					base.Invalidate();
				}
				break;
			case BreadcrumbsAddressBar.Element.Icon:
				this.OnMouseOverIcon(e);
				break;
			case BreadcrumbsAddressBar.Element.RootButton:
				this.OnMouseOverUpButton();
				break;
			case BreadcrumbsAddressBar.Element.Node:
				this.OnMouseOverNode(hitTestInfo.Index);
				break;
			case BreadcrumbsAddressBar.Element.Separator:
				this.OnMouseOverSeparator(hitTestInfo.Index);
				break;
			case BreadcrumbsAddressBar.Element.ComboBoxDropButton:
				this.OnMouseOverComboBoxButton();
				break;
			case BreadcrumbsAddressBar.Element.RefreshButton:
				this.OnMouseOverRefreshButton();
				break;
			}
			base.OnMouseMove(e);
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (base.DesignMode || this.Nodes == null)
			{
				this.fButtonPressing = false;
				base.OnMouseDown(e);
				return;
			}
			BreadcrumbsAddressBar.HitTestInfo hitTestInfo = this.HitTest(e.Location);
			if (this.textBoxAddress.Focused && hitTestInfo.Element != BreadcrumbsAddressBar.Element.ComboBoxDropButton)
			{
				this.fButtonPressing = false;
				base.OnMouseDown(e);
				return;
			}
			if (e.Button == MouseButtons.Right)
			{
				if (hitTestInfo.Element == BreadcrumbsAddressBar.Element.Icon)
				{
					this.fMouseDownOnIcon = true;
					this.pntMouseDownOnIcon = e.Location;
				}
				base.OnMouseDown(e);
				return;
			}
			if (this.fButtonPressing && this.activeNodeIndex == -1 && this.ActiveElement != BreadcrumbsAddressBar.Element.ComboBoxDropButton && this.ActiveElement != BreadcrumbsAddressBar.Element.RefreshButton)
			{
				if (this.ActiveElement != BreadcrumbsAddressBar.Element.RootButton && this.activeSeparatorIndex == -1)
				{
					this.ActivateTextBox();
				}
				if (this.activeSeparatorIndex != -1 || this.ActiveElement == BreadcrumbsAddressBar.Element.RootButton)
				{
					this.separatorClickCount = 3;
					this.fButtonPressing = false;
					this.CloseMenu();
				}
				base.Invalidate();
				base.OnMouseDown(e);
				return;
			}
			this.fButtonPressing = false;
			this.fMouseDownOnIcon = false;
			this.pntMouseDownOnIcon = Point.Empty;
			switch (hitTestInfo.Element)
			{
			case BreadcrumbsAddressBar.Element.Empty:
				this.ActivateTextBox();
				break;
			case BreadcrumbsAddressBar.Element.Icon:
				this.fMouseDownOnIcon = true;
				this.pntMouseDownOnIcon = e.Location;
				base.OnMouseDown(e);
				return;
			case BreadcrumbsAddressBar.Element.RootButton:
				this.fButtonPressing = true;
				this.separatorClickCount = 1;
				this.OnUpButtonClick();
				break;
			case BreadcrumbsAddressBar.Element.Node:
				if (this.Nodes.IsValidIndex(this.activeNodeIndex))
				{
					this.OnNodeClick(this.Nodes[this.activeNodeIndex], e.Button);
				}
				break;
			case BreadcrumbsAddressBar.Element.Separator:
				this.fButtonPressing = true;
				this.separatorClickCount = 1;
				if (this.Nodes.IsValidIndex(this.activeSeparatorIndex))
				{
					this.ShowMenuForNode(this.Nodes[this.activeSeparatorIndex]);
				}
				break;
			case BreadcrumbsAddressBar.Element.ComboBoxDropButton:
				this.fButtonPressing = false;
				this.OnComboBoxDropButtonClick();
				break;
			}
			base.Invalidate();
			base.OnMouseDown(e);
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (base.DesignMode)
			{
				base.OnMouseUp(e);
				return;
			}
			this.fMouseDownOnIcon = false;
			this.pntMouseDownOnIcon = Point.Empty;
			if (e.Button == MouseButtons.Right)
			{
				this.fButtonPressing = false;
			}
			else if (this.ActiveElement == BreadcrumbsAddressBar.Element.ComboBoxDropButton)
			{
				this.fButtonPressing = false;
			}
			else if (this.ActiveElement == BreadcrumbsAddressBar.Element.RefreshButton)
			{
				this.fButtonPressing = false;
				this.OnRefreshButtonClick();
				this.Searching = false;
				base.Invalidate();
			}
			else if (this.ActiveElement == BreadcrumbsAddressBar.Element.RootButton)
			{
				if (e.Button != MouseButtons.Right)
				{
					if (this.separatorClickCount == 2)
					{
						this.fButtonPressing = false;
						this.separatorClickCount = 0;
						this.CloseMenu();
					}
					else
					{
						this.separatorClickCount = 2;
					}
				}
			}
			else if (this.activeSeparatorIndex != -1)
			{
				if (this.separatorClickCount == 2)
				{
					this.fButtonPressing = false;
					this.separatorClickCount = 0;
					this.CloseMenu();
				}
				else
				{
					this.separatorClickCount = 2;
				}
			}
			else
			{
				base.Invalidate();
			}
			base.OnMouseUp(e);
		}

		protected override void OnMouseDoubleClick(MouseEventArgs e)
		{
			if (e.X < this.WIDTH_ICONAREA)
			{
				if (this.textBoxAddress.Focused)
				{
					this.OnComboBoxDropButtonClick();
				}
				else
				{
					this.ActivateTextBox();
				}
			}
			else
			{
				BreadcrumbsAddressBar.HitTestInfo hitTestInfo = this.HitTest(e.Location);
				if (hitTestInfo.Element == BreadcrumbsAddressBar.Element.Node)
				{
					BreadcrumbsAddressBar.Node node = this.Nodes[hitTestInfo.Index];
					if (node.IsBottom && this.Navigating != null)
					{
						this.Navigating(this, new BreadcrumbsEventArgs(BreadcrumbsEvent.Refresh, node.PIDL, null));
					}
				}
			}
			base.OnMouseDoubleClick(e);
		}

		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			if (e.KeyChar == '\u001b')
			{
				this.fButtonPressing = false;
				e.Handled = true;
				base.Invalidate();
			}
			else if (e.KeyChar == '\r')
			{
				this.NotifyEnterDown();
				e.Handled = true;
			}
			base.OnKeyPress(e);
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			Keys keyData = e.KeyData;
			if (keyData != Keys.Escape)
			{
				switch (keyData)
				{
				case Keys.Left:
					this.NotifyArrowKey(true);
					break;
				case Keys.Up:
					this.NotifyArrowUpDown(true);
					break;
				case Keys.Right:
					this.NotifyArrowKey(false);
					break;
				case Keys.Down:
					this.NotifyArrowUpDown(false);
					break;
				}
			}
			else if (!this.textBoxAddress.Focused && !this.panelTextBoxes.Visible)
			{
				this.NotifyEscPress();
			}
			base.OnKeyDown(e);
		}

		protected override void OnResize(EventArgs e)
		{
			this.fAllLevelDisplayed = false;
			base.OnResize(e);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			bool flag = Control.MouseButtons == MouseButtons.Left;
			bool fNodePressing = (flag || this.fButtonPressing) && this.separatorClickCount != 3;
			this.DrawBackGround(e.Graphics);
			this.DrawNodes(e.Graphics, fNodePressing);
			this.DrawButtons(e.Graphics, fNodePressing, flag);
		}

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 32 && MenuUtility.InMenuMode)
			{
				Point point = base.PointToClient(Control.MousePosition);
				this.OnMouseMove(new MouseEventArgs(Control.MouseButtons, 0, point.X, point.Y, 0));
			}
			base.WndProc(ref m);
		}

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				if (QEnvironment.RightToLeft)
				{
					createParams.ExStyle |= 4194304;
				}
				return createParams;
			}
		}

		void OnMouseOverNode(int index)
		{
			this.ActiveElement = BreadcrumbsAddressBar.Element.Node;
			this.activeNodeIndex = index;
			if (this.hoveredNodeIndex != index)
			{
				bool flag = (this.hoveredNodeIndex & 255) == index;
				this.hoveredNodeIndex = index;
				base.Invalidate();
				if (this.fButtonPressing)
				{
					if (this.fLastHasChild || index != this.Nodes.Count - 1)
					{
						if (!flag)
						{
							this.ShowMenuForNode(this.Nodes[index]);
							return;
						}
					}
					else
					{
						this.CloseMenu();
					}
				}
			}
		}

		void OnMouseOverSeparator(int index)
		{
			this.ActiveElement = BreadcrumbsAddressBar.Element.Separator;
			this.activeSeparatorIndex = index;
			if (this.hoveredNodeIndex != index + 65280)
			{
				bool flag = this.hoveredNodeIndex == index;
				this.hoveredNodeIndex = index + 65280;
				base.Invalidate();
				if (this.fButtonPressing && !flag)
				{
					this.ShowMenuForNode(this.Nodes[index]);
				}
			}
		}

		void OnMouseOverRefreshButton()
		{
			this.ActiveElement = BreadcrumbsAddressBar.Element.RefreshButton;
			if (this.hoveredNodeIndex != -4)
			{
				this.hoveredNodeIndex = -4;
				base.Invalidate();
			}
		}

		void OnMouseOverComboBoxButton()
		{
			this.ActiveElement = BreadcrumbsAddressBar.Element.ComboBoxDropButton;
			if (this.hoveredNodeIndex != -3)
			{
				this.hoveredNodeIndex = -3;
				base.Invalidate();
			}
		}

		void OnMouseOverUpButton()
		{
			this.ActiveElement = BreadcrumbsAddressBar.Element.RootButton;
			if (this.hoveredNodeIndex != -2)
			{
				this.hoveredNodeIndex = -2;
				base.Invalidate();
				if (this.fButtonPressing)
				{
					this.OnUpButtonClick();
				}
			}
		}

		void OnMouseOverIcon(MouseEventArgs e)
		{
			this.ActiveElement = BreadcrumbsAddressBar.Element.Icon;
			if (this.hoveredNodeIndex != -1)
			{
				this.hoveredNodeIndex = -1;
				base.Invalidate();
			}
			if (this.fMouseDownOnIcon && DragDropUtils.OutOfSystemDragSize(this.pntMouseDownOnIcon, e.Location, base.Scaling))
			{
				this.fMouseDownOnIcon = false;
				this.pntMouseDownOnIcon = Point.Empty;
				this.OnIconDragStart();
			}
		}

		void OnNodeClick(BreadcrumbsAddressBar.Node node, MouseButtons mouseButtons = MouseButtons.None)
		{
			if (mouseButtons != MouseButtons.None && this.NodeClick != null)
			{
				BreadcrumbsEventArgs e = new BreadcrumbsEventArgs(BreadcrumbsEvent.NodeClick, node.PIDL, null)
				{
					IsLastNode = (this.Nodes.IndexOf(node) == this.Nodes.Count - 1),
					Button = mouseButtons
				};
				this.NodeClick(this, e);
			}
		}

		void OnNodeActivate(BreadcrumbsAddressBar.Node node)
		{
			if (!node.IsBottom && this.Navigating != null)
			{
				this.Navigating(this, new BreadcrumbsEventArgs(BreadcrumbsEvent.Navigation, node.PIDL, null));
			}
		}

		void ShowMenuForNode(BreadcrumbsAddressBar.Node node)
		{
			if (this.MenuOpening != null)
			{
				IntPtr pidlChild = (this.activeSeparatorIndex < this.Nodes.Count - 1) ? this.Nodes[this.activeSeparatorIndex + 1].PIDL : IntPtr.Zero;
				Point pnt = base.PointToScreen(new Point(node.X + node.Width - this.OFFSET_MENUXPOS, base.Height));
				BreadcrumbsEventArgs e = new BreadcrumbsEventArgs(BreadcrumbsEvent.Menu, node.PIDL, pidlChild, pnt);
				this.MenuOpening(this, e);
			}
		}

		void CloseMenu()
		{
			if (this.MenuClosing != null)
			{
				this.MenuClosing(this, EventArgs.Empty);
			}
		}

		void OnUpButtonClick()
		{
			if (this.MenuOpening != null && this.Nodes.IsValidIndex(this.displayedLevel))
			{
				Point pnt = base.PointToScreen(new Point(this.WIDTH_ICONAREA - this.OFFSET_MENUXPOS, base.Height));
				this.MenuOpening(this, new BreadcrumbsEventArgs(BreadcrumbsEvent.RootMenu, this.Nodes[this.displayedLevel].PIDL, IntPtr.Zero, pnt));
			}
		}

		void OnComboBoxDropButtonClick()
		{
			if (!this.panelTextBoxes.Visible)
			{
				this.ActivateTextBox();
			}
			this.breadcrumbsComboBox.Enabled = true;
			this.RefreshComboBoxItems();
			this.breadcrumbsComboBox.ImageList = this.ImageList;
			this.breadcrumbsComboBox.DroppedDown = true;
		}

		void RefreshComboBoxItems()
		{
			try
			{
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\TypedPaths"))
				{
					if (registryKey != null)
					{
						this.breadcrumbsComboBox.BeginUpdate();
						this.breadcrumbsComboBox.Items.Clear();
						foreach (string name in registryKey.GetValueNames())
						{
							string text = registryKey.GetValue(name) as string;
							if (!string.IsNullOrEmpty(text))
							{
								this.breadcrumbsComboBox.Items.Add(text);
							}
						}
						this.breadcrumbsComboBox.EndUpdate();
					}
				}
			}
			catch (Exception)
			{
			}
		}

		void OnRefreshButtonClick()
		{
			if (this.Navigating != null)
			{
				if (this.Searching)
				{
					if (base.ActiveControl == this.textBoxAddress)
					{
						this.ActivateThis(true);
					}
					this.Navigating(this, new BreadcrumbsEventArgs(BreadcrumbsEvent.Stop, IntPtr.Zero, null));
					return;
				}
				if (base.ActiveControl == this.textBoxAddress)
				{
					this.ActivateThis(true);
					this.Navigating(this, new BreadcrumbsEventArgs(BreadcrumbsEvent.Navigation, IntPtr.Zero, this.textBoxAddress.Text));
					return;
				}
				this.Navigating(this, new BreadcrumbsEventArgs(BreadcrumbsEvent.Refresh, IntPtr.Zero, null));
			}
		}

		void OnIconDragStart()
		{
			if (this.IconDragStart != null)
			{
				this.IconDragStart(this, new BreadcrumbsEventArgs(BreadcrumbsEvent.DragStart, this.PIDL, null));
			}
		}

		void OnPathChanged(string path)
		{
			if (BreadcrumbsAddressBar.VerifyPath(path))
			{
				this.ActivateThis(false);
				if (this.Navigating != null)
				{
					this.Navigating(this, new BreadcrumbsEventArgs(BreadcrumbsEvent.Navigation, IntPtr.Zero, BreadcrumbsHelper.MakeBrowsablePath(path)));
					return;
				}
			}
			else
			{
				SystemSounds.Hand.Play();
			}
		}

		static bool VerifyPath(string path)
		{
			return !string.IsNullOrEmpty(path) && !path.StartsWith("http", StringComparison.OrdinalIgnoreCase) && !path.StartsWith("search", StringComparison.OrdinalIgnoreCase);
		}

		void ActivateTextBox()
		{
			this.fButtonPressing = false;
			this.textBoxAddress.Enabled = true;
			this.textBoxAddress.Text = this.Path;
			this.textBoxAddress.SelectionStart = 0;
			this.textBoxAddress.SelectionLength = this.textBoxAddress.Text.Length;
			this.panelTextBoxes.Size = new Size(base.Width - (this.WIDTH_ICONAREA + this.WIDTH_COMBOBOX + this.WIDTH_REFRESH + 3), this.HEIGHT_TEXT);
			this.panelTextBoxes.Location = new Point(this.WIDTH_ICONAREA + 3, (this.HEIGHT - this.HEIGHT_TEXT) / 2 + (QEnvironment.IsWindows10AndLater ? -1 : 0));
			this.panelTextBoxes.Visible = true;
			this.textBoxAddress.Focus();
			this.Refresh();
		}

		void ActivateThis(bool fFocus)
		{
			this.textBoxAddress.Enabled = false;
			this.panelTextBoxes.Visible = false;
			this.breadcrumbsComboBox.DroppedDown = false;
			this.breadcrumbsComboBox.Enabled = false;
			if (fFocus)
			{
				base.Focus();
			}
			this.Refresh();
		}

		void DrawBackGround(Graphics g)
		{
			bool focused = this.textBoxAddress.Focused;
			Rectangle rectangle = new Rectangle(0, 0, base.Width, base.Height);
			Graphic.FillRectangleRTL(g, QEnvironment.InNightMode ? ShellColors.Default : ((focused || this.fMouseEnter) ? SystemColors.Window : BreadcrumbsAddressBar.BreadcrumbsBackColor), rectangle, QEnvironment.RightToLeft);
			if (QEnvironment.RightToLeft)
			{
				rectangle = new Rectangle(1, 0, base.Width - 1, base.Height);
			}
			if (QEnvironment.InNightMode)
			{
				Graphic.DrawRectangleRTL(g, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width - 1, rectangle.Height - 1), SystemColors.GrayText, QEnvironment.RightToLeft);
			}
			else
			{
				Graphic.DrawImageWithSizingMargin(this.imageResource.GetBody(focused ? 3 : (this.fMouseEnter ? 1 : 0)), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.BodySizingMargin, rectangle);
			}
			if (this.ImageList != null && this.ImageList.Images.ContainsKey(this.IconKey))
			{
				bool flag = (this.ActiveElement == BreadcrumbsAddressBar.Element.RootButton && this.fButtonPressing) || focused;
				Size smallIconSize = Graphic.GetSmallIconSize(ExplorerManager.WindowScaling);
				Point location = Graphic.ScaleBy(ExplorerManager.WindowScaling, new Point(4, 3));
				if (flag)
				{
					location.Offset(1, 1);
				}
				if (QEnvironment.RightToLeft)
				{
					location.Offset(smallIconSize.Width, 0);
					g.DrawImage(this.ImageList.Images[this.IconKey], new Rectangle(location, new Size(-smallIconSize.Width, smallIconSize.Height)));
					return;
				}
				g.DrawImage(this.ImageList.Images[this.IconKey], new Rectangle(location, smallIconSize));
			}
		}

		void DrawNodes(Graphics g, bool fNodePressing)
		{
			if (this.Nodes != null && this.Nodes.Count > 0 && !this.textBoxAddress.Focused)
			{
				int i = base.Width - (this.WIDTH_ICONAREA + this.WIDTH_SEPARATOR + this.WIDTH_COMBOBOX + this.WIDTH_REFRESH) - 24;
				int num = this.Nodes.Count - 1;
				if (i >= this.Nodes[this.Nodes.Count - 1].Width)
				{
					int num2 = 0;
					while (i > num2)
					{
						if (i > num2 + this.WIDTH_SEPARATOR + this.Nodes[num].Width)
						{
							num2 += this.WIDTH_SEPARATOR + this.Nodes[num].Width;
							if (num == 0)
							{
								break;
							}
							num--;
						}
						else
						{
							if (num < this.Nodes.Count - 1)
							{
								num++;
								break;
							}
							break;
						}
					}
				}
				this.fAllLevelDisplayed = (num == 0);
				this.displayedLevel = num;
				int num3 = this.WIDTH_ICONAREA + this.WIDTH_SEPARATOR;
				for (int j = 0; j < num; j++)
				{
					this.Nodes[j].X = 0;
				}
				for (int k = num; k < this.Nodes.Count; k++)
				{
					Rectangle rectangle = new Rectangle(num3, this.NODETEXT_PADDING_TOP, this.Nodes[k].Width, this.HEIGHT_TEXT);
					Rectangle bounds = rectangle;
					if (k == this.activeNodeIndex)
					{
						if (this.fButtonPressing)
						{
							Graphic.DrawImageWithSizingMargin(this.imageResource.GetPart(2), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.PartSizingMargin, new Rectangle(num3, 0, rectangle.Width, this.NodeHeight));
							bounds.X++;
							bounds.Y++;
						}
						else
						{
							Graphic.DrawImageWithSizingMargin(this.imageResource.GetPart(1), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.PartSizingMargin, new Rectangle(num3, 0, rectangle.Width, this.NodeHeight));
						}
					}
					else if (k == this.activeSeparatorIndex)
					{
						if (fNodePressing)
						{
							Graphic.DrawImageWithSizingMargin(this.imageResource.GetPart(5), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.PartSizingMargin, new Rectangle(num3, 0, rectangle.Width, this.NodeHeight));
							bounds.X++;
							bounds.Y++;
						}
						else
						{
							Graphic.DrawImageWithSizingMargin(this.imageResource.GetPart(7), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.PartSizingMargin, new Rectangle(num3, 0, rectangle.Width, this.NodeHeight));
						}
					}
					TextRenderer.DrawText(g, this.Nodes[k].Text, this.Font, bounds, this.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoClipping | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
					this.Nodes[k].X = num3;
					num3 += rectangle.Width;
					if (this.fLastHasChild || k != this.Nodes.Count - 1)
					{
						Rectangle rectangle2 = new Rectangle(num3, 0, this.WIDTH_SEPARATOR, this.NodeHeight);
						if (k == this.activeNodeIndex)
						{
							Graphic.DrawImageWithSizingMargin(this.imageResource.GetPartEdged(this.fButtonPressing ? 2 : 1), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.PartEdgedSizingMargin, rectangle2);
							Graphic.DrawImage(this.imageResource.GetArrow(this.fButtonPressing ? 2 : 1), g, rectangle2);
						}
						else if (k == this.activeSeparatorIndex)
						{
							Graphic.DrawImageWithSizingMargin(this.imageResource.GetPartEdged(fNodePressing ? 2 : 1), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.PartEdgedSizingMargin, rectangle2);
							Graphic.DrawImage(this.imageResource.GetArrow(fNodePressing ? 2 : 1), g, rectangle2);
						}
						else
						{
							Graphic.DrawImage(this.imageResource.GetArrow(0), g, rectangle2);
						}
						num3 += this.WIDTH_SEPARATOR;
					}
				}
			}
		}

		void DrawButtons(Graphics g, bool fNodePressing, bool fLButtonDown)
		{
			if (base.Enabled && !this.textBoxAddress.Focused)
			{
				Rectangle rectangle = new Rectangle(this.WIDTH_ICONAREA, 0, this.WIDTH_SEPARATOR, this.NodeHeight);
				int index = (this.ActiveElement == BreadcrumbsAddressBar.Element.RootButton) ? (fNodePressing ? 2 : 1) : 0;
				if (this.fAllLevelDisplayed)
				{
					Graphic.DrawImageWithSizingMargin(this.imageResource.GetPartEdged(index), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.PartEdgedSizingMargin, rectangle);
					Graphic.DrawImage(this.imageResource.GetArrow(index), g, rectangle);
				}
				else
				{
					Graphic.DrawImageWithSizingMargin(this.imageResource.GetPartEdged(index), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.PartEdgedSizingMargin, rectangle);
					Graphic.DrawImage(this.imageResource.GetUpButton(index), g, rectangle);
				}
			}
			Bitmap button = this.imageResource.GetButton(3);
			Rectangle rctTarget = new Rectangle(base.Width - (button.Width + this.WIDTH_REFRESH - 1), 0, button.Width, base.Height);
			if (this.breadcrumbsComboBox.DroppedDown)
			{
				Rectangle rctDestination = new Rectangle(base.Width - (this.WIDTH_SEPARATOR + this.WIDTH_REFRESH), 0, this.WIDTH_SEPARATOR, this.NodeHeight);
				Graphic.DrawImageWithSizingMargin(this.imageResource.GetPartEdged(2), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.PartEdgedSizingMargin, rctDestination);
				rctTarget.X += this.WIDTH_COMBOBOX - this.WIDTH_SEPARATOR - 1;
			}
			else
			{
				Rectangle rctDestination2 = new Rectangle(base.Width - (this.WIDTH_COMBOBOX + this.WIDTH_REFRESH), 0, this.WIDTH_COMBOBOX, this.NodeHeight);
				Graphic.DrawImageWithSizingMargin(this.imageResource.GetPartEdged((this.ActiveElement == BreadcrumbsAddressBar.Element.ComboBoxDropButton) ? 1 : 0), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.PartEdgedSizingMargin, rctDestination2);
			}
			if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.OS != OperatingSystem.Windows7)
			{
				rctTarget.Offset(-4, 0);
			}
			Graphic.DrawImage(button, g, rctTarget);
			Rectangle rctDestination3 = new Rectangle(base.Width - this.WIDTH_REFRESH - 1, 0, this.WIDTH_REFRESH, base.Height);
			Rectangle rctTarget2 = new Rectangle(base.Width - this.WIDTH_REFRESH - 1, 0, this.WIDTH_REFRESH, base.Height);
			int num = (this.ActiveElement == BreadcrumbsAddressBar.Element.RefreshButton) ? (fLButtonDown ? 2 : 1) : 0;
			if (this.Searching)
			{
				Graphic.DrawImageWithSizingMargin(this.imageResource.GetRefresh(num), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.RefreshSizingMargin, rctDestination3);
				Graphic.DrawImage(this.imageResource.GetButton(1), g, rctTarget2);
				return;
			}
			if (this.fTextBoxUserEdited)
			{
				Graphic.DrawImageWithSizingMargin(this.imageResource.GetRefresh(num), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.RefreshSizingMargin, rctDestination3);
				Graphic.DrawImage(this.imageResource.GetButton(0), g, rctTarget2);
				return;
			}
			Graphic.DrawImageWithSizingMargin(this.imageResource.GetRefresh(num), g, BreadcrumbsAddressBar.BreadcrumbsImagesManager.RefreshSizingMargin, rctDestination3);
			if (num == 2)
			{
				rctTarget2.Offset(1, 1);
			}
			Graphic.DrawImage(this.imageResource.GetButton(2), g, rctTarget2);
		}

		int NodeHeight
		{
			get
			{
				return base.Height - 1;
			}
		}

		static Font CreateDefaultFont()
		{
			try
			{
				if (QEnvironment.IsWindows10AndLater)
				{
					using (Font iconTitleFont = SystemFonts.IconTitleFont)
					{
						return new Font(iconTitleFont.Name, Graphic.GetFontPixelSize(iconTitleFont.SizeInPoints, ExplorerManager.WindowScaling), iconTitleFont.Style, GraphicsUnit.Pixel);
					}
				}
				string text = StringResources.LoadIndirectString("@" + Environment.GetFolderPath(Environment.SpecialFolder.Resources) + "\\Themes\\Aero\\aero.msstyles,-501", null, true);
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(new char[]
					{
						','
					});
					if (array.Length > 1)
					{
						try
						{
							using (Font iconTitleFont2 = SystemFonts.IconTitleFont)
							{
								return new Font(array[0], iconTitleFont2.SizeInPoints);
							}
						}
						catch
						{
						}
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return Graphic.CreateDefaultFont();
		}

		public void NotifyEscPress()
		{
			this.fButtonPressing = false;
			this.separatorClickCount = 3;
			base.Invalidate();
		}

		public void NotifyArrowKey(Keys key)
		{
			switch (key)
			{
			case Keys.Left:
				this.NotifyArrowKey(true);
				return;
			case Keys.Up:
				this.NotifyArrowUpDown(true);
				return;
			case Keys.Right:
				this.NotifyArrowKey(false);
				return;
			case Keys.Down:
				this.NotifyArrowUpDown(false);
				return;
			default:
				return;
			}
		}

		void NotifyArrowKey(bool fLeft)
		{
			if (this.MenuClosing != null)
			{
				this.MenuClosing(this, EventArgs.Empty);
			}
			if (this.ActiveElement == BreadcrumbsAddressBar.Element.RootButton)
			{
				if (fLeft)
				{
					this.activeNodeIndex = this.Nodes.Count - 1;
				}
				else
				{
					this.activeNodeIndex = this.displayedLevel;
				}
				this.ActiveElement = BreadcrumbsAddressBar.Element.Node;
			}
			else if (this.activeNodeIndex != -1)
			{
				if (fLeft)
				{
					if (this.activeNodeIndex > this.displayedLevel)
					{
						this.activeNodeIndex--;
					}
					else
					{
						this.activeSeparatorIndex = -1;
						this.activeNodeIndex = -1;
						this.ActiveElement = BreadcrumbsAddressBar.Element.RootButton;
					}
				}
				else if (this.activeNodeIndex < this.Nodes.Count - 1)
				{
					this.activeNodeIndex++;
				}
				else
				{
					this.activeSeparatorIndex = -1;
					this.activeNodeIndex = -1;
					this.ActiveElement = BreadcrumbsAddressBar.Element.RootButton;
				}
			}
			else if (fLeft)
			{
				this.activeNodeIndex = this.Nodes.Count - 1;
			}
			else
			{
				this.activeNodeIndex = this.displayedLevel;
			}
			if (this.fButtonPressing)
			{
				this.NotifyArrowUpDown(false);
			}
			base.Invalidate();
		}

		void NotifyArrowUpDown(bool fUp)
		{
			int num = (this.activeNodeIndex != -1) ? this.activeNodeIndex : ((this.activeSeparatorIndex != -1) ? this.activeSeparatorIndex : -1);
			if (num != -1)
			{
				this.fButtonPressing = true;
				this.separatorClickCount = 2;
				base.Invalidate();
				this.ShowMenuForNode(this.Nodes[num]);
				return;
			}
			if (this.ActiveElement == BreadcrumbsAddressBar.Element.RootButton)
			{
				this.fButtonPressing = true;
				this.separatorClickCount = 2;
				base.Invalidate();
				this.OnUpButtonClick();
			}
		}

		public void NotifyEnterDown()
		{
			if (this.activeSeparatorIndex != -1 || this.activeNodeIndex != -1)
			{
				if (this.activeNodeIndex == -1)
				{
					this.activeNodeIndex = this.activeSeparatorIndex;
				}
				this.activeSeparatorIndex = -1;
				this.OnNodeActivate(this.Nodes[this.activeNodeIndex]);
			}
		}

		public void FocusTextBox()
		{
			base.Focus();
			this.ActivateTextBox();
		}

		public bool TextboxFocused
		{
			get
			{
				return this.textBoxAddress.Focused;
			}
		}

		public void OnUIActivateIO()
		{
			this.ActivateThis(true);
			this.activeSeparatorIndex = -1;
			this.activeNodeIndex = -1;
			this.ActiveElement = BreadcrumbsAddressBar.Element.RootButton;
			base.Invalidate();
		}

		public void RefreshThemeColors()
		{
			BreadcrumbsAddressBar.BreadcrumbsBackColor = (this.fWindows7 ? Color.FromArgb(240, 247, 254) : (QEnvironment.InNightMode ? ShellColors.Default : SystemColors.Window));
			if (QEnvironment.InNightMode)
			{
				this.ForeColor = ShellColors.Text;
				this.textBoxAddress.BackColor = ShellColors.Default;
				this.textBoxAddress.ForeColor = ShellColors.Text;
				this.breadcrumbsComboBox.BackColor = ShellColors.Default;
				this.breadcrumbsComboBox.ForeColor = ShellColors.Text;
				return;
			}
			this.ForeColor = SystemColors.WindowText;
			this.textBoxAddress.BackColor = SystemColors.Window;
			this.textBoxAddress.ForeColor = SystemColors.WindowText;
			this.breadcrumbsComboBox.BackColor = SystemColors.Window;
			this.breadcrumbsComboBox.ForeColor = SystemColors.WindowText;
		}

		void textBoxAddress_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				if (this.breadcrumbsComboBox.DroppedDown)
				{
					this.breadcrumbsComboBox.DroppedDown = false;
					this.panelTextBoxes.Visible = true;
					this.textBoxAddress.Focus();
				}
				else
				{
					this.ActivateThis(true);
				}
				e.Handled = true;
				return;
			}
			if (e.KeyCode == Keys.Return)
			{
				if (this.breadcrumbsComboBox.DroppedDown)
				{
					if (this.breadcrumbsComboBox.SelectedIndex != -1)
					{
						this.OnPathChanged(this.breadcrumbsComboBox.Items[this.breadcrumbsComboBox.SelectedIndex].ToString());
					}
				}
				else
				{
					this.OnPathChanged(this.textBoxAddress.Text);
				}
				e.Handled = true;
				return;
			}
			if (e.KeyCode != Keys.Down && e.KeyCode != Keys.Up)
			{
				if (!this.fTextBoxUserEdited)
				{
					this.fTextBoxUserEdited = true;
					base.Invalidate();
				}
				return;
			}
			if (this.breadcrumbsComboBox.DroppedDown)
			{
				if (this.breadcrumbsComboBox.Items.Count > 0)
				{
					this.fNowComboBoxSelectionChangingByKey = true;
					this.breadcrumbsComboBox.SelectItem(e.KeyCode == Keys.Down);
					this.fNowComboBoxSelectionChangingByKey = false;
					this.textBoxAddress.Text = this.breadcrumbsComboBox.SelectedItem.ToString();
					this.textBoxAddress.SelectionStart = 0;
					this.textBoxAddress.SelectionLength = this.textBoxAddress.Text.Length;
				}
				e.Handled = true;
				return;
			}
			this.breadcrumbsComboBox.Enabled = true;
			this.breadcrumbsComboBox.DroppedDown = true;
		}

		void textBoxAddress_LostFocus(object sender, EventArgs e)
		{
			if (!this.breadcrumbsComboBox.ContainsFocus)
			{
				if (this.fTextBoxUserEdited)
				{
					this.fTextBoxUserEdited = false;
					base.Invalidate();
				}
				this.ActivateThis(false);
			}
		}

		void breadcrumbsComboBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.fNowComboBoxSelectionChangingByKey && this.breadcrumbsComboBox.SelectedIndex != -1)
			{
				this.OnPathChanged(this.breadcrumbsComboBox.Items[this.breadcrumbsComboBox.SelectedIndex].ToString());
			}
		}

		void breadcrumbsComboBox_Enter(object sender, EventArgs e)
		{
			this.fButtonPressing = false;
		}

		void breadcrumbsComboBox_LostFocus(object sender, EventArgs e)
		{
			this.ActivateThis(false);
		}

		void breadcrumbsComboBox_DropDownClosed(object sender, EventArgs e)
		{
			base.Invalidate();
			this.breadcrumbsComboBox.Enabled = false;
		}

		void ContextMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			switch (this.ContextMenuStrip.Items.IndexOf(e.ClickedItem))
			{
			case 0:
				using (ShellItem shellItem = new ShellItem(this.PIDL, false))
				{
					using (ShellItem parent = shellItem.Parent)
					{
						ShellMethods.SetClipboardFileDropPaths(parent, shellItem.LastPIDL.AsArray<IntPtr>(), false, base.Handle, true);
						return;
					}
				}
				break;
			case 1:
				break;
			case 2:
				this.ActivateTextBox();
				return;
			default:
				return;
			}
			ShellMethods.SetStringClipboard(this.Path, false);
		}

		protected override void OnDpiChanged(int oldDpi, int newDpi)
		{
			if (oldDpi != newDpi)
			{
				this.ScaleBar((float)newDpi / 96f);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			this.ImageList = null;
			this.Font = null;
			this.ClearNodes();
			if (this.ShellFolder != null)
			{
				Marshal.ReleaseComObject(this.ShellFolder);
				this.ShellFolder = null;
			}
			if (this.imageResource != null)
			{
				this.imageResource.Dispose();
				this.imageResource = null;
			}
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			this.components = new Container();
			this.panelTextBoxes = new Panel();
			this.textBoxAddress = new TextBox();
			this.breadcrumbsComboBox = new BreadcrumbsAddressBar.BreadcrumbsComboBox(this.dimensions);
			this.panelTextBoxes.SuspendLayout();
			base.SuspendLayout();
			this.panelTextBoxes.BackColor = Color.Transparent;
			this.panelTextBoxes.Controls.Add(this.textBoxAddress);
			this.panelTextBoxes.Controls.Add(this.breadcrumbsComboBox);
			this.panelTextBoxes.Location = new Point(24, 1);
			this.panelTextBoxes.Name = "panelTextBoxes";
			this.panelTextBoxes.Padding = new Padding(0, 0, 0, 0);
			this.panelTextBoxes.Size = new Size(61, 22);
			this.panelTextBoxes.TabIndex = 0;
			this.panelTextBoxes.Visible = false;
			this.textBoxAddress.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.textBoxAddress.AutoCompleteSource = AutoCompleteSource.FileSystem;
			this.textBoxAddress.BorderStyle = BorderStyle.None;
			this.textBoxAddress.Dock = DockStyle.Fill;
			this.textBoxAddress.Enabled = false;
			this.textBoxAddress.Location = new Point(0, 3);
			this.textBoxAddress.Margin = new Padding(0);
			this.textBoxAddress.Name = "textBoxAddress";
			this.textBoxAddress.Size = new Size(61, 16);
			this.textBoxAddress.TabIndex = 0;
			this.textBoxAddress.KeyDown += this.textBoxAddress_KeyDown;
			this.breadcrumbsComboBox.DrawMode = DrawMode.OwnerDrawFixed;
			this.breadcrumbsComboBox.ItemHeight = 16;
			this.breadcrumbsComboBox.Location = new Point(0, 2);
			this.breadcrumbsComboBox.Name = "breadcrumbsComboBox";
			this.breadcrumbsComboBox.Size = new Size(16, 22);
			this.breadcrumbsComboBox.TabIndex = 1;
			this.breadcrumbsComboBox.TabStop = false;
			this.breadcrumbsComboBox.Visible = false;
			this.breadcrumbsComboBox.SelectedIndexChanged += this.breadcrumbsComboBox_SelectedIndexChanged;
			this.breadcrumbsComboBox.DropDownClosed += this.breadcrumbsComboBox_DropDownClosed;
			this.breadcrumbsComboBox.Enter += this.breadcrumbsComboBox_Enter;
			base.Controls.Add(this.panelTextBoxes);
			base.Name = "BreadcrumbsAddressBar";
			base.Size = new Size(128, 24);
			this.Text = "BreadcrumbsAddressBar";
			this.panelTextBoxes.ResumeLayout(false);
			this.panelTextBoxes.PerformLayout();
			base.ResumeLayout(false);
		}

		BreadcrumbsAddressBar.BreadcrumbsImagesManager imageResource;

		readonly bool fWindows7;

		bool fMouseEnter;

		bool fNowComboBoxSelectionChangingByKey;

		bool fMouseDownOnIcon;

		Point pntMouseDownOnIcon;

		bool fButtonPressing;

		bool fAllLevelDisplayed;

		bool fTextBoxUserEdited;

		bool fLastHasChild;

		bool fNowSearching;

		int activeNodeIndex = -1;

		int activeSeparatorIndex = -1;

		int hoveredNodeIndex = -6;

		int displayedLevel;

		int separatorClickCount;

		const int MAX_TEXT_LEN = 25;

		const int PANELPADDING_TOP = 2;

		const int PANELPADDING_TOP_10 = 3;

		const TextFormatFlags TEXTFORMATFLAGS = TextFormatFlags.HorizontalCenter | TextFormatFlags.NoClipping | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

		int WIDTH_ICONAREA;

		int WIDTH_SEPARATOR;

		int WIDTH_COMBOBOX;

		int WIDTH_REFRESH;

		int HEIGHT;

		int HEIGHT_TEXT;

		int NODETEXT_PADDING_TOP;

		int OFFSET_MENUXPOS;

		BreadcrumbsAddressBar.Dimensions dimensions;

		const int INDEX_ICON = -1;

		const int INDEX_UPBUTTON = -2;

		const int INDEX_COMBOBTN = -3;

		const int INDEX_REFRESH = -4;

		const int INDEX_NONE = -6;

		static Color BreadcrumbsBackColor;

		static string[] contextMenuStringCache;

		ItemIDList CurrentIDL;

		IContainer components;

		BreadcrumbsAddressBar.BreadcrumbsComboBox breadcrumbsComboBox;

		Panel panelTextBoxes;

		TextBox textBoxAddress;

		sealed class Node : IDisposable
		{
			public Node(IntPtr pidl, string text)
			{
				this.PIDL = pidl;
				this.Text = text;
				this.IsDesktop = (PInvoke.ILGetSize(pidl) == 2);
			}

			~Node()
			{
				this.Dispose(false);
			}

			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			void Dispose(bool disposing)
			{
				if (!this.disposed)
				{
					this.disposed = true;
					if (this.PIDL != IntPtr.Zero)
					{
						PInvoke.CoTaskMemFree(this.PIDL);
						this.PIDL = IntPtr.Zero;
					}
				}
			}

			public IntPtr PIDL { get; set; }

			public string Text { get; set; }

			public int X { get; set; }

			public int Width { get; set; }

			public int BuddySeparatorX
			{
				get
				{
					return this.X + this.Width - 1;
				}
			}

			public bool IsBottom { get; set; }

			public bool HasChild
			{
				get
				{
					return true;
				}
			}

			public bool IsDesktop { get; set; }

			public static BreadcrumbsAddressBar.Node FromPidl(IntPtr pidl, IShellFolder sf)
			{
				string text;
				sf.GetDisplayNameOf(pidl, SHGDNF.NORMAL, out text);
				return new BreadcrumbsAddressBar.Node(pidl, text ?? string.Empty);
			}

			bool disposed;
		}

		sealed class HitTestInfo
		{
			public HitTestInfo(BreadcrumbsAddressBar.Element element, int index = 0)
			{
				this.Element = element;
				this.Index = index;
			}

			public BreadcrumbsAddressBar.Element Element { get; set; }

			public int Index { get; set; }
		}

		enum Element
		{
			Empty,
			Icon,
			RootButton,
			Node,
			Separator,
			ComboBoxDropButton,
			RefreshButton
		}

		sealed class BreadcrumbsComboBox : ComboBox
		{
			public BreadcrumbsComboBox(BreadcrumbsAddressBar.Dimensions dimensions)
			{
				this.dimensions = dimensions;
				base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
				base.DrawMode = DrawMode.OwnerDrawFixed;
				base.TabStop = false;
			}

			protected override void OnDrawItem(DrawItemEventArgs e)
			{
				if (e.Index != -1)
				{
					e.DrawBackground();
					string text = base.Items[e.Index].ToString();
					if (this.ImageList != null)
					{
						string key = Graphic.GetImageKey(text, null, null, null, this.ImageList, false);
						if (!this.ImageList.Images.ContainsKey(key))
						{
							key = "folder";
						}
						Size smallIconSize = Graphic.GetSmallIconSize(this.GetParentScaling());
						e.Graphics.DrawImage(this.ImageList.Images[key], QEnvironment.RightToLeft ? new Rectangle(new Point(e.Bounds.Width - smallIconSize.Width - 3, e.Bounds.Y + 3), smallIconSize) : new Rectangle(new Point(3, e.Bounds.Y + 3), smallIconSize));
					}
					using (SolidBrush solidBrush = new SolidBrush(this.ForeColor))
					{
						using (StringFormat stringFormat = new StringFormat(StringFormatFlags.NoWrap))
						{
							stringFormat.Trimming = StringTrimming.EllipsisCharacter;
							stringFormat.LineAlignment = StringAlignment.Center;
							Rectangle r;
							if (QEnvironment.RightToLeft)
							{
								stringFormat.Alignment = StringAlignment.Far;
								r = new Rectangle(0, e.Bounds.Y, e.Bounds.Width - (this.dimensions.WIDTH_ICONAREA - 1), e.Bounds.Height);
							}
							else
							{
								r = new Rectangle(this.dimensions.WIDTH_ICONAREA - 1, e.Bounds.Y, e.Bounds.Width - (this.dimensions.WIDTH_ICONAREA - 1), e.Bounds.Height);
							}
							e.Graphics.DrawString(text, this.Font, e.State.HasFlag(DrawItemState.Selected) ? SystemBrushes.HighlightText : solidBrush, r, stringFormat);
						}
					}
				}
			}

			public void SelectItem(bool fDown)
			{
				if (base.Items.Count > 0)
				{
					int selectedIndex = this.SelectedIndex;
					if (selectedIndex == -1)
					{
						this.SelectedIndex = (fDown ? 0 : (base.Items.Count - 1));
						return;
					}
					if (fDown)
					{
						if (selectedIndex < base.Items.Count - 1)
						{
							this.SelectedIndex = selectedIndex + 1;
							return;
						}
						this.SelectedIndex = 0;
						return;
					}
					else
					{
						if (selectedIndex == 0)
						{
							this.SelectedIndex = base.Items.Count - 1;
							return;
						}
						this.SelectedIndex = selectedIndex - 1;
					}
				}
			}

			protected override void WndProc(ref Message m)
			{
				if (m.Msg == 308 && this.BreadcrumbsHandle != IntPtr.Zero)
				{
					Rectangle windowRect = PInvoke.GetWindowRect(this.BreadcrumbsHandle);
					Rectangle rectangle = new Rectangle(windowRect.X, windowRect.Bottom - (this.Windows7 ? 0 : 2), windowRect.Width - this.dimensions.WIDTH_REFRESH, (base.Items.Count > 0) ? (base.ItemHeight * base.Items.Count) : base.DropDownHeight);
					Rectangle windowRect2 = PInvoke.GetWindowRect(m.LParam);
					if (rectangle.X != windowRect2.X || rectangle.Y != windowRect2.Y || rectangle.Width != windowRect2.Width)
					{
						PInvoke.SetWindowPos(m.LParam, IntPtr.Zero, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, SWP.NOZORDER | SWP.NOACTIVATE | SWP.NOOWNERZORDER);
					}
				}
				base.WndProc(ref m);
			}

			float GetParentScaling()
			{
				IObjectWithDpi dpiawareParent = DpiManager.GetDPIAwareParent(this);
				if (dpiawareParent != null)
				{
					return dpiawareParent.Scaling;
				}
				return DpiManager.SystemScaling;
			}

			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public IntPtr BreadcrumbsHandle { get; set; }

			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public bool Windows7 { get; set; }

			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public ImageList ImageList { get; set; }

			BreadcrumbsAddressBar.Dimensions dimensions;
		}

		sealed class BreadcrumbsImagesManager : IDisposable
		{
			public BreadcrumbsImagesManager()
			{
				this.InitializeStrips();
			}

			public void Refresh()
			{
				IEnumerable<ImageStrip> enumerable = new ImageStrip[]
				{
					this.imageStripBody,
					this.imageStripUpButton,
					this.imageStripPart,
					this.imageStripPartFarEdge,
					this.imageStripArrow,
					this.imageStripButtons,
					this.imageStripRefresh
				};
				this.InitializeStrips();
				enumerable.ForEach(delegate(ImageStrip strip)
				{
					strip.Dispose();
				});
			}

			void InitializeStrips()
			{
				this.imageStripBody = new ImageStrip(this.getBitmap(0), BreadcrumbsAddressBar.BreadcrumbsImagesManager.bodySizes[(int)BreadcrumbsAddressBar.BreadcrumbsImagesManager.os], true);
				this.imageStripUpButton = new ImageStrip(this.getBitmap(1), new Size(10, 18), true);
				this.imageStripPart = new ImageStrip(this.getBitmap(2), new Size(5, 21), true);
				this.imageStripPartFarEdge = new ImageStrip(this.getBitmap(3), new Size(6, 21), true);
				this.imageStripArrow = new ImageStrip(this.getBitmap(4), BreadcrumbsAddressBar.BreadcrumbsImagesManager.arrowSizes[BreadcrumbsAddressBar.BreadcrumbsImagesManager.getIndexFromDPI], true);
				this.imageStripButtons = new ImageStrip(this.getBitmap(5), BreadcrumbsAddressBar.BreadcrumbsImagesManager.buttonSizes[BreadcrumbsAddressBar.BreadcrumbsImagesManager.getIndexFromDPI], false);
				this.imageStripRefresh = new ImageStrip(this.getBitmap(6), new Size(4, 21), true);
			}

			Bitmap getBitmap(int index)
			{
				switch (index)
				{
				case 0:
					if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os == OperatingSystem.Windows7)
					{
						return Images7.breadcrums_7_body;
					}
					if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os != OperatingSystem.Windows8)
					{
						return Image10.breadcrums_10_body;
					}
					return Image10.breadcrums_10_body;
				case 1:
					if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os == OperatingSystem.Windows7)
					{
						return Images7.breadcrums_7_upbutton;
					}
					if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os != OperatingSystem.Windows8)
					{
						return Image10.breadcrums_10_upbutton;
					}
					return Image10.breadcrums_10_upbutton;
				case 2:
					if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os == OperatingSystem.Windows7)
					{
						return Images7.breadcrums_7_part;
					}
					if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os != OperatingSystem.Windows8)
					{
						return Image10.breadcrums_10_part;
					}
					return Image10.breadcrums_10_part;
				case 3:
					if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os == OperatingSystem.Windows7)
					{
						return Images7.breadcrums_7_partFarEdged;
					}
					if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os != OperatingSystem.Windows8)
					{
						return Image10.breadcrums_10_partFarEdged;
					}
					return Image10.breadcrums_10_partFarEdged;
				case 4:
					switch (BreadcrumbsAddressBar.BreadcrumbsImagesManager.getIndexFromDPI)
					{
					case 0:
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os == OperatingSystem.Windows7)
						{
							return Images7.breadcrums_7_arrow96;
						}
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os != OperatingSystem.Windows8)
						{
							return Image10.breadcrums_10_arrow96;
						}
						return Image10.breadcrums_10_arrow96;
					case 1:
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os == OperatingSystem.Windows7)
						{
							return Images7.breadcrums_7_arrow120;
						}
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os != OperatingSystem.Windows8)
						{
							return Image10.breadcrums_10_arrow120;
						}
						return Image10.breadcrums_10_arrow120;
					case 2:
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os == OperatingSystem.Windows7)
						{
							return Images7.breadcrums_7_arrow144;
						}
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os != OperatingSystem.Windows8)
						{
							return Image10.breadcrums_10_arrow144;
						}
						return Image10.breadcrums_10_arrow144;
					default:
						throw new Exception();
					}
					break;
				case 5:
					switch (BreadcrumbsAddressBar.BreadcrumbsImagesManager.getIndexFromDPI)
					{
					case 0:
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os == OperatingSystem.Windows7)
						{
							return Images7.breadcrums_7_buttons96;
						}
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os != OperatingSystem.Windows8)
						{
							return Image10.breadcrums_10_buttons96;
						}
						return Image10.breadcrums_10_buttons96;
					case 1:
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os == OperatingSystem.Windows7)
						{
							return Images7.breadcrums_7_buttons120;
						}
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os != OperatingSystem.Windows8)
						{
							return Image10.breadcrums_10_buttons120;
						}
						return Image10.breadcrums_10_buttons120;
					case 2:
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os == OperatingSystem.Windows7)
						{
							return Images7.breadcrums_7_buttons144;
						}
						if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os != OperatingSystem.Windows8)
						{
							return Image10.breadcrums_10_buttons144;
						}
						return Image10.breadcrums_10_buttons144;
					default:
						throw new Exception();
					}
					break;
				case 6:
					if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os == OperatingSystem.Windows7)
					{
						return Images7.breadcrums_7_refresh;
					}
					if (BreadcrumbsAddressBar.BreadcrumbsImagesManager.os != OperatingSystem.Windows8)
					{
						return Image10.breadcrums_10_refresh;
					}
					return Image10.breadcrums_10_refresh;
				default:
					throw new Exception();
				}
			}

			static int getIndexFromDPI
			{
				get
				{
					int windowDpi = ExplorerManager.WindowDpi;
					if ((float)windowDpi <= 96f)
					{
						return 0;
					}
					if ((float)windowDpi > 120f)
					{
						return 2;
					}
					return 1;
				}
			}

			public void Dispose()
			{
				if (this.imageStripBody != null)
				{
					this.imageStripBody.Dispose();
					this.imageStripBody = null;
				}
				if (this.imageStripUpButton != null)
				{
					this.imageStripUpButton.Dispose();
					this.imageStripUpButton = null;
				}
				if (this.imageStripPart != null)
				{
					this.imageStripPart.Dispose();
					this.imageStripPart = null;
				}
				if (this.imageStripPartFarEdge != null)
				{
					this.imageStripPartFarEdge.Dispose();
					this.imageStripPartFarEdge = null;
				}
				if (this.imageStripArrow != null)
				{
					this.imageStripArrow.Dispose();
					this.imageStripArrow = null;
				}
				if (this.imageStripButtons != null)
				{
					this.imageStripButtons.Dispose();
					this.imageStripButtons = null;
				}
				if (this.imageStripRefresh != null)
				{
					this.imageStripRefresh.Dispose();
					this.imageStripRefresh = null;
				}
			}

			public Bitmap GetBody(int index)
			{
				return this.imageStripBody[index];
			}

			public Bitmap GetUpButton(int index)
			{
				return this.imageStripUpButton[index];
			}

			public Bitmap GetPart(int index)
			{
				return this.imageStripPart[index];
			}

			public Bitmap GetPartEdged(int index)
			{
				return this.imageStripPartFarEdge[index];
			}

			public Bitmap GetArrow(int index)
			{
				return this.imageStripArrow[index];
			}

			public Bitmap GetButton(int index)
			{
				return this.imageStripButtons[index];
			}

			public Bitmap GetRefresh(int index)
			{
				return this.imageStripRefresh[index];
			}

			public static Padding BodySizingMargin
			{
				get
				{
					return BreadcrumbsAddressBar.BreadcrumbsImagesManager.bodySizingMargins[(int)BreadcrumbsAddressBar.BreadcrumbsImagesManager.os];
				}
			}

			public static Padding PartSizingMargin
			{
				get
				{
					return BreadcrumbsAddressBar.BreadcrumbsImagesManager.partSizingMargins[(int)BreadcrumbsAddressBar.BreadcrumbsImagesManager.os];
				}
			}

			public static Padding PartEdgedSizingMargin
			{
				get
				{
					return BreadcrumbsAddressBar.BreadcrumbsImagesManager.partEdgedSizingMargins[(int)BreadcrumbsAddressBar.BreadcrumbsImagesManager.os];
				}
			}

			public static Padding RefreshSizingMargin
			{
				get
				{
					return BreadcrumbsAddressBar.BreadcrumbsImagesManager.refreshSizingMargins[(int)BreadcrumbsAddressBar.BreadcrumbsImagesManager.os];
				}
			}

			public static OperatingSystem OS
			{
				get
				{
					return BreadcrumbsAddressBar.BreadcrumbsImagesManager.os;
				}
			}

			static OperatingSystem os = QEnvironment.OS;

			ImageStrip imageStripBody;

			ImageStrip imageStripUpButton;

			ImageStrip imageStripPart;

			ImageStrip imageStripPartFarEdge;

			ImageStrip imageStripArrow;

			ImageStrip imageStripButtons;

			ImageStrip imageStripRefresh;

			static Size[] bodySizes = new Size[]
			{
				new Size(7, 24),
				new Size(5, 21),
				new Size(5, 21),
				new Size(5, 21)
			};

			static Size[] arrowSizes = new Size[]
			{
				new Size(10, 9),
				new Size(9, 9),
				new Size(15, 14)
			};

			static Size[] buttonSizes = new Size[]
			{
				new Size(16, 16),
				new Size(20, 20),
				new Size(24, 24)
			};

			static Padding[] bodySizingMargins = new Padding[]
			{
				new Padding(1, 1, 1, 1),
				new Padding(1, 1, 1, 1),
				new Padding(1, 1, 1, 1),
				new Padding(1, 1, 1, 1)
			};

			static Padding[] partSizingMargins = new Padding[]
			{
				new Padding(3, 3, 1, 1),
				new Padding(1, 2, 0, 1),
				new Padding(1, 2, 0, 1),
				new Padding(1, 2, 0, 1)
			};

			static Padding[] partEdgedSizingMargins = new Padding[]
			{
				new Padding(3, 3, 2, 1),
				new Padding(1, 2, 1, 1),
				new Padding(1, 2, 1, 1),
				new Padding(1, 2, 1, 1)
			};

			static Padding[] refreshSizingMargins = new Padding[]
			{
				new Padding(2, 4, 1, 2),
				new Padding(2, 2, 1, 2),
				new Padding(2, 2, 1, 2),
				new Padding(2, 2, 1, 2)
			};
		}

		sealed class Dimensions
		{
			public int WIDTH_ICONAREA;

			public int WIDTH_SEPARATOR;

			public int WIDTH_COMBOBOX;

			public int WIDTH_REFRESH;
		}
	}
}
