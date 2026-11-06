using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using Microsoft.Win32;
using QTPlugin;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class CommandControl : DpiAwareControl
	{
		public CommandControl(IContainer container, CommandControlProxy proxy)
		{
			if (container != null)
			{
				container.Add(this);
				this.components = container;
			}
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			this.Proxy = proxy;
			this.InitializeComponent();
		}

		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if ((msg - 43 <= 1 || msg == 279) && this.contextMenuMessageHandler.Handle(ref m))
			{
				return;
			}
			base.WndProc(ref m);
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			this.contextMenuMessageHandler = new ContextMenuMessageHandler(this);
			base.OnHandleCreated(e);
		}

		protected override void OnDpiChanged(int oldDpi, int newDpi)
		{
			if (this.filterBox != null && !this.filterBox.IsDisposed)
			{
				using (Font iconTitleFont = SystemFonts.IconTitleFont)
				{
					this.filterBox.Font = new Font(iconTitleFont.FontFamily, Graphic.GetFontPixelSize(iconTitleFont.SizeInPoints, ExplorerManager.WindowScaling), GraphicsUnit.Pixel);
				}
			}
		}

		CommandControlProxy Proxy { get; set; }

		ExplorerManager explorerManager
		{
			get
			{
				return this.Proxy.ExplorerManager;
			}
		}

		IntPtr hwndExplorer
		{
			get
			{
				return this.Proxy.Explorer;
			}
		}

		T GetObjectForCommandBar<T>(T first, T second, T vertical)
		{
			switch (this.Proxy.BarType)
			{
			case CommandBarType.Horizontal1st:
				return first;
			case CommandBarType.Horizontal2nd:
				return second;
			case CommandBarType.Vertical:
				return vertical;
			}
			throw new Exception();
		}

		void InitializeComponent()
		{
			this.toolStrip = new ToolStripEx();
			this.toolStrip.SuspendLayout();
			base.SuspendLayout();
			this.toolStrip.BackColor = Color.Transparent;
			this.toolStrip.Dock = DockStyle.Fill;
			this.toolStrip.Frozen = this.IsFrozen;
			this.toolStrip.GripStyle = ToolStripGripStyle.Hidden;
			this.toolStrip.ImeMode = ImeMode.Disable;
			this.toolStrip.LayoutStyle = (this.IsVertical ? ToolStripLayoutStyle.VerticalStackWithOverflow : ToolStripLayoutStyle.HorizontalStackWithOverflow);
			this.toolStrip.NotifyMouseWheel = true;
			this.toolStrip.Padding = (this.IsVertical ? CommandBarConstants.BarPaddingV : CommandBarConstants.BarPadding);
			this.toolStrip.Renderer = new CommandBarRenderer();
			this.toolStrip.ItemClicked += this.toolStrip_ItemClicked;
			this.toolStrip.SplitButtonClick += this.toolStrip_SplitButtonClick;
			this.toolStrip.GotFocus += this.toolStrip_GotFocus;
			this.toolStrip.MouseWheel += this.toolStrip_MouseWheel;
			this.toolStrip.BeforeMouseDown += this.toolStrip_BeforeMouseDown;
			this.toolStrip.MouseDoubleClick += this.toolStrip_MouseDoubleClick;
			this.toolStrip.MouseMoveForStatusbar += this.toolStrip_MouseMoveEx;
			this.toolStrip.MouseUpEx += this.toolStrip_MouseUpEx;
			this.toolStrip.MouseLeave += this.toolStrip_MouseLeave;
			this.toolStrip.PreviewKeyDown += this.toolStrip_PreviewKeyDown;
			this.toolStrip.AfterPaint += this.toolStrip_AfterPaint;
			this.toolStrip.ItemAdding += this.toolStrip_ItemAdding;
			this.toolStrip.ControlHostAdded += this.toolStrip_ControlHostAdded;
			this.toolStrip.ControlHostRemoved += this.toolStrip_ControlHostRemoved;
			this.BackColor = Color.Transparent;
			base.Controls.Add(this.toolStrip);
			base.Padding = Padding.Empty;
			base.Margin = Padding.Empty;
			this.Text = "CommandControl";
			this.toolStrip.ResumeLayout(false);
			base.ResumeLayout();
		}

		public void Initialize()
		{
			this.explorerManager.NavigateComplete += this.explorerManager_NavigateComplete;
			this.explorerManager.KeyUp += this.explorerManager_KeyUp;
			this.viewFilter = new ViewFilter(this.explorerManager);
			this.CreateButtons();
			this.qdropTarget = new QDropTarget(this, true);
			this.qdropTarget.DragEnter += this.qdropTarget_DragEnter;
			this.qdropTarget.DragOver += this.qdropTarget_DragOver;
			this.qdropTarget.DragLeave += this.qdropTarget_DragLeave;
			this.qdropTarget.Drop += this.qdropTarget_Drop;
		}

		public void RefreshOptions()
		{
			this.Refresh();
		}

		public void RefreshColors()
		{
			if (this.filterBox != null)
			{
				this.filterBox.ForeColor = (QEnvironment.InNightMode ? ShellColors.Text : SystemColors.WindowText);
				this.filterBox.BackColor = (QEnvironment.InNightMode ? ShellColors.Default : SystemColors.Window);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (this.qdropTarget != null)
			{
				this.qdropTarget.Dispose();
				this.qdropTarget = null;
			}
			if (this.ImageTrash != null)
			{
				this.ImageTrash.ForEach(delegate(Image b)
				{
					b.Dispose();
				});
				this.ImageTrash.Clear();
				this.ImageTrash = null;
			}
			if (this.dropDownTrashBin != null)
			{
				this.dropDownTrashBin.Dispose();
				this.dropDownTrashBin = null;
			}
			base.Dispose(disposing);
		}

		public int OnTranslateAcceleratorIO(ref MSG msg)
		{
			if (msg.message == 256)
			{
				Keys keys = (Keys)((long)msg.wParam);
				bool flag = MCR.KEYMESSAGEFLAGS_REPEAT(msg.lParam);
				if (this.SubDirTipEnabled && (keys | Control.ModifierKeys | (Keys)1048576) == (Keys)Config.ShortcutKeys[41])
				{
					for (int i = 0; i < this.toolStrip.Items.Count; i++)
					{
						ToolStripItem toolStripItem = this.toolStrip.Items[i];
						if (toolStripItem.Selected)
						{
							ICommandButton commandButton = toolStripItem as ICommandButton;
							if (!flag && commandButton != null && toolStripItem.Visible && toolStripItem.Enabled)
							{
								if (commandButton.ButtonInfo.Type == CommandType.Group)
								{
									this.ShowSubDirTipForGroup(toolStripItem, commandButton.ButtonInfo, true);
								}
								else
								{
									this.ShowSubDirTip(toolStripItem, commandButton.ButtonInfo, true);
								}
							}
							return 0;
						}
					}
					return 1;
				}
				if (this.IsVertical)
				{
					if (keys <= Keys.Return)
					{
						if (keys != Keys.Tab)
						{
							if (keys != Keys.Return)
							{
								goto IL_4AE;
							}
							goto IL_17E;
						}
					}
					else
					{
						switch (keys)
						{
						case Keys.Space:
						case Keys.Left:
						case Keys.Right:
							goto IL_17E;
						case Keys.Prior:
						case Keys.Next:
						case Keys.End:
						case Keys.Home:
							goto IL_4AE;
						case Keys.Up:
						case Keys.Down:
							break;
						default:
							if (keys != Keys.F6)
							{
								goto IL_4AE;
							}
							break;
						}
					}
					if (this.subDirTip != null && this.subDirTip.Visible && this.subDirTip.IsShownByKey)
					{
						return 0;
					}
					bool fBack = (Control.ModifierKeys == Keys.Shift && (keys == Keys.Tab || keys == Keys.F6)) || keys == Keys.Up;
					return this.SelectNextItem(fBack);
					IL_17E:
					if (keys == Keys.Left || keys == Keys.Right)
					{
						foreach (object obj in this.toolStrip.Items)
						{
							ToolStripItem toolStripItem2 = (ToolStripItem)obj;
							if (toolStripItem2.Visible && toolStripItem2.Enabled && toolStripItem2.Selected && toolStripItem2 is ToolStripControlHost)
							{
								return 1;
							}
						}
						if (QEnvironment.RightToLeft ? (keys == Keys.Right) : (keys == Keys.Left))
						{
							return 1;
						}
					}
					if (MenuUtility.InMenuMode)
					{
						return 1;
					}
					if (this.toolStrip.OverflowButton.Selected)
					{
						this.toolStrip.OverflowButton.ShowDropDown();
						return 0;
					}
					for (int j = 0; j < this.toolStrip.Items.Count; j++)
					{
						if (this.toolStrip.Items[j].Selected)
						{
							ToolStripItem toolStripItem3 = this.toolStrip.Items[j];
							ToolStripDropDownItem toolStripDropDownItem = toolStripItem3 as ToolStripDropDownItem;
							if (toolStripDropDownItem != null)
							{
								ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB = toolStripItem3 as ToolStripSplitDropDownButtonSB;
								if (toolStripSplitDropDownButtonSB != null && keys == Keys.Return)
								{
									toolStripSplitDropDownButtonSB.PerformButtonClick();
								}
								else
								{
									toolStripDropDownItem.ShowDropDown();
								}
							}
							else
							{
								if (toolStripItem3 is ToolStripSearchBox)
								{
									return 1;
								}
								if (keys != Keys.Left && keys != Keys.Right)
								{
									toolStripItem3.PerformClick();
								}
							}
							return 0;
						}
					}
				}
				else
				{
					if (keys <= Keys.Return)
					{
						if (keys != Keys.Tab)
						{
							if (keys != Keys.Return)
							{
								goto IL_4AE;
							}
							goto IL_3E8;
						}
					}
					else
					{
						if (keys == Keys.Space)
						{
							goto IL_3E8;
						}
						switch (keys)
						{
						case Keys.Left:
						case Keys.Right:
							break;
						case Keys.Up:
							goto IL_4AE;
						case Keys.Down:
							goto IL_3E8;
						default:
							if (keys != Keys.F6)
							{
								goto IL_4AE;
							}
							break;
						}
					}
					if (this.subDirTip != null && this.subDirTip.Visible && this.subDirTip.IsShownByKey)
					{
						return 0;
					}
					if (keys == Keys.Right || keys == Keys.Left)
					{
						foreach (object obj2 in this.toolStrip.Items)
						{
							ToolStripItem toolStripItem4 = (ToolStripItem)obj2;
							if (toolStripItem4.Visible && toolStripItem4.Enabled && toolStripItem4.Selected && toolStripItem4 is ToolStripControlHost)
							{
								return 1;
							}
						}
					}
					bool fBack2 = (Control.ModifierKeys == Keys.Shift && (keys == Keys.Tab || keys == Keys.F6)) || keys == Keys.Left;
					return this.SelectNextItem(fBack2);
					IL_3E8:
					if (MenuUtility.InMenuMode)
					{
						return 1;
					}
					if (this.toolStrip.OverflowButton.Selected)
					{
						this.toolStrip.OverflowButton.ShowDropDown();
						return 0;
					}
					for (int k = 0; k < this.toolStrip.Items.Count; k++)
					{
						if (this.toolStrip.Items[k].Selected)
						{
							ToolStripItem toolStripItem5 = this.toolStrip.Items[k];
							ToolStripDropDownItem toolStripDropDownItem2 = toolStripItem5 as ToolStripDropDownItem;
							if (toolStripDropDownItem2 != null)
							{
								ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB2 = toolStripItem5 as ToolStripSplitDropDownButtonSB;
								if (toolStripSplitDropDownButtonSB2 != null && keys == Keys.Return)
								{
									toolStripSplitDropDownButtonSB2.PerformButtonClick();
								}
								else
								{
									toolStripDropDownItem2.ShowDropDown();
								}
							}
							else
							{
								if (toolStripItem5 is ToolStripSearchBox)
								{
									return 1;
								}
								if (keys != Keys.Down)
								{
									toolStripItem5.PerformClick();
								}
							}
							return 0;
						}
					}
				}
				IL_4AE:
				if (keys <= Keys.Delete)
				{
					if (keys <= Keys.Escape)
					{
						if (keys != Keys.Back)
						{
							if (keys != Keys.Escape)
							{
								return 1;
							}
							this.explorerManager.InvokeCommand(BarCommand.FocusListView, TargetView.Default);
							return 0;
						}
						else
						{
							{
								IEnumerator enumerator = this.toolStrip.Items.GetEnumerator();
								while (enumerator.MoveNext())
								{
									object obj3 = enumerator.Current;
									ToolStripItem toolStripItem6 = (ToolStripItem)obj3;
									if (toolStripItem6.Selected && toolStripItem6 is ToolStripControlHost)
									{
										PInvoke.SendMessage(msg.hwnd, 258, msg.wParam, msg.lParam);
										return 0;
									}
								}
								return 1;
							}
						}
					}
					else if (keys - Keys.End > 1)
					{
						if (keys != Keys.Delete)
						{
							return 1;
						}
					}
					else
					{
						if (this.toolStrip.SelectedItem is ToolStripControlHost)
						{
							PInvoke.SendMessage(msg.hwnd, 256, msg.wParam, msg.lParam);
							return 0;
						}
						if (this.toolStrip.Items.Count <= 0)
						{
							return 1;
						}
						if (keys == Keys.Home)
						{
							for (int l = 0; l < this.toolStrip.Items.Count; l++)
							{
								ToolStripItem toolStripItem7 = this.toolStrip.Items[l];
								if (toolStripItem7.Visible)
								{
									toolStripItem7.Select();
									return 0;
								}
							}
							return 1;
						}
						for (int m = this.toolStrip.Items.Count - 1; m > -1; m--)
						{
							ToolStripItem toolStripItem8 = this.toolStrip.Items[m];
							if (toolStripItem8.Visible)
							{
								toolStripItem8.Select();
								return 0;
							}
						}
						return 1;
					}
					foreach (object obj4 in this.toolStrip.Items)
					{
						ToolStripItem toolStripItem9 = (ToolStripItem)obj4;
						if (toolStripItem9.Selected)
						{
							if (toolStripItem9 is ToolStripControlHost)
							{
								PInvoke.SendMessage(msg.hwnd, 256, msg.wParam, msg.lParam);
								break;
							}
							this.RemoveItem(toolStripItem9, true);
							break;
						}
					}
					return 0;
				}
				if (keys <= Keys.C)
				{
					if (keys != Keys.A && keys != Keys.C)
					{
						return 1;
					}
				}
				else
				{
					switch (keys)
					{
					case Keys.V:
					case Keys.X:
					case Keys.Z:
						break;
					case Keys.W:
					case Keys.Y:
						return 1;
					default:
						if (keys != Keys.Apps)
						{
							return 1;
						}
						return 0;
					}
				}
				if (Control.ModifierKeys == Keys.Control && this.filterBox != null && this.filterBox.Selected)
				{
					PInvoke.TranslateMessage(ref msg);
					if (keys == Keys.A)
					{
						this.filterBox.SelectAll();
					}
					return 0;
				}
				return 1;
			}
			return 1;
		}

		int SelectNextItem(bool fBack)
		{
			if (fBack && this.toolStrip.OverflowButton.Selected)
			{
				for (int i = this.toolStrip.Items.Count - 1; i > -1; i--)
				{
					ToolStripItem toolStripItem = this.toolStrip.Items[i];
					if (toolStripItem.Visible)
					{
						toolStripItem.Select();
						return 0;
					}
				}
			}
			int count = this.toolStrip.Items.Count;
			int j = 0;
			while (j < this.toolStrip.Items.Count)
			{
				if (this.toolStrip.Items[j].Selected)
				{
					ToolStripItem toolStripItem2 = this.toolStrip.Items[j];
					if (toolStripItem2 is ToolStripControlHost)
					{
						this.toolStrip.Select();
					}
					if ((toolStripItem2 = this.toolStrip.GetNextItem(toolStripItem2, fBack ? ArrowDirection.Left : ArrowDirection.Right)) == null)
					{
						return 1;
					}
					int num = this.toolStrip.Items.IndexOf(toolStripItem2);
					if (fBack)
					{
						if (num > j || toolStripItem2 is ToolStripOverflowButton)
						{
							return 1;
						}
					}
					else if (num < j)
					{
						if (this.toolStrip.OverflowButton.Visible)
						{
							this.toolStrip.OverflowButton.Select();
							return 0;
						}
						return 1;
					}
					ToolStripControlHost toolStripControlHost = toolStripItem2 as ToolStripControlHost;
					if (toolStripControlHost != null)
					{
						toolStripControlHost.Control.Select();
						return 0;
					}
					toolStripItem2.Select();
					return 0;
				}
				else
				{
					j++;
				}
			}
			return 1;
		}

		public int OnUIActivateIO(bool fActivate)
		{
			if (fActivate)
			{
				this.toolStrip.Focus();
				if (this.toolStrip.Items.Count == 0)
				{
					return 0;
				}
				if (Control.ModifierKeys != Keys.Shift)
				{
					int i = 0;
					while (i < this.toolStrip.Items.Count)
					{
						ToolStripItem toolStripItem = this.toolStrip.Items[i];
						if (toolStripItem.Visible && !(toolStripItem is ToolStripSeparator))
						{
							if (toolStripItem is ToolStripControlHost)
							{
								((ToolStripControlHost)toolStripItem).Control.Select();
								break;
							}
							toolStripItem.Select();
							break;
						}
						else
						{
							i++;
						}
					}
				}
				else if (this.toolStrip.OverflowButton.Visible)
				{
					this.toolStrip.OverflowButton.Select();
				}
				else
				{
					int j = this.toolStrip.Items.Count - 1;
					while (j > -1)
					{
						ToolStripItem toolStripItem = this.toolStrip.Items[j];
						if (toolStripItem.Visible && !(toolStripItem is ToolStripSeparator))
						{
							if (toolStripItem is ToolStripControlHost)
							{
								((ToolStripControlHost)toolStripItem).Control.Select();
								break;
							}
							toolStripItem.Select();
							break;
						}
						else
						{
							j--;
						}
					}
				}
			}
			return 0;
		}

		public int IconSize
		{
			get
			{
				return this.GetObjectForCommandBar<int>(Config.CommandBarIconSize1st, Config.CommandBarIconSize2nd, Config.CommandBarIconSizeVrt);
			}
		}

		public TextImageRelation TextImageRelation
		{
			get
			{
				if (Config.Get(this.GetObjectForCommandBar<BitVectorArray.Section>(Scts.CommandBar_TextImageRelation1st, Scts.CommandBar_TextImageRelation2nd, Scts.CommandBar_TextImageRelationVert)) == 1)
				{
					return TextImageRelation.ImageBeforeText;
				}
				return TextImageRelation.ImageAboveText;
			}
			set
			{
				BitVectorArray.Section objectForCommandBar = this.GetObjectForCommandBar<BitVectorArray.Section>(Scts.CommandBar_TextImageRelation1st, Scts.CommandBar_TextImageRelation2nd, Scts.CommandBar_TextImageRelationVert);
				if (value == TextImageRelation.ImageBeforeText)
				{
					Config.Set(objectForCommandBar, 1);
				}
				else
				{
					Config.Set(objectForCommandBar, 0);
				}
				Config.Sync();
			}
		}

		bool ShowTextLabel
		{
			get
			{
				return Config.Get(this.GetObjectForCommandBar<BitVectorArray.Section>(Scts.CommandBar_ShowTextLabel, Scts.CommandBar_ShowTextLabel2nd, Scts.CommandBar_ShowTextLabelVrt)) == 0;
			}
		}

		CommandBarType BarType
		{
			get
			{
				return this.Proxy.BarType;
			}
		}

		public int BarHeight
		{
			get
			{
				if (this.TextImageRelation == TextImageRelation.ImageAboveText && !this.IsVertical)
				{
					return this.IconSize + this.toolStrip.GetPropping() + Graphic.ScaleBy(base.Scaling, 20);
				}
				return this.IconSize + this.toolStrip.GetPropping();
			}
		}

		bool IsVertical
		{
			get
			{
				return this.BarType == CommandBarType.Vertical;
			}
		}

		SubFolderTipSource TipSource
		{
			get
			{
				return this.GetObjectForCommandBar<SubFolderTipSource>(SubFolderTipSource.CommandBar1st, SubFolderTipSource.CommandBar2nd, SubFolderTipSource.CommandBarVrt);
			}
		}

		Color MakeBackgroundColor()
		{
			if (!this.IsVertical)
			{
				if (!QEnvironment.LaterThan10Beta17666)
				{
					return Color.Transparent;
				}
				return ShellColors.Default;
			}
			else
			{
				if (Config.Bool(Scts.DrawVerticalExplorerBarBgColor))
				{
					return Config.ExplorerBarVertBGColor;
				}
				if (!QEnvironment.InNightMode)
				{
					return Config.Default.ExplorerBarVertBGColor;
				}
				return ShellColors.Default;
			}
		}

		bool DefaultLabelVisible
		{
			get
			{
				return !Config.Bool(Scts.CommandBar_DefautLabelInvisibile) && this.AnyItemShowText;
			}
		}

		bool AnyItemShowText
		{
			get
			{
				using (IEnumerator<CommandButtonInfo> enumerator = this.CommandButtonItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.TextLabelEnabled)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		public bool IsFrozen
		{
			get
			{
				return Config.Bool(this.GetObjectForCommandBar<BitVectorArray.Section>(Scts.CommandBar_Frozen1st, Scts.CommandBar_Frozen2nd, Scts.CommandBar_FrozenVrt));
			}
			set
			{
				Config.Set(this.GetObjectForCommandBar<BitVectorArray.Section>(Scts.CommandBar_Frozen1st, Scts.CommandBar_Frozen2nd, Scts.CommandBar_FrozenVrt), value);
				Config.Sync();
				this.toolStrip.Frozen = value;
			}
		}

		public bool CanScrollTabBarWhenWheeledOnThis(IntPtr hwnd)
		{
			return this.IsFrozen && (hwnd == base.Handle || (this.toolStrip.IsHandleCreated && hwnd == this.toolStrip.Handle));
		}

		public bool DropdownsHaveKeyFocus
		{
			get
			{
				return this.ddmrRecentlyClosed != null && this.ddmrRecentlyClosed.IsHandleCreated && this.ddmrRecentlyClosed.Visible;
			}
		}

		public static CommandBarImageCache ImageCache
		{
			get
			{
				return CommandControl.commandBarImageCache;
			}
		}

		public bool ItemCreated { get; set; }

		IncrementalSelector IncrementalSelector
		{
			get
			{
				if (this.incrementalSelector == null)
				{
					this.incrementalSelector = new IncrementalSelector(this.components, new RegexProvider(this.explorerManager.PluginManager));
				}
				return this.incrementalSelector;
			}
		}

		public bool OnContextMenu(Point pnt)
		{
			bool fByKey = false;
			ToolStripItem toolStripItem;
			if (pnt.X == -1 && pnt.Y == -1)
			{
				toolStripItem = this.toolStrip.SelectedItem;
				if (toolStripItem != null)
				{
					Rectangle rectangle = this.toolStrip.RectangleToScreen(toolStripItem.Bounds);
					pnt = new Point(QEnvironment.RightToLeft ? (rectangle.Left + 4) : (rectangle.Right - 4), rectangle.Bottom - 4);
					fByKey = true;
				}
			}
			else
			{
				toolStripItem = this.toolStrip.GetItemAt(this.toolStrip.PointToClient(pnt));
			}
			if (toolStripItem != null && toolStripItem.Visible && !(toolStripItem is ToolStripOverflowButton))
			{
				this.ShowItemContextMenu(toolStripItem, pnt, fByKey, this.contextMenuMessageHandler);
				return true;
			}
			return false;
		}

		public void RaiseMouseDoubleClick(Point pnt)
		{
			this.toolStrip_MouseDoubleClick(this.toolStrip, new MouseEventArgs(MouseButtons.Left, 2, pnt.X, pnt.Y, 0));
		}

		public void OnOpacityChanged(int opacity)
		{
			foreach (object obj in this.toolStrip.Items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				ICommandButton commandButton = toolStripItem as ICommandButton;
				if (commandButton != null && commandButton.ButtonInfo != null && commandButton.ButtonInfo.MatchWithBuiltinID(BuiltinCommandID.WindowOpacity))
				{
					((ToolStripTrackBar)toolStripItem).SetValueWithoutEvent(opacity);
					break;
				}
			}
		}

		public void OnFocus()
		{
			if (this.IsVertical && !this.toolStrip.Focused && this.toolStrip.Focus() && this.toolStrip.Items.Count > 0)
			{
				this.toolStrip.Items[0].Select();
			}
		}

		public override void Refresh()
		{
			this.toolStrip.Refresh();
			this.toolStrip.RaiseOnResize();
			base.Refresh();
		}

		sealed class __c__DisplayClass87_0
		{
			public CommandControl __4__this;

			public ShellNotifyInfo sni;

			public List<Tuple<ToolStripItem, CommandButtonInfo>> lstAffectedItems;

			public bool fAnyChange;

			public SHCNE shellEvent;

			public Action<ToolStripItem> search;
		}

		sealed class __c__DisplayClass87_1
		{
			public CommandControl.__c__DisplayClass87_0 CS___8__locals1;

			public string path;
		}

		public void NotifyShellChange(ShellNotifyInfo sni, bool fPrimaryInProcess)
		{
			CommandControl.__c__DisplayClass87_0 CS___8__locals1 = new CommandControl.__c__DisplayClass87_0();
			CS___8__locals1.__4__this = this;
			CS___8__locals1.sni = sni;
			CS___8__locals1.lstAffectedItems = new List<Tuple<ToolStripItem, CommandButtonInfo>>();
			CS___8__locals1.fAnyChange = false;
			CS___8__locals1.shellEvent = (SHCNE)CS___8__locals1.sni.lEvent;
			CS___8__locals1.search = null;
			CommandControl.__c__DisplayClass87_1 CS___8__locals2 = new CommandControl.__c__DisplayClass87_1();
			CS___8__locals2.CS___8__locals1 = CS___8__locals1;
			SHCNE shellEvent = CS___8__locals2.CS___8__locals1.shellEvent;
			IShellFolder shellFolder;
			if (shellEvent <= SHCNE.MEDIAREMOVED)
			{
				if (shellEvent <= SHCNE.MKDIR)
				{
					switch (shellEvent)
					{
					case SHCNE.RENAMEITEM:
						goto IL_21C;
					case SHCNE.CREATE:
					case SHCNE.DELETE:
						break;
					case SHCNE.RENAMEITEM | SHCNE.CREATE:
						return;
					default:
						if (shellEvent != SHCNE.MKDIR)
						{
							return;
						}
						break;
					}
				}
				else if (shellEvent != SHCNE.RMDIR && shellEvent != SHCNE.MEDIAINSERTED && shellEvent != SHCNE.MEDIAREMOVED)
				{
					return;
				}
			}
			else if (shellEvent <= SHCNE.DRIVEADD)
			{
				if (shellEvent != SHCNE.DRIVEREMOVED && shellEvent != SHCNE.DRIVEADD)
				{
					return;
				}
			}
			else if (shellEvent != SHCNE.UPDATEDIR)
			{
				if (shellEvent == SHCNE.UPDATEITEM)
				{
					PInvoke.SHGetDesktopFolder(out shellFolder);
					try
					{
						CS___8__locals2.CS___8__locals1.search = delegate(ToolStripItem tsi)
						{
							ICommandButton commandButton = tsi as ICommandButton;
							if (commandButton != null && commandButton.ButtonInfo != null)
							{
								if (commandButton.ButtonInfo.Type == CommandType.File && !commandButton.ButtonInfo.IsSlow)
								{
									using (ShellItem shellItem = commandButton.ButtonInfo.CreateShellItem(CS___8__locals2.CS___8__locals1.__4__this.hwndExplorer, ResolveOption.Silent, 200, true, false))
									{
										if (shellItem.Available && ShellMethods.CompareIDs(CS___8__locals2.CS___8__locals1.sni.pidl1, shellItem.PIDL, shellFolder))
										{
											if (shellItem.HasPath && !PathString.IsNetwork(shellItem.Path))
											{
												using (ShellItem shellItem2 = new ShellItem(shellItem.Path))
												{
													if (shellItem2.Available && !ShellMethods.IsIDLNullOrEmpty(commandButton.ButtonInfo.IDL))
													{
														commandButton.ButtonInfo.IDL = shellItem2.IDL;
														CS___8__locals2.CS___8__locals1.fAnyChange = true;
													}
												}
											}
											tsi.Image = CommandControl.commandBarImageCache.CreateImageForInfo(commandButton.ButtonInfo, CS___8__locals2.CS___8__locals1.__4__this.IconSize, CS___8__locals2.CS___8__locals1.__4__this.ImageTrash, true);
										}
									}
								}
								ToolStripDropDownItem toolStripDropDownItem = tsi as ToolStripDropDownItem;
								if (toolStripDropDownItem != null && toolStripDropDownItem.HasDropDownItems)
								{
									foreach (object obj9 in toolStripDropDownItem.DropDownItems)
									{
										ToolStripItem obj10 = (ToolStripItem)obj9;
										CS___8__locals2.CS___8__locals1.search(obj10);
									}
								}
							}
						};
						foreach (object obj in this.toolStrip.Items)
						{
							ToolStripItem obj2 = (ToolStripItem)obj;
							CS___8__locals2.CS___8__locals1.search(obj2);
						}
						if (CS___8__locals2.CS___8__locals1.fAnyChange && fPrimaryInProcess)
						{
							QCommandBar.SaveSettings(CommandBarSyncGenres.Items, this.BarType);
						}
					}
					finally
					{
						if (shellFolder != null)
						{
							Marshal.ReleaseComObject(shellFolder);
						}
					}
					return;
				}
				if (shellEvent != SHCNE.RENAMEFOLDER)
				{
					return;
				}
				goto IL_21C;
			}
			else
			{
				CS___8__locals2.CS___8__locals1.search = delegate(ToolStripItem tsi)
				{
					ICommandButton commandButton = tsi as ICommandButton;
					if (commandButton != null && commandButton.ButtonInfo != null)
					{
						if (commandButton.ButtonInfo.Type == CommandType.File && !commandButton.ButtonInfo.IsSlow)
						{
							using (ShellItem shellItem = commandButton.ButtonInfo.CreateShellItem(CS___8__locals2.CS___8__locals1.__4__this.hwndExplorer, ResolveOption.Silent, 200, true, false))
							{
								if (PInvoke.ILIsParent(CS___8__locals2.CS___8__locals1.sni.pidl1, shellItem.PIDL, false) && (!shellItem.HasPath || !PathString.IsNetwork(shellItem.Path)) && !shellItem.Validate())
								{
									CS___8__locals2.CS___8__locals1.lstAffectedItems.Add(Tuple.Create<ToolStripItem, CommandButtonInfo>(tsi, commandButton.ButtonInfo));
								}
							}
						}
						ToolStripDropDownItem toolStripDropDownItem = tsi as ToolStripDropDownItem;
						if (toolStripDropDownItem != null && toolStripDropDownItem.HasDropDownItems)
						{
							foreach (object obj9 in toolStripDropDownItem.DropDownItems)
							{
								ToolStripItem obj10 = (ToolStripItem)obj9;
								CS___8__locals2.CS___8__locals1.search(obj10);
							}
						}
					}
				};
				foreach (object obj3 in this.toolStrip.Items)
				{
					ToolStripItem obj4 = (ToolStripItem)obj3;
					CS___8__locals2.CS___8__locals1.search(obj4);
				}
				if (CS___8__locals2.CS___8__locals1.lstAffectedItems.Count > 0)
				{
					this.RefreshItemsOnNotifyShellChange(CS___8__locals2.CS___8__locals1.lstAffectedItems, CS___8__locals2.CS___8__locals1.sni);
					return;
				}
				return;
			}
			CS___8__locals2.path = ShellMethods.GetPath(CS___8__locals2.CS___8__locals1.sni.pidl1);
			CS___8__locals2.CS___8__locals1.search = delegate(ToolStripItem tsi)
			{
				ICommandButton commandButton = tsi as ICommandButton;
				if (commandButton != null && commandButton.ButtonInfo != null)
				{
					if (commandButton.ButtonInfo.Type == CommandType.File && !commandButton.ButtonInfo.IsSlow)
					{
						using (ShellItem shellItem = commandButton.ButtonInfo.CreateShellItem(CS___8__locals2.CS___8__locals1.__4__this.hwndExplorer, ResolveOption.Silent, 200, true, false))
						{
							bool fImmediate = CS___8__locals2.CS___8__locals1.shellEvent == SHCNE.MKDIR || CS___8__locals2.CS___8__locals1.shellEvent == SHCNE.CREATE;
							if ((shellItem.HasPath && string.Equals(CS___8__locals2.path, shellItem.Path, StringComparison.OrdinalIgnoreCase)) || PInvoke.ILIsParent(CS___8__locals2.CS___8__locals1.sni.pidl1, shellItem.PIDL, fImmediate))
							{
								CS___8__locals2.CS___8__locals1.lstAffectedItems.Add(Tuple.Create<ToolStripItem, CommandButtonInfo>(tsi, commandButton.ButtonInfo));
							}
						}
					}
					ToolStripDropDownItem toolStripDropDownItem = tsi as ToolStripDropDownItem;
					if (toolStripDropDownItem != null && toolStripDropDownItem.HasDropDownItems)
					{
						foreach (object obj9 in toolStripDropDownItem.DropDownItems)
						{
							ToolStripItem obj10 = (ToolStripItem)obj9;
							CS___8__locals2.CS___8__locals1.search(obj10);
						}
					}
				}
			};
			foreach (object obj5 in this.toolStrip.Items)
			{
				ToolStripItem obj6 = (ToolStripItem)obj5;
				CS___8__locals2.CS___8__locals1.search(obj6);
			}
			if (CS___8__locals2.CS___8__locals1.lstAffectedItems.Count > 0)
			{
				this.RefreshItemsOnNotifyShellChange(CS___8__locals2.CS___8__locals1.lstAffectedItems, CS___8__locals2.CS___8__locals1.sni);
				return;
			}
			return;
			IL_21C:
			shellFolder = null;
			try
			{
				if (CS___8__locals2.CS___8__locals1.sni.pidl2 != IntPtr.Zero && PInvoke.SHGetDesktopFolder(out shellFolder) == 0)
				{
					CS___8__locals2.CS___8__locals1.search = delegate(ToolStripItem tsi)
					{
						ICommandButton commandButton = tsi as ICommandButton;
						if (commandButton != null && commandButton.ButtonInfo != null)
						{
							if (commandButton.ButtonInfo.Type == CommandType.File && !commandButton.ButtonInfo.IsSlow)
							{
								using (ShellItem shellItem = commandButton.ButtonInfo.CreateShellItem(CS___8__locals2.CS___8__locals1.__4__this.hwndExplorer, ResolveOption.Silent, 200, true, false))
								{
									if (shellItem.Available && ShellMethods.CompareIDs(CS___8__locals2.CS___8__locals1.sni.pidl1, shellItem.PIDL, shellFolder))
									{
										if (!ShellMethods.IsIDLNullOrEmpty(commandButton.ButtonInfo.IDL))
										{
											commandButton.ButtonInfo.IDL = ShellMethods.GetIDLData(CS___8__locals2.CS___8__locals1.sni.pidl2);
										}
										else
										{
											commandButton.ButtonInfo.Path = ShellMethods.GetDisplayName(shellFolder, CS___8__locals2.CS___8__locals1.sni.pidl2, false);
										}
										CS___8__locals2.CS___8__locals1.lstAffectedItems.Add(Tuple.Create<ToolStripItem, CommandButtonInfo>(tsi, commandButton.ButtonInfo));
									}
								}
							}
							ToolStripDropDownItem toolStripDropDownItem = tsi as ToolStripDropDownItem;
							if (toolStripDropDownItem != null && toolStripDropDownItem.HasDropDownItems)
							{
								foreach (object obj9 in toolStripDropDownItem.DropDownItems)
								{
									ToolStripItem obj10 = (ToolStripItem)obj9;
									CS___8__locals2.CS___8__locals1.search(obj10);
								}
							}
						}
					};
					foreach (object obj7 in this.toolStrip.Items)
					{
						ToolStripItem obj8 = (ToolStripItem)obj7;
						CS___8__locals2.CS___8__locals1.search(obj8);
					}
				}
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
			}
			if (CS___8__locals2.CS___8__locals1.lstAffectedItems.Count > 0)
			{
				this.RefreshItemsOnNotifyShellChange(CS___8__locals2.CS___8__locals1.lstAffectedItems, CS___8__locals2.CS___8__locals1.sni);
				if (fPrimaryInProcess)
				{
					QCommandBar.SaveSettings(CommandBarSyncGenres.Items, this.BarType);
					return;
				}
			}
		}

		public void RefreshBarState(BuiltinButtonRefreshes flag, BuiltinButtonRefreshes mask, BuiltinButtonRefreshSource source)
		{
			bool flag2 = mask.HasFlag(BuiltinButtonRefreshes.ActiveView);
			bool fUpdateBack = mask.HasFlag(BuiltinButtonRefreshes.TravelBack);
			bool fUpdataFwrd = mask.HasFlag(BuiltinButtonRefreshes.TravelForward);
			bool fEnableBack = flag.HasFlag(BuiltinButtonRefreshes.TravelBack);
			bool fEnableFwrd = flag.HasFlag(BuiltinButtonRefreshes.TravelForward);
			bool fEnableMenu = fEnableBack | fEnableFwrd;
			bool fEnableMenu2 = fEnableMenu;
			bool fUpdateCloseLeft = mask.HasFlag(BuiltinButtonRefreshes.CloseLeft);
			bool fUpdateCloseRight = mask.HasFlag(BuiltinButtonRefreshes.CloseRight);
			mask.HasFlag(BuiltinButtonRefreshes.CloseAllButActive);
			mask.HasFlag(BuiltinButtonRefreshes.CloseActive);
			bool fUpdateTopmost = mask.HasFlag(BuiltinButtonRefreshes.Topmost);
			bool fUpdateGoUp = mask.HasFlag(BuiltinButtonRefreshes.DisableGoUpOneLevel);
			bool fUpdateCloseWindow = mask.HasFlag(BuiltinButtonRefreshes.CloseWindow);
			bool fNoTabBar = mask.HasFlag(BuiltinButtonRefreshes.NoTabBar);
			Action<ToolStripItem> refresh = null;
			refresh = delegate(ToolStripItem tsi)
			{
				ICommandButton commandButton = tsi as ICommandButton;
				if (commandButton != null && commandButton.ButtonInfo != null)
				{
					if (commandButton.ButtonInfo.Type == CommandType.BuiltIn)
					{
						bool flag3 = CommandControl.assocViewContainsSource(commandButton.ButtonInfo, source);
						switch (commandButton.ButtonInfo.BuiltinCommand)
						{
						case BuiltinCommandID.NavigationBack:
							if (fUpdateBack && flag3)
							{
								if (fNoTabBar)
								{
									this.UpdateItem(tsi, false, false);
									this.UpdateNavButtonTexts(tsi, false, true);
								}
								else
								{
									this.UpdateItem(tsi, fEnableBack, fEnableMenu);
									this.UpdateNavButtonTexts(tsi, fEnableBack, true);
									if (tsi is ToolStripSplitDropDownButtonSB)
									{
									}
								}
							}
							break;
						case BuiltinCommandID.NavigationForward:
							if (fUpdataFwrd && flag3)
							{
								if (fNoTabBar)
								{
									this.UpdateItem(tsi, false, false);
									this.UpdateNavButtonTexts(tsi, false, false);
								}
								else
								{
									this.UpdateItem(tsi, fEnableFwrd, fEnableMenu);
									this.UpdateNavButtonTexts(tsi, fEnableFwrd, false);
								}
							}
							break;
						case BuiltinCommandID.WindowTopMost:
							if (fUpdateTopmost)
							{
								ToolStripButton toolStripButton = tsi as ToolStripButton;
								if (toolStripButton != null)
								{
									toolStripButton.Checked = flag.HasFlag(BuiltinButtonRefreshes.Topmost);
								}
							}
							break;
						case BuiltinCommandID.CloseCurrent:
							if (fUpdateCloseRight && flag3)
							{
								tsi.Enabled = flag.HasFlag(BuiltinButtonRefreshes.CloseActive);
							}
							break;
						case BuiltinCommandID.CloseAllButCurrent:
							if (fUpdateCloseRight && flag3)
							{
								tsi.Enabled = (!fNoTabBar && flag.HasFlag(BuiltinButtonRefreshes.CloseAllButActive));
							}
							break;
						case BuiltinCommandID.CloseWindow:
							if (fUpdateCloseWindow && source.HasFlag(BuiltinButtonRefreshSource.Default))
							{
								tsi.Enabled = flag.HasFlag(BuiltinButtonRefreshes.CloseWindow);
							}
							break;
						case BuiltinCommandID.CloseLeft:
							if (fUpdateCloseLeft && flag3)
							{
								tsi.Enabled = (!fNoTabBar && flag.HasFlag(BuiltinButtonRefreshes.CloseLeft));
							}
							break;
						case BuiltinCommandID.CloseRight:
							if (fUpdateCloseRight && flag3)
							{
								tsi.Enabled = (!fNoTabBar && flag.HasFlag(BuiltinButtonRefreshes.CloseRight));
							}
							break;
						case BuiltinCommandID.GoUpOne:
							if (fUpdateGoUp && flag3)
							{
								tsi.Enabled = !flag.HasFlag(BuiltinButtonRefreshes.DisableGoUpOneLevel);
							}
							break;
						}
					}
					ToolStripDropDownItem toolStripDropDownItem = tsi as ToolStripDropDownItem;
					if (toolStripDropDownItem != null && toolStripDropDownItem.HasDropDownItems)
					{
						foreach (object obj3 in toolStripDropDownItem.DropDownItems)
						{
							ToolStripItem obj4 = (ToolStripItem)obj3;
							refresh(obj4);
						}
					}
				}
			};
			foreach (object obj in this.toolStrip.Items)
			{
				ToolStripItem obj2 = (ToolStripItem)obj;
				refresh(obj2);
			}
			if (this.ddmbNavigation != null && this.ddmbNavigation.Visible)
			{
				this.ddmbNavigation.Close(ToolStripDropDownCloseReason.ItemClicked);
			}
			if (this.ddmrGroupButton != null && this.ddmrGroupButton.Visible)
			{
				this.ddmrGroupButton.Close(ToolStripDropDownCloseReason.ItemClicked);
			}
			if (this.ddmrRecentlyClosed != null && this.ddmrRecentlyClosed.Visible)
			{
				this.ddmrRecentlyClosed.Close(ToolStripDropDownCloseReason.ItemClicked);
			}
			if (this.ddmrAppLauncherButton != null && this.ddmrAppLauncherButton.Visible)
			{
				this.ddmrAppLauncherButton.Close(ToolStripDropDownCloseReason.ItemClicked);
			}
			if (this.ddmrRecentFiles != null && this.ddmrRecentFiles.Visible)
			{
				this.ddmrRecentFiles.Close(ToolStripDropDownCloseReason.ItemClicked);
			}
		}

		static bool assocViewContainsSource(CommandButtonInfo cbi, BuiltinButtonRefreshSource source)
		{
			BuiltinButtonRefreshSource builtinButtonRefreshSource = BuiltinButtonRefreshSource.None;
			switch (cbi.TargetView)
			{
			case TargetView.None:
				builtinButtonRefreshSource = BuiltinButtonRefreshSource.All;
				break;
			case TargetView.Default:
				builtinButtonRefreshSource = BuiltinButtonRefreshSource.Default;
				break;
			case TargetView.Second:
				builtinButtonRefreshSource = BuiltinButtonRefreshSource.Second;
				break;
			case TargetView.Third:
				builtinButtonRefreshSource = BuiltinButtonRefreshSource.Third;
				break;
			}
			return (source & builtinButtonRefreshSource) > BuiltinButtonRefreshSource.None;
		}

		public void RefreshBarStaticState(CommandBarSyncStaticCommand command, int value)
		{
			bool flag = value != 0;
			switch (command)
			{
			case CommandBarSyncStaticCommand.EnableGroupButton:
				this.EnableBuilInItemByID(BuiltinCommandID.Group, flag);
				return;
			case CommandBarSyncStaticCommand.EnableRecentTabButton:
				this.EnableBuilInItemByID(BuiltinCommandID.RecentTab, flag);
				return;
			case CommandBarSyncStaticCommand.EnableLauncherButton:
				this.EnableBuilInItemByID(BuiltinCommandID.AppLauncher, flag);
				return;
			case CommandBarSyncStaticCommand.EnableRecentFileButton:
				this.EnableBuilInItemByID(BuiltinCommandID.RecentFile, flag);
				return;
			case CommandBarSyncStaticCommand.RefreshMediaButton:
				if (this.tssbPreviewStopMedia != null && (this.tssbPreviewStopMedia.Checked ^ flag))
				{
					this.toolStrip.SuspendLayout();
					this.tssbPreviewStopMedia.Checked = flag;
					this.toolStrip.ResumeLayout();
					return;
				}
				break;
			case CommandBarSyncStaticCommand.SearchBoxWidthChanged:
				if (this.filterBox != null && !this.IsVertical)
				{
					ToolStripItem toolStripItem = this.filterBox;
					Config.SearchBoxWidth = value;
					toolStripItem.Width = value;
					this.toolStrip.RaiseOnResize();
					return;
				}
				break;
			case CommandBarSyncStaticCommand.SearchBoxACUpdated:
				if (this.filterBox != null)
				{
					this.filterBox.RefreshAutoCompleteSource();
				}
				break;
			default:
				return;
			}
		}

		public void RefreshInstance(CommandBarSyncGenres flags)
		{
			if (flags.HasFlag(CommandBarSyncGenres.Config))
			{
				this.RefreshItemTextImageRelation();
			}
			flags.HasFlag(CommandBarSyncGenres.Images);
			if (flags.HasFlag(CommandBarSyncGenres.Plugins))
			{
				this.UnloadPluginsOnCreation();
			}
			if (flags.HasFlag(CommandBarSyncGenres.Items))
			{
				this.CreateButtons();
			}
		}

		void UpdateItem(ToolStripItem item, bool fEnable, bool fEnableMenu)
		{
			ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB = item as ToolStripSplitDropDownButtonSB;
			if (toolStripSplitDropDownButtonSB != null)
			{
				toolStripSplitDropDownButtonSB.ButtonEnabled = fEnable;
				toolStripSplitDropDownButtonSB.DropDownButtonEnabled = fEnableMenu;
				return;
			}
			item.Enabled = fEnable;
		}

		void UpdateNavButtonTexts(ToolStripItem item, bool fEnable, bool fBack)
		{
			IItemWithDetailInfo itemWithDetailInfo = item as IItemWithDetailInfo;
			if (itemWithDetailInfo != null)
			{
				if (this.explorerManager.Toolbars.IsTabBarAvailable)
				{
					itemWithDetailInfo.Details = this.explorerManager.Toolbars.TabBar.MakeTravelBtnTooltipText(fBack);
				}
				if (Config.Bool(Scts.ShowTooltip) && this.explorerManager.Toolbars.IsTabBarAvailable)
				{
					item.ToolTipText = (fEnable ? itemWithDetailInfo.Details : null);
				}
			}
		}

		void SetIconSize(int iconSize)
		{
			if (this.IconSize != iconSize)
			{
				switch (this.BarType)
				{
				case CommandBarType.Horizontal1st:
					Config.CommandBarIconSize1st = iconSize;
					break;
				case CommandBarType.Horizontal2nd:
					Config.CommandBarIconSize2nd = iconSize;
					break;
				case CommandBarType.Vertical:
					Config.CommandBarIconSizeVrt = iconSize;
					break;
				}
				QCommandBar.SaveSettings(CommandBarSyncGenres.Config, this.BarType);
				QCommandBar.Sync(CommandBarSyncGenres.Config | CommandBarSyncGenres.Items, this.BarType, this.explorerManager.Handle);
				this.toolStrip.SuspendLayout();
				this.toolStrip.ImageScalingSize = new Size(this.IconSize, this.IconSize);
				foreach (object obj in this.toolStrip.Items)
				{
					ToolStripItem toolStripItem = (ToolStripItem)obj;
					CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(toolStripItem);
					if (commandButtonInfoFromItem != null)
					{
						Bitmap bitmap = CommandControl.commandBarImageCache.CreateImageForInfo(commandButtonInfoFromItem, iconSize, this.ImageTrash, false);
						if (commandButtonInfoFromItem.Type == CommandType.PlugIn)
						{
							if (bitmap != null)
							{
								toolStripItem.Image = bitmap;
							}
							else
							{
								this.LoadPluginDefaultImageFromItem(toolStripItem);
							}
						}
						else
						{
							toolStripItem.Image = bitmap;
						}
					}
					ToolStripDropDownButtonSB toolStripDropDownButtonSB = toolStripItem as ToolStripDropDownButtonSB;
					if (toolStripDropDownButtonSB != null)
					{
						toolStripDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
					}
				}
				this.toolStrip.ResumeLayout();
				this.toolStrip.RaiseOnResize();
				this.ResetMaxSize();
				this.ResetMinSize();
				this.Proxy.RefreshRebar();
			}
		}

		public void UpdateIconSize(PopupMenuCommand popupMenuCommand)
		{
			int iconSize = 16;
			switch (popupMenuCommand)
			{
			case PopupMenuCommand.ImageSizeSmall:
				iconSize = 16;
				break;
			case PopupMenuCommand.ImageSizeSmall24:
				iconSize = 24;
				break;
			case PopupMenuCommand.ImageSizeSmall32:
				iconSize = 32;
				break;
			case PopupMenuCommand.ImageSizeMedium:
				iconSize = 48;
				break;
			case PopupMenuCommand.ImageSizeLarge:
				iconSize = 96;
				break;
			case PopupMenuCommand.ImageSizeExtraLarge:
				iconSize = 256;
				break;
			}
			this.SetIconSize(iconSize);
		}

		void SaveAndSync(bool fCreateItems = false, CommandBarType additionalType = (CommandBarType)0)
		{
			if (this.timerWheel != null)
			{
				this.timerWheel.Enabled = false;
			}
			QCommandBar.SaveSettings(CommandBarSyncGenres.Items, this.BarType | additionalType);
			QCommandBar.Sync(CommandBarSyncGenres.Items, this.BarType | additionalType, this.explorerManager.Handle);
			if (fCreateItems)
			{
				this.CreateButtons();
			}
		}

		static void NotifyToOptionWindow(int message, CommandButtonInfo cbi)
		{
			IntPtr currentWindowHandle = OptionDialog.CurrentWindowHandle;
			if (currentWindowHandle != IntPtr.Zero)
			{
				if (message == 32768)
				{
					PInvoke.PostMessage(currentWindowHandle, 32768, cbi.ID, 0);
					return;
				}
				if (message != 32769)
				{
					return;
				}
				PInvoke.SendMessageTimeout(currentWindowHandle, 32769, (IntPtr)cbi.ID, IntPtr.Zero);
			}
		}

		IList<CommandButtonInfo> CommandButtonItems
		{
			get
			{
				return this.GetObjectForCommandBar<IList<CommandButtonInfo>>(CommandButtonManager.Items1st, CommandButtonManager.Items2nd, CommandButtonManager.VerticalItems);
			}
		}

		public void CreateButtons()
		{
			this.toolStrip.SuspendLayout();
			this.toolStrip.ShowItemToolTipsEx = Config.Bool(Scts.ShowTooltip);
			this.toolStrip.ImageScalingSize = new Size(this.IconSize, this.IconSize);
			if (!this.IsVertical)
			{
				if (this.Proxy.Shrunken)
				{
					this.Proxy.RestoreHeight = this.BarHeight;
				}
				else
				{
					this.Proxy.Height = this.BarHeight;
				}
			}
			if (this.viewFilter.Filtered)
			{
				this.ClearFilterBox(false);
				this.explorerManager.Explorer.Refresh();
			}
			this.ClearToolStripItems();
			this.explorerManager.PluginManager.ClearBackgroundMultiples();
			this.ClearImageCache();
			TextImageRelation textImageRelation = this.TextImageRelation;
			try
			{
				CommandButtonManager.EnterReadLock(this.BarType);
				foreach (CommandButtonInfo commandButtonInfo in this.CommandButtonItems)
				{
					ToolStripItem toolStripItem = null;
					if (commandButtonInfo.Type == CommandType.BuiltIn)
					{
						if (this.IsForbiddenBuiltinDuplication(commandButtonInfo.BuiltinCommand))
						{
							continue;
						}
						toolStripItem = this.CreateBuiltinButton(commandButtonInfo);
					}
					if (commandButtonInfo.Type == CommandType.PlugIn)
					{
						toolStripItem = this.CreatePluginItem(commandButtonInfo);
						if (toolStripItem != null && !string.IsNullOrEmpty(commandButtonInfo.DisplayText))
						{
							toolStripItem.Text = commandButtonInfo.DisplayText;
						}
					}
					else if (commandButtonInfo.Type == CommandType.ScriptingCommand)
					{
						toolStripItem = this.CreateScriptingCommandButton(commandButtonInfo);
					}
					else if (commandButtonInfo.Type == CommandType.File)
					{
						toolStripItem = this.CreateFileButton(commandButtonInfo);
					}
					else if (commandButtonInfo.Type == CommandType.Group)
					{
						toolStripItem = this.CreateGroupButton(commandButtonInfo);
					}
					if (toolStripItem != null)
					{
						toolStripItem.TextImageRelation = textImageRelation;
						ToolStripDropDownItem toolStripDropDownItem = toolStripItem as ToolStripDropDownItem;
						if (toolStripDropDownItem != null)
						{
							toolStripDropDownItem.DropDownOpening += this.topLevel_commandButton_DropDownOpening;
						}
						if (commandButtonInfo.Fixation != 0)
						{
							this.InsertBeforeFirstNotFixed(toolStripItem, false, false, false);
						}
						else
						{
							this.toolStrip.Items.Add(toolStripItem);
						}
					}
				}
			}
			finally
			{
				CommandButtonManager.ReleaseReadLock(this.BarType);
			}
			this.toolStrip.ResumeLayout();
			this.ResetMinSize();
			this.ResetMaxSize();
			this.Proxy.RefreshRebar();
			this.explorerManager.PluginManager.ClearBackgroundMultipleOrders();
			this.ItemCreated = true;
			this.explorerManager.OnCommandBarItemsCreated(this.Proxy.CommandControlOwner);
		}

		ToolStripItem CreateBuiltinButton(CommandButtonInfo cbi)
		{
			BuiltinCommandID commandID = (BuiltinCommandID)cbi.CommandID;
			ToolStripItem toolStripItem;
			switch (commandID)
			{
			case BuiltinCommandID.Separator:
				return new ToolStripSeparatorEx
				{
					Tag = cbi
				};
			case BuiltinCommandID.NavigationBack:
			case BuiltinCommandID.NavigationForward:
			{
				if (cbi.CommandID == 1)
				{
					if (this.CommandButtonItems.FirstOrDefault((CommandButtonInfo info) => info.CommandID == 2) == null)
					{
						goto IL_3E7;
					}
				}
				if (cbi.CommandID != 2)
				{
					toolStripItem = new ToolStripButtonSB(cbi);
					goto IL_473;
				}
				IL_3E7:
				ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB = new ToolStripSplitDropDownButtonSB(cbi);
				if (this.ddmbNavigation == null)
				{
					this.ddmbNavigation = new DropDownMenuBase(this.components, true, true, true);
					this.ddmbNavigation.ImageList = Graphic.ImageList;
					this.ddmbNavigation.Closed += this.builtInCommandDropDowns_Closed;
				}
				toolStripSplitDropDownButtonSB.DropDown = this.ddmbNavigation;
				toolStripSplitDropDownButtonSB.DropDownOpening += this.builtInCommandItems_DropDownOpening;
				toolStripSplitDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
				toolStripItem = toolStripSplitDropDownButtonSB;
				goto IL_473;
			}
			case BuiltinCommandID.Group:
			case BuiltinCommandID.RecentTab:
			case BuiltinCommandID.AppLauncher:
				break;
			case BuiltinCommandID.NewWindow:
			case BuiltinCommandID.Clone:
			case BuiltinCommandID.Lock:
				goto IL_46C;
			case BuiltinCommandID.MiscTool:
			{
				ToolStripDropDownButtonSB toolStripDropDownButtonSB = new ToolStripDropDownButtonSB(cbi);
				toolStripDropDownButtonSB.DropDown = this.CreateBuiltinMenuDropDownMiscTool();
				toolStripDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
				toolStripItem = toolStripDropDownButtonSB;
				goto IL_473;
			}
			case BuiltinCommandID.WindowTopMost:
				this.tsbTopMost = new ToolStripButtonSB(cbi);
				toolStripItem = this.tsbTopMost;
				goto IL_473;
			default:
				switch (commandID)
				{
				case BuiltinCommandID.RecentFile:
					break;
				case BuiltinCommandID.WindowOpacity:
				{
					ToolStripTrackBar toolStripTrackBar = new ToolStripTrackBar(cbi.DisplayText);
					toolStripTrackBar.ToolTipText = CommandBarImageHelper.MakeBuiltinTooltipStr(cbi.CommandID);
					toolStripTrackBar.Details = CommandBarImageHelper.MakeBuiltinDetailedTooltipStr(cbi.CommandID);
					toolStripTrackBar.ButtonInfo = cbi;
					int num;
					byte valueWithoutEvent;
					int num2;
					if (PInvoke.GetLayeredWindowAttributes(this.hwndExplorer, out num, out valueWithoutEvent, out num2))
					{
						toolStripTrackBar.SetValueWithoutEvent((int)valueWithoutEvent);
					}
					toolStripTrackBar.ValueChanged += this.trackBar_ValueChanged;
					return toolStripTrackBar;
				}
				case BuiltinCommandID.StopPreview:
					this.tssbPreviewStopMedia = new ToolStripSplitDropDownButtonSB(cbi);
					this.tssbPreviewStopMedia.ToolTipText = CommandBarImageHelper.MakeBuiltinTooltipStr(cbi.CommandID);
					this.tssbPreviewStopMedia.Details = CommandBarImageHelper.MakeBuiltinDetailedTooltipStr(cbi.CommandID);
					this.tssbPreviewStopMedia.UseAltImage = true;
					this.tssbPreviewStopMedia.Checked = Config.Bool(Scts.PreviewStop);
					this.tssbPreviewStopMedia.CheckOnClick = true;
					this.tssbPreviewStopMedia.CheckedChanged += this.tssbPreviewStopMedia_CheckedChanged;
					this.tssbPreviewStopMedia.Image = CommandControl.commandBarImageCache.CreateImageForInfo(cbi, this.IconSize, this.ImageTrash, false);
					this.tssbPreviewStopMedia.DisplayStyle = this.MakeItemDisplayStyle(cbi);
					this.tssbPreviewStopMedia.SetExtraButtonSize(this.IconSize, this.IsVertical);
					this.tssbPreviewStopMedia.DropDown = this.CreateBuiltinMenuDropDownStopPreview(false);
					this.tssbPreviewStopMedia.DropDownButtonEnabled = !this.tssbPreviewStopMedia.Checked;
					this.tssbPreviewStopMedia.DropDownOpening += this.builtInCommandItems_DropDownOpening;
					return this.tssbPreviewStopMedia;
				case BuiltinCommandID.FilterBox:
					this.filterBox = new ToolStripSearchBox(this.IconSize, this.IsVertical, Config.SearchBoxWidth, this.components, QEnvironment.InNightMode);
					using (Font iconTitleFont = SystemFonts.IconTitleFont)
					{
						this.filterBox.Font = new Font(iconTitleFont.FontFamily, Graphic.GetFontPixelSize(iconTitleFont.SizeInPoints, ExplorerManager.WindowScaling), FontStyle.Regular, GraphicsUnit.Pixel);
					}
					this.filterBox.ToolTipText = CommandBarImageHelper.MakeBuiltinTooltipStr(cbi.CommandID);
					this.filterBox.Details = CommandBarImageHelper.MakeBuiltinDetailedTooltipStr(cbi.CommandID);
					this.filterBox.ButtonInfo = cbi;
					this.filterBox.AutoSize = this.IsVertical;
					this.filterBox.SearchStart += this.searchBox_SearchStart;
					this.filterBox.SearchComplete += this.searchBox_SearchComplete;
					this.filterBox.ResizeComplete += this.searchBox_ResizeComplete;
					this.filterBox.Escaped += this.searchBox_Escaped;
					this.filterBox.GotFocus += this.searchBox_GotFocus;
					this.filterBox.LostFocus += this.searchBox_LostFocus;
					this.filterBox.AutoCompleteSourceUpdated += this.searchBox_AutoCompleteSourceUpdated;
					if (QEnvironment.InNightMode)
					{
						this.filterBox.ForeColor = ShellColors.Text;
						this.filterBox.BackColor = ShellColors.Default;
					}
					return this.filterBox;
				default:
					goto IL_46C;
				}
				break;
			}
			toolStripItem = this.CreateBuiltInDropDownButton(cbi);
			goto IL_473;
			IL_46C:
			toolStripItem = new ToolStripButtonSB(cbi);
			IL_473:
			toolStripItem.DisplayStyle = this.MakeItemDisplayStyle(cbi);
			toolStripItem.Image = CommandControl.commandBarImageCache.CreateImageForInfo(cbi, this.IconSize, this.ImageTrash, false);
			toolStripItem.ToolTipText = CommandBarImageHelper.MakeBuiltinTooltipStr(cbi.CommandID);
			IItemWithDetailInfo itemWithDetailInfo = toolStripItem as IItemWithDetailInfo;
			if (itemWithDetailInfo != null)
			{
				itemWithDetailInfo.Details = CommandBarImageHelper.MakeBuiltinDetailedTooltipStr(cbi.CommandID);
			}
			if ((cbi.BuiltinCommand == BuiltinCommandID.Clone || cbi.BuiltinCommand == BuiltinCommandID.Lock || cbi.BuiltinCommand == BuiltinCommandID.CloseAllButCurrent) && ExplorerManager.ToolbarManager.AllTabBarDisabled)
			{
				toolStripItem.Enabled = false;
			}
			return toolStripItem;
		}

		ToolStripDropDownButtonSB CreateBuiltInDropDownButton(CommandButtonInfo cbi)
		{
			ToolStripDropDownButtonSB toolStripDropDownButtonSB = new ToolStripDropDownButtonSB(cbi);
			toolStripDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
			toolStripDropDownButtonSB.DropDown = this.CreateBuiltInDropDown(cbi);
			toolStripDropDownButtonSB.DropDownOpening += this.builtInCommandItems_DropDownOpening;
			BuiltinCommandID commandID = (BuiltinCommandID)cbi.CommandID;
			switch (commandID)
			{
			case BuiltinCommandID.Group:
				toolStripDropDownButtonSB.Enabled = (GroupManager.ItemCount > 0 || Config.Bool(Scts.GroupMenuManagementItems));
				break;
			case BuiltinCommandID.RecentTab:
				toolStripDropDownButtonSB.Enabled = (RecentTabManager.ItemCount > 0);
				break;
			case BuiltinCommandID.AppLauncher:
				toolStripDropDownButtonSB.Enabled = LauncherManager.ItemExists;
				break;
			default:
				if (commandID == BuiltinCommandID.RecentFile)
				{
					toolStripDropDownButtonSB.Enabled = (RecentFileManager.ItemCount(false) > 0 || RecentFileManager.ItemCount(true) > 0);
				}
				break;
			}
			return toolStripDropDownButtonSB;
		}

		ToolStripDropDown CreateBuiltInDropDown(CommandButtonInfo cbi)
		{
			BuiltinCommandID commandID = (BuiltinCommandID)cbi.CommandID;
			switch (commandID)
			{
			case BuiltinCommandID.Group:
				break;
			case BuiltinCommandID.RecentTab:
				if (this.ddmrRecentlyClosed == null)
				{
					this.ddmrRecentlyClosed = new FolderDropDownMenu(this.components, true, false, true, base.Handle, true, false, true);
					this.ddmrRecentlyClosed.ImageList = Graphic.ImageList;
					this.ddmrRecentlyClosed.IncrementalSelector = this.IncrementalSelector;
					this.ddmrRecentlyClosed.ReorderEnabled = false;
					this.ddmrRecentlyClosed.ItemRightClicked += this.builtInCommandDropDowns_ItemRightClicked;
					this.ddmrRecentlyClosed.ItemClicked += this.builtInCommandDropDowns_ItemClicked;
					this.ddmrRecentlyClosed.Closed += this.builtInCommandDropDowns_Closed;
					this.ddmrRecentlyClosed.PreviewKeyDown += this.builtInCommandDropDowns_PreviewKeyDown;
				}
				return this.ddmrRecentlyClosed;
			case BuiltinCommandID.AppLauncher:
				if (this.ddmrAppLauncherButton == null)
				{
					this.ddmrAppLauncherButton = new FolderDropDownMenu(this.components, false, false, true, base.Handle, false, true, false);
					this.ddmrAppLauncherButton.ImageList = Graphic.ImageList;
					this.ddmrAppLauncherButton.IncrementalSelector = this.IncrementalSelector;
					this.ddmrAppLauncherButton.ReorderEnabled = true;
					this.ddmrAppLauncherButton.ExplorerHandle = this.hwndExplorer;
					this.ddmrAppLauncherButton.Name = "Software\\Quizo\\QTTabBar\\AppLauncher";
					this.ddmrAppLauncherButton.Renamable = true;
					this.ddmrAppLauncherButton.ItemRightClicked += this.builtInCommandDropDowns_ItemRightClicked;
					this.ddmrAppLauncherButton.ReorderFinished += this.builtInCommandDropDowns_ReorderFinished;
					this.ddmrAppLauncherButton.ItemClicked += this.builtInCommandDropDowns_ItemClicked;
					this.ddmrAppLauncherButton.Closed += this.builtInCommandDropDowns_Closed;
					this.ddmrAppLauncherButton.Renaming += MenuUtility.ApplicationLauncherMenu_Renaming;
					this.ddmrAppLauncherButton.Renamed += MenuUtility.ApplicationLauncherMenu_Renamed;
					this.ddmrAppLauncherButton.DropToMenu += this.AppLauncherDropDowns_DropToMenu;
					this.ddmrAppLauncherButton.QueryDropDescription += this.AppLauncherDropDowns_QueryDropDescription;
				}
				return this.ddmrAppLauncherButton;
			default:
				if (commandID == BuiltinCommandID.RecentFile)
				{
					if (this.ddmrRecentFiles == null)
					{
						this.ddmrRecentFiles = new DropDownMenuEx(this.components);
						this.ddmrRecentFiles.ImageList = Graphic.ImageList;
						this.ddmrRecentFiles.IncrementalSelector = this.IncrementalSelector;
						this.ddmrRecentFiles.ReorderEnabled = false;
						this.ddmrRecentFiles.DragParentWindow = this.hwndExplorer;
						this.ddmrRecentFiles.MenuMouseDown += MenuUtility.RecentFileMenu_MenuMouseDown;
						this.ddmrRecentFiles.MenuDragMove += MenuUtility.RecentFileMenu_MenuDragMove;
						this.ddmrRecentFiles.ItemRightClicked += this.builtInCommandDropDowns_ItemRightClicked;
						this.ddmrRecentFiles.ItemClicked += this.builtInCommandDropDowns_ItemClicked;
						this.ddmrRecentFiles.Closed += this.builtInCommandDropDowns_Closed;
						this.ddmrRecentFiles.PreviewKeyDown += this.builtInCommandDropDowns_PreviewKeyDown;
					}
					return this.ddmrRecentFiles;
				}
				break;
			}
			if (this.ddmrGroupButton == null)
			{
				this.ddmrGroupButton = new DropDownMenuEx(this.components, true, false);
				this.ddmrGroupButton.ImageList = Graphic.ImageList;
				this.ddmrGroupButton.IncrementalSelector = this.IncrementalSelector;
				this.ddmrGroupButton.ExplorerHandle = this.hwndExplorer;
				this.ddmrGroupButton.ReorderEnabled = true;
				this.ddmrGroupButton.Renamable = true;
				this.ddmrGroupButton.ProhibitedKey.Add("groupsManagement");
				this.ddmrGroupButton.ItemRightClicked += MenuUtility.GroupMenu_ItemRightClicked;
				this.ddmrGroupButton.ItemMiddleClicked += this.groupButtonDropDown_ItemMiddleClicked;
				this.ddmrGroupButton.ReorderFinished += this.builtInCommandDropDowns_ReorderFinished;
				this.ddmrGroupButton.ItemClicked += this.builtInCommandDropDowns_ItemClicked;
				this.ddmrGroupButton.Closed += this.builtInCommandDropDowns_Closed;
				this.ddmrGroupButton.Renaming += MenuUtility.GroupMenu_Renaming;
				this.ddmrGroupButton.Renamed += MenuUtility.GroupMenu_Renamed;
				this.ddmrGroupButton.PreviewKeyDown += this.builtInCommandDropDowns_PreviewKeyDown;
			}
			return this.ddmrGroupButton;
		}

		bool IsForbiddenBuiltinDuplication(BuiltinCommandID id)
		{
			return id != BuiltinCommandID.Separator && this.searchBuiltinCommandInToolStrip(id);
		}

		bool searchBuiltinCommandInToolStrip(BuiltinCommandID id)
		{
			foreach (object obj in this.toolStrip.Items)
			{
				CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem((ToolStripItem)obj);
				if (commandButtonInfoFromItem != null && commandButtonInfoFromItem.Type == CommandType.BuiltIn && commandButtonInfoFromItem.BuiltinCommand == id)
				{
					return true;
				}
			}
			return false;
		}

		ToolStripItem CreateFileButton(CommandButtonInfo cbi)
		{
			string text = cbi.DisplayText;
			string text2 = cbi.TooltipText;
			string details = cbi.StatusText;
			bool flag = true;
			byte[] idl;
			Bitmap image;
			using (ShellItem shellItem = cbi.CreateShellItemSimpleOnFail(this.hwndExplorer, ResolveOption.None, 0))
			{
				if (shellItem.Available)
				{
					idl = shellItem.IDL;
					image = CommandControl.commandBarImageCache.CreateImageForInfo(cbi, this.IconSize, this.ImageTrash, false);
					string text3 = shellItem.Path;
					if (PathString.IsNamespace(text3))
					{
						text3 = shellItem.DisplayName;
					}
					bool flag2 = false;
					if (PathString.IsDrive(text3) && shellItem.IsRemovable)
					{
						try
						{
							flag = DriveMonitor.IsReady(text3);
							if (flag)
							{
								string text4;
								if (CommandButtonManager.dicVolumeDisplayNames.TryGetValue(PathString.GetVolumeSerialNumber(text3), out text4))
								{
									flag2 = true;
									text = text4;
								}
								else
								{
									string defaultRemovableDriveDisplayName = PathString.GetDefaultRemovableDriveDisplayName(text3, shellItem.DisplayName);
									if (cbi.DisplayText == defaultRemovableDriveDisplayName)
									{
										text = shellItem.DisplayName;
									}
								}
							}
							goto IL_F3;
						}
						catch
						{
							flag = false;
							goto IL_F3;
						}
					}
					if (!cbi.IsSlow && !shellItem.Validate())
					{
						flag = false;
					}
					IL_F3:
					text2 = ((cbi.TextLabelEnabled || cbi.DisplayText == text3) ? string.Empty : (flag2 ? (text + "\r\n") : (cbi.DisplayText + "\r\n"))) + text3 + ((cbi.IsSlow || !flag) ? string.Empty : ("\r\n" + ShellMethods.GetShellInfoTipText(shellItem.PIDL, false)));
					details = text2.Replace("\r\n", ", ");
				}
				else
				{
					idl = null;
					image = CommandControl.commandBarImageCache.GetUnknownIcon(this.IconSize, this.ImageTrash, false);
					text2 = cbi.Path;
					flag = PathString.IsNetwork(cbi.Path);
				}
			}
			switch (cbi.SubType)
			{
			default:
				return new ToolStripButtonSB(cbi)
				{
					Text = text,
					DisplayStyle = this.MakeItemDisplayStyle(cbi),
					ToolTipText = text2,
					Details = details,
					Image = image,
					Enabled = flag
				};
			case CommandSubType.DropDown:
			{
				ToolStripDropDownButtonSB toolStripDropDownButtonSB = new ToolStripDropDownButtonSB(cbi);
				toolStripDropDownButtonSB.DisplayStyle = this.MakeItemDisplayStyle(cbi);
				toolStripDropDownButtonSB.Text = text;
				toolStripDropDownButtonSB.ToolTipText = text2;
				toolStripDropDownButtonSB.Details = details;
				toolStripDropDownButtonSB.Image = image;
				toolStripDropDownButtonSB.Enabled = (flag || !cbi.ExpandTypeDependentMembers);
				toolStripDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
				if (cbi.ExpandTypeDependentMembers)
				{
					if (cbi.IsGroupFile)
					{
						toolStripDropDownButtonSB.DropDown = this.CreateSubDirTip().CreateGroupFileDropDown(new GroupFileResolver(cbi.Path), this.TipSource);
					}
					else
					{
						toolStripDropDownButtonSB.DropDown = this.CreateSubDirTip().CreateDirectoryDropDown(idl, this.TipSource, null, TargetView.Default);
					}
				}
				else
				{
					toolStripDropDownButtonSB.DropDown = this.CreateDefaultCommandDropDown();
				}
				return toolStripDropDownButtonSB;
			}
			case CommandSubType.Split:
			{
				ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB = new ToolStripSplitDropDownButtonSB(cbi);
				toolStripSplitDropDownButtonSB.DisplayStyle = this.MakeItemDisplayStyle(cbi);
				toolStripSplitDropDownButtonSB.Text = text;
				toolStripSplitDropDownButtonSB.ToolTipText = text2;
				toolStripSplitDropDownButtonSB.Details = details;
				toolStripSplitDropDownButtonSB.Image = image;
				toolStripSplitDropDownButtonSB.ButtonEnabled = flag;
				toolStripSplitDropDownButtonSB.DropDownButtonEnabled = (flag || !cbi.ExpandTypeDependentMembers);
				toolStripSplitDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
				if (cbi.ExpandTypeDependentMembers)
				{
					if (cbi.IsGroupFile)
					{
						toolStripSplitDropDownButtonSB.DropDown = this.CreateSubDirTip().CreateGroupFileDropDown(new GroupFileResolver(cbi.Path), this.TipSource);
					}
					else
					{
						toolStripSplitDropDownButtonSB.DropDown = this.CreateSubDirTip().CreateDirectoryDropDown(idl, this.TipSource, null, TargetView.Default);
					}
				}
				else
				{
					toolStripSplitDropDownButtonSB.DropDown = this.CreateDefaultCommandDropDown();
				}
				return toolStripSplitDropDownButtonSB;
			}
			}
		}

		ToolStripItem CreateGroupButton(CommandButtonInfo cbi)
		{
			Bitmap image = CommandControl.commandBarImageCache.CreateImageForInfo(cbi, this.IconSize, this.ImageTrash, false);
			bool flag = true;
			string text = cbi.DisplayText ?? string.Empty;
			string toolTipText;
			string details;
			if (cbi.GroupNames != null)
			{
				int num = 0;
				int num2 = 0;
				string text2 = string.Empty;
				foreach (string text3 in cbi.GroupNames)
				{
					num++;
					text2 = text2 + text3 + ", ";
					GroupItemInfo groupItemInfo;
					if (GroupManager.TryGet(text3, out groupItemInfo))
					{
						num2 += groupItemInfo.Items.Count;
					}
				}
				text2 = text2.TrimEnd(new char[]
				{
					',',
					' '
				});
				string str = StringResources.PluralizeWithFormat(StringResources.Global._Global[0], num2);
				toolTipText = StringResources.VersatileBar.Menu[21] + text2 + "\r\n" + str;
				details = StringResources.VersatileBar.Menu[21] + text2 + ", " + str;
				if (string.IsNullOrEmpty(text))
				{
					string[] groupNames = cbi.GroupNames;
					int i = 0;
					if (i < groupNames.Length)
					{
						text = groupNames[i];
					}
				}
			}
			else
			{
				flag = false;
				details = (toolTipText = StringResources.VersatileBar.Menu[21] + "No members.");
			}
			switch (cbi.SubType)
			{
			default:
				return new ToolStripButtonSB(cbi)
				{
					Text = text,
					DisplayStyle = this.MakeItemDisplayStyle(cbi),
					Image = image,
					Enabled = flag,
					ToolTipText = toolTipText,
					Details = details
				};
			case CommandSubType.DropDown:
			{
				ToolStripDropDownButtonSB toolStripDropDownButtonSB = new ToolStripDropDownButtonSB(cbi);
				toolStripDropDownButtonSB.Text = text;
				toolStripDropDownButtonSB.DisplayStyle = this.MakeItemDisplayStyle(cbi);
				toolStripDropDownButtonSB.Image = image;
				toolStripDropDownButtonSB.Enabled = (flag || !cbi.ExpandTypeDependentMembers);
				toolStripDropDownButtonSB.Details = details;
				toolStripDropDownButtonSB.ToolTipText = toolTipText;
				toolStripDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
				if (cbi.ExpandTypeDependentMembers)
				{
					toolStripDropDownButtonSB.DropDown = this.CreateSubDirTip().CreateGroupFileDropDown(new GroupFileResolver(GroupItemInfo.FromNames(cbi.GroupNames)), this.TipSource);
				}
				else
				{
					toolStripDropDownButtonSB.DropDown = this.CreateDefaultCommandDropDown();
				}
				return toolStripDropDownButtonSB;
			}
			case CommandSubType.Split:
			{
				ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB = new ToolStripSplitDropDownButtonSB(cbi);
				toolStripSplitDropDownButtonSB.Text = text;
				toolStripSplitDropDownButtonSB.DisplayStyle = this.MakeItemDisplayStyle(cbi);
				toolStripSplitDropDownButtonSB.Image = image;
				toolStripSplitDropDownButtonSB.ButtonEnabled = flag;
				toolStripSplitDropDownButtonSB.DropDownButtonEnabled = (flag || !cbi.ExpandTypeDependentMembers);
				toolStripSplitDropDownButtonSB.Details = details;
				toolStripSplitDropDownButtonSB.ToolTipText = toolTipText;
				toolStripSplitDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
				if (cbi.ExpandTypeDependentMembers)
				{
					toolStripSplitDropDownButtonSB.DropDown = this.CreateSubDirTip().CreateGroupFileDropDown(new GroupFileResolver(GroupItemInfo.FromNames(cbi.GroupNames)), this.TipSource);
				}
				else
				{
					toolStripSplitDropDownButtonSB.DropDown = this.CreateDefaultCommandDropDown();
				}
				return toolStripSplitDropDownButtonSB;
			}
			}
		}

		ToolStripItem CreateScriptingCommandButton(CommandButtonInfo cbi)
		{
			Bitmap image = CommandControl.commandBarImageCache.CreateImageForInfo(cbi, this.IconSize, this.ImageTrash, false);
			switch (cbi.SubType)
			{
			default:
				return new ToolStripButtonSB(cbi)
				{
					DisplayStyle = this.MakeItemDisplayStyle(cbi),
					Image = image,
					Details = cbi.StatusText,
					ToolTipText = cbi.TooltipText
				};
			case CommandSubType.DropDown:
			{
				ToolStripDropDownButtonSB toolStripDropDownButtonSB = new ToolStripDropDownButtonSB(cbi);
				toolStripDropDownButtonSB.DisplayStyle = this.MakeItemDisplayStyle(cbi);
				toolStripDropDownButtonSB.Image = image;
				toolStripDropDownButtonSB.Details = cbi.StatusText;
				toolStripDropDownButtonSB.ToolTipText = cbi.TooltipText;
				toolStripDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
				toolStripDropDownButtonSB.DropDown = this.CreateDefaultCommandDropDown();
				return toolStripDropDownButtonSB;
			}
			case CommandSubType.Split:
			{
				ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB = new ToolStripSplitDropDownButtonSB(cbi);
				toolStripSplitDropDownButtonSB.DisplayStyle = this.MakeItemDisplayStyle(cbi);
				toolStripSplitDropDownButtonSB.Image = image;
				toolStripSplitDropDownButtonSB.Details = cbi.StatusText;
				toolStripSplitDropDownButtonSB.ToolTipText = cbi.TooltipText;
				toolStripSplitDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
				toolStripSplitDropDownButtonSB.DropDown = this.CreateDefaultCommandDropDown();
				return toolStripSplitDropDownButtonSB;
			}
			}
		}

		ToolStripItem CreateSubItem(CommandButtonInfo cbiSub, DropDownMenuEx ddmr)
		{
			ToolStripItem toolStripItem = null;
			switch (cbiSub.Type)
			{
			case CommandType.BuiltIn:
				toolStripItem = this.CreateBuiltinMenuItem(cbiSub);
				if (CommandButtonInfo.BuiltInSubCommandHasMenu(cbiSub.BuiltinCommand) || cbiSub.SubType == CommandSubType.Normal)
				{
					return toolStripItem;
				}
				break;
			case CommandType.ScriptingCommand:
				toolStripItem = this.CreateScriptingCommandMenuItem(cbiSub);
				break;
			case CommandType.File:
				toolStripItem = this.CreateFileMenuItem(cbiSub);
				break;
			case CommandType.Group:
				toolStripItem = this.CreateGroupMenuItem(cbiSub, ddmr);
				break;
			}
			if (cbiSub.SubType == CommandSubType.Normal)
			{
				return toolStripItem;
			}
			ToolStripMenuItem toolStripMenuItem = toolStripItem as ToolStripMenuItem;
			if (toolStripMenuItem != null && toolStripMenuItem.Enabled)
			{
				ToolStripDropDown dropDown = null;
				if (cbiSub.ExpandTypeDependentMembers)
				{
					if (cbiSub.IsGroupFile)
					{
						dropDown = this.CreateSubDirTip().CreateGroupFileDropDown(new GroupFileResolver(cbiSub.Path), this.TipSource);
					}
					else if (cbiSub.IsFolder)
					{
						dropDown = this.CreateSubDirTip().CreateDirectoryDropDown(cbiSub.IDL, this.TipSource, null, TargetView.Default);
					}
					else if (cbiSub.Type == CommandType.Group)
					{
						return toolStripItem;
					}
				}
				else if (cbiSub.SubItems != null && cbiSub.SubItems.Count > 0)
				{
					dropDown = this.CreateDefaultCommandDropDown();
				}
				toolStripMenuItem.DropDown = dropDown;
			}
			return toolStripItem;
		}

		ToolStripItem CreateGroupMenuItem(CommandButtonInfo cbiSub, DropDownMenuEx ddmr)
		{
			if (cbiSub.GroupNames == null)
			{
				return new QMenuItem(cbiSub)
				{
					Enabled = false
				};
			}
			if (cbiSub.GroupNames.Length == 1 || cbiSub.SubType == CommandSubType.Normal)
			{
				GroupItemInfo groupItemInfo;
				if (GroupManager.TryGet(cbiSub.GroupNames[0], out groupItemInfo) && groupItemInfo.Items.Count > 0)
				{
					QMenuItem qmenuItem = MenuUtility.CreateGroupItemCore(ddmr, groupItemInfo, new ToolStripItemClickedEventHandler(this.groupSubItems_Click), new EventHandler<ItemRightClickedEventArgs>(this.builtInCommandDropDowns_ItemRightClicked), new EventPack(new Func<SubDirTip>(this.CreateSubDirTip), this.TipSource)
					{
						TargetView = cbiSub.TargetView
					}, cbiSub.ExpandTypeDependentMembers && cbiSub.SubType > CommandSubType.Normal, Config.Bool(Scts.GroupFolderMenuForSubItems), false);
					qmenuItem.Text = cbiSub.DisplayText;
					qmenuItem.ButtonInfo = cbiSub;
					return qmenuItem;
				}
				return new QMenuItem(cbiSub)
				{
					Enabled = false
				};
			}
			else
			{
				DropDownMenuEx dropDownMenuEx = new DropDownMenuEx(null);
				string[] groupNames = cbiSub.GroupNames;
				for (int i = 0; i < groupNames.Length; i++)
				{
					GroupItemInfo groupItemInfo2;
					if (GroupManager.TryGet(groupNames[i], out groupItemInfo2) && groupItemInfo2.Items.Count > 0)
					{
						dropDownMenuEx.Items.Add(MenuUtility.CreateGroupItemCore(dropDownMenuEx, groupItemInfo2, new ToolStripItemClickedEventHandler(this.groupSubItems_Click), new EventHandler<ItemRightClickedEventArgs>(this.builtInCommandDropDowns_ItemRightClicked), new EventPack(new Func<SubDirTip>(this.CreateSubDirTip), this.TipSource)
						{
							TargetView = cbiSub.TargetView
						}, cbiSub.ExpandTypeDependentMembers, Config.Bool(Scts.GroupFolderMenuForSubItems), false));
					}
					else
					{
						QMenuItem qmenuItem2 = new QMenuItem(cbiSub);
						qmenuItem2.Enabled = false;
						dropDownMenuEx.Items.Add(qmenuItem2);
					}
				}
				if (dropDownMenuEx.Items.Count > 0)
				{
					dropDownMenuEx.ItemClicked += this.groupItemRootDropDown_ItemClicked;
					dropDownMenuEx.ImageList = Graphic.ImageList;
					return new QMenuItem(cbiSub)
					{
						DropDown = dropDownMenuEx,
						ImageKey = dropDownMenuEx.Items[0].ImageKey
					};
				}
				dropDownMenuEx.Dispose();
				return new QMenuItem(cbiSub)
				{
					Enabled = false
				};
			}
		}

		void groupItemRootDropDown_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				QMenuItem qmenuItem2 = qmenuItem.OwnerItem as QMenuItem;
				if (qmenuItem2 != null)
				{
					GroupItemInfo groupItemInfo = qmenuItem.GroupItemInfo;
					qmenuItem.GetRootDropDown().Close(ToolStripDropDownCloseReason.ItemClicked);
					this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.Group, groupItemInfo.Name, (BarCommandOptions)0)
					{
						TargetView = qmenuItem2.ButtonInfo.TargetView
					});
				}
			}
		}

		ToolStripItem CreateBuiltinMenuItem(CommandButtonInfo cbi)
		{
			BuiltinCommandID commandID = (BuiltinCommandID)cbi.CommandID;
			if (commandID != BuiltinCommandID.Separator)
			{
				if (commandID - BuiltinCommandID.Group > 2)
				{
					switch (commandID)
					{
					case BuiltinCommandID.RecentFile:
						goto IL_2D;
					case BuiltinCommandID.WindowOpacity:
					case BuiltinCommandID.FilterBox:
						return null;
					}
					QMenuItem qmenuItem = new QMenuItem(cbi);
					this.LoadImageForMenuItem(qmenuItem);
					qmenuItem.ToolTipText = CommandBarImageHelper.MakeBuiltinTooltipStr(cbi.CommandID);
					qmenuItem.Details = CommandBarImageHelper.MakeBuiltinDetailedTooltipStr(cbi.CommandID);
					if (cbi.BuiltinCommand == BuiltinCommandID.MiscTool)
					{
						qmenuItem.DropDown = this.CreateBuiltinMenuDropDownMiscTool();
					}
					else if (cbi.BuiltinCommand == BuiltinCommandID.StopPreview)
					{
						qmenuItem.DropDown = this.CreateBuiltinMenuDropDownStopPreview(true);
						qmenuItem.DropDownOpening += this.builtInCommandItems_DropDownOpening;
					}
					return qmenuItem;
				}
				IL_2D:
				return this.CreateBuiltInDropDownMenuItem(cbi);
			}
			return new ToolStripSeparatorEx();
		}

		ToolStripDropDown CreateBuiltinMenuDropDownMiscTool()
		{
			DropDownMenuBase dropDownMenuBase = new DropDownMenuBase(this.components);
			dropDownMenuBase.ShowCheckMargin = RendererProvider.RequiresCheckMargin;
			dropDownMenuBase.ShowImageMargin = false;
			dropDownMenuBase.Items.AddRange(new ToolStripItem[]
			{
				new QMenuItem(StringResources.ButtonBar.Menu[2], BarCommand.ClipboardSelectionPaths),
				new QMenuItem(StringResources.ButtonBar.Menu[3], BarCommand.ClipboardSelectionNames),
				new QMenuItem(StringResources.ButtonBar.Menu[4], BarCommand.ClipboardCurrentPath),
				new QMenuItem(StringResources.ButtonBar.Menu[5], BarCommand.ClipboardCurrentName),
				new QMenuItem(StringResources.ButtonBar.Menu[6], BarCommand.ShowHashWindowForSelection),
				new QMenuItem(StringResources.ButtonBar.Menu[7], BarCommand.ClipboardAllTabPaths)
			});
			bool flag = Config.Bool(Scts.ShowTooltip) && Config.Bool(Scts.DetailTooltip);
			for (int i = 0; i < dropDownMenuBase.Items.Count; i++)
			{
				QMenuItem qmenuItem = dropDownMenuBase.Items[i] as QMenuItem;
				qmenuItem.Details = StringResources.ButtonBar.Tooltip[i + 24];
				if (flag)
				{
					qmenuItem.ToolTipText = qmenuItem.Details;
				}
			}
			dropDownMenuBase.ItemClicked += this.copyButtonDropDown_ItemClicked;
			dropDownMenuBase.Opening += this.copyButtonDropDown_Opening;
			dropDownMenuBase.Closed += this.builtInCommandDropDowns_Closed;
			return dropDownMenuBase;
		}

		ToolStripDropDown CreateBuiltinMenuDropDownStopPreview(bool fSubItem = false)
		{
			DropDownMenuBase dropDownMenuBase = new DropDownMenuBase(this.components);
			if (fSubItem)
			{
				dropDownMenuBase.Items.AddRange(new ToolStripItem[]
				{
					new QMenuItem(PopupMenuCommand.StopPreview, MenuGenre.CommandBarBuilin, StringResources.ButtonBar.Buttons[22], StringResources.ButtonBar.Tooltip[22], null),
					new ToolStripSeparatorEx()
				});
			}
			ToolStripItemCollection items = dropDownMenuBase.Items;
			ToolStripItem[] toolStripItems = new ToolStripMenuItem[]
			{
				new QMenuItem(PopupMenuCommand.StopPreviewPicture, MenuGenre.CommandBarBuilin, StringResources.ButtonBar.Menu[11], StringResources.ButtonBar.Tooltip[32], null),
				new QMenuItem(PopupMenuCommand.StopPreviewMovie, MenuGenre.CommandBarBuilin, StringResources.ButtonBar.Menu[12], StringResources.ButtonBar.Tooltip[33], null),
				new QMenuItem(PopupMenuCommand.StopPreviewText, MenuGenre.CommandBarBuilin, StringResources.ButtonBar.Menu[13], StringResources.ButtonBar.Tooltip[34], null)
			};
			items.AddRange(toolStripItems);
			dropDownMenuBase.ItemClicked += this.builtInCommandDropDowns_ItemClicked;
			return dropDownMenuBase;
		}

		QMenuItem CreateBuiltInDropDownMenuItem(CommandButtonInfo cbi)
		{
			QMenuItem qmenuItem = new QMenuItem(cbi);
			this.LoadImageForMenuItem(qmenuItem);
			qmenuItem.Details = CommandBarImageHelper.MakeBuiltinDetailedTooltipStr(cbi.CommandID);
			qmenuItem.DropDown = this.CreateBuiltInDropDown(cbi);
			if (qmenuItem.DropDown.Items.Count == 0)
			{
				qmenuItem.DropDown.Items.Add(MenuUtility.CreateDummyItem(false));
			}
			qmenuItem.DropDownOpening += this.builtInCommandItems_DropDownOpening;
			BuiltinCommandID commandID = (BuiltinCommandID)cbi.CommandID;
			switch (commandID)
			{
			case BuiltinCommandID.Group:
				qmenuItem.Enabled = (GroupManager.ItemCount > 0 || Config.Bool(Scts.GroupMenuManagementItems));
				break;
			case BuiltinCommandID.RecentTab:
				qmenuItem.Enabled = (RecentTabManager.ItemCount > 0);
				break;
			case BuiltinCommandID.AppLauncher:
				qmenuItem.Enabled = LauncherManager.ItemExists;
				break;
			default:
				if (commandID == BuiltinCommandID.RecentFile)
				{
					qmenuItem.Enabled = (RecentFileManager.ItemCount(false) > 0 || RecentFileManager.ItemCount(true) > 0);
				}
				break;
			}
			return qmenuItem;
		}

		QMenuItem CreateFileMenuItem(CommandButtonInfo cbi)
		{
			QMenuItem result;
			using (ShellItem shellItem = cbi.CreateShellItemSimpleOnFail(IntPtr.Zero, ResolveOption.None, 0))
			{
				QMenuItem qmenuItem = new QMenuItem(cbi);
				if (shellItem.Available)
				{
					qmenuItem.IDL = shellItem.IDL;
					qmenuItem.Path = shellItem.Path;
					this.LoadImageForMenuItem(qmenuItem);
					string text = shellItem.Path;
					if (PathString.IsNamespace(text))
					{
						text = shellItem.DisplayName;
					}
					bool flag = false;
					if (PathString.IsDrive(text) && shellItem.IsRemovable)
					{
						try
						{
							qmenuItem.Enabled = DriveMonitor.IsReady(text);
							if (qmenuItem.Enabled)
							{
								string text2;
								if (CommandButtonManager.dicVolumeDisplayNames.TryGetValue(PathString.GetVolumeSerialNumber(text), out text2))
								{
									flag = true;
									qmenuItem.Text = text2;
								}
								else
								{
									string defaultRemovableDriveDisplayName = PathString.GetDefaultRemovableDriveDisplayName(text, shellItem.DisplayName);
									if (cbi.DisplayText == defaultRemovableDriveDisplayName)
									{
										qmenuItem.Text = shellItem.DisplayName;
									}
								}
							}
							goto IL_E7;
						}
						catch
						{
							qmenuItem.Enabled = false;
							goto IL_E7;
						}
					}
					if (!cbi.IsSlow && !shellItem.Validate())
					{
						qmenuItem.Enabled = false;
					}
					IL_E7:
					string str = (cbi.TextLabelEnabled || cbi.DisplayText == text) ? string.Empty : (flag ? (qmenuItem.Text + "\r\n") : (cbi.DisplayText + "\r\n"));
					qmenuItem.ToolTipText = str + text + ((cbi.IsSlow || !qmenuItem.Enabled) ? string.Empty : ("\r\n" + ShellMethods.GetShellInfoTipText(shellItem.PIDL, false)));
					qmenuItem.Details = qmenuItem.ToolTipText.Replace("\r\n", ", ");
				}
				else
				{
					qmenuItem.Enabled = false;
				}
				result = qmenuItem;
			}
			return result;
		}

		QMenuItem CreateScriptingCommandMenuItem(CommandButtonInfo cbi)
		{
			QMenuItem qmenuItem = new QMenuItem(cbi);
			this.LoadImageForMenuItem(qmenuItem);
			qmenuItem.Details = cbi.StatusText;
			qmenuItem.ToolTipText = cbi.TooltipText;
			return qmenuItem;
		}

		ToolStripDropDown CreateDefaultCommandDropDown()
		{
			DropDownMenuEx dropDownMenuEx = new DropDownMenuEx(null, false, false, false);
			dropDownMenuEx.ImageList = Graphic.ImageList;
			dropDownMenuEx.IncrementalSelector = this.IncrementalSelector;
			dropDownMenuEx.Items.Add(MenuUtility.CreateDummyItem(true));
			dropDownMenuEx.Opening += this.commandButtonDropDown_Opening;
			dropDownMenuEx.ItemClicked += this.commandButtonDropDown_ItemClicked;
			dropDownMenuEx.ItemMiddleClicked += this.commandButtonDropDown_ItemMiddleClicked;
			dropDownMenuEx.ItemRightClicked += this.commandButtonDropDown_ItemRightClicked;
			dropDownMenuEx.MenuMouseDown += this.commandButtonDropDown_MenuMouseDown;
			dropDownMenuEx.MenuDragMove += this.commandButtonDropDown_MenuDragMove;
			return dropDownMenuEx;
		}

		void ValidateSubItemsOnOpening(IEnumerable<ICommandButton> items)
		{
		}

		ToolStripItemDisplayStyle MakeItemDisplayStyle(CommandButtonInfo cbi)
		{
			if (cbi.ImageDisabled)
			{
				return ToolStripItemDisplayStyle.Text;
			}
			if (!this.ShowTextLabel)
			{
				return ToolStripItemDisplayStyle.Image;
			}
			if (!cbi.TextLabelEnabled)
			{
				return ToolStripItemDisplayStyle.Image;
			}
			return ToolStripItemDisplayStyle.ImageAndText;
		}

		Image LoadImageForPluginItem(IPluginClient instance, CommandButtonInfo cbi)
		{
			Image image = CommandControl.commandBarImageCache.CreateImageForInfo(cbi, this.IconSize, this.ImageTrash, false);
			if (image == null)
			{
				try
				{
					IPluginItemWithImage pluginItemWithImage = instance as IPluginItemWithImage;
					if (pluginItemWithImage != null)
					{
						image = pluginItemWithImage.GetItemImage(this.IconSize, 0);
						if (image != null)
						{
							image = Graphic.CreateScaledBitmap(image, this.IconSize, this.IconSize, Graphic.GetInterpolationModeFromSize(image.Width, this.IconSize));
							this.ImageTrash.Add(image);
						}
					}
					else
					{
						IBarButton barButton = instance as IBarButton;
						if (barButton != null)
						{
							image = barButton.GetImage(this.IconSize > 16 || base.Dpi >= 144);
							if (image != null)
							{
								image = Graphic.CreateScaledBitmap(image, this.IconSize, this.IconSize, Graphic.GetInterpolationModeFromSize(image.Width, this.IconSize));
								this.ImageTrash.Add(image);
							}
						}
					}
				}
				catch (Exception ex)
				{
					PluginManager.HandlePluginException(ex, this.hwndExplorer, cbi.PluginID, "Refreshing plugin image and text.");
				}
				if (image == null)
				{
					image = CommandControl.commandBarImageCache.GetUnknownIcon(this.IconSize, this.ImageTrash, false);
				}
			}
			return image;
		}

		void LoadPluginDefaultImageFromItem(ToolStripItem tsi)
		{
			ICommandButton commandButton = tsi as ICommandButton;
			if (commandButton != null)
			{
				if (commandButton.PluginClient != null)
				{
					tsi.Image = this.LoadImageForPluginItem(commandButton.PluginClient, commandButton.ButtonInfo);
					return;
				}
			}
			else
			{
				CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(tsi);
				Plugin plugin;
				if (commandButtonInfoFromItem != null && this.explorerManager.PluginManager.TryGetPlugin(commandButtonInfoFromItem.PluginID, out plugin))
				{
					int index = 0;
					if (plugin.Instance is IBarMultipleCustomItems)
					{
						this.dicPluginCustomItem.TryGetValue(tsi, out index);
					}
					this.NotifyCustomButtonIconSize(plugin, index);
				}
			}
		}

		void NotifyCustomButtonIconSize(Plugin plugin, int index)
		{
			IPluginItemWithImage pluginItemWithImage = plugin.Instance as IPluginItemWithImage;
			if (pluginItemWithImage != null)
			{
				pluginItemWithImage.GetItemImage(this.IconSize, index);
			}
		}

		void LoadImageForMenuItem(QMenuItem qmi)
		{
			if (!string.IsNullOrEmpty(qmi.ButtonInfo.IconResource))
			{
				qmi.ImageKey = Graphic.EnsureImageKeyFromIconResource(qmi.ButtonInfo.IconResource, Graphic.ImageList);
				return;
			}
			switch (qmi.ButtonInfo.Type)
			{
			case CommandType.BuiltIn:
				qmi.Image = CommandControl.commandBarImageCache.CreateImageForInfo(qmi.ButtonInfo, Graphic.GetSmallIconSize(base.Scaling).Width, this.ImageTrash, false);
				return;
			case CommandType.ScriptingCommand:
				qmi.Image = CommandControl.commandBarImageCache.CreateImageForInfo(qmi.ButtonInfo, Graphic.GetSmallIconSize(base.Scaling).Width, this.ImageTrash, false);
				break;
			case CommandType.PlugIn:
				break;
			case CommandType.File:
				qmi.SetImageReservationKey(qmi.Path, null);
				return;
			case CommandType.Group:
				if (qmi.GroupItemInfo != null)
				{
					qmi.IDL = qmi.GroupItemInfo.Items[0];
					if (string.IsNullOrEmpty(qmi.GroupItemInfo.IconResource))
					{
						qmi.SetImageReservationKey(qmi.GroupItemInfo.EnsurePath(0), null);
						return;
					}
					qmi.ImageKey = Graphic.EnsureImageKeyFromIconResource(qmi.GroupItemInfo.IconResource, Graphic.ImageList);
					return;
				}
				break;
			default:
				return;
			}
		}

		void OnTravelLogDropDownOpening(ToolStripDropDownItem button)
		{
			while (button.DropDownItems.Count > 0)
			{
				button.DropDownItems[0].Dispose();
			}
			TabBarBase tabBarBase = null;
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(button);
			if (commandButtonInfoFromItem != null)
			{
				switch (commandButtonInfoFromItem.TargetView)
				{
				case TargetView.None:
					tabBarBase = this.explorerManager.GetFocusedTabBar();
					goto IL_CF;
				case TargetView.Second:
					if (this.explorerManager.Toolbars.IsSecondViewBarTabAvailable)
					{
						tabBarBase = this.explorerManager.Toolbars.SecondViewBar;
						goto IL_CF;
					}
					goto IL_CF;
				case TargetView.Third:
					if (this.explorerManager.Toolbars.IsThirdViewBarTabAvailable)
					{
						tabBarBase = this.explorerManager.Toolbars.ThirdViewBar;
						goto IL_CF;
					}
					goto IL_CF;
				}
				tabBarBase = (this.explorerManager.Toolbars.IsTabBarAvailable ? this.explorerManager.Toolbars.TabBar : null);
			}
			IL_CF:
			if (tabBarBase != null)
			{
				List<QMenuItem> list = tabBarBase.CreateNavBtnMenuItems(true);
				if (list.Count != 0)
				{
					ToolStripItemCollection dropDownItems = button.DropDownItems;
					ToolStripItem[] toolStripItems = list.ToArray();
					dropDownItems.AddRange(toolStripItems);
					button.DropDownItems.AddRange(tabBarBase.CreateBranchMenu(true, this.components).ToArray());
					((ToolStripSplitDropDownButtonSB)button).InitializeDropDownClickedEvent(new ToolStripItemClickedEventHandler(tabBarBase.travelLogDropDown_ItemClicked));
					return;
				}
			}
			((ToolStripSplitDropDownButtonSB)button).InitializeDropDownClickedEvent(null);
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem("none");
			toolStripMenuItem.Enabled = false;
			button.DropDownItems.Add(toolStripMenuItem);
		}

		void OnGroupDropDownOpening(ToolStripDropDownItem dropDownItem, CommandButtonInfo cbi)
		{
			if (GroupManager.IsDirtyFor(this.ddmrGroupButton))
			{
				MenuUtility.CreateGroupItems(dropDownItem, new EventHandler(this.groupManagementItems_Click), new ToolStripItemClickedEventHandler(this.groupSubItems_Click), new EventHandler<ItemRightClickedEventArgs>(this.builtInCommandDropDowns_ItemRightClicked), new EventPack(new Func<SubDirTip>(this.CreateSubDirTip), this.TipSource)
				{
					TargetView = cbi.TargetView
				});
			}
			else if (this.subDirTip != null)
			{
				this.subDirTip.UpdateEventInfo(this.TipSource, cbi.TargetView);
			}
			this.ddmrGroupButton.TargetView = cbi.TargetView;
		}

		void OnAppLauncherDropDownOpening(CommandButtonInfo cbi)
		{
			if (LauncherManager.ItemExists && this.ddmrAppLauncherButton != null)
			{
				if (LauncherManager.IsDirtyFor(this.toolStrip))
				{
					while (this.ddmrAppLauncherButton.Items.Count > 0)
					{
						this.ddmrAppLauncherButton.Items[0].Dispose();
					}
				}
				TargetView targetView = CommandInvoker.MakeTargetViewFromCommandAndEnvironment(cbi.TargetView, this.explorerManager.GetFocusedTargetView(false));
				if (this.ddmrAppLauncherButton.Items.Count == 0)
				{
					this.lstTokenedItems.Clear();
					List<ToolStripItem> list = MenuUtility.CreateAppLauncherItems(new EventPack(base.Handle, this.hwndExplorer, new EventHandler<ItemRightClickedEventArgs>(this.builtInCommandDropDowns_ItemRightClicked), new EventHandler(this.directoryMenuItems_DoubleClicked), new Action<IEnumerable<ToolStripItem>, bool, TargetView>(this.ReplaceTokenCallback), new Func<SubDirTip>(this.CreateSubDirTip), this.TipSource, new Action<DropDownMenuEx>(this.SubscribeStatusText))
					{
						TargetView = targetView,
						DropToMenuEventHandler = new EventHandler<QDragEventArgs>(this.AppLauncherDropDowns_DropToMenu),
						QueryDropDescriptionHandler = new EventHandler<QDragEventArgs>(this.AppLauncherDropDowns_QueryDropDescription)
					}, true);
					this.ReplaceTokenCallback(list, true, targetView);
					this.ddmrAppLauncherButton.AddItemsRange(list.ToArray(), "u");
					return;
				}
				if (this.lstTokenedItems.Count > 0)
				{
					foreach (QMenuItem qmenuItem in this.lstTokenedItems)
					{
						qmenuItem.MenuItemArguments.RestoreOriginalArgs();
					}
					this.ReplaceTokenCallback(this.lstTokenedItems.ToArray(), false, targetView);
				}
				if (this.subDirTip != null)
				{
					this.subDirTip.UpdateEventInfo(this.TipSource, targetView);
				}
			}
		}

		void OnRecentFileDropDownOpening()
		{
			if (RecentFileManager.IsDirtyFor(this.toolStrip))
			{
				while (this.ddmrRecentFiles.Items.Count > 0)
				{
					this.ddmrRecentFiles.Items[0].Dispose();
				}
				List<ToolStripItem> list = MenuUtility.CreateRecentFilesItems();
				if (list.Count > 0)
				{
					this.ddmrRecentFiles.Items.AddRange(list.ToArray());
				}
			}
		}

		static void OnStopPreviewDropDownOpening(ToolStripDropDownItem dropDownItem)
		{
			foreach (object obj in dropDownItem.DropDown.Items)
			{
				QMenuItem qmenuItem = ((ToolStripItem)obj) as QMenuItem;
				if (qmenuItem != null)
				{
					bool flag = Config.Bool(Scts.PreviewStop);
					switch (qmenuItem.PopupMenuCommand)
					{
					case PopupMenuCommand.StopPreview:
						qmenuItem.Checked = flag;
						break;
					case PopupMenuCommand.StopPreviewPicture:
						qmenuItem.Checked = Config.Bool(Scts.PreviewStopPicture);
						qmenuItem.Enabled = !flag;
						break;
					case PopupMenuCommand.StopPreviewMovie:
						qmenuItem.Checked = Config.Bool(Scts.PreviewStopMedia);
						qmenuItem.Enabled = !flag;
						break;
					case PopupMenuCommand.StopPreviewText:
						qmenuItem.Checked = Config.Bool(Scts.PreviewStopText);
						qmenuItem.Enabled = !flag;
						break;
					}
				}
			}
		}

		void ReplaceTokenCallback(IEnumerable<ToolStripItem> items, bool fInitialize, TargetView targetView)
		{
			CustomViewBase view = this.explorerManager.GetView(targetView) ?? this.explorerManager.View;
			this.ReplaceTokens(items, new TokenReplacer(view), fInitialize);
		}

		void ReplaceTokens(IEnumerable<ToolStripItem> lstItems, TokenReplacer tokenReplacer, bool fInitialize)
		{
			foreach (ToolStripItem toolStripItem in lstItems)
			{
				QMenuItem qmenuItem = toolStripItem as QMenuItem;
				if (qmenuItem != null)
				{
					MenuItemArguments menuItemArguments = qmenuItem.MenuItemArguments;
					if (menuItemArguments != null)
					{
						if (menuItemArguments.Target == MenuTarget.File)
						{
							string text = qmenuItem.Name;
							string text2 = PathString.GetFileName(menuItemArguments.Path);
							TokenReplacementResults tokenReplacementResults = tokenReplacer.Process(menuItemArguments);
							if (tokenReplacementResults.HasFlag(TokenReplacementResults.WorkingDirectory))
							{
								text += "*";
							}
							if (tokenReplacementResults.HasFlag(TokenReplacementResults.Arguments | TokenReplacementResults.Exact))
							{
								if (tokenReplacementResults.HasFlag(TokenReplacementResults.Single))
								{
									string fileName = PathString.GetFileName(menuItemArguments.Argument);
									text = text + " - " + fileName;
									text2 = text2 + ", " + fileName;
								}
								else if (tokenReplacementResults.HasFlag(TokenReplacementResults.CurrentFolder))
								{
									string str = StringResources.ButtonBar.Menu[8];
									text = text + " - " + str;
									text2 = text2 + ", \t" + str;
								}
								else if (tokenReplacementResults.HasFlag(TokenReplacementResults.Multiple))
								{
									string str2 = StringResources.ButtonBar.Menu[9];
									text = text + " - " + str2;
									text2 = text2 + ", " + str2;
								}
							}
							if (fInitialize && AppLauncher.IsTokened(menuItemArguments))
							{
								this.lstTokenedItems.Add(qmenuItem);
							}
							qmenuItem.Text = PathString.MakeMenuEllipsis(text);
							qmenuItem.Details = text2;
						}
						else if (menuItemArguments.Target == MenuTarget.VirtualFolder && qmenuItem.HasDropDownItems)
						{
							this.ReplaceTokens(qmenuItem.DropDownItems.OfType<ToolStripItem>(), tokenReplacer, fInitialize);
						}
					}
				}
			}
		}

		void SubscribeStatusText(DropDownMenuEx dropDown)
		{
		}

		ToolStripItem CreatePluginItem(CommandButtonInfo cbi)
		{
			try
			{
				bool fLarge = this.IconSize > 16;
				PluginInformation pluginInformation;
				if (PluginManager.TryGetPluginInformation(cbi.PluginID, out pluginInformation) && pluginInformation.Enabled)
				{
					Plugin plugin = this.explorerManager.PluginManager.Load(pluginInformation, null);
					if (plugin != null)
					{
						IBarButton barButton = plugin.Instance as IBarButton;
						if (barButton != null)
						{
							barButton.InitializeItem();
							IBarDropButton barDropButton = plugin.Instance as IBarDropButton;
							ToolStripItem toolStripItem;
							if (barDropButton != null)
							{
								if (barDropButton.IsSplitButton)
								{
									ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB = new ToolStripSplitDropDownButtonSB(cbi);
									toolStripSplitDropDownButtonSB.Text = barDropButton.Text;
									toolStripSplitDropDownButtonSB.ToolTipText = barDropButton.Text;
									toolStripSplitDropDownButtonSB.Details = barDropButton.Text;
									toolStripSplitDropDownButtonSB.ImageScaling = ToolStripItemImageScaling.None;
									toolStripSplitDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
									toolStripSplitDropDownButtonSB.PluginClient = plugin.Instance;
									toolStripSplitDropDownButtonSB.DisplayStyle = this.MakeItemDisplayStyle(cbi);
									DropDownMenuEx dropDownMenuEx = new DropDownMenuEx(this.components);
									toolStripSplitDropDownButtonSB.DropDown = dropDownMenuEx;
									toolStripSplitDropDownButtonSB.DropDownOpening += this.pluginButton_DropDownOpening;
									toolStripSplitDropDownButtonSB.ButtonClick += this.pluginButton_ButtonClick;
									dropDownMenuEx.ItemClicked += this.pluginDropDown_ItemClicked;
									dropDownMenuEx.ItemRightClicked += this.pluginDropDown_ItemRightClicked;
									toolStripItem = toolStripSplitDropDownButtonSB;
								}
								else
								{
									ToolStripDropDownButtonSB toolStripDropDownButtonSB = new ToolStripDropDownButtonSB(cbi);
									toolStripDropDownButtonSB.Text = barDropButton.Text;
									toolStripDropDownButtonSB.ToolTipText = barDropButton.Text;
									toolStripDropDownButtonSB.Details = barDropButton.Text;
									toolStripDropDownButtonSB.ImageScaling = ToolStripItemImageScaling.None;
									toolStripDropDownButtonSB.PluginClient = plugin.Instance;
									toolStripDropDownButtonSB.DisplayStyle = this.MakeItemDisplayStyle(cbi);
									toolStripDropDownButtonSB.SetExtraButtonSize(this.IconSize, this.IsVertical);
									DropDownMenuEx dropDownMenuEx2 = new DropDownMenuEx(this.components);
									toolStripDropDownButtonSB.DropDown = dropDownMenuEx2;
									toolStripDropDownButtonSB.DropDownOpening += this.pluginButton_DropDownOpening;
									dropDownMenuEx2.ItemClicked += this.pluginDropDown_ItemClicked;
									dropDownMenuEx2.ItemRightClicked += this.pluginDropDown_ItemRightClicked;
									toolStripItem = toolStripDropDownButtonSB;
								}
							}
							else
							{
								ToolStripButtonSB toolStripButtonSB = new ToolStripButtonSB(cbi);
								toolStripButtonSB.Text = barButton.Text;
								toolStripButtonSB.ToolTipText = barButton.Text;
								toolStripButtonSB.Details = barButton.Text;
								toolStripButtonSB.PluginClient = plugin.Instance;
								toolStripButtonSB.DisplayStyle = this.MakeItemDisplayStyle(cbi);
								toolStripButtonSB.Click += this.pluginButton_ButtonClick;
								toolStripItem = toolStripButtonSB;
							}
							if (string.IsNullOrEmpty(cbi.DisplayText))
							{
								cbi.DisplayText = toolStripItem.Text;
							}
							toolStripItem.Image = this.LoadImageForPluginItem(barButton, cbi);
							return toolStripItem;
						}
						IBarCustomItem barCustomItem = plugin.Instance as IBarCustomItem;
						if (barCustomItem != null)
						{
							DisplayStyle displayStyle = (this.ShowTextLabel && cbi.TextLabelEnabled) ? DisplayStyle.ShowTextLabel : DisplayStyle.NoLabel;
							ToolStripItem toolStripItem2 = barCustomItem.CreateItem(fLarge, displayStyle);
							if (toolStripItem2 != null)
							{
								toolStripItem2.Tag = cbi;
								if (string.IsNullOrEmpty(cbi.DisplayText))
								{
									cbi.DisplayText = toolStripItem2.Text;
								}
								Bitmap bitmap = CommandControl.commandBarImageCache.CreateImageForInfo(cbi, this.IconSize, this.ImageTrash, false);
								if (bitmap != null)
								{
									toolStripItem2.ImageScaling = ToolStripItemImageScaling.None;
									toolStripItem2.Image = bitmap;
								}
								this.dicPluginCustomItem[toolStripItem2] = 0;
								this.NotifyCustomButtonIconSize(plugin, 0);
								return toolStripItem2;
							}
						}
						else
						{
							IBarMultipleCustomItems barMultipleCustomItems = plugin.Instance as IBarMultipleCustomItems;
							if (barMultipleCustomItems != null)
							{
								DisplayStyle displayStyle2 = (this.ShowTextLabel && cbi.TextLabelEnabled) ? DisplayStyle.ShowTextLabel : DisplayStyle.NoLabel;
								int num = this.explorerManager.PluginManager.IncrementBackgroundMultiple(pluginInformation);
								if (num == 0)
								{
									int[] order = null;
									List<int> list;
									if (this.explorerManager.PluginManager.TryGetMultipleOrder(pluginInformation.PluginID, out list))
									{
										order = list.ToArray();
									}
									barMultipleCustomItems.Initialize(order);
								}
								ToolStripItem toolStripItem3 = barMultipleCustomItems.CreateItem(fLarge, displayStyle2, num);
								if (toolStripItem3 != null)
								{
									toolStripItem3.Tag = cbi;
									if (string.IsNullOrEmpty(cbi.DisplayText))
									{
										cbi.DisplayText = toolStripItem3.Text;
									}
									Bitmap bitmap2 = CommandControl.commandBarImageCache.CreateImageForInfo(cbi, this.IconSize, this.ImageTrash, false);
									if (bitmap2 != null)
									{
										toolStripItem3.ImageScaling = ToolStripItemImageScaling.None;
										toolStripItem3.Image = bitmap2;
									}
									this.dicPluginCustomItem[toolStripItem3] = num;
									this.NotifyCustomButtonIconSize(plugin, num);
									return toolStripItem3;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				PluginManager.HandlePluginException(ex, this.hwndExplorer, cbi.PluginID, "Loading plugin button.");
			}
			return null;
		}

		void UnloadPluginsOnCreation()
		{
			List<string> list = (from cbi in CommandButtonManager.PluginItems
			select cbi.PluginID).ToList<string>();
			foreach (Plugin plugin in this.explorerManager.PluginManager.Plugins)
			{
				if (!list.Contains(plugin.PluginInformation.PluginID))
				{
					this.UnloadPluginCore(plugin);
				}
			}
		}

		void UnloadPluginCore(Plugin p)
		{
			if (p.PluginInformation.PluginType == PluginType.Interactive)
			{
				this.explorerManager.PluginManager.UnloadPluginInstance(p.PluginInformation.PluginID, EndCode.Unloaded);
				return;
			}
			if (p.PluginInformation.PluginType == PluginType.Background || p.PluginInformation.PluginType == PluginType.BackgroundMultiple)
			{
				try
				{
					if (p.Instance != null)
					{
						p.Instance.Close(EndCode.Hidden);
					}
				}
				catch (Exception ex)
				{
					PluginManager.HandlePluginException(ex, this.hwndExplorer, p.PluginInformation.Name, "Closing plugin button. (EndCode.Hidden)");
				}
			}
		}

		public bool UpdatePluginButton(IBarButton barButton, bool fEnabled, bool fRefreshImage)
		{
			bool result = false;
			foreach (object obj in this.toolStrip.Items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				ICommandButton commandButton = toolStripItem as ICommandButton;
				if (commandButton != null && commandButton.ButtonInfo != null && commandButton.ButtonInfo.Type == CommandType.PlugIn && commandButton.PluginClient == barButton)
				{
					this.UpdateItem(toolStripItem, fEnabled, fEnabled);
					toolStripItem.ToolTipText = barButton.Text;
					if (fRefreshImage)
					{
						toolStripItem.Image = this.LoadImageForPluginItem(commandButton.PluginClient, commandButton.ButtonInfo);
					}
					result = true;
				}
			}
			return result;
		}

		void pluginDropDown_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			ICommandButton commandButton = ((ToolStripDropDown)sender).OwnerItem as ICommandButton;
			if (commandButton != null && commandButton.ButtonInfo != null)
			{
				IBarDropButton barDropButton = commandButton.PluginClient as IBarDropButton;
				if (barDropButton != null)
				{
					try
					{
						barDropButton.OnDropDownItemClick(e.ClickedItem, MouseButtons.Left);
					}
					catch (Exception ex)
					{
						PluginManager.HandlePluginException(ex, this.hwndExplorer, commandButton.ButtonInfo.PluginID, "Dropdown menu is clicked.");
					}
				}
			}
		}

		void pluginDropDown_ItemRightClicked(object sender, ItemRightClickedEventArgs e)
		{
			ICommandButton commandButton = ((ToolStripDropDown)sender).OwnerItem as ICommandButton;
			if (commandButton != null && commandButton.ButtonInfo != null)
			{
				IBarDropButton barDropButton = commandButton.PluginClient as IBarDropButton;
				if (barDropButton != null)
				{
					try
					{
						barDropButton.OnDropDownItemClick(e.ClickedItem, MouseButtons.Right);
					}
					catch (Exception ex)
					{
						PluginManager.HandlePluginException(ex, this.hwndExplorer, commandButton.ButtonInfo.PluginID, "Dropdown menu is right clicked.");
					}
				}
			}
		}

		void pluginButton_DropDownOpening(object sender, EventArgs e)
		{
			this.toolStrip.HideToolTip();
			ToolStripDropDownItem toolStripDropDownItem = (ToolStripDropDownItem)sender;
			toolStripDropDownItem.DropDown.SuspendLayout();
			ICommandButton commandButton = toolStripDropDownItem as ICommandButton;
			if (commandButton != null && commandButton.ButtonInfo != null)
			{
				IBarDropButton barDropButton = commandButton.PluginClient as IBarDropButton;
				if (barDropButton != null)
				{
					try
					{
						barDropButton.OnDropDownOpening((ToolStripDropDownMenu)toolStripDropDownItem.DropDown);
					}
					catch (Exception ex)
					{
						PluginManager.HandlePluginException(ex, this.hwndExplorer, commandButton.ButtonInfo.PluginID, "On dropdwon menu is showing.");
					}
				}
			}
			toolStripDropDownItem.DropDown.ResumeLayout();
		}

		void pluginButton_ButtonClick(object sender, EventArgs e)
		{
			ICommandButton commandButton = ((ToolStripItem)sender) as ICommandButton;
			if (commandButton != null && commandButton.ButtonInfo != null)
			{
				IBarButton barButton = commandButton.PluginClient as IBarButton;
				if (barButton != null)
				{
					try
					{
						barButton.OnButtonClick();
					}
					catch (Exception ex)
					{
						PluginManager.HandlePluginException(ex, this.hwndExplorer, commandButton.ButtonInfo.PluginID, "On button clicked.");
					}
				}
			}
		}

		void ClearToolStripItems()
		{
			this.tsbTopMost = null;
			this.tssbPreviewStopMedia = null;
			List<ToolStripItem> list = new List<ToolStripItem>();
			foreach (object obj in this.toolStrip.Items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				if (!this.dicPluginCustomItem.ContainsKey(toolStripItem))
				{
					list.Add(toolStripItem);
				}
			}
			this.toolStrip.Items.Clear();
			this.dicPluginCustomItem.Clear();
			foreach (ToolStripItem toolStripItem2 in list)
			{
				toolStripItem2.Dispose();
			}
			IContainer container = this.dropDownTrashBin;
			if (container != null)
			{
				container.Dispose();
			}
			this.dropDownTrashBin = new Container();
		}

		void ClearImageCache()
		{
			this.ImageTrash.ForEach(delegate(Image b)
			{
				b.Dispose();
			});
			this.ImageTrash.Clear();
		}

		void RefreshItemsOnNotifyShellChange(IEnumerable<Tuple<ToolStripItem, CommandButtonInfo>> affectedItems, ShellNotifyInfo sni)
		{
			SHCNE lEvent = (SHCNE)sni.lEvent;
			if (lEvent <= SHCNE.MEDIAINSERTED)
			{
				if (lEvent <= SHCNE.MKDIR)
				{
					switch (lEvent)
					{
					case SHCNE.RENAMEITEM:
						goto IL_2C5;
					case SHCNE.CREATE:
						break;
					case SHCNE.RENAMEITEM | SHCNE.CREATE:
						return;
					case SHCNE.DELETE:
						goto IL_AE;
					default:
						if (lEvent != SHCNE.MKDIR)
						{
							return;
						}
						break;
					}
					using (IEnumerator<Tuple<ToolStripItem, CommandButtonInfo>> enumerator = affectedItems.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Tuple<ToolStripItem, CommandButtonInfo> tuple = enumerator.Current;
							this.UpdateItem(tuple.Item1, true, true);
						}
						return;
					}
				}
				else if (lEvent != SHCNE.RMDIR)
				{
					if (lEvent != SHCNE.MEDIAINSERTED)
					{
						return;
					}
					goto IL_E3;
				}
				IL_AE:
				using (IEnumerator<Tuple<ToolStripItem, CommandButtonInfo>> enumerator = affectedItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Tuple<ToolStripItem, CommandButtonInfo> tuple2 = enumerator.Current;
						this.UpdateItem(tuple2.Item1, false, false);
					}
					return;
				}
			}
			else if (lEvent <= SHCNE.DRIVEREMOVED)
			{
				if (lEvent != SHCNE.MEDIAREMOVED && lEvent != SHCNE.DRIVEREMOVED)
				{
					return;
				}
			}
			else if (lEvent != SHCNE.DRIVEADD)
			{
				if (lEvent == SHCNE.UPDATEDIR)
				{
					goto IL_325;
				}
				if (lEvent != SHCNE.RENAMEFOLDER)
				{
					return;
				}
				goto IL_2C5;
			}
			IL_E3:
			string path = ShellMethods.GetPath(sni.pidl1);
			bool flag = lEvent == SHCNE.MEDIAINSERTED || (lEvent == SHCNE.DRIVEADD && DriveMonitor.IsReady(path));
			bool flag2 = PathString.IsDrive(path);
			using (ShellItem shellItem = new ShellItem(sni.pidl1, false))
			{
				using (IEnumerator<Tuple<ToolStripItem, CommandButtonInfo>> enumerator = affectedItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Tuple<ToolStripItem, CommandButtonInfo> tuple3 = enumerator.Current;
						this.UpdateItem(tuple3.Item1, flag, flag);
						tuple3.Item1.Image = CommandControl.commandBarImageCache.CreateImageForInfo(tuple3.Item2, this.IconSize, this.ImageTrash, true);
						if (flag)
						{
							if (flag2)
							{
								string text;
								if (CommandButtonManager.dicVolumeDisplayNames.TryGetValue(PathString.GetVolumeSerialNumber(path), out text))
								{
									tuple3.Item1.Text = text;
								}
								else
								{
									string defaultRemovableDriveDisplayName = PathString.GetDefaultRemovableDriveDisplayName(path, shellItem.DisplayName);
									if (tuple3.Item2.DisplayText == defaultRemovableDriveDisplayName)
									{
										tuple3.Item1.Text = shellItem.DisplayName;
									}
								}
							}
							if (tuple3.Item2.ExpandTypeDependentMembers)
							{
								ToolStripDropDownItem toolStripDropDownItem = tuple3.Item1 as ToolStripDropDownItem;
								if (toolStripDropDownItem != null)
								{
									if (toolStripDropDownItem.HasDropDownItems)
									{
										toolStripDropDownItem.DropDown.Dispose();
									}
									toolStripDropDownItem.DropDown = this.CreateSubDirTip().CreateDirectoryDropDown(shellItem.IDL, this.TipSource, null, TargetView.Default);
									QMenuItem qmenuItem = toolStripDropDownItem as QMenuItem;
									if (qmenuItem != null)
									{
										qmenuItem.OnceOpened = false;
									}
								}
							}
						}
						else
						{
							tuple3.Item1.Text = tuple3.Item2.DisplayText;
							if (tuple3.Item2.ExpandTypeDependentMembers)
							{
								ToolStripDropDownItem toolStripDropDownItem2 = tuple3.Item1 as ToolStripDropDownItem;
								if (toolStripDropDownItem2 != null && toolStripDropDownItem2.HasDropDownItems)
								{
									toolStripDropDownItem2.DropDown.Items.Clear();
								}
							}
						}
					}
					return;
				}
			}
			IL_2C5:
			using (ShellItem shellItem2 = new ShellItem(sni.pidl2, false))
			{
				using (IEnumerator<Tuple<ToolStripItem, CommandButtonInfo>> enumerator = affectedItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Tuple<ToolStripItem, CommandButtonInfo> tuple4 = enumerator.Current;
						tuple4.Item2.IDL = shellItem2.IDL;
						tuple4.Item2.Path = shellItem2.Path;
					}
					return;
				}
			}
			IL_325:
			foreach (Tuple<ToolStripItem, CommandButtonInfo> tuple5 in affectedItems)
			{
				this.UpdateItem(tuple5.Item1, false, false);
			}
		}

		public void SetTextImageRelation(bool imageAboveText)
		{
			if (imageAboveText)
			{
				if (this.TextImageRelation != TextImageRelation.ImageAboveText)
				{
					this.TextImageRelation = TextImageRelation.ImageAboveText;
					this.RefreshItemTextImageRelation();
					QCommandBar.SaveSettings(CommandBarSyncGenres.Config, this.BarType);
					QCommandBar.Sync(CommandBarSyncGenres.Config, this.BarType, this.explorerManager.Handle);
					return;
				}
			}
			else if (this.TextImageRelation != TextImageRelation.ImageBeforeText)
			{
				this.TextImageRelation = TextImageRelation.ImageBeforeText;
				this.RefreshItemTextImageRelation();
				QCommandBar.SaveSettings(CommandBarSyncGenres.Config, this.BarType);
				QCommandBar.Sync(CommandBarSyncGenres.Config, this.BarType, this.explorerManager.Handle);
			}
		}

		void RefreshItemTextImageRelation()
		{
			TextImageRelation textImageRelation = this.TextImageRelation;
			this.toolStrip.SuspendLayout();
			this.toolStrip.ImageScalingSize = new Size(this.IconSize, this.IconSize);
			foreach (object obj in this.toolStrip.Items)
			{
				((ToolStripItem)obj).TextImageRelation = textImageRelation;
			}
			this.toolStrip.ResumeLayout();
			this.ResetMinSize();
			this.ResetMaxSize();
			this.Proxy.RefreshRebar();
		}

		void RefreshCommandBar()
		{
			this.ResetMinSize();
			this.ResetMaxSize();
			this.Proxy.RefreshRebar();
		}

		void ResetMinSize()
		{
			this.Proxy.MinSize = new Size(Graphic.ScaleBy(base.Scaling, 16), this.BarHeight);
		}

		void ResetMaxSize()
		{
			if (this.IsVertical)
			{
				if (this.TextImageRelation == TextImageRelation.ImageAboveText)
				{
					this.Proxy.MaxSize = new Size(-1, Math.Max(this.MaxFullTextWidth + this.toolStrip.GetPropping() + this.toolStrip.GetItemPadding().Horizontal + this.toolStrip.Padding.Horizontal, this.BarHeight));
					return;
				}
				if (this.TextImageRelation == TextImageRelation.ImageBeforeText)
				{
					this.Proxy.MaxSize = new Size(-1, Math.Max(this.MaxFullTextWidth + this.IconSize + this.toolStrip.GetPropping() + this.toolStrip.GetItemPadding().Horizontal + this.toolStrip.Padding.Horizontal, this.Proxy.MinSize.Height));
				}
			}
		}

		int MaxFullTextWidth
		{
			get
			{
				int num = -2;
				foreach (object obj in this.toolStrip.Items)
				{
					ICommandButton commandButton = ((ToolStripItem)obj) as ICommandButton;
					if (commandButton != null && num < commandButton.FullTextWidth)
					{
						num = commandButton.FullTextWidth;
					}
				}
				if (num == -2)
				{
					num = 64;
				}
				return Math.Max(0, num);
			}
		}

		object InvokeCommand(CommandButtonInfo cbi, ToolStripItem tsi, MouseButtons mouseButton = MouseButtons.Left, PopupMenuCommand menuCommand = PopupMenuCommand.InvokedAsRoot)
		{
			if (cbi.Type == CommandType.BuiltIn)
			{
				BuiltinCommandID commandID = (BuiltinCommandID)cbi.CommandID;
				if (commandID != BuiltinCommandID.NavigationBack)
				{
					if (commandID == BuiltinCommandID.NavigationForward)
					{
						this.toolStrip.HideToolTip();
					}
				}
				else
				{
					this.toolStrip.HideToolTip();
				}
			}
			if (menuCommand == PopupMenuCommand.InvokedAsRoot)
			{
				int interactiveValueFrom = UserEvents.GetInteractiveValueFrom(mouseButton, UserEvents.CommandButtonClick, UserEvents.CommandButtonMiddleClick, null, null, false, false);
				if (15 == interactiveValueFrom)
				{
					this.StartEditItem(cbi, tsi);
					return null;
				}
			}
			return new CommandInvoker(this.explorerManager, cbi.TargetView, this.explorerManager.GetFocusedTargetView(false), null).Perform(cbi, false, menuCommand, mouseButton);
		}

		void toolStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			this.toolStrip.HideToolTip();
			if (e.ClickedItem is ToolStripDropDownItem)
			{
				return;
			}
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(e.ClickedItem);
			if (commandButtonInfoFromItem != null && !commandButtonInfoFromItem.IgnoreClickEvent)
			{
				this.InvokeCommand(commandButtonInfoFromItem, e.ClickedItem, MouseButtons.Left, PopupMenuCommand.InvokedAsRoot);
			}
		}

		void toolStrip_SplitButtonClick(object sender, ToolStripItemClickedEventArgs e)
		{
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(e.ClickedItem);
			if (commandButtonInfoFromItem != null && !commandButtonInfoFromItem.IgnoreClickEvent)
			{
				this.InvokeCommand(commandButtonInfoFromItem, e.ClickedItem, MouseButtons.Left, PopupMenuCommand.InvokedAsRoot);
			}
		}

		SubDirTip CreateSubDirTip()
		{
			if (this.subDirTip == null)
			{
				this.subDirTip = this.explorerManager.View.CreateSubFolderTip();
				this.explorerManager.SubFolderMenuEvents += this.explorerManager_SubFolderMenuEvents;
			}
			return this.subDirTip;
		}

		Point MakeSubDirTipPoint(ToolStripItem tsi)
		{
			if (QEnvironment.RightToLeft)
			{
				Point point = this.toolStrip.PointToScreen(tsi.Bounds.Location);
				int tipSize = SubDirTip.GetTipSize(point);
				point.Y += tsi.Bounds.Size.Height;
				if (this.IconSize <= 16)
				{
					point.X -= tipSize / 3;
					point.Y -= tipSize * 2 / 3;
				}
				else
				{
					point.Y -= tipSize;
					if (this.IconSize < 48)
					{
						if (this.IsVertical)
						{
							point.X -= 2;
						}
						else
						{
							point.Y += 2;
						}
					}
				}
				return point;
			}
			Point point2 = this.toolStrip.PointToScreen(tsi.Bounds.Location + tsi.Bounds.Size);
			int tipSize2 = SubDirTip.GetTipSize(point2);
			if (this.IconSize <= 16)
			{
				point2.X -= tipSize2 * 2 / 3;
				point2.Y -= tipSize2 * 2 / 3;
			}
			else
			{
				point2.X -= tipSize2;
				point2.Y -= tipSize2;
				if (this.IconSize < 48)
				{
					if (this.IsVertical)
					{
						point2.X += 2;
					}
					else
					{
						point2.Y += 2;
					}
				}
			}
			return point2;
		}

		bool ShowSubDirTip(ToolStripItem tsi, CommandButtonInfo cbi, bool fExplicit)
		{
			this.tsiSubDirTipped = tsi;
			this.cbiSubDirTipped = cbi;
			string path = cbi.Path;
			byte[] idl = cbi.IDL;
			bool fQTG;
			if (ExplorerManager.TryMakeSubFolderTipPath(ref path, ref idl, false, fExplicit, out fQTG, this.hwndExplorer))
			{
				this.CreateSubDirTip();
				this.subDirTip.ShowSubDirTip(idl, this.MakeSubDirTipPoint(tsi), fQTG, this.TipSource, cbi.TargetView);
				if (fExplicit)
				{
					this.subDirTip.PerformClickByKey();
				}
				return true;
			}
			return false;
		}

		bool ShowSubDirTipForGroup(ToolStripItem tsi, CommandButtonInfo cbi, bool fByKey)
		{
			this.tsiSubDirTipped = tsi;
			this.cbiSubDirTipped = cbi;
			if (cbi.GroupNames != null)
			{
				GroupItemInfo[] array = GroupItemInfo.FromNames(cbi.GroupNames);
				if (array.Length != 0)
				{
					this.CreateSubDirTip();
					this.subDirTip.ShowSubDirTip(array, this.MakeSubDirTipPoint(tsi), this.TipSource, cbi.TargetView);
					if (fByKey)
					{
						this.subDirTip.PerformClickByKey();
					}
					return true;
				}
			}
			return false;
		}

		void HideSubDirTip()
		{
			this.tsiSubDirTipped = null;
			this.cbiSubDirTipped = null;
			if (this.subDirTip != null && this.subDirTip.Visible)
			{
				this.subDirTip.HideSubDirTip(true);
				if (this.timerDragOver != null)
				{
					this.timerDragOver.Enabled = false;
				}
			}
		}

		bool MouseIsOnSubDirTip()
		{
			return this.subDirTip != null && this.subDirTip.Visible && this.subDirTip.MouseIsOnThis();
		}

		bool SubDirTipEnabled
		{
			get
			{
				return Config.Bool(this.GetObjectForCommandBar<BitVectorArray.Section>(Scts.CommandBar_EnableSubDirTip2nd, Scts.CommandBar_EnableSubDirTip2nd, Scts.CommandBar_EnableSubDirTipVrt));
			}
		}

		void toolStrip_BeforeMouseDown(object sender, MouseEventArgs e)
		{
			this.tsiMiddleClicked = null;
			if (e.Button == MouseButtons.Left && !Config.Bool(Scts.CommandBar_NoStartDrag))
			{
				ToolStripItem itemAt = this.toolStrip.GetItemAt(e.Location);
				if (itemAt != null)
				{
					if (itemAt.Enabled)
					{
						ToolStripDropDownItem toolStripDropDownItem = itemAt as ToolStripDropDownItem;
						if (toolStripDropDownItem != null && !toolStripDropDownItem.DropDown.Visible)
						{
							ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB = itemAt as ToolStripSplitDropDownButtonSB;
							if (toolStripSplitDropDownButtonSB == null)
							{
								return;
							}
							if (toolStripSplitDropDownButtonSB.CurrentItemPart != ToolStripSplitDropDownButtonSB.ItemPart.Button)
							{
								return;
							}
						}
					}
					ToolStripSeparator toolStripSeparator = itemAt as ToolStripSeparator;
					if (toolStripSeparator != null)
					{
						this.separatorDragStart = toolStripSeparator;
						this.explorerManager.CommandBarDragStartItem = toolStripSeparator;
						this.pntDragStart = e.Location;
						this.explorerManager.CommandBarDragStartSource = this.BarType;
						return;
					}
					CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(itemAt);
					if (commandButtonInfoFromItem != null && commandButtonInfoFromItem.CanDragDrop)
					{
						this.tsiDragStart = itemAt;
						this.explorerManager.CommandBarDragStartItem = itemAt;
						this.cbiDragStart = commandButtonInfoFromItem;
						this.pntDragStart = e.Location;
						this.explorerManager.CommandBarDragStartSource = this.BarType;
						return;
					}
				}
			}
			else if (e.Button == MouseButtons.Middle)
			{
				this.tsiMiddleClicked = this.toolStrip.GetItemAt(e.Location);
			}
		}

		void toolStrip_MouseMoveEx(object sender, MouseEventArgs e)
		{
			if (this.tsiDragStart != null || this.separatorDragStart != null)
			{
				if (DragDropUtils.OutOfSystemDragSize(this.pntDragStart, e.Location, base.Scaling))
				{
					if (this.cbiDragStart != null)
					{
						this.DoDragDropCommandButtonInfo(this.cbiDragStart, this.tsiDragStart);
					}
					else if (this.separatorDragStart != null)
					{
						this.DoDragDropCommandButtonInfo((CommandButtonInfo)this.separatorDragStart.Tag, this.separatorDragStart);
					}
					this.ClearDragStartItems();
					return;
				}
			}
			else
			{
				if (this.SubDirTipEnabled && (Config.Bool(Scts.SubDirTipForInactiveWindow) || this.hwndExplorer == PInvoke.GetForegroundWindow()))
				{
					ToolStripItem itemAt = this.toolStrip.GetItemAt(e.Location);
					ICommandButton commandButton = itemAt as ICommandButton;
					if (commandButton != null && itemAt.Enabled)
					{
						if (commandButton.ButtonInfo == this.cbiSubDirTipped)
						{
							return;
						}
						if (commandButton.ButtonInfo.Type == CommandType.Group)
						{
							if ((!commandButton.ButtonInfo.ExpandTypeDependentMembers || !commandButton.ButtonInfo.HasDropDown) && this.ShowSubDirTipForGroup(itemAt, commandButton.ButtonInfo, false))
							{
								return;
							}
						}
						else if (commandButton.ButtonInfo.Type == CommandType.File && (commandButton.ButtonInfo.IsFolder || commandButton.ButtonInfo.IsGroupFile) && (!commandButton.ButtonInfo.ExpandTypeDependentMembers || !commandButton.ButtonInfo.HasDropDown) && this.ShowSubDirTip(itemAt, commandButton.ButtonInfo, false))
						{
							return;
						}
					}
				}
				this.HideSubDirTip();
			}
		}

		void toolStrip_MouseUpEx(object sender, MouseEventArgs e)
		{
			this.ClearDragStartItems();
			if (e.Button == MouseButtons.Middle)
			{
				ToolStripItem itemAt = this.toolStrip.GetItemAt(e.Location);
				ICommandButton commandButton = itemAt as ICommandButton;
				if (commandButton != null && itemAt.Enabled && itemAt == this.tsiMiddleClicked)
				{
					this.InvokeCommand(commandButton.ButtonInfo, itemAt, MouseButtons.Middle, PopupMenuCommand.InvokedAsRoot);
					ReflectionUtil.UpdateToolTip(this.toolStrip, null);
				}
				this.tsiMiddleClicked = null;
			}
		}

		DragDropEffects DoDragDropCommandButtonInfo(CommandButtonInfo cbi, ToolStripItem tsiSource)
		{
			if (cbi.Type == CommandType.File)
			{
				using (DataObjectFactory dataObjectFactory = new DataObjectFactory(cbi.CreateShellItemNoResolution()))
				{
					System.Runtime.InteropServices.ComTypes.IDataObject dataObject = dataObjectFactory.Create();
					if (dataObject != null)
					{
						IntPtr intPtr = CommandControl.AllocateGlobalMemForDragDrop(cbi);
						if (intPtr != IntPtr.Zero)
						{
							FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.CommandButtonInfo, TYMED.TYMED_HGLOBAL);
							STGMEDIUM stgmedium = new STGMEDIUM
							{
								tymed = TYMED.TYMED_HGLOBAL,
								unionmember = intPtr
							};
							dataObject.SetDataEx(ref formatetc, ref stgmedium, true);
							DragDropEffects result;
							PInvoke.SHDoDragDrop(IntPtr.Zero, dataObject, null, DragDropEffects.Copy | DragDropEffects.Move | DragDropEffects.Link, out result);
							return result;
						}
					}
					return DragDropEffects.None;
				}
			}
			try
			{
				using (QDataObject qdataObject = new QDataObject())
				{
					IntPtr intPtr2 = CommandControl.AllocateGlobalMemForDragDrop(cbi);
					if (intPtr2 != IntPtr.Zero)
					{
						FORMATETC formatetc2 = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.CommandButtonInfo, TYMED.TYMED_HGLOBAL);
						STGMEDIUM stgmedium2 = new STGMEDIUM
						{
							tymed = TYMED.TYMED_HGLOBAL,
							unionmember = intPtr2
						};
						qdataObject.SetDataEx(ref formatetc2, ref stgmedium2, true);
						if (cbi.Type == CommandType.Group)
						{
							string text = ShellMethods.MakeZeroDelimitedStrings(cbi.GroupNames);
							int num = text.Length * Marshal.SystemDefaultCharSize;
							IntPtr intPtr3 = PInvoke.GlobalAlloc(66U, (IntPtr)(4 + num));
							if (intPtr3 != IntPtr.Zero)
							{
								IntPtr intPtr4 = PInvoke.GlobalLock(intPtr3);
								Marshal.WriteInt32(intPtr4, num);
								Marshal.Copy(text.ToCharArray(), 0, intPtr4 + 4, text.Length);
								PInvoke.GlobalUnlock(intPtr3);
								FORMATETC formatetc3 = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.Groups, TYMED.TYMED_HGLOBAL);
								STGMEDIUM stgmedium3 = new STGMEDIUM
								{
									tymed = TYMED.TYMED_HGLOBAL,
									unionmember = intPtr3
								};
								qdataObject.SetDataEx(ref formatetc3, ref stgmedium3, true);
							}
						}
						qdataObject.SetDropDescription(new DROPDESCRIPTION
						{
							type = DROPIMAGETYPE.INVALID
						});
						int colorKey = ColorTranslator.ToWin32(Color.White);
						using (QDragDropHelper qdragDropHelper = new QDragDropHelper(CommandControl.CreateDragImageFromItem(tsiSource)))
						{
							qdragDropHelper.EnableDescription();
							qdragDropHelper.InitializeFromBitmap(qdataObject, tsiSource.TranslateScreenToItemCoords(Control.MousePosition), colorKey, this.toolStrip.Handle);
						}
						bool flag = tsiSource.Owner is ToolStripEx && this.IsFrozen;
						DragDropEffects allowedEffects = (cbi.Type == CommandType.PlugIn) ? (flag ? DragDropEffects.None : DragDropEffects.Move) : (DragDropEffects.Copy | DragDropEffects.Move | DragDropEffects.Link);
						QDragSourceHelper.NotFileDragDrop = true;
						DragDropEffects result2 = QDragSourceHelper.DoDragDrop(qdataObject, this.toolStrip, allowedEffects);
						QDragSourceHelper.NotFileDragDrop = false;
						return result2;
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return DragDropEffects.None;
		}

		static IntPtr AllocateGlobalMemForDragDrop(CommandButtonInfo cbi)
		{
			IntPtr intPtr = PInvoke.GlobalAlloc(66U, (IntPtr)4);
			if (intPtr != IntPtr.Zero)
			{
				Marshal.WriteInt32(PInvoke.GlobalLock(intPtr), cbi.ID);
				PInvoke.GlobalUnlock(intPtr);
			}
			return intPtr;
		}

		static Bitmap CreateDragImageFromItem(ToolStripItem tsi)
		{
			ToolStripControlHost toolStripControlHost = tsi as ToolStripControlHost;
			if (toolStripControlHost != null)
			{
				Size size = tsi.Size;
				Bitmap bitmap = new Bitmap(size.Width, size.Height);
				Rectangle targetBounds = new Rectangle(tsi.TranslateClientToItemCoords(toolStripControlHost.Control.Location), size);
				toolStripControlHost.Control.DrawToBitmap(bitmap, targetBounds);
				return bitmap;
			}
			Size size2 = tsi.Size;
			Bitmap bitmap2 = new Bitmap(size2.Width, size2.Height);
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(tsi);
			if (commandButtonInfoFromItem != null)
			{
				using (Graphics graphics = Graphics.FromImage(bitmap2))
				{
					ToolStripRendererHelper.OnPaintToolStripButtonCore(new PaintEventArgs(graphics, new Rectangle(Point.Empty, size2)), tsi, commandButtonInfoFromItem, false, true, 1f);
				}
			}
			return bitmap2;
		}

		void ClearDragStartItems()
		{
			if (this.explorerManager.CommandBarDragStartItem == this.tsiDragStart || this.explorerManager.CommandBarDragStartItem == this.separatorDragStart)
			{
				this.explorerManager.CommandBarDragStartItem = null;
				this.explorerManager.CommandBarDragStartSource = (CommandBarType)0;
			}
			if (this.explorerManager.CommandBarDragStartMenuItem == this.tsiDragStartSubitem)
			{
				this.explorerManager.CommandBarDragStartMenuItem = null;
				this.explorerManager.CommandBarDragStartMenuSource = (CommandBarType)0;
			}
			this.tsiDragStart = null;
			this.cbiDragStart = null;
			this.tsiDragStartSubitem = null;
			this.separatorDragStart = null;
			this.pntDragStart = Point.Empty;
		}

		void qdropTarget_DragEnter(object sender, QDragEventArgs e)
		{
			e.Effect = DragDropEffects.None;
			e.Continue = true;
			ushort[] source;
			if (e.Data.QueryAllDataFormats(new ushort[]
			{
				ClipboardFormats.CommandButtonInfo,
				ClipboardFormats.ShellIDList,
				15,
				ClipboardFormats.Tab,
				ClipboardFormats.CommandOptionItemInfo
			}, out source))
			{
				this.fAllowedDropFormat = true;
				if (source.Contains(ClipboardFormats.CommandButtonInfo))
				{
					using (GlobalMemoryObject globalMemoryObject = e.Data.Extract(ClipboardFormats.CommandButtonInfo))
					{
						int num = 0;
						if (globalMemoryObject != null && globalMemoryObject.Pointer != IntPtr.Zero)
						{
							byte[] array = new byte[4];
							Marshal.Copy(globalMemoryObject.Pointer, array, 0, 4);
							num = BitConverter.ToInt32(array, 0);
						}
						if (num != 0)
						{
							this.cbiDragSource = CommandButtonManager.FindByID(num, false);
							if (this.cbiDragSource != null)
							{
								if (this.cbiDragSource.Fixation != 0)
								{
									this.fDragSourceButtonIsFixed = true;
								}
								if (this.cbiDragSource.Type == CommandType.BuiltIn && this.IsForbiddenBuiltinDuplication(this.cbiDragSource.BuiltinCommand))
								{
									if (this.tsiDragStart == null)
									{
										this.fNotAllowedDuplicaton = true;
									}
									else
									{
										this.fOnlyMoveAllowedDuplication = true;
									}
								}
							}
						}
						goto IL_1DC;
					}
				}
				if (source.Contains(ClipboardFormats.CommandOptionItemInfo))
				{
					using (GlobalMemoryObject globalMemoryObject2 = e.Data.Extract(ClipboardFormats.CommandOptionItemInfo))
					{
						if (globalMemoryObject2 != null && globalMemoryObject2.Pointer != IntPtr.Zero)
						{
							CommandOptionItemInfo commandOptionItemInfo = PInvoke.PtrToStructure<CommandOptionItemInfo>(globalMemoryObject2.Pointer);
							if (commandOptionItemInfo.id != 0)
							{
								CommandButtonInfo commandButtonInfo = CommandButtonManager.FindInPool(commandOptionItemInfo.id);
								if (commandButtonInfo != null && commandButtonInfo.Type == CommandType.BuiltIn && this.IsForbiddenBuiltinDuplication(commandButtonInfo.BuiltinCommand))
								{
									this.fNotAllowedDuplicaton = true;
								}
							}
							else if (commandOptionItemInfo.type == 0 && this.IsForbiddenBuiltinDuplication((BuiltinCommandID)commandOptionItemInfo.commandID))
							{
								this.fNotAllowedDuplicaton = true;
							}
							else
							{
								int type = commandOptionItemInfo.type;
							}
						}
					}
				}
			}
			IL_1DC:
			this.fDataSourceContainsFile = (source.Contains(ClipboardFormats.ShellIDList) || source.Contains((ushort)15));
		}

		void qdropTarget_DragOver(object sender, QDragEventArgs e)
		{
			if (!this.fAllowedDropFormat || e.AllowedEffect == DragDropEffects.None)
			{
				e.Effect = DragDropEffects.None;
				return;
			}
			Point point = this.toolStrip.PointToClient(new Point(e.X, e.Y));
			if (this.IsVertical)
			{
				point.X = this.toolStrip.Width / 2;
			}
			else
			{
				point.Y = this.toolStrip.Height / 2;
			}
			ToolStripItem itemAt = this.toolStrip.GetItemAt(point);
			DragOverPart dragOverPart = (itemAt == null) ? DragOverPart.None : QDragDropHelper.MakeDragOverPart(itemAt.Bounds, point, this.IsVertical);
			DragOverPart dragOverPart2 = (itemAt == null) ? DragOverPart.None : QDragDropHelper.MakeDragOverPartNoCenter(itemAt.Bounds, point, this.IsVertical);
			if (itemAt != this.tsiHovered || this.previousKeyState != e.KeyState || this.previousDragPart != dragOverPart || this.previousDragPartNoCenter != dragOverPart2)
			{
				DragDropEffects dragDropEffects = DragDropEffects.None;
				int num = -1;
				byte[] array = null;
				ToolStripItem toolStripItem = null;
				bool fNoDropBecauseOfFrozen = false;
				bool fWaitingDropdown = false;
				bool fDroppingToDisabled = false;
				this.tsiDropTarget = null;
				this.idlDropTarget = null;
				this.fDropToAppLauncherBtn = false;
				if (itemAt != null)
				{
					if (this.tsiDragStart == itemAt || this.separatorDragStart == itemAt)
					{
						this.HideSubDirTip();
					}
					else
					{
						bool flag = false;
						CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(itemAt);
						bool flag2 = commandButtonInfoFromItem != null && commandButtonInfoFromItem.Fixation != 0;
						bool flag3 = commandButtonInfoFromItem != null && commandButtonInfoFromItem.Type == CommandType.BuiltIn && commandButtonInfoFromItem.BuiltinCommand == BuiltinCommandID.AppLauncher;
						if (commandButtonInfoFromItem != null && (itemAt.Enabled || flag3))
						{
							bool flag4 = commandButtonInfoFromItem.DropNotAllowed || ((this.tsiDragStart != null || this.explorerManager.CommandBarDragStartItem != null) && Config.Bool(Scts.CommandBar_NoDropSiblings));
							if (commandButtonInfoFromItem.Type == CommandType.Group || commandButtonInfoFromItem.IsGroupFile)
							{
								flag = true;
							}
							else
							{
								if (commandButtonInfoFromItem.Type == CommandType.File)
								{
									if (!this.fDataSourceContainsFile)
									{
										goto IL_2B2;
									}
									using (ShellItem shellItem = commandButtonInfoFromItem.CreateShellItemNoResolution())
									{
										if (shellItem.Available)
										{
											if (!flag4)
											{
												array = shellItem.IDL;
												ShellMethods.CanDropTo(e.Data, shellItem, e.KeyState, e.AllowedEffect, out dragDropEffects, true);
											}
											flag = shellItem.IsFolder;
											toolStripItem = itemAt;
										}
										goto IL_2B2;
									}
								}
								if (commandButtonInfoFromItem.Type == CommandType.BuiltIn)
								{
									if (commandButtonInfoFromItem.BuiltinCommand == BuiltinCommandID.RecentTab || commandButtonInfoFromItem.BuiltinCommand == BuiltinCommandID.AppLauncher)
									{
										flag = this.fDataSourceContainsFile;
										fWaitingDropdown = true;
										if (commandButtonInfoFromItem.BuiltinCommand == BuiltinCommandID.AppLauncher)
										{
											this.fDropToAppLauncherBtn = true;
											dragDropEffects = DragDropEffects.Copy;
											if (!itemAt.Enabled)
											{
												fDroppingToDisabled = true;
											}
										}
									}
								}
								else if (commandButtonInfoFromItem.Type == CommandType.ScriptingCommand && !flag4 && CommandControl.IsDropTarget(commandButtonInfoFromItem) && this.cbiDragSource != null && this.cbiDragSource.Type != CommandType.PlugIn)
								{
									dragDropEffects = (((e.KeyState & 8) != 0) ? DragDropEffects.Copy : DragDropEffects.Move);
									toolStripItem = itemAt;
								}
							}
						}
						IL_2B2:
						if (itemAt is ToolStripOverflowButton)
						{
							if (!this.IsFrozen)
							{
								for (int i = this.toolStrip.Items.Count - 1; i > -1; i--)
								{
									if (this.toolStrip.Items[i].Placement == ToolStripItemPlacement.Main)
									{
										CommandButtonInfo commandButtonInfoFromItem2 = CommandControl.GetCommandButtonInfoFromItem(this.toolStrip.Items[i]);
										if (commandButtonInfoFromItem2 != null)
										{
											this.fToggleSourceFixationOnDrop = (commandButtonInfoFromItem2.Fixation != 0 ^ this.fDragSourceButtonIsFixed);
										}
										num = i + 1;
										break;
									}
								}
							}
						}
						else if (dragDropEffects == DragDropEffects.None && !flag)
						{
							this.fToggleSourceFixationOnDrop = (flag2 ^ this.fDragSourceButtonIsFixed);
							num = this.toolStrip.Items.IndexOf(itemAt) + ((dragOverPart2 == DragOverPart.Near) ? 0 : 1);
						}
						else if (dragOverPart != DragOverPart.Center)
						{
							this.fToggleSourceFixationOnDrop = (flag2 ^ this.fDragSourceButtonIsFixed);
							num = this.toolStrip.Items.IndexOf(itemAt) + ((dragOverPart == DragOverPart.Near) ? 0 : 1);
						}
						else
						{
							if (itemAt != this.tsiSubDirTipped && this.tsiSubDirTipped != null)
							{
								this.HideSubDirTip();
							}
							itemAt.Select();
							if (flag)
							{
								this.StartDropHiliteTimer(itemAt, commandButtonInfoFromItem);
							}
							else
							{
								this.StopDropHiliteTimer();
							}
						}
						if (this.IsFrozen && num != -1)
						{
							fNoDropBecauseOfFrozen = (dragDropEffects == DragDropEffects.None);
							num = -1;
						}
					}
				}
				else
				{
					if (this.toolStrip.OverflowButton != null && this.toolStrip.OverflowButton.Visible)
					{
						for (int j = this.toolStrip.Items.Count - 1; j > -1; j--)
						{
							if (this.toolStrip.Items[j].Placement == ToolStripItemPlacement.Main)
							{
								CommandButtonInfo commandButtonInfoFromItem3 = CommandControl.GetCommandButtonInfoFromItem(this.toolStrip.Items[j]);
								if (commandButtonInfoFromItem3 != null)
								{
									this.fToggleSourceFixationOnDrop = (commandButtonInfoFromItem3.Fixation != 0 ^ this.fDragSourceButtonIsFixed);
								}
								num = j + 1;
								break;
							}
						}
					}
					else
					{
						if (this.toolStrip.Items.Count > 0)
						{
							ToolStripItem toolStripItem2 = this.toolStrip.Items[this.toolStrip.Items.Count - 1];
							if (toolStripItem2 != this.explorerManager.CommandBarDragStartItem)
							{
								CommandButtonInfo commandButtonInfoFromItem4 = CommandControl.GetCommandButtonInfoFromItem(toolStripItem2);
								if (commandButtonInfoFromItem4 != null)
								{
									this.fToggleSourceFixationOnDrop = (commandButtonInfoFromItem4.Fixation != 0 ^ this.fDragSourceButtonIsFixed);
								}
							}
						}
						num = this.toolStrip.Items.Count;
					}
					if (this.IsFrozen)
					{
						fNoDropBecauseOfFrozen = true;
						num = -1;
					}
				}
				if (num != -1 && (this.tsiDragStart != null || this.separatorDragStart != null) && !Control.ModifierKeys.HasFlag(Keys.Control))
				{
					int num2 = this.toolStrip.Items.IndexOf(this.tsiDragStart ?? this.separatorDragStart);
					if (num == num2 || num == num2 + 1)
					{
						num = -1;
					}
				}
				if (this.fNotAllowedDuplicaton || (this.fOnlyMoveAllowedDuplication && Control.ModifierKeys == Keys.Control))
				{
					e.Effect = DragDropEffects.None;
					num = -1;
					this.toolStrip.InsertionPoint = num;
				}
				else
				{
					this.toolStrip.InsertionPoint = num;
					if (num != -1)
					{
						e.Effect = CommandControl.makeInsertionEffects(e.AllowedEffect, (Control.ModifierKeys == Keys.Control) ? DragDropEffects.Copy : DragDropEffects.Move);
						ReflectionUtil.ClearAllSelectionsExcept(this.toolStrip, null);
					}
					else
					{
						e.Effect = dragDropEffects;
						this.idlDropTarget = array;
						this.tsiDropTarget = toolStripItem;
					}
				}
				this.SetDropDescription(e, num, fNoDropBecauseOfFrozen, fWaitingDropdown, fDroppingToDisabled);
				this.tsiHovered = itemAt;
				this.previousKeyState = e.KeyState;
				this.previousDropEffects = e.Effect;
				this.previousDragPart = dragOverPart;
				this.previousDragPartNoCenter = dragOverPart2;
				return;
			}
			e.Effect = this.previousDropEffects;
		}

		void qdropTarget_Drop(object sender, QDragEventArgs e)
		{
			try
			{
				if (!ShellMethods.IsIDLNullOrEmpty(this.idlDropTarget))
				{
					e.TargetIDL = this.idlDropTarget;
					e.Continue = true;
				}
				else
				{
					ushort num;
					if (e.Data.QueryDataFormats(new ushort[]
					{
						ClipboardFormats.CommandButtonInfo,
						ClipboardFormats.ShellIDList,
						15,
						ClipboardFormats.Tab,
						ClipboardFormats.CommandOptionItemInfo
					}, out num))
					{
						if (num == ClipboardFormats.CommandButtonInfo)
						{
							using (GlobalMemoryObject globalMemoryObject = e.Data.Extract(num))
							{
								int num2 = 0;
								if (globalMemoryObject != null && globalMemoryObject.Pointer != IntPtr.Zero)
								{
									byte[] array = new byte[4];
									Marshal.Copy(globalMemoryObject.Pointer, array, 0, 4);
									num2 = BitConverter.ToInt32(array, 0);
								}
								if (num2 != 0)
								{
									this.AddDroppedItemsFromID(num2, e.Effect);
								}
								goto IL_194;
							}
						}
						if (num == ClipboardFormats.ShellIDList || num == 15)
						{
							List<IntPtr> list = e.Data.ExtractToPidl();
							if (list != null && list.Count > 0)
							{
								if (this.fDropToAppLauncherBtn)
								{
									this.AppendToApplauncher(list);
								}
								else
								{
									this.AddItemsFromPIDLs(list, false);
								}
							}
						}
						else
						{
							if (num == ClipboardFormats.Tab)
							{
								using (GlobalMemoryObject globalMemoryObject2 = e.Data.Extract(num))
								{
									if (globalMemoryObject2 != null && globalMemoryObject2.Pointer != IntPtr.Zero)
									{
										QTabItem qtabItem = QTabItem.Deserialize(globalMemoryObject2.Pointer, false, TargetView.Second);
										if (qtabItem != null)
										{
											this.AddItemsFromPIDLs(new List<IntPtr>
											{
												ShellMethods.CreateIDL(qtabItem.CurrentIDL)
											}, false);
										}
									}
									goto IL_194;
								}
							}
							if (num == ClipboardFormats.CommandOptionItemInfo)
							{
								this.OnOptionItemDrop(e);
							}
						}
					}
					IL_194:;
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.toolStrip.InsertionPoint = -1;
				this.RefreshAfterDragEnd();
				this.HideSubDirTip();
				this.StopDropHiliteTimer();
			}
		}

		void qdropTarget_DragLeave(object sender, EventArgs e)
		{
			if (this.toolStrip.InsertionPoint != -1)
			{
				this.toolStrip.InsertionPoint = -1;
				this.toolStrip.Refresh();
			}
			this.RefreshAfterDragEnd();
			this.StopDropHiliteTimer();
		}

		void RefreshAfterDragEnd()
		{
			if (this.idlDropTarget != null)
			{
				this.idlDropTarget = null;
				ReflectionUtil.ClearAllSelectionsExcept(this.toolStrip, null);
			}
			this.cbiDragSource = null;
			this.fDataSourceContainsFile = false;
			this.fNotAllowedDuplicaton = false;
			this.fOnlyMoveAllowedDuplication = false;
			this.fDragSourceButtonIsFixed = false;
			this.fToggleSourceFixationOnDrop = false;
			this.fAllowedDropFormat = false;
			this.fDropToAppLauncherBtn = false;
			this.tsiDropTarget = null;
			this.tsiHovered = null;
			this.previousKeyState = -1;
			this.previousDropEffects = DragDropEffects.None;
			this.previousDragPart = DragOverPart.None;
			this.previousDragPartNoCenter = DragOverPart.None;
		}

		void OnOptionItemDrop(QDragEventArgs e)
		{
			using (GlobalMemoryObject globalMemoryObject = e.Data.Extract(ClipboardFormats.CommandOptionItemInfo))
			{
				if (globalMemoryObject != null && globalMemoryObject.Pointer != IntPtr.Zero)
				{
					CommandOptionItemInfo commandOptionItemInfo = PInvoke.PtrToStructure<CommandOptionItemInfo>(globalMemoryObject.Pointer);
					CommandButtonInfo commandButtonInfo;
					if (commandOptionItemInfo.id != 0)
					{
						commandButtonInfo = CommandButtonManager.FindInPool(commandOptionItemInfo.id);
					}
					else if (!string.IsNullOrEmpty(commandOptionItemInfo.pluginID))
					{
						commandButtonInfo = CommandButtonInfo.FromPluginID(commandOptionItemInfo.pluginID, null);
					}
					else
					{
						commandButtonInfo = CommandButtonInfo.FromBuiltinID((BuiltinCommandID)commandOptionItemInfo.commandID);
					}
					if (commandButtonInfo != null)
					{
						commandButtonInfo.Fixation = (this.fToggleSourceFixationOnDrop ? 1 : 0);
						ToolStripItem toolStripItem = this.CreateItemFromInfo(commandButtonInfo, false);
						if (toolStripItem != null)
						{
							this.toolStrip.Items.Insert((this.toolStrip.InsertionPoint == -1) ? this.toolStrip.Items.Count : this.toolStrip.InsertionPoint, toolStripItem);
							this.RebuildCommandButtonInfosFromToolStrip(false);
						}
						QCommandBar.SaveSettings(CommandBarSyncGenres.Items, this.BarType);
						QCommandBar.Sync(CommandBarSyncGenres.Items, this.BarType, this.explorerManager.Handle);
						if (commandButtonInfo.Type == CommandType.PlugIn)
						{
							CommandControl.NotifyToOptionWindow(32768, commandButtonInfo);
							Plugin plugin;
							if (this.explorerManager.PluginManager.TryGetPlugin(commandButtonInfo.PluginID, out plugin))
							{
								this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.ButtonItemAddedToBar, plugin.Instance));
							}
						}
					}
				}
			}
		}

		static DragDropEffects makeInsertionEffects(DragDropEffects sourceAllowedEffects, DragDropEffects preferredEffect)
		{
			if ((sourceAllowedEffects & preferredEffect) != DragDropEffects.None)
			{
				return preferredEffect;
			}
			if ((sourceAllowedEffects & DragDropEffects.Copy) != DragDropEffects.None)
			{
				return DragDropEffects.Copy;
			}
			if ((sourceAllowedEffects & DragDropEffects.Move) != DragDropEffects.None)
			{
				return DragDropEffects.Move;
			}
			if ((sourceAllowedEffects & DragDropEffects.Link) != DragDropEffects.None)
			{
				return DragDropEffects.Link;
			}
			return DragDropEffects.None;
		}

		void StartDropHiliteTimer(ToolStripItem tsi, CommandButtonInfo cbi)
		{
			if (this.tsiDropTarget == null || this.tsiDropTarget != tsi)
			{
				this.fDropTargetMenuTogglingTimerPending = false;
			}
			if (this.tsiDropTarget == null || this.tsiDropTarget != tsi || this.fDropTargetMenuTogglingTimerPending)
			{
				this.tsiDropTarget = tsi;
				this.StopDropHiliteTimer();
				if (cbi.DropDownType == 2)
				{
					if (tsi is ToolStripDropDownItem)
					{
						if (this.timerDragOverDropDown == null)
						{
							this.timerDragOverDropDown = new IndexedTimer(this.components);
							this.timerDragOverDropDown.Tick += this.timerDragOverDropDown_Tick;
						}
						this.timerDragOverDropDown.Interval = Config.HoverMenuDelay;
						this.timerDragOverDropDown.Index = cbi.ID;
						this.timerDragOverDropDown.Restart();
					}
				}
				else if (cbi.DropDownType == 1)
				{
					if (this.timerDragOver == null)
					{
						this.timerDragOver = new IndexedTimer(this.components);
						this.timerDragOver.Tick += this.timerDragOver_Tick;
					}
					this.timerDragOver.Index = cbi.ID;
					this.timerDragOver.Interval = Config.HoverMenuDelay;
					this.timerDragOver.Restart();
				}
				this.fDropTargetMenuTogglingTimerPending = false;
			}
		}

		void StopDropHiliteTimer()
		{
			if (this.timerDragOver != null)
			{
				this.timerDragOver.Stop();
			}
			if (this.timerDragOverDropDown != null)
			{
				this.timerDragOverDropDown.Stop();
			}
		}

		void timerDragOver_Tick(object sender, EventArgs e)
		{
			this.timerDragOver.Enabled = false;
			if (this.subDirTip != null && this.subDirTip.IsMouseOnMenus)
			{
				return;
			}
			ToolStripItem itemAt = this.toolStrip.GetItemAt(this.toolStrip.PointToClient(Control.MousePosition));
			if (itemAt != null && itemAt == this.tsiDropTarget)
			{
				CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(itemAt);
				if (commandButtonInfoFromItem != null && commandButtonInfoFromItem.ID == this.timerDragOver.Index)
				{
					if (this.subDirTip != null && this.subDirTip.MenuIsVisible)
					{
						this.HideSubDirTip();
					}
					else
					{
						if (this.subDirTip != null)
						{
							this.subDirTip.HideMenu();
						}
						if (this.ShowSubDirTipForGroup(itemAt, commandButtonInfoFromItem, false) || this.ShowSubDirTip(itemAt, commandButtonInfoFromItem, false))
						{
							WindowUtil.BringExplorerToFront(this.hwndExplorer);
							this.subDirTip.ShowMenuForDropHilited(this.IconSize, commandButtonInfoFromItem.TargetView);
						}
					}
					this.fDropTargetMenuTogglingTimerPending = true;
				}
			}
		}

		void timerDragOverDropDown_Tick(object sender, EventArgs e)
		{
			this.timerDragOverDropDown.Enabled = false;
			ToolStripItem itemAt = this.toolStrip.GetItemAt(this.toolStrip.PointToClient(Control.MousePosition));
			if (itemAt != null)
			{
				ICommandButton commandButton = itemAt as ICommandButton;
				if (commandButton != null && commandButton.ButtonInfo != null && commandButton.ButtonInfo.ID == this.timerDragOverDropDown.Index)
				{
					ToolStripDropDownItem toolStripDropDownItem = itemAt as ToolStripDropDownItem;
					if (toolStripDropDownItem != null)
					{
						if (toolStripDropDownItem.DropDown.Visible)
						{
							toolStripDropDownItem.HideDropDown();
						}
						else
						{
							toolStripDropDownItem.ShowDropDown();
						}
						this.fDropTargetMenuTogglingTimerPending = true;
					}
				}
			}
		}

		void SetDropDescription(QDragEventArgs e, int insertionPoint, bool fNoDropBecauseOfFrozen, bool fWaitingDropdown, bool fDroppingToDisabled)
		{
			try
			{
				DROPDESCRIPTION description = default(DROPDESCRIPTION);
				if (fWaitingDropdown)
				{
					description.type = DROPIMAGETYPE.LABEL;
					if (fDroppingToDisabled)
					{
						description.szMessage = StringResources.Global.DropHelper[2];
					}
					else
					{
						description.szMessage = StringResources.CommandBar.DragDrop[6];
					}
				}
				else if (e.Effect == DragDropEffects.None)
				{
					if (fNoDropBecauseOfFrozen)
					{
						description.type = DROPIMAGETYPE.NONE;
						description.szMessage = StringResources.CommandBar.DragDrop[3];
					}
					else
					{
						description.type = DROPIMAGETYPE.INVALID;
					}
				}
				else if (insertionPoint != -1)
				{
					if (this.cbiDragSource != null || this.explorerManager.CommandBarDragStartItem != null)
					{
						bool flag = e.Effect == DragDropEffects.Copy;
						description.szMessage = (flag ? StringResources.CommandBar.DragDrop[2] : StringResources.CommandBar.DragDrop[1]);
						description.type = (flag ? DROPIMAGETYPE.COPY : DROPIMAGETYPE.MOVE);
					}
					else
					{
						description.szMessage = StringResources.CommandBar.DragDrop[0];
						description.type = DROPIMAGETYPE.COPY;
					}
				}
				else if (this.idlDropTarget != null)
				{
					description = QDragDropHelper.CreateFileDropDescription((ItemIDList)this.idlDropTarget, e.Effect);
				}
				else
				{
					if (this.tsiDropTarget == null)
					{
						return;
					}
					if (this.cbiDragSource != null || this.explorerManager.CommandBarDragStartItem != null)
					{
						bool flag2 = e.Effect == DragDropEffects.Copy;
						description.szMessage = (flag2 ? StringResources.CommandBar.DragDrop[5] : StringResources.CommandBar.DragDrop[4]);
						description.type = (flag2 ? DROPIMAGETYPE.COPY : DROPIMAGETYPE.MOVE);
					}
					else
					{
						description.szMessage = StringResources.CommandBar.DragDrop[0];
						description.type = DROPIMAGETYPE.LABEL;
					}
				}
				e.SetDescription(description);
			}
			catch (Exception)
			{
			}
		}

		public void HandleMouseWheel(MouseEventArgs e)
		{
			if (Control.ModifierKeys == Keys.Control)
			{
				this.WheelIconSize(e);
				return;
			}
			this.ScrollToolStrip(e);
		}

		void ScrollToolStrip(MouseEventArgs e)
		{
			if (this.toolStrip.Items.Count > 1 && !this.IsFrozen)
			{
				this.toolStrip.SuspendLayout();
				this.toolStrip.RaiseOnMouseLeave();
				this.toolStrip.ShowItemToolTipsEx = false;
				bool flag = false;
				try
				{
					if (e.Delta > 0)
					{
						ToolStripItem toolStripItem = this.toolStrip.Items[this.toolStrip.Items.Count - 1];
						CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(toolStripItem);
						if (commandButtonInfoFromItem != null && commandButtonInfoFromItem.Fixation == 0)
						{
							this.toolStrip.Items.RemoveAt(this.toolStrip.Items.Count - 1);
							this.InsertBeforeFirstNotFixed(toolStripItem, true, true, false);
							flag = true;
							ToolStripDropDownItem toolStripDropDownItem = toolStripItem as ToolStripDropDownItem;
							if (toolStripDropDownItem != null && toolStripDropDownItem.HasDropDownItems && toolStripDropDownItem.DropDown.Visible)
							{
								toolStripDropDownItem.HideDropDown();
							}
						}
					}
					else
					{
						Tuple<ToolStripItem, CommandButtonInfo> tuple = this.FirstNotFixedOrDefault();
						if (tuple != null)
						{
							ToolStripItem item = tuple.Item1;
							CommandButtonInfo item2 = tuple.Item2;
							this.toolStrip.Items.Remove(item);
							this.toolStrip.Items.Add(item);
							this.RebuildCommandButtonInfosFromToolStrip(true);
							flag = true;
							ToolStripDropDownItem toolStripDropDownItem2 = item as ToolStripDropDownItem;
							if (toolStripDropDownItem2 != null && toolStripDropDownItem2.HasDropDownItems && toolStripDropDownItem2.DropDown.Visible)
							{
								toolStripDropDownItem2.HideDropDown();
							}
						}
					}
					if (this.toolStrip.OverflowButton != null && this.toolStrip.OverflowButton.Visible && this.toolStrip.OverflowButton.HasDropDownItems && this.toolStrip.OverflowButton.DropDown.Visible)
					{
						this.toolStrip.OverflowButton.DropDown.Close();
					}
				}
				finally
				{
					this.toolStrip.ShowItemToolTipsEx = Config.Bool(Scts.ShowTooltip);
					this.toolStrip.ResumeLayout();
					if (e.Delta > 0)
					{
						for (int i = this.toolStrip.Items.Count - 1; i > -1; i--)
						{
							ToolStripDropDownItem toolStripDropDownItem3 = this.toolStrip.Items[i] as ToolStripDropDownItem;
							if (toolStripDropDownItem3 != null && toolStripDropDownItem3.HasDropDownItems && toolStripDropDownItem3.DropDown.Visible && toolStripDropDownItem3.IsOnOverflow)
							{
								toolStripDropDownItem3.HideDropDown();
								break;
							}
						}
					}
				}
				if (flag)
				{
					if (this.timerWheel == null)
					{
						this.timerWheel = new Timer(this.components);
						this.timerWheel.Interval = 1250;
						this.timerWheel.Tick += this.timerWheel_Tick;
					}
					this.timerWheel.Restart();
				}
			}
		}

		void WheelIconSize(MouseEventArgs e)
		{
			if (this.timerWheel != null)
			{
				this.timerWheel.Stop();
			}
			if (this.IsFrozen)
			{
				SystemSounds.Asterisk.Play();
				return;
			}
			int num = this.IconSize;
			bool flag = e.Delta < 0;
			if (num <= 24)
			{
				if (num != 16)
				{
					if (num == 24)
					{
						num = (flag ? 16 : 32);
						goto IL_8C;
					}
				}
				else
				{
					if (!flag)
					{
						num = 24;
						goto IL_8C;
					}
					goto IL_8C;
				}
			}
			else
			{
				if (num == 32)
				{
					num = (flag ? 24 : 48);
					goto IL_8C;
				}
				if (num == 48)
				{
					num = (flag ? 32 : (num + 4));
					goto IL_8C;
				}
			}
			num += (flag ? -4 : 4);
			IL_8C:
			num = Math.Min(256, Math.Max(16, num));
			this.fIconSizeUpdating = true;
			this.HideSubDirTip();
			this.SetIconSize(num);
		}

		void timerWheel_Tick(object sender, EventArgs e)
		{
			this.timerWheel.Enabled = false;
			if (!this.explorerManager.IsClosing && !this.explorerManager.IsDisposed)
			{
				this.SaveAndSync(false, (CommandBarType)0);
			}
		}

		void ShowItemContextMenu(ToolStripItem tsi, Point pnt, bool fByKey, ContextMenuMessageHandler contextMenuMessageHandler)
		{
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(tsi);
			if (commandButtonInfoFromItem != null)
			{
				this.SetContextMenuedItem(tsi, true);
				PopupMenuInfo info = new PopupMenuInfo(pnt, this.hwndExplorer, fByKey, this.IsFrozen, contextMenuMessageHandler, tsi);
				CommandButtonPopupMenu commandButtonPopupMenu = new CommandButtonMenuFactory(commandButtonInfoFromItem, null).Create() as CommandButtonPopupMenu;
				PopupMenuCommand popupMenuCommand = commandButtonPopupMenu.Show(info);
				if (popupMenuCommand != PopupMenuCommand.UserCancel)
				{
					DropDownMenuEx dropDownMenuEx = tsi.Owner as DropDownMenuEx;
					if (dropDownMenuEx != null)
					{
						dropDownMenuEx.ForceClose();
					}
				}
				this.OnContextMenuForItemInvoked(tsi, commandButtonInfoFromItem, popupMenuCommand, fByKey, commandButtonPopupMenu.InvokedSubItem);
			}
		}

		void OnContextMenuForItemInvoked(ToolStripItem tsi, CommandButtonInfo cbi, PopupMenuCommand pmc, bool fByKey, ItemIDList invokedIDL)
		{
			switch (pmc)
			{
			case PopupMenuCommand.Execute:
			case PopupMenuCommand.OpenBackground:
			case PopupMenuCommand.OpenInPlace:
			case PopupMenuCommand.OpenNewWindow:
			case PopupMenuCommand.OpenParent:
				this.InvokeCommand(cbi, tsi, MouseButtons.Left, pmc);
				break;
			case PopupMenuCommand.OpenNewTab:
				MessageBox.Show("NOT IMPLEMENTED");
				break;
			case PopupMenuCommand.ReplaceWithGroup:
			case PopupMenuCommand.EditColor:
			case PopupMenuCommand.ClearColor:
			case PopupMenuCommand.CreateNewItem:
				break;
			case PopupMenuCommand.RemoveThis:
				this.RemoveItem(tsi, fByKey);
				break;
			case PopupMenuCommand.RenameItem:
				this.RenameItem(tsi, fByKey);
				break;
			case PopupMenuCommand.ToggleTextLabel:
				this.ToggleItemText(tsi, fByKey);
				break;
			case PopupMenuCommand.SetIcon:
				this.SetIcon(tsi);
				break;
			case PopupMenuCommand.RemoveIcon:
				this.ResetIcon(tsi);
				break;
			case PopupMenuCommand.EditThis:
				this.StartEditItem(cbi, tsi);
				break;
			case PopupMenuCommand.ExportThis:
				this.ExportCommandInfo(cbi);
				break;
			default:
				if (pmc == PopupMenuCommand.GroupSubItemInvoked)
				{
					if (invokedIDL != null)
					{
						this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, invokedIDL, (BarCommandOptions)0, 0, CommandReturnType.None));
					}
				}
				break;
			}
			this.SetContextMenuedItem(tsi, false);
			this.toolStrip.Refresh();
		}

		void ExportCommandInfo(CommandButtonInfo cbi)
		{
			using (System.Windows.Forms.SaveFileDialog saveFileDialog = new System.Windows.Forms.SaveFileDialog())
			{
				saveFileDialog.Filter = CommandButtonInfo.FilterString;
				saveFileDialog.FileName = (string.IsNullOrEmpty(cbi.DisplayText) ? "New Command Button File.QTTabBarCommand" : cbi.DisplayText);
				if (DialogResult.OK == saveFileDialog.ShowDialog(new Win32Window(this.hwndExplorer)))
				{
					cbi.Save(saveFileDialog.FileName);
				}
			}
		}

		void SetContextMenuedItem(ToolStripItem tsi, bool fSet)
		{
			ICommandButton commandButton = tsi as ICommandButton;
			if (commandButton != null)
			{
				commandButton.ContextMenued = fSet;
				return;
			}
			ToolStripSeparatorEx toolStripSeparatorEx = tsi as ToolStripSeparatorEx;
			if (toolStripSeparatorEx != null)
			{
				toolStripSeparatorEx.ContextMenued = fSet;
			}
		}

		public void AddItemsFromPIDLs(List<IntPtr> lstPIDLs, bool fNoCheckCount = false)
		{
			if (!fNoCheckCount && lstPIDLs.Count > 12 && !Config.Bool(Scts.NoDialogForCommandButtonAddMany) && 6 != (int)MessageForm.Show(this.hwndExplorer, StringResources.Format(StringResources.CommandBar.Dialog[0], new object[]
			{
				StringResources.PluralizeWithFormat(StringResources.Global._Global[0], lstPIDLs.Count)
			}), "QTTabBar", MessageBoxIcon.Question, -1, Scts.NoDialogForCommandButtonAddMany))
			{
				return;
			}
			int num = (this.toolStrip.InsertionPoint == -1) ? this.CommandButtonItems.Count : this.toolStrip.InsertionPoint;
			bool defaultLabelVisible = this.DefaultLabelVisible;
			foreach (IntPtr pidl in lstPIDLs)
			{
				using (ShellItem shellItem = new ShellItem(pidl, true))
				{
					if (shellItem.Available)
					{
						this.CommandButtonItems.Insert(num++, CommandButtonInfo.FromIDL(shellItem, null, defaultLabelVisible, this.fToggleSourceFixationOnDrop));
					}
				}
			}
			this.SaveAndSync(true, (CommandBarType)0);
		}

		void AddDroppedItemsFromID(int id, DragDropEffects finalEffect)
		{
			CommandBarType barType;
			CommandButtonInfo commandButtonInfo = CommandButtonManager.FindByID(id, false, out barType);
			ToolStripItem toolStripItem;
			if ((toolStripItem = this.tsiDragStart) == null)
			{
				toolStripItem = (this.separatorDragStart ?? this.tsiDragStartSubitem);
			}
			bool flag = toolStripItem != null;
			bool flag2 = !flag && (this.explorerManager.CommandBarDragStartItem ?? this.explorerManager.CommandBarDragStartMenuItem) != null;
			bool flag3 = flag || flag2;
			CommandBarType barType2 = this.BarType;
			bool flag4 = !CommandButtonManager.IsOwnerFrozen(barType) && (finalEffect == DragDropEffects.Move || (commandButtonInfo != null && commandButtonInfo.Type == CommandType.PlugIn));
			commandButtonInfo = CommandButtonManager.FindByID(id, flag4);
			if (commandButtonInfo != null)
			{
				if (this.tsiDropTarget != null)
				{
					CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(this.tsiDropTarget);
					if (CommandControl.IsDropTarget(commandButtonInfoFromItem))
					{
						this.AddDroppedItemIntoTarget(commandButtonInfo, commandButtonInfoFromItem, flag4);
						return;
					}
				}
				ToolStripItem toolStripItem2 = null;
				foreach (ICommandControlOwner commandControlOwner in this.explorerManager.Toolbars.AvailableCommandControlOwners)
				{
					toolStripItem2 = commandControlOwner.CommandControl.GetItemFromID(id);
					if (toolStripItem2 != null)
					{
						break;
					}
				}
				if (toolStripItem2 != null)
				{
					CommandButtonInfo commandButtonInfo2 = commandButtonInfo.Clone(true, false, false);
					if (this.fToggleSourceFixationOnDrop)
					{
						commandButtonInfo2.Fixation = ((commandButtonInfo2.Fixation == 0) ? 1 : 0);
					}
					ToolStripItem toolStripItem3 = this.CreateItemFromInfo(commandButtonInfo2, false);
					if (toolStripItem3 != null)
					{
						int index = (this.toolStrip.InsertionPoint == -1) ? this.toolStrip.Items.Count : this.toolStrip.InsertionPoint;
						this.toolStrip.Items.Insert(index, toolStripItem3);
						if (flag4)
						{
							toolStripItem2.Dispose();
						}
						this.RebuildCommandButtonInfosFromToolStrip(false);
						this.SaveAndSync(false, (flag2 || !flag3) ? CommandBarType.All : ((CommandBarType)0));
					}
				}
			}
		}

		void AddDroppedItemIntoTarget(CommandButtonInfo cbiSource, CommandButtonInfo cbiTarget, bool fMove)
		{
			if (this.tsiDropTarget != null)
			{
				if (cbiTarget.SubItems == null)
				{
					cbiTarget.SubItems = new List<CommandButtonInfo>();
				}
				ToolStripItem toolStripItem;
				if ((toolStripItem = this.tsiDragStart) == null && (toolStripItem = this.separatorDragStart) == null && (toolStripItem = this.tsiDragStartSubitem) == null)
				{
					toolStripItem = (this.explorerManager.CommandBarDragStartItem ?? this.explorerManager.CommandBarDragStartMenuItem);
				}
				bool flag = toolStripItem == null;
				if (fMove && !flag)
				{
					CommandButtonInfo parent = cbiSource.Parent;
					if (parent != null && parent.SubItems != null)
					{
						parent.SubItems.Remove(cbiSource);
					}
					cbiTarget.SubItems.Add(cbiSource);
					cbiSource.Parent = cbiTarget;
					ToolStripItem toolStripItem2 = this.tsiDragStart ?? this.separatorDragStart;
					if (toolStripItem2 != null)
					{
						this.CommandButtonItems.Remove(cbiSource);
						toolStripItem2.Dispose();
						this.SaveAndSync(false, (CommandBarType)0);
					}
					else if (this.tsiDragStartSubitem != null)
					{
						this.tsiDragStartSubitem.Dispose();
						this.SaveAndSync(false, (CommandBarType)0);
					}
					else if (this.explorerManager.CommandBarDragStartItem != null)
					{
						this.explorerManager.CommandBarDragStartItem.Dispose();
						this.explorerManager.CommandBarDragStartItem = null;
						this.SaveAndSync(false, this.explorerManager.CommandBarDragStartSource);
					}
					else if (this.explorerManager.CommandBarDragStartMenuItem != null)
					{
						this.explorerManager.CommandBarDragStartMenuItem.Dispose();
						this.explorerManager.CommandBarDragStartMenuItem = null;
						this.SaveAndSync(false, this.explorerManager.CommandBarDragStartMenuSource);
					}
				}
				else
				{
					cbiSource = cbiSource.Clone(true, false, false);
					cbiTarget.SubItems.Add(cbiSource);
					cbiSource.Parent = cbiTarget;
					this.SaveAndSync(false, (CommandBarType)0);
				}
				this.RefreshEditedItem(this.tsiDropTarget, cbiTarget, cbiTarget.Fixation != 0);
			}
		}

		public void AddFromGroupItem(string groupName)
		{
			CommandButtonInfo commandButtonInfo = CommandButtonInfo.FromGroupName(groupName);
			commandButtonInfo.TextLabelEnabled = this.DefaultLabelVisible;
			this.CommandButtonItems.Add(commandButtonInfo);
			this.toolStrip.Items.Add(this.CreateGroupButton(commandButtonInfo));
			this.SaveAndSync(false, (CommandBarType)0);
		}

		public void AddFromAppLauncherItem(QMenuItem qmi)
		{
			if (qmi != null && qmi.Target == MenuTarget.File)
			{
				string name = ((DropDownMenuEx)qmi.Owner).Name;
				string name2 = qmi.Name;
				if (name.StartsWith("Software\\Quizo\\QTTabBar\\AppLauncher"))
				{
					using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(name))
					{
						if (registryKey != null)
						{
							string[] array = registryKey.GetValue(name2) as string[];
							if (array != null && array.Length != 0)
							{
								CommandButtonInfo commandButtonInfo = CommandButtonInfo.FromAppLauncherRaw(array);
								commandButtonInfo.TextLabelEnabled = this.DefaultLabelVisible;
								this.CommandButtonItems.Add(commandButtonInfo);
								ToolStripItem toolStripItem = this.CreateItemFromInfo(commandButtonInfo, false);
								if (toolStripItem != null)
								{
									this.toolStrip.Items.Add(toolStripItem);
								}
								this.SaveAndSync(false, (CommandBarType)0);
							}
						}
					}
				}
			}
		}

		public void AddSeparator()
		{
			CommandButtonInfo commandButtonInfo = CommandButtonInfo.FromBuiltinID(BuiltinCommandID.Separator);
			this.CommandButtonItems.Add(commandButtonInfo);
			this.toolStrip.Items.Add(this.CreateBuiltinButton(commandButtonInfo));
			this.SaveAndSync(false, (CommandBarType)0);
		}

		public void AddBrowsedFolderAndFile()
		{
			using (ModalSetter.Activate(this.hwndExplorer))
			{
				using (FileOpenDialogEx fileOpenDialogEx = new FileOpenDialogEx(true))
				{
					if (fileOpenDialogEx.ShowDialog(this.hwndExplorer) == DialogResult.OK)
					{
						IShellItemArray shellItemArray = fileOpenDialogEx.ShellItemArray;
						try
						{
							List<IntPtr> list = shellItemArray.ExtractToPidl();
							if (list.Count > 0)
							{
								this.AddItemsFromPIDLs(list, false);
							}
						}
						finally
						{
							if (shellItemArray != null)
							{
								Marshal.ReleaseComObject(shellItemArray);
							}
						}
					}
				}
			}
		}

		void RebuildCommandButtonInfosFromToolStrip(bool fRequireLock = false)
		{
			try
			{
				if (fRequireLock)
				{
					CommandButtonManager.EnterWriteLock(this.BarType);
				}
				this.CommandButtonItems.Clear();
				foreach (object obj in this.toolStrip.Items)
				{
					CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem((ToolStripItem)obj);
					if (commandButtonInfoFromItem != null)
					{
						this.CommandButtonItems.Add(commandButtonInfoFromItem);
					}
				}
			}
			finally
			{
				if (fRequireLock)
				{
					CommandButtonManager.ReleaseWriteLock(this.BarType);
				}
			}
		}

		ToolStripItem CreateItemFromInfo(CommandButtonInfo cbi, bool fSkipDuplicationCheck = false)
		{
			ToolStripItem toolStripItem = null;
			switch (cbi.Type)
			{
			case CommandType.BuiltIn:
				if (fSkipDuplicationCheck || cbi.CommandID == 0 || !this.CommandButtonItems.Any((CommandButtonInfo c) => c.Type == CommandType.BuiltIn && c.CommandID == cbi.CommandID))
				{
					toolStripItem = this.CreateBuiltinButton(cbi);
				}
				break;
			case CommandType.ScriptingCommand:
				toolStripItem = this.CreateScriptingCommandButton(cbi);
				break;
			case CommandType.PlugIn:
				toolStripItem = this.CreatePluginItem(cbi);
				if (toolStripItem != null && !string.IsNullOrEmpty(cbi.DisplayText))
				{
					toolStripItem.Text = cbi.DisplayText;
				}
				break;
			case CommandType.File:
				toolStripItem = this.CreateFileButton(cbi);
				break;
			case CommandType.Group:
				toolStripItem = this.CreateGroupButton(cbi);
				break;
			}
			if (toolStripItem != null)
			{
				toolStripItem.TextImageRelation = this.TextImageRelation;
			}
			return toolStripItem;
		}

		static bool IsDropTarget(CommandButtonInfo cbiTarget)
		{
			return cbiTarget != null && cbiTarget.Type == CommandType.ScriptingCommand && (cbiTarget.ScriptingCommand == ScriptingCommand.NoOp || cbiTarget.SubType > CommandSubType.Normal);
		}

		void searchBox_GotFocus(object sender, EventArgs e)
		{
			this.explorerManager.StopShrinkToolbars = true;
		}

		void searchBox_LostFocus(object sender, EventArgs e)
		{
			this.explorerManager.StopShrinkToolbars = false;
		}

		void searchBox_Escaped(object sender, EventArgs e)
		{
			this.explorerManager.FocusListView(TargetView.Default);
		}

		void searchBox_ResizeComplete(object sender, EventArgs e)
		{
			if (!this.IsVertical)
			{
				Config.SearchBoxWidth = ((ToolStripSearchBox)sender).Width;
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
				{
					registryKey.SetValue("SearchBoxWidth", Config.SearchBoxWidth);
				}
				InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.SearchBoxWidthChanged, base.Handle, Config.SearchBoxWidth);
				InstanceManager.SyncProcesses(32770, (IntPtr)5, (IntPtr)Config.SearchBoxWidth, true);
				this.toolStrip.RaiseOnResize();
			}
		}

		void searchBox_SearchStart(object sender, CancelEventArgs e)
		{
			ToolStripSearchBox toolStripSearchBox = (ToolStripSearchBox)sender;
			this.viewFilter.Filter(toolStripSearchBox.Text, TargetView.Default);
			if (toolStripSearchBox.Text.Length == 0)
			{
				this.explorerManager.Explorer.Refresh();
			}
		}

		void searchBox_SearchComplete(object sender, EventArgs e)
		{
			bool flag = this.filterBox.Text.Length == 0;
			foreach (ICommandControlOwner commandControlOwner in this.explorerManager.Toolbars.CommandControlOwners)
			{
				if (commandControlOwner != null && commandControlOwner != this.Proxy.CommandControlOwner)
				{
					if (flag)
					{
						commandControlOwner.ClearFilterBox(false);
					}
					else
					{
						commandControlOwner.TrySetFilterBoxText(this.filterBox.Text, false);
					}
				}
			}
		}

		void searchBox_AutoCompleteSourceUpdated(object sender, EventArgs e)
		{
			InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.SearchBoxACUpdated, base.Handle, 0);
			InstanceManager.SyncProcesses(32770, (IntPtr)6, IntPtr.Zero, true);
		}

		public bool ClearFilterBox(bool fFocusListView)
		{
			bool result = false;
			if (this.filterBox != null)
			{
				this.filterBox.RefreshText();
				if (fFocusListView && this.filterBox.Focused)
				{
					this.explorerManager.FocusListView(TargetView.Default);
				}
				result = true;
			}
			this.viewFilter.Clear(true);
			return result;
		}

		public bool FocusFilterBox()
		{
			if (this.filterBox != null && !this.filterBox.IsDisposed)
			{
				this.filterBox.Focus();
				return true;
			}
			return false;
		}

		public bool TrySetFilterBoxText(string str, bool fFiringEvent = true)
		{
			if (this.filterBox != null && this.filterBox.Enabled)
			{
				if (fFiringEvent)
				{
					this.filterBox.Focus();
					this.filterBox.Text = (str ?? string.Empty);
				}
				else
				{
					this.filterBox.SetTextWithoutEvent(str);
				}
				return true;
			}
			return false;
		}

		public bool ClearFilterBoxAutoCompleteSource()
		{
			if (this.filterBox != null)
			{
				this.filterBox.ClearAutoCompleteSource();
				return true;
			}
			return false;
		}

		public bool PerformClickBuiltInItem(BuiltinCommandID builInCommandID)
		{
			foreach (object obj in this.toolStrip.Items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				ICommandButton commandButton = toolStripItem as ICommandButton;
				if (commandButton != null && commandButton.ButtonInfo != null && commandButton.ButtonInfo.Type == CommandType.BuiltIn && commandButton.ButtonInfo.CommandID == (int)builInCommandID)
				{
					ToolStripDropDownItem toolStripDropDownItem = toolStripItem as ToolStripDropDownItem;
					if (toolStripDropDownItem != null)
					{
						if (toolStripDropDownItem.DropDown.Visible)
						{
							toolStripDropDownItem.HideDropDown();
						}
						else
						{
							toolStripDropDownItem.ShowDropDown();
						}
					}
					else
					{
						toolStripItem.PerformClick();
					}
					return true;
				}
			}
			return false;
		}

		public bool PerformClickFromID(int id)
		{
			foreach (object obj in this.toolStrip.Items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(toolStripItem);
				if (commandButtonInfoFromItem != null && commandButtonInfoFromItem.ID == id)
				{
					ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB = toolStripItem as ToolStripSplitDropDownButtonSB;
					if (toolStripSplitDropDownButtonSB != null)
					{
						toolStripSplitDropDownButtonSB.PerformButtonClick();
					}
					else
					{
						ToolStripDropDownButtonSB toolStripDropDownButtonSB = toolStripItem as ToolStripDropDownButtonSB;
						if (toolStripDropDownButtonSB != null)
						{
							if (toolStripDropDownButtonSB.DropDown.Visible)
							{
								toolStripDropDownButtonSB.HideDropDown();
							}
							else
							{
								toolStripDropDownButtonSB.ShowDropDown();
							}
						}
						else
						{
							toolStripItem.PerformClick();
						}
					}
					return true;
				}
			}
			return false;
		}

		void EnableBuilInItemByID(BuiltinCommandID id, bool fEnable)
		{
			foreach (object obj in this.toolStrip.Items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				ICommandButton commandButton = toolStripItem as ICommandButton;
				if (commandButton != null && commandButton.ButtonInfo != null && commandButton.ButtonInfo.Type == CommandType.BuiltIn && commandButton.ButtonInfo.BuiltinCommand == id)
				{
					this.UpdateItem(toolStripItem, fEnable, fEnable);
					break;
				}
			}
		}

		void StartEditItem(CommandButtonInfo cbi, ToolStripItem tsiTarget = null)
		{
			bool fFixedBeforeEdit = cbi.Fixation != 0;
			using (CommandEditorForm commandEditorForm = new CommandEditorForm(cbi, null, false, new Func<BuiltinCommandID, bool>(this.IsForbiddenBuiltinDuplication), null, null, true))
			{
				if (cbi.Type == CommandType.PlugIn && tsiTarget != null)
				{
					commandEditorForm.InitialDisplayText = tsiTarget.Text;
				}
				if (DialogResult.OK == commandEditorForm.ShowDialog(new Win32Window(this.hwndExplorer)))
				{
					CommandControl.commandBarImageCache.Refresh(cbi);
					if (tsiTarget != null)
					{
						this.RefreshEditedItem(tsiTarget, cbi, fFixedBeforeEdit);
					}
					this.SaveAndSync(false, (CommandBarType)0);
				}
			}
		}

		public void CreateNewItem()
		{
			CommandButtonInfo commandButtonInfo = new CommandButtonInfo
			{
				TextLabelEnabled = true
			};
			using (CommandEditorForm commandEditorForm = new CommandEditorForm(commandButtonInfo, null, true, new Func<BuiltinCommandID, bool>(this.IsForbiddenBuiltinDuplication), null, null, true))
			{
				if (DialogResult.OK == commandEditorForm.ShowDialog(new Win32Window(this.hwndExplorer)))
				{
					ToolStripItem toolStripItem = this.CreateItemFromInfo(commandButtonInfo, false);
					if (toolStripItem != null)
					{
						if (commandButtonInfo.Fixation != 0)
						{
							this.InsertBeforeFirstNotFixed(toolStripItem, true, false, true);
						}
						else
						{
							this.toolStrip.Items.Add(toolStripItem);
							this.CommandButtonItems.Add(commandButtonInfo);
						}
						this.SaveAndSync(false, (CommandBarType)0);
					}
				}
			}
		}

		public void CreateVirtaulFolder()
		{
			CommandButtonInfo commandButtonInfo = new CommandButtonInfo
			{
				Type = CommandType.ScriptingCommand,
				SubType = CommandSubType.DropDown,
				TextLabelEnabled = true,
				CommandID = 104,
				DisplayText = "Virtual folder",
				TooltipText = StringResources.ButtonBar.Tooltip[35],
				IconResource = "\"%SystemRoot%\\system32\\SHELL32.dll\", 3"
			};
			ToolStripItem value = this.CreateItemFromInfo(commandButtonInfo, false);
			this.toolStrip.Items.Add(value);
			this.CommandButtonItems.Add(commandButtonInfo);
			this.SaveAndSync(false, (CommandBarType)0);
		}

		void RefreshEditedItem(ToolStripItem tsiOld, CommandButtonInfo cbi, bool fFixedBeforeEdit)
		{
			ToolStrip owner = tsiOld.Owner;
			if (owner != null)
			{
				bool flag = owner is ToolStripDropDown;
				int num = owner.Items.IndexOf(tsiOld);
				if (num != -1)
				{
					ToolStripItem toolStripItem = flag ? this.CreateSubItem(cbi, (DropDownMenuEx)owner) : this.CreateItemFromInfo(cbi, true);
					if (toolStripItem != null)
					{
						owner.SuspendLayout();
						QMenuItem qmenuItem = tsiOld as QMenuItem;
						if (qmenuItem != null)
						{
							qmenuItem.DropDown = null;
						}
						tsiOld.Dispose();
						if (flag)
						{
							owner.Items.Insert(num, toolStripItem);
						}
						else if (fFixedBeforeEdit)
						{
							if (cbi.Fixation == 0)
							{
								this.InsertBeforeFirstNotFixed(toolStripItem, true, false, false);
							}
							else
							{
								this.toolStrip.Items.Insert(num, toolStripItem);
							}
						}
						else if (cbi.Fixation != 0)
						{
							this.InsertBeforeFirstNotFixed(toolStripItem, true, false, false);
						}
						else
						{
							this.toolStrip.Items.Insert(num, toolStripItem);
						}
						owner.ResumeLayout();
					}
				}
			}
		}

		void RemoveItem(ToolStripItem tsi, bool fByKey)
		{
			int index = -1;
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(tsi);
			if (commandButtonInfoFromItem != null && (Config.Bool(Scts.NoDialogForRemoveItemFromVBar) || 6 == (int)MessageForm.Show(this.hwndExplorer, string.Format(StringResources.Dialogs.VersatileBar[0], commandButtonInfoFromItem.DisplayText), StringResources.Dialogs.VersatileBar[1], MessageBoxIcon.Question, -1, Scts.NoDialogForRemoveItemFromVBar)))
			{
				CommandControl.NotifyToOptionWindow(32769, commandButtonInfoFromItem);
				if (commandButtonInfoFromItem.Parent != null)
				{
					commandButtonInfoFromItem.Parent.SubItems.Remove(commandButtonInfoFromItem);
				}
				else
				{
					index = this.toolStrip.Items.IndexOf(tsi);
					this.CommandButtonItems.Remove(commandButtonInfoFromItem);
				}
				tsi.Dispose();
				this.SaveAndSync(commandButtonInfoFromItem.Type == CommandType.PlugIn, (CommandBarType)0);
				if (fByKey)
				{
					this.SelectNextItemOnChange(index);
				}
			}
		}

		void RenameItem(ToolStripItem tsi, bool fByKey)
		{
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(tsi);
			if (commandButtonInfoFromItem != null)
			{
				using (RenameDialog renameDialog = new RenameDialog
				{
					AllowEmpty = true
				})
				{
					if (this.explorerManager.IsTopMost)
					{
						renameDialog.TopMost = true;
					}
					if (renameDialog.ShowDialog(this.hwndExplorer, tsi.Text, StringResources.Dialogs.VersatileBar[2]) == DialogResult.OK)
					{
						string displayText = commandButtonInfoFromItem.DisplayText;
						this.RenameItemCore(commandButtonInfoFromItem, renameDialog.NewName);
						this.SaveAndSync(true, (CommandBarType)0);
					}
					if (fByKey)
					{
						tsi.Select();
					}
				}
			}
		}

		void RenameItemCore(CommandButtonInfo cbi, string strNewName)
		{
			if (cbi.Type == CommandType.File)
			{
				using (ShellItem shellItem = cbi.CreateShellItem(this.hwndExplorer, ResolveOption.ModalUI, cbi.ResolutionTimeout, true, false))
				{
					if (shellItem.HasPath && PathString.IsDrive(shellItem.Path) && shellItem.IsRemovable)
					{
						if (DriveMonitor.IsReady(shellItem.Path) && shellItem.Validate())
						{
							int volumeSerialNumber = PathString.GetVolumeSerialNumber(shellItem.Path);
							if (volumeSerialNumber != -1)
							{
								CommandButtonManager.UpdateVolumeSerialNumber(volumeSerialNumber, strNewName);
								if (string.IsNullOrEmpty(strNewName))
								{
									cbi.DisplayText = shellItem.DisplayName;
								}
								return;
							}
						}
						if (!string.IsNullOrEmpty(strNewName))
						{
							cbi.DisplayText = strNewName;
							return;
						}
						cbi.DisplayText = shellItem.DisplayName;
						return;
					}
				}
				if (!string.IsNullOrEmpty(strNewName))
				{
					cbi.DisplayText = strNewName;
					return;
				}
				cbi.DisplayText = PathString.GetFileName(cbi.Path);
				return;
			}
			else
			{
				if (!string.IsNullOrEmpty(strNewName))
				{
					cbi.DisplayText = strNewName;
					return;
				}
				cbi.DisplayText = CommandBarImageHelper.MakeItemDefaultDisplayText(cbi);
			}
		}

		void ToggleItemText(ToolStripItem tsi, bool fByKey)
		{
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(tsi);
			if (commandButtonInfoFromItem != null)
			{
				commandButtonInfoFromItem.TextLabelEnabled = !commandButtonInfoFromItem.TextLabelEnabled;
				if (!(tsi is ToolStripMenuItem))
				{
					tsi.DisplayStyle = this.MakeItemDisplayStyle(commandButtonInfoFromItem);
					this.ResetMinSize();
					this.ResetMaxSize();
					this.Proxy.RefreshRebar();
				}
				this.SaveAndSync(false, (CommandBarType)0);
				if (fByKey && tsi.Visible)
				{
					tsi.Select();
				}
			}
		}

		public void ToggleAllTextLabels()
		{
			bool flag = false;
			using (IEnumerator<CommandButtonInfo> enumerator = this.CommandButtonItems.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.TextLabelEnabled)
					{
						flag = true;
						break;
					}
				}
			}
			foreach (CommandButtonInfo commandButtonInfo in this.CommandButtonItems)
			{
				commandButtonInfo.TextLabelEnabled = !flag;
			}
			this.toolStrip.SuspendLayout();
			foreach (object obj in this.toolStrip.Items)
			{
				((ToolStripItem)obj).DisplayStyle = (flag ? ToolStripItemDisplayStyle.Image : ToolStripItemDisplayStyle.ImageAndText);
			}
			this.toolStrip.ResumeLayout();
			this.RefreshCommandBar();
			this.SaveAndSync(false, (CommandBarType)0);
		}

		void SetIcon(ToolStripItem tsi)
		{
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(tsi);
			if (commandButtonInfoFromItem != null)
			{
				IconPickDialog iconPickDialog = new IconPickDialog();
				iconPickDialog.IconResource = commandButtonInfoFromItem.IconResource;
				if (DialogResult.OK == iconPickDialog.ShowDialog(this))
				{
					commandButtonInfoFromItem.IconResource = iconPickDialog.IconResource;
					if (tsi is QMenuItem)
					{
						this.LoadImageForMenuItem((QMenuItem)tsi);
					}
					else
					{
						tsi.Image = CommandControl.commandBarImageCache.CreateImageForInfo(commandButtonInfoFromItem, this.IconSize, this.ImageTrash, true);
					}
					this.SaveAndSync(false, (CommandBarType)0);
				}
			}
		}

		void ResetIcon(ToolStripItem tsi)
		{
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(tsi);
			if (commandButtonInfoFromItem != null)
			{
				commandButtonInfoFromItem.IconResource = null;
				if (commandButtonInfoFromItem.Type == CommandType.PlugIn)
				{
					this.LoadPluginDefaultImageFromItem(tsi);
				}
				else
				{
					tsi.Image = CommandControl.commandBarImageCache.CreateImageForInfo(commandButtonInfoFromItem, this.IconSize, this.ImageTrash, true);
				}
				this.SaveAndSync(false, (CommandBarType)0);
			}
		}

		void SelectNextItemOnChange(int index)
		{
			if (this.toolStrip.Items.Count > index && index > -1)
			{
				while (this.toolStrip.Items.Count > index && this.toolStrip.Items[index] is ToolStripSeparator)
				{
					index++;
				}
				if (this.toolStrip.Items.Count > index)
				{
					this.toolStrip.Items[index].Select();
					return;
				}
			}
			if (this.toolStrip.Items.Count > 0)
			{
				index = this.toolStrip.Items.Count - 1;
				while (-1 < index && this.toolStrip.Items[index] is ToolStripSeparator)
				{
					index--;
				}
				if (index > -1)
				{
					this.toolStrip.Items[index].Select();
				}
			}
		}

		void InsertBeforeFirstNotFixed(ToolStripItem tsi, bool fRefreshInfoList = false, bool fRequireLock = false, bool fRefreshInfoListIfAllFixed = false)
		{
			for (int i = 0; i < this.toolStrip.Items.Count; i++)
			{
				CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(this.toolStrip.Items[i]);
				if (commandButtonInfoFromItem == null || commandButtonInfoFromItem.Fixation == 0)
				{
					this.toolStrip.Items.Insert(i, tsi);
					if (fRefreshInfoList)
					{
						this.RebuildCommandButtonInfosFromToolStrip(fRequireLock);
					}
					return;
				}
			}
			this.toolStrip.Items.Add(tsi);
			if (fRefreshInfoListIfAllFixed)
			{
				this.RebuildCommandButtonInfosFromToolStrip(fRequireLock);
			}
		}

		Tuple<ToolStripItem, CommandButtonInfo> FirstNotFixedOrDefault()
		{
			for (int i = 0; i < this.toolStrip.Items.Count; i++)
			{
				ToolStripItem toolStripItem = this.toolStrip.Items[i];
				CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(toolStripItem);
				if (commandButtonInfoFromItem != null && commandButtonInfoFromItem.Fixation == 0)
				{
					return Tuple.Create<ToolStripItem, CommandButtonInfo>(toolStripItem, commandButtonInfoFromItem);
				}
			}
			return null;
		}

		static CommandButtonInfo GetCommandButtonInfoFromItem(ToolStripItem tsi)
		{
			if (tsi != null)
			{
				ICommandButton commandButton = tsi as ICommandButton;
				if (commandButton != null)
				{
					return commandButton.ButtonInfo;
				}
				CommandButtonInfo commandButtonInfo = tsi.Tag as CommandButtonInfo;
				if (commandButtonInfo != null)
				{
					return commandButtonInfo;
				}
			}
			return null;
		}

		public ToolStripItem GetItemFromID(int id)
		{
			foreach (object obj in this.toolStrip.Items)
			{
				ToolStripItem arg = (ToolStripItem)obj;
				Func<ToolStripItem, ToolStripItem> search = null;
				search = delegate(ToolStripItem tsi)
				{
					CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(tsi);
					if (commandButtonInfoFromItem != null)
					{
						if (commandButtonInfoFromItem.ID == id)
						{
							return tsi;
						}
						ToolStripDropDownItem toolStripDropDownItem = tsi as ToolStripDropDownItem;
						if (toolStripDropDownItem != null && toolStripDropDownItem.HasDropDownItems)
						{
							foreach (object obj2 in toolStripDropDownItem.DropDownItems)
							{
								ToolStripItem arg2 = (ToolStripItem)obj2;
								ToolStripItem toolStripItem2 = search(arg2);
								if (toolStripItem2 != null)
								{
									return toolStripItem2;
								}
							}
						}
					}
					return null;
				};
				ToolStripItem toolStripItem = search(arg);
				if (toolStripItem != null)
				{
					return toolStripItem;
				}
			}
			return null;
		}

		void explorerManager_NavigateComplete(object sender, ExplorerManagerEventArgs e)
		{
			if (this.filterBox != null)
			{
				this.filterBox.Enabled = !ShellItem.IsUnderLibrary(e.IDL);
			}
		}

		void explorerManager_SubFolderMenuEvents(object sender, ExplorerManagerEventArgs e)
		{
			if (e.Source == this.TipSource)
			{
				SubFolderTipEventKind subFolderTipEventKind = e.SubFolderTipEventKind;
				if (subFolderTipEventKind != SubFolderTipEventKind.MouseLeaving)
				{
					if (subFolderTipEventKind != SubFolderTipEventKind.MouseWheelEx)
					{
						return;
					}
					this.HideSubDirTip();
					this.HandleMouseWheel(e.MouseEventArgs);
				}
				else if (this.toolStrip.IsHandleCreated && this.toolStrip.Handle != PInvoke.WindowFromPoint(Control.MousePosition))
				{
					this.HideSubDirTip();
					return;
				}
			}
		}

		void explorerManager_KeyUp(object sender, KeyHookEventArgs e)
		{
			if (e.KeyCode == Keys.ControlKey)
			{
				this.fIconSizeUpdating = false;
				this.toolStrip.Refresh();
			}
		}

		void toolStrip_GotFocus(object sender, EventArgs e)
		{
			this.Proxy.OnGotFocus();
		}

		void toolStrip_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			ToolStripItem itemAt = this.toolStrip.GetItemAt(e.Location);
			if ((itemAt == null || itemAt.GetType().Name == "ToolStripSpacerItem") && this.explorerManager != null && this.BarType != CommandBarType.Vertical && this.explorerManager.Toolbars.IsTopTabBarVisible)
			{
				this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NotifyDoubleClick));
			}
		}

		void toolStrip_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			if (keyCode <= Keys.Left)
			{
				if (keyCode != Keys.Tab && keyCode != Keys.Left)
				{
					return;
				}
			}
			else if (keyCode != Keys.Right && keyCode != Keys.F6)
			{
				return;
			}
			e.IsInputKey = true;
			MenuUtility.ExitMenuMode();
		}

		void toolStrip_MouseLeave(object sender, EventArgs e)
		{
			if (!this.MouseIsOnSubDirTip())
			{
				this.HideSubDirTip();
			}
		}

		void toolStrip_MouseWheel(object sender, MouseEventArgs e)
		{
			this.HandleMouseWheel(e);
		}

		void toolStrip_AfterPaint(object sender, PaintEventArgs e)
		{
			if (this.fIconSizeUpdating)
			{
				try
				{
					using (Font font = Graphic.CreateDefaultFont(15f, FontStyle.Regular))
					{
						Graphic.DrawDriveLetter(e.Graphics, this.IconSize.ToString(), font, this.IsVertical ? new Rectangle(0, this.toolStrip.Height - 32, 64, 32) : new Rectangle(this.toolStrip.Width - 64, this.toolStrip.Height - 32, 64, 32), true, this.IsVertical ? TextFormatFlags.Bottom : (TextFormatFlags.Bottom | TextFormatFlags.Right));
					}
				}
				catch
				{
				}
			}
		}

		void toolStrip_ItemAdding(object sender, ToolStripItemEventArgs e)
		{
			e.Item.Margin = (this.IsVertical ? CommandBarConstants.ItemMarginV : CommandBarConstants.ItemMargin);
		}

		void toolStrip_ControlHostAdded(object sender, ToolStripItemEventArgs e)
		{
			ToolStripSearchBox toolStripSearchBox = e.Item as ToolStripSearchBox;
			if (toolStripSearchBox != null)
			{
				this.filterBox = toolStripSearchBox;
			}
		}

		void toolStrip_ControlHostRemoved(object sender, ToolStripItemEventArgs e)
		{
			ToolStripSearchBox toolStripSearchBox = e.Item as ToolStripSearchBox;
			if (toolStripSearchBox != null && toolStripSearchBox == this.filterBox)
			{
				this.filterBox = null;
			}
		}

		void topLevel_commandButton_DropDownOpening(object sender, EventArgs e)
		{
			this.HideSubDirTip();
		}

		void trackBar_ValueChanged(object sender, EventArgs e)
		{
			int value = ((ToolStripTrackBar)sender).Value;
			PInvoke.SetWindowLongPtr(this.hwndExplorer, GWL.EXSTYLE, PInvoke.Ptr_OP_OR(PInvoke.GetWindowLongPtr(this.hwndExplorer, GWL.EXSTYLE), 524288U));
			PInvoke.SetLayeredWindowAttributes(this.hwndExplorer, 0, (byte)value, 2);
			this.explorerManager.Explorer.StatusText = (value * 100 / 255).ToString() + "%";
		}

		void tssbPreviewStopMedia_CheckedChanged(object sender, EventArgs e)
		{
			this.tssbPreviewStopMedia.DropDownButtonEnabled = !this.tssbPreviewStopMedia.Checked;
			if (this.tssbPreviewStopMedia.Checked ^ Config.Bool(Scts.PreviewStop))
			{
				this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.PreviewStopFor)
				{
					Bool = this.tssbPreviewStopMedia.Checked
				});
			}
		}

		void builtInCommandItems_DropDownOpening(object sender, EventArgs e)
		{
			this.toolStrip.HideToolTip();
			ToolStripDropDownItem toolStripDropDownItem = (ToolStripDropDownItem)sender;
			toolStripDropDownItem.DropDown.SuspendLayout();
			((DropDownMenuBase)toolStripDropDownItem.DropDown).Alpha = Config.MenuOpacity;
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(toolStripDropDownItem);
			if (commandButtonInfoFromItem != null)
			{
				BuiltinCommandID builtinCommand = commandButtonInfoFromItem.BuiltinCommand;
				switch (builtinCommand)
				{
				case BuiltinCommandID.NavigationBack:
				case BuiltinCommandID.NavigationForward:
					this.OnTravelLogDropDownOpening(toolStripDropDownItem);
					break;
				case BuiltinCommandID.Group:
					this.OnGroupDropDownOpening(toolStripDropDownItem, commandButtonInfoFromItem);
					break;
				case BuiltinCommandID.RecentTab:
					MenuUtility.CreateRecentTabItems(toolStripDropDownItem);
					break;
				case BuiltinCommandID.AppLauncher:
					this.OnAppLauncherDropDownOpening(commandButtonInfoFromItem);
					break;
				default:
					if (builtinCommand != BuiltinCommandID.RecentFile)
					{
						if (builtinCommand == BuiltinCommandID.StopPreview)
						{
							CommandControl.OnStopPreviewDropDownOpening(toolStripDropDownItem);
						}
					}
					else
					{
						this.OnRecentFileDropDownOpening();
					}
					break;
				}
			}
			toolStripDropDownItem.DropDown.ResumeLayout();
		}

		void commandButtonDropDown_Opening(object sender, CancelEventArgs e)
		{
			DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
			if (dropDownMenuEx.OnlyDummyItem)
			{
				CommandButtonInfo commandButtonInfo = null;
				ICommandButton commandButton = dropDownMenuEx.OwnerItem as ICommandButton;
				if (commandButton != null)
				{
					commandButtonInfo = commandButton.ButtonInfo;
				}
				if (commandButtonInfo != null && commandButtonInfo.SubItems != null && commandButtonInfo.SubItems.Count > 0)
				{
					dropDownMenuEx.Items[0].Dispose();
					foreach (CommandButtonInfo cbiSub in commandButtonInfo.SubItems)
					{
						ToolStripItem toolStripItem = this.CreateSubItem(cbiSub, dropDownMenuEx);
						if (toolStripItem != null)
						{
							dropDownMenuEx.Items.Add(toolStripItem);
						}
					}
				}
			}
			this.ValidateSubItemsOnOpening(dropDownMenuEx.Items.OfType<ICommandButton>());
		}

		void commandButtonDropDown_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null && qmenuItem.ButtonInfo != null)
			{
				bool hasDropDownItems = qmenuItem.HasDropDownItems;
				this.InvokeCommand(qmenuItem.ButtonInfo, qmenuItem, MouseButtons.Left, PopupMenuCommand.InvokedAsRoot);
				if (hasDropDownItems)
				{
					qmenuItem.GetRootDropDown().Close(ToolStripDropDownCloseReason.ItemClicked);
				}
			}
		}

		void commandButtonDropDown_ItemMiddleClicked(object sender, ItemRightClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null && qmenuItem.ButtonInfo != null)
			{
				this.InvokeCommand(qmenuItem.ButtonInfo, qmenuItem, MouseButtons.Middle, PopupMenuCommand.InvokedAsRoot);
			}
		}

		void commandButtonDropDown_ItemRightClicked(object sender, ItemRightClickedEventArgs e)
		{
			this.ShowItemContextMenu(e.ClickedItem, ((DropDownMenuEx)sender).PointToScreen(e.Point), false, e.MessageHandlerObject);
		}

		void commandButtonDropDown_MenuMouseDown(object sender, QMenuMouseEventArgs e)
		{
			if ((e.Button == MouseButtons.Left || e.Button == MouseButtons.Right) && e.Item != null)
			{
				DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
				dropDownMenuEx.SuppressStartIndex = dropDownMenuEx.Items.IndexOf(e.Item);
				dropDownMenuEx.DragStarted = true;
				dropDownMenuEx.DragSourceItem = e.Item;
				dropDownMenuEx.DragStartPoint = e.Location;
			}
		}

		void commandButtonDropDown_MenuDragMove(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
			{
				DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
				QMenuItem dragSourceItem = dropDownMenuEx.DragSourceItem;
				if (dragSourceItem != null && DragDropUtils.OutOfSystemDragSize(dropDownMenuEx.DragStartPoint, e.Location, base.Scaling))
				{
					dropDownMenuEx.DragStarted = false;
					CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(dragSourceItem);
					if (commandButtonInfoFromItem != null)
					{
						this.tsiDragStartSubitem = dragSourceItem;
						this.explorerManager.CommandBarDragStartMenuItem = dragSourceItem;
						this.explorerManager.CommandBarDragStartMenuSource = this.BarType;
						DragDropEffects dragDropEffects = this.DoDragDropCommandButtonInfo(commandButtonInfoFromItem, dragSourceItem);
						this.ClearDragStartItems();
						if (dragDropEffects != DragDropEffects.None)
						{
							dropDownMenuEx.Close();
						}
						if (dragDropEffects == DragDropEffects.Move)
						{
							dropDownMenuEx.Items.Remove(dragSourceItem);
							if (commandButtonInfoFromItem.Parent != null)
							{
								commandButtonInfoFromItem.Parent.SubItems.Remove(commandButtonInfoFromItem);
								this.SaveAndSync(false, (CommandBarType)0);
							}
						}
					}
				}
			}
		}

		void builtInCommandDropDowns_ReorderFinished(object sender, ToolStripItemClickedEventArgs e)
		{
			DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
			ICommandButton commandButton = dropDownMenuEx.OwnerItem as ICommandButton;
			if (commandButton != null && commandButton.ButtonInfo != null)
			{
				if (commandButton.ButtonInfo.MatchWithBuiltinID(BuiltinCommandID.Group))
				{
					GroupManager.OnReorderFinished(dropDownMenuEx.Items);
					return;
				}
				if (commandButton.ButtonInfo.MatchWithBuiltinID(BuiltinCommandID.AppLauncher))
				{
					LauncherManager.OnReorderFinished(dropDownMenuEx.Items);
				}
			}
		}

		void builtInCommandDropDowns_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			ToolStripItem ownerItem = ((ToolStripDropDown)sender).OwnerItem;
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (ownerItem == null || qmenuItem == null)
			{
				return;
			}
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(ownerItem);
			if (commandButtonInfoFromItem != null && commandButtonInfoFromItem.Type == CommandType.BuiltIn)
			{
				BuiltinCommandID builtinCommand = commandButtonInfoFromItem.BuiltinCommand;
				switch (builtinCommand)
				{
				case BuiltinCommandID.Group:
					if (qmenuItem.Genre == MenuGenre.Group)
					{
						qmenuItem.GetRootDropDown().Close(ToolStripDropDownCloseReason.ItemClicked);
						CommandInfo commandInfo = GroupManager.OnMenuItemClicked(qmenuItem.GroupItemInfo.Name, MouseButtons.Left, commandButtonInfoFromItem.TargetView, this.explorerManager.GetFocusedTargetView(false));
						if (commandInfo.Options != BarCommandOptions.DoNothing)
						{
							this.explorerManager.InvokeCommand(commandInfo);
							return;
						}
					}
					break;
				case BuiltinCommandID.RecentTab:
					this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, qmenuItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
					{
						TargetView = CommandInvoker.MakeTargetViewFromCommandAndEnvironment(commandButtonInfoFromItem.TargetView, this.explorerManager.GetFocusedTargetView(false))
					});
					return;
				case BuiltinCommandID.AppLauncher:
					if (qmenuItem.Target == MenuTarget.File)
					{
						AppLauncher.Execute(qmenuItem.MenuItemArguments, this.hwndExplorer);
						return;
					}
					break;
				default:
				{
					if (builtinCommand == BuiltinCommandID.RecentFile)
					{
						AppLauncher.Execute(qmenuItem.MenuItemArguments, this.hwndExplorer);
						return;
					}
					if (builtinCommand != BuiltinCommandID.StopPreview)
					{
						return;
					}
					CommandInfo commandInfo2 = new CommandInfo(BarCommand.PreviewStopFor);
					switch (qmenuItem.PopupMenuCommand)
					{
					case PopupMenuCommand.StopPreview:
						commandInfo2.Int = 0;
						commandInfo2.Bool = !Config.Bool(Scts.PreviewStop);
						break;
					case PopupMenuCommand.StopPreviewPicture:
						commandInfo2.Int = 1;
						commandInfo2.Bool = !Config.Bool(Scts.PreviewStopPicture);
						break;
					case PopupMenuCommand.StopPreviewMovie:
						commandInfo2.Int = 2;
						commandInfo2.Bool = !Config.Bool(Scts.PreviewStopMedia);
						break;
					case PopupMenuCommand.StopPreviewText:
						commandInfo2.Int = 3;
						commandInfo2.Bool = !Config.Bool(Scts.PreviewStopText);
						break;
					}
					this.explorerManager.InvokeCommand(commandInfo2);
					break;
				}
				}
			}
		}

		void builtInCommandDropDowns_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				QMenuItem qmenuItem = ((DropDownMenuBase)sender).GetSelectedItem() as QMenuItem;
				if (qmenuItem != null)
				{
					ToolStripItem nextItem = ((DropDownMenuBase)sender).GetNextItem(qmenuItem, ArrowDirection.Down);
					if (sender == this.ddmrRecentlyClosed)
					{
						RecentTabManager.Remove(new LogData[]
						{
							new LogData(qmenuItem.IDL, qmenuItem.Path)
						});
						qmenuItem.Dispose();
						InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.EnableRecentTabButton, IntPtr.Zero, 0);
					}
					else if (sender == this.ddmrRecentFiles)
					{
						RecentFileManager.Remove(new string[][]
						{
							qmenuItem.MenuItemArguments.arrRecentFileData
						});
						qmenuItem.Dispose();
					}
					else if (sender == this.ddmrGroupButton)
					{
						if (this.ddmrGroupButton.ContextMenuVisible)
						{
							return;
						}
						this.ddmrGroupButton.TryRemoveItem(qmenuItem, string.Format(StringResources.Dialogs.Group[3], qmenuItem.GroupItemInfo.Name), StringResources.Dialogs.Group[4], Scts.NoDialogForRemoveGroupItem, new Action<QMenuItem>(MenuUtility.RemoveGroupItem), false);
					}
					if (nextItem != null)
					{
						nextItem.Select();
					}
				}
			}
		}

		void builtInCommandDropDowns_Closed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			if (this.explorerManager.Toolbars.IsTabBarAvailable)
			{
				PInvoke.SendMessage(this.explorerManager.Toolbars.TabBarHandle, 32772, 0, 0);
			}
			if (!(((ToolStripDropDown)sender).OwnerItem is ToolStripMenuItem))
			{
				MenuUtility.ExitMenuMode();
			}
		}

		void builtInCommandDropDowns_ItemRightClicked(object sender, ItemRightClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				DropDownMenuEx dropDown = (DropDownMenuEx)sender;
				using (ShellItem shellItem = (qmenuItem.Genre == MenuGenre.RecentlyClosedTab || qmenuItem.Genre == MenuGenre.GroupSubItem) ? new ShellItem(qmenuItem.IDL, this.hwndExplorer, ResolveOption.UI, Config.ResolverLongTimeout, false) : new ShellItem(qmenuItem.Path, this.hwndExplorer, ResolveOption.UI, Config.ResolverLongTimeout))
				{
					PopupMenuCommand[] commands;
					if (shellItem.Available)
					{
						commands = MenuUtility.MakePopupMenuCommandForMenuItem(qmenuItem, false);
					}
					else if (qmenuItem.Target == MenuTarget.VirtualFolder)
					{
						PopupMenuCommand[] array = new PopupMenuCommand[]
						{
							PopupMenuCommand.SetIcon,
							PopupMenuCommand.UserCancelOrError,
							PopupMenuCommand.Separator,
							PopupMenuCommand.ForceRename,
							PopupMenuCommand.RemoveThis
						};
						array[1] = (PopupMenuCommand)((qmenuItem.ImageKey != "folder") ? 13 : 117);
						commands = array;
					}
					else
					{
						commands = new PopupMenuCommand[]
						{
							PopupMenuCommand.RemoveThis
						};
					}
					if (shellItem.ModalDialogShownWhileResolve)
					{
						dropDown.SetActiveFromRoot();
					}
					PopupMenuCommand popupMenuCommand = ShellMethods.PopUpContextMenu(shellItem, e.MakeRightClickedLocation(), ref e.MessageHandlerObject.ContextMenu2, e.MessageHandlerObject.Hwnd, commands, delegate()
					{
						dropDown.ForceClose();
					});
					if (popupMenuCommand <= PopupMenuCommand.OpenInNewTab3rd)
					{
						switch (popupMenuCommand)
						{
						case PopupMenuCommand.OpenInPlace:
							dropDown.ForceClose();
							this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
							e.PostProcess = RightClickedPostProcess.CloseAll;
							break;
						case PopupMenuCommand.OpenNewWindow:
						case PopupMenuCommand.ReplaceWithGroup:
						case PopupMenuCommand.ToggleTextLabel:
							break;
						case PopupMenuCommand.OpenParent:
							using (ShellItem parent = shellItem.Parent)
							{
								if (parent.Available)
								{
									dropDown.ForceClose();
									this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, parent.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
								}
							}
							e.PostProcess = RightClickedPostProcess.CloseAll;
							break;
						case PopupMenuCommand.RemoveThis:
							if (qmenuItem.Genre == MenuGenre.RecentlyClosedTab)
							{
								RecentTabManager.Remove(new LogData[]
								{
									new LogData(qmenuItem.IDL, qmenuItem.Path)
								});
								qmenuItem.Dispose();
								InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.EnableRecentTabButton, IntPtr.Zero, 0);
							}
							else if (qmenuItem.Genre == MenuGenre.RecentFile)
							{
								RecentFileManager.Remove(new string[][]
								{
									qmenuItem.MenuItemArguments.arrRecentFileData
								});
								qmenuItem.Dispose();
							}
							else if (qmenuItem.Genre == MenuGenre.Application)
							{
								if (dropDown.TryRemoveItem(qmenuItem, string.Format(StringResources.Dialogs.AppLauncher[0], qmenuItem.Name), StringResources.Dialogs.AppLauncher[1], Scts.NODialogForRemoveAppItem, new Action<QMenuItem>(MenuUtility.RemoveAppLauncherItem), false) && dropDown.Items.Count == 0 && dropDown.OwnerItem != null)
								{
									dropDown.OwnerItem.Enabled = false;
								}
							}
							else if (qmenuItem.Genre == MenuGenre.GroupSubItem)
							{
								if (qmenuItem.GroupItemInfo.Items.Count == 1)
								{
									DropDownMenuEx dropDownMenuEx = dropDown.OwnerItem.Owner as DropDownMenuEx;
									if (dropDownMenuEx != null)
									{
										QMenuItem qmenuItem2 = dropDown.OwnerItem as QMenuItem;
										if (qmenuItem2 != null)
										{
											dropDownMenuEx.TryRemoveItem(qmenuItem2, string.Format(StringResources.Dialogs.Group[3], qmenuItem.GroupItemInfo.Name), StringResources.Dialogs.Group[4], Scts.NoDialogForRemoveGroupItem, new Action<QMenuItem>(MenuUtility.RemoveGroupItem), false);
										}
									}
								}
								else
								{
									dropDown.TryRemoveItem(qmenuItem, string.Format(StringResources.Dialogs.Group[5], qmenuItem.Name), StringResources.Dialogs.Group[6], Scts.NoDialogForRemoveGroupSubItem, new Action<QMenuItem>(MenuUtility.RemoveGroupSubItem), false);
								}
							}
							if (dropDown.Items.Count == 0)
							{
								e.PostProcess = RightClickedPostProcess.Close;
							}
							break;
						case PopupMenuCommand.RenameItem:
							if (qmenuItem.Genre == MenuGenre.Application)
							{
								dropDown.RenameItem(qmenuItem);
							}
							break;
						case PopupMenuCommand.SetIcon:
							if (qmenuItem.MenuItemArguments != null)
							{
								IconPickDialog iconPickDialog = new IconPickDialog();
								if (string.IsNullOrEmpty(qmenuItem.MenuItemArguments.IconResource))
								{
									if (qmenuItem.Target != MenuTarget.VirtualFolder)
									{
										iconPickDialog.Path = qmenuItem.MenuItemArguments.Path;
									}
								}
								else
								{
									iconPickDialog.IconResource = qmenuItem.MenuItemArguments.IconResource;
								}
								if (DialogResult.OK == iconPickDialog.ShowDialog(new Win32Window(e.ShieldWindow)))
								{
									MenuUtility.SetIconForAppLauncherItem(qmenuItem, iconPickDialog.IconResource);
								}
							}
							break;
						case PopupMenuCommand.RemoveIcon:
							MenuUtility.SetIconForAppLauncherItem(qmenuItem, null);
							break;
						default:
							if (popupMenuCommand != PopupMenuCommand.OpenInNewTab2nd)
							{
								if (popupMenuCommand == PopupMenuCommand.OpenInNewTab3rd)
								{
									dropDown.ForceClose();
									this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
									{
										TargetView = TargetView.Third
									});
									e.PostProcess = RightClickedPostProcess.CloseAll;
								}
							}
							else
							{
								dropDown.ForceClose();
								this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
								{
									TargetView = TargetView.Second
								});
								e.PostProcess = RightClickedPostProcess.CloseAll;
							}
							break;
						}
					}
					else if (popupMenuCommand != PopupMenuCommand.UserCancel)
					{
						if (popupMenuCommand != PopupMenuCommand.ShellContextMenuInvoked)
						{
							if (popupMenuCommand != PopupMenuCommand.Error)
							{
							}
						}
						else
						{
							e.PostProcess = RightClickedPostProcess.CloseAll;
						}
					}
				}
			}
		}

		void groupButtonDropDown_ItemMiddleClicked(object sender, ItemRightClickedEventArgs e)
		{
			ToolStripItem ownerItem = ((ToolStripDropDown)sender).OwnerItem;
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (ownerItem != null && qmenuItem != null)
			{
				CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(ownerItem);
				if (commandButtonInfoFromItem != null)
				{
					CommandInfo commandInfo = GroupManager.OnMenuItemClicked(qmenuItem.GroupItemInfo.Name, MouseButtons.Middle, commandButtonInfoFromItem.TargetView, this.explorerManager.GetFocusedTargetView(false));
					if (commandInfo.Options != BarCommandOptions.DoNothing)
					{
						this.explorerManager.InvokeCommand(commandInfo);
					}
				}
			}
		}

		void groupManagementItems_Click(object sender, EventArgs e)
		{
			ToolStripItem toolStripItem = sender as ToolStripItem;
			if (toolStripItem != null && toolStripItem.Tag != null && this.explorerManager != null)
			{
				switch ((int)toolStripItem.Tag)
				{
				case 0:
					this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.CreateNewGroup, BarCommandArg.Current, (BarCommandOptions)0));
					return;
				case 1:
					this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.CreateNewGroup, BarCommandArg.All, (BarCommandOptions)0));
					return;
				case 2:
					this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.GlobalOption, 11, (BarCommandOptions)0));
					return;
				case 3:
					NewGroupOrLibraryForm.CreateNew(this.hwndExplorer);
					break;
				default:
					return;
				}
			}
		}

		void groupSubItems_Click(object sender, ToolStripItemClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				TargetView targetView = TargetView.Default;
				DropDownMenuEx dropDownMenuEx = e.ClickedItem.Owner as DropDownMenuEx;
				if (dropDownMenuEx != null)
				{
					targetView = dropDownMenuEx.TargetView;
				}
				if (qmenuItem.HasDropDownItems)
				{
					qmenuItem.GetRootDropDown().Close(ToolStripDropDownCloseReason.ItemClicked);
				}
				this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, qmenuItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
				{
					TargetView = targetView
				});
			}
		}

		void directoryMenuItems_DoubleClicked(object sender, EventArgs e)
		{
			this.ddmrAppLauncherButton.Close();
			if (this.explorerManager != null)
			{
				this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, ((QMenuItem)sender).IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
			}
		}

		void copyButtonDropDown_Opening(object sender, CancelEventArgs e)
		{
			this.toolStrip.HideToolTip();
			DropDownMenuBase dropDownMenuBase = (DropDownMenuBase)sender;
			dropDownMenuBase.Alpha = Config.MenuOpacity;
			for (int i = 0; i < 5; i++)
			{
				if (!Config.Bool(Scts.DisableMenuShortcutKeyString))
				{
					((ToolStripMenuItem)dropDownMenuBase.Items[i]).ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[27 + i]);
				}
				else
				{
					((ToolStripMenuItem)dropDownMenuBase.Items[i]).ShortcutKeyDisplayString = string.Empty;
				}
			}
			int num = 0;
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(dropDownMenuBase.OwnerItem);
			if (commandButtonInfoFromItem != null)
			{
				TargetView targetView = commandButtonInfoFromItem.TargetView;
				if (targetView == TargetView.None)
				{
					targetView = this.explorerManager.GetFocusedTargetView(false);
				}
				if (targetView != TargetView.Second)
				{
					if (targetView != TargetView.Third)
					{
						num = this.explorerManager.View.SelectedItemCount;
					}
					else if (this.explorerManager.Toolbars.IsThirdViewBarTabAvailable)
					{
						num = this.explorerManager.Toolbars.ThirdViewBar.ActiveTab.View.SelectedItemCount;
					}
				}
				else if (this.explorerManager.Toolbars.IsSecondViewBarTabAvailable)
				{
					num = this.explorerManager.Toolbars.SecondViewBar.ActiveTab.View.SelectedItemCount;
				}
			}
			dropDownMenuBase.Items[0].Enabled = (dropDownMenuBase.Items[1].Enabled = (num > 0));
			dropDownMenuBase.Items[2].Enabled = (dropDownMenuBase.Items[3].Enabled = true);
		}

		void copyButtonDropDown_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			TargetView targetView = TargetView.Default;
			CommandButtonInfo commandButtonInfoFromItem = CommandControl.GetCommandButtonInfoFromItem(e.ClickedItem.OwnerItem);
			if (commandButtonInfoFromItem != null)
			{
				targetView = commandButtonInfoFromItem.TargetView;
				if (targetView == TargetView.None)
				{
					targetView = this.explorerManager.GetFocusedTargetView(false);
				}
			}
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				this.explorerManager.InvokeCommand(qmenuItem.Command, targetView);
			}
		}

		void AppLauncherDropDowns_DropToMenu(object sender, QDragEventArgs e)
		{
			List<IntPtr> list = e.Data.ExtractToPidl();
			if (list != null && list.Count > 0)
			{
				FolderDropDownMenu folderDropDownMenu = (FolderDropDownMenu)sender;
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(folderDropDownMenu.Name, true))
				{
					if (registryKey != null)
					{
						registryKey.DeleteAllValues();
						bool flag = false;
						int num = 1;
						string[] value = new string[]
						{
							string.Empty,
							string.Empty,
							string.Empty,
							string.Empty
						};
						for (int i = 0; i < folderDropDownMenu.Items.Count; i++)
						{
							if (i == e.Index && !flag)
							{
								CommandControl.writeRegDroppedNewAppLaunchers(list, registryKey, from tsi in folderDropDownMenu.Items.OfType<ToolStripItem>()
								select tsi.Name);
								flag = true;
							}
							ToolStripItem toolStripItem = folderDropDownMenu.Items[i];
							if (toolStripItem is ToolStripSeparator)
							{
								registryKey.SetValue("Separator" + num++.ToString(), value);
							}
							else
							{
								QMenuItem qmenuItem = toolStripItem as QMenuItem;
								if (qmenuItem != null)
								{
									MenuItemArguments menuItemArguments = qmenuItem.MenuItemArguments;
									if (menuItemArguments.Target == MenuTarget.VirtualFolder)
									{
										registryKey.SetValue(toolStripItem.Name, new byte[0]);
									}
									else
									{
										registryKey.SetValue(toolStripItem.Name, new string[]
										{
											menuItemArguments.OriginalPath,
											menuItemArguments.OriginalArgument,
											menuItemArguments.OriginalWorkingDirectory,
											menuItemArguments.KeyShortcut.ToString(),
											menuItemArguments.IconResource ?? string.Empty
										});
									}
								}
							}
						}
						if (!flag)
						{
							CommandControl.writeRegDroppedNewAppLaunchers(list, registryKey, from tsi in folderDropDownMenu.Items.OfType<ToolStripItem>()
							select tsi.Name);
						}
						LauncherManager.Initialize(false);
						LauncherManager.SetDirty();
						InstanceManager.SyncProcesses(32790, IntPtr.Zero, IntPtr.Zero, true);
					}
				}
			}
			this.ddmrAppLauncherButton.Close(ToolStripDropDownCloseReason.AppFocusChange);
		}

		void AppLauncherDropDowns_QueryDropDescription(object sender, QDragEventArgs e)
		{
			e.DropDescription = StringResources.Global.DropHelper[2];
		}

		static void writeRegDroppedNewAppLaunchers(IEnumerable<IntPtr> pidls, RegistryKey rk, IEnumerable<string> names)
		{
			List<string> list = new List<string>(names);
			foreach (IntPtr pidl in pidls)
			{
				try
				{
					using (ShellItem shellItem = new ShellItem(pidl, true))
					{
						if (shellItem.HasPath)
						{
							int num = 2;
							string text = PathString.LimitLength(shellItem.DisplayName, 2556);
							string text2 = text;
							while (list.Contains(text2, StringComparer.OrdinalIgnoreCase))
							{
								text2 = text + " (" + num++.ToString() + ")";
							}
							list.Add(text2);
							if (shellItem.IsFolder)
							{
								rk.SetValue(text2, new string[]
								{
									shellItem.Path,
									string.Empty,
									string.Empty,
									"0",
									string.Empty
								});
							}
							else
							{
								rk.SetValue(text2, new string[]
								{
									shellItem.Path,
									string.Empty,
									Path.GetDirectoryName(shellItem.Path) ?? string.Empty,
									"0",
									string.Empty
								});
							}
						}
					}
				}
				catch (Exception ex)
				{
					DebugUtil.AppendToCriticalExceptionLog(ex, null);
				}
			}
		}

		void AppendToApplauncher(List<IntPtr> pidls)
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("AppLauncher", true, true))
			{
				string[] valueNames = registryKey.GetValueNames();
				CommandControl.writeRegDroppedNewAppLaunchers(pidls, registryKey, valueNames);
				LauncherManager.Initialize(false);
				LauncherManager.SetDirty();
				InstanceManager.SyncProcesses(32790, IntPtr.Zero, IntPtr.Zero, true);
				this.RefreshApplauncherBtnState();
			}
		}

		void RefreshApplauncherBtnState()
		{
			bool itemExists = LauncherManager.ItemExists;
			foreach (object obj in this.toolStrip.Items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				ICommandButton commandButton = toolStripItem as ICommandButton;
				if (commandButton != null)
				{
					CommandButtonInfo buttonInfo = commandButton.ButtonInfo;
					if (buttonInfo != null && buttonInfo.Type == CommandType.BuiltIn && buttonInfo.BuiltinCommand == BuiltinCommandID.AppLauncher)
					{
						toolStripItem.Enabled = itemExists;
						ToolStripDropDownButton toolStripDropDownButton = (ToolStripDropDownButton)toolStripItem;
						if (toolStripDropDownButton.HasDropDownItems)
						{
							toolStripDropDownButton.DropDown.Close();
						}
					}
				}
			}
		}

		const int SAVEDELAY_AFTERWHEELED = 1250;

		public const int IconSizeSmall16 = 16;

		public const int IconSizeSmall24 = 24;

		public const int IconSizeSmall32 = 32;

		public const int IconSizeMedium = 48;

		public const int IconSizeLarge = 96;

		public const int IconSizeExtraLarge = 256;

		ToolStripEx toolStrip;

		DropDownMenuBase ddmbNavigation;

		DropDownMenuEx ddmrGroupButton;

		DropDownMenuEx ddmrRecentFiles;

		FolderDropDownMenu ddmrRecentlyClosed;

		FolderDropDownMenu ddmrAppLauncherButton;

		IContainer components;

		IContainer dropDownTrashBin;

		ToolStripButtonSB tsbTopMost;

		ToolStripSplitDropDownButtonSB tssbPreviewStopMedia;

		ToolStripSearchBox filterBox;

		ContextMenuMessageHandler contextMenuMessageHandler;

		IncrementalSelector incrementalSelector;

		bool fIconSizeUpdating;

		QDropTarget qdropTarget;

		static CommandBarImageCache commandBarImageCache = new CommandBarImageCache();

		List<Image> ImageTrash = new List<Image>();

		Dictionary<ToolStripItem, int> dicPluginCustomItem = new Dictionary<ToolStripItem, int>();

		List<QMenuItem> lstTokenedItems = new List<QMenuItem>();

		Timer timerWheel;

		ToolStripItem tsiMiddleClicked;

		ToolStripItem tsiSubDirTipped;

		CommandButtonInfo cbiSubDirTipped;

		SubDirTip subDirTip;

		CommandButtonInfo cbiDragStart;

		CommandButtonInfo cbiDragSource;

		ToolStripItem tsiDragStart;

		ToolStripItem tsiDragStartSubitem;

		ToolStripSeparator separatorDragStart;

		Point pntDragStart;

		bool fAllowedDropFormat;

		bool fNotAllowedDuplicaton;

		bool fOnlyMoveAllowedDuplication;

		bool fDragSourceButtonIsFixed;

		bool fToggleSourceFixationOnDrop;

		bool fDataSourceContainsFile;

		bool fDropTargetMenuTogglingTimerPending;

		bool fDropToAppLauncherBtn;

		byte[] idlDropTarget;

		ToolStripItem tsiDropTarget;

		ToolStripItem tsiHovered;

		int previousKeyState;

		DragDropEffects previousDropEffects;

		DragOverPart previousDragPart = DragOverPart.None;

		DragOverPart previousDragPartNoCenter = DragOverPart.None;

		IndexedTimer timerDragOverDropDown;

		IndexedTimer timerDragOver;

		ViewFilter viewFilter;
	}
}
