using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace QTTabBarLib
{
	static class ReflectionUtil
	{
		public static void SetActiveToolStrip(ToolStrip toolStrip)
		{
			if (ReflectionUtil.miSetActiveToolStrip == null)
			{
				ReflectionUtil.miSetActiveToolStrip = Type.GetType("System.Windows.Forms.ToolStripManager+ModalMenuFilter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").GetMethod("SetActiveToolStrip", BindingFlags.Static | BindingFlags.NonPublic, null, new Type[]
				{
					typeof(ToolStrip)
				}, null);
			}
			ReflectionUtil.miSetActiveToolStrip.Invoke(null, new object[]
			{
				toolStrip
			});
		}

		public static void ExitMenuMode()
		{
			try
			{
				if (ReflectionUtil.miExitMenuMode == null)
				{
					ReflectionUtil.miExitMenuMode = Type.GetType("System.Windows.Forms.ToolStripManager+ModalMenuFilter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").GetMethod("ExitMenuMode", BindingFlags.Static | BindingFlags.NonPublic);
				}
				ReflectionUtil.miExitMenuMode.Invoke(null, null);
			}
			catch (Exception)
			{
			}
		}

		public static void SuspendMenuMode()
		{
			if (ReflectionUtil.miSuspendMenuMode == null)
			{
				ReflectionUtil.miSuspendMenuMode = Type.GetType("System.Windows.Forms.ToolStripManager+ModalMenuFilter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").GetMethod("SuspendMenuMode", BindingFlags.Static | BindingFlags.NonPublic);
			}
			ReflectionUtil.miSuspendMenuMode.Invoke(null, null);
		}

		public static void ResumeMenuMode()
		{
			if (ReflectionUtil.miResumeMenuMode == null)
			{
				ReflectionUtil.miResumeMenuMode = Type.GetType("System.Windows.Forms.ToolStripManager+ModalMenuFilter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").GetMethod("ResumeMenuMode", BindingFlags.Static | BindingFlags.NonPublic);
			}
			ReflectionUtil.miResumeMenuMode.Invoke(null, null);
		}

		public static bool InMenuMode
		{
			get
			{
				try
				{
					if (ReflectionUtil.piInMenuMode == null)
					{
						ReflectionUtil.piInMenuMode = Type.GetType("System.Windows.Forms.ToolStripManager+ModalMenuFilter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").GetProperty("InMenuMode", BindingFlags.Static | BindingFlags.NonPublic);
					}
					return (bool)ReflectionUtil.piInMenuMode.GetValue(null, null);
				}
				catch (Exception)
				{
				}
				return false;
			}
		}

		public static void SetShowUnderlines()
		{
			if (ReflectionUtil.piModalMenuFilterInstance == null)
			{
				ReflectionUtil.piModalMenuFilterInstance = Type.GetType("System.Windows.Forms.ToolStripManager+ModalMenuFilter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").GetProperty("Instance", BindingFlags.Static | BindingFlags.NonPublic);
				ReflectionUtil.piShowUnderlines = Type.GetType("System.Windows.Forms.ToolStripManager+ModalMenuFilter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").GetProperty("ShowUnderlines");
			}
			ReflectionUtil.piShowUnderlines.SetValue(ReflectionUtil.piModalMenuFilterInstance.GetValue(null, null), true, null);
		}

		public static void ClearAllSelectionsExcept(ToolStrip toolStrip, ToolStripItem item)
		{
			if (ReflectionUtil.miClearAllSelectionsExcept == null)
			{
				ReflectionUtil.miClearAllSelectionsExcept = typeof(ToolStrip).GetMethod("ClearAllSelectionsExcept", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.miClearAllSelectionsExcept.Invoke(toolStrip, new object[]
			{
				item
			});
		}

		public static void UpdateToolTip(ToolStrip toolStrip, ToolStripItem item)
		{
			if (ReflectionUtil.miUpdateToolTip == null)
			{
				ReflectionUtil.miUpdateToolTip = typeof(ToolStrip).GetMethod("UpdateToolTip", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.miUpdateToolTip.Invoke(toolStrip, new object[]
			{
				item
			});
		}

		public static void MouseHoverTimer_Cancel(ToolStrip toolStrip)
		{
			try
			{
				if (ReflectionUtil.piMouseHoverTimer == null)
				{
					ReflectionUtil.piMouseHoverTimer = typeof(ToolStrip).GetProperty("MouseHoverTimer", BindingFlags.Instance | BindingFlags.NonPublic);
				}
				if (ReflectionUtil.miCancel == null)
				{
					ReflectionUtil.miCancel = Type.GetType("System.Windows.Forms.MouseHoverTimer, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").GetMethod("Cancel", Type.EmptyTypes);
				}
				ReflectionUtil.miCancel.Invoke(ReflectionUtil.piMouseHoverTimer.GetValue(toolStrip, null), null);
			}
			catch (Exception)
			{
			}
		}

		public static ToolTip ToolStrip_ToolTip(ToolStrip toolStrip)
		{
			if (ReflectionUtil.piToolTip == null)
			{
				ReflectionUtil.piToolTip = typeof(ToolStrip).GetProperty("ToolTip", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			return ReflectionUtil.piToolTip.GetValue(toolStrip, null) as ToolTip;
		}

		public static void SetCurrentlyActiveTooltipItem(ToolStrip toolStrip, ToolStripItem item)
		{
			if (ReflectionUtil.fiCurrentlyActiveTooltipItem == null)
			{
				ReflectionUtil.fiCurrentlyActiveTooltipItem = typeof(ToolStrip).GetField("currentlyActiveTooltipItem", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.fiCurrentlyActiveTooltipItem.SetValue(toolStrip, item);
		}

		public static ToolStripItem GetCurrentlyActiveTooltipItem(ToolStrip toolStrip)
		{
			if (ReflectionUtil.fiCurrentlyActiveTooltipItem == null)
			{
				ReflectionUtil.fiCurrentlyActiveTooltipItem = typeof(ToolStrip).GetField("currentlyActiveTooltipItem", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			return (ToolStripItem)ReflectionUtil.fiCurrentlyActiveTooltipItem.GetValue(toolStrip);
		}

		public static ToolStripItem GetLastMouseActiveItem(ToolStrip toolStrip)
		{
			if (ReflectionUtil.fiLastMouseActiveItem == null)
			{
				ReflectionUtil.fiLastMouseActiveItem = typeof(ToolStrip).GetField("lastMouseActiveItem", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			return (ToolStripItem)ReflectionUtil.fiLastMouseActiveItem.GetValue(toolStrip);
		}

		public static void SetLastMouseActiveItem(ToolStrip toolStrip, ToolStripItem tsi)
		{
			if (ReflectionUtil.fiLastMouseActiveItem == null)
			{
				ReflectionUtil.fiLastMouseActiveItem = typeof(ToolStrip).GetField("lastMouseActiveItem", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.fiLastMouseActiveItem.SetValue(toolStrip, tsi);
		}

		public static Rectangle GetDropDownBounds(ToolStripDropDown toolStripDropDown, int x, int y, int width, int height)
		{
			if (ReflectionUtil.miGetDropDownBounds == null)
			{
				ReflectionUtil.miGetDropDownBounds = typeof(ToolStripDropDown).GetMethod("GetDropDownBounds", BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[]
				{
					typeof(Rectangle)
				}, null);
			}
			return (Rectangle)ReflectionUtil.miGetDropDownBounds.Invoke(toolStripDropDown, new object[]
			{
				new Rectangle(x, y, width, height)
			});
		}

		public static void ChangeSelection(ToolStripDropDownMenu toolStripDropDownMenu, ToolStripItem item)
		{
			if (ReflectionUtil.miChangeSelection == null)
			{
				ReflectionUtil.miChangeSelection = typeof(ToolStripDropDownMenu).GetMethod("ChangeSelection", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.miChangeSelection.Invoke(toolStripDropDownMenu, new object[]
			{
				item
			});
		}

		public static void ScrollInternal(ToolStripDropDownMenu toolStripDropDownMenu, bool fUp)
		{
			if (ReflectionUtil.miScroll == null)
			{
				ReflectionUtil.miScroll = typeof(ToolStripDropDownMenu).GetMethod("ScrollInternal", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.ExactBinding, null, new Type[]
				{
					typeof(bool)
				}, null);
			}
			ReflectionUtil.miScroll.Invoke(toolStripDropDownMenu, new object[]
			{
				fUp
			});
		}

		public static bool RequiresScrollButtons(ToolStripDropDownMenu toolStripDropDownMenu)
		{
			if (ReflectionUtil.piRequiresScrollButtons == null)
			{
				ReflectionUtil.piRequiresScrollButtons = typeof(ToolStripDropDownMenu).GetProperty("RequiresScrollButtons", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			return (bool)ReflectionUtil.piRequiresScrollButtons.GetValue(toolStripDropDownMenu, null);
		}

		public static ToolStripControlHost UpDownScrollButton(ToolStripDropDownMenu toolStripDropDownMenu, bool fUp)
		{
			if (fUp)
			{
				if (ReflectionUtil.piUpScrollButton == null)
				{
					ReflectionUtil.piUpScrollButton = typeof(ToolStripDropDownMenu).GetProperty("UpScrollButton", BindingFlags.Instance | BindingFlags.NonPublic);
				}
				return (ToolStripControlHost)ReflectionUtil.piUpScrollButton.GetValue(toolStripDropDownMenu, null);
			}
			if (ReflectionUtil.piDownScrollButton == null)
			{
				ReflectionUtil.piDownScrollButton = typeof(ToolStripDropDownMenu).GetProperty("DownScrollButton", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			return (ToolStripControlHost)ReflectionUtil.piDownScrollButton.GetValue(toolStripDropDownMenu, null);
		}

		public static void Unselect(ToolStripItem toolStripItem)
		{
			if (ReflectionUtil.miUnselect == null)
			{
				ReflectionUtil.miUnselect = typeof(ToolStripItem).GetMethod("Unselect", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.miUnselect.Invoke(toolStripItem, null);
		}

		public static Rectangle ImageRectangle(ToolStripItem toolStripItem)
		{
			if (ReflectionUtil.piInternalLayout == null)
			{
				ReflectionUtil.piInternalLayout = typeof(ToolStripItem).GetProperty("InternalLayout", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			if (ReflectionUtil.piImageRectangle == null)
			{
				ReflectionUtil.piImageRectangle = Type.GetType("System.Windows.Forms.ToolStripItemInternalLayout, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").GetProperty("ImageRectangle", BindingFlags.Instance | BindingFlags.Public);
			}
			return (Rectangle)ReflectionUtil.piImageRectangle.GetValue(ReflectionUtil.piInternalLayout.GetValue(toolStripItem, null), null);
		}

		public static void RefreshCachedTextSizeWithTabsExpanded(ToolStripItem toolStripItem)
		{
			if (ReflectionUtil.fiCachedTextSize == null)
			{
				ReflectionUtil.fiCachedTextSize = typeof(ToolStripItem).GetField("cachedTextSize", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.fiCachedTextSize.SetValue(toolStripItem, TextRenderer.MeasureText(toolStripItem.Text, toolStripItem.Font, new Size(1024, 1024), TextFormatFlags.ExpandTabs));
		}

		public static void RefreshMenuShowTimer()
		{
			if (ReflectionUtil.fiToolStripMenuTimer == null)
			{
				ReflectionUtil.fiToolStripMenuTimer = typeof(ToolStripMenuItem).GetField("menuTimer", BindingFlags.Static | BindingFlags.NonPublic);
			}
			if (ReflectionUtil.fiToolStripMenuTimerSlowShow == null)
			{
				ReflectionUtil.fiToolStripMenuTimerSlowShow = Type.GetType("System.Windows.Forms.MenuTimer, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089").GetField("slowShow", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			object value = ReflectionUtil.fiToolStripMenuTimer.GetValue(null);
			ReflectionUtil.fiToolStripMenuTimerSlowShow.SetValue(value, Math.Max(1, ShellSettings.MenuShowDelay));
		}

		public static void RendererRefreshCache()
		{
			if (ReflectionUtil.miVisualStyleRendererRefreshCache == null)
			{
				ReflectionUtil.miVisualStyleRendererRefreshCache = typeof(VisualStyleRenderer).GetMethod("RefreshCache", BindingFlags.Static | BindingFlags.NonPublic);
			}
			ReflectionUtil.miVisualStyleRendererRefreshCache.Invoke(null, null);
		}

		public static void SetTrackPosition(ToolTip toolTip, Point pntScreen)
		{
			if (ReflectionUtil.miSetTrackPosition == null)
			{
				ReflectionUtil.miSetTrackPosition = typeof(ToolTip).GetMethod("SetTrackPosition", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.miSetTrackPosition.Invoke(toolTip, new object[]
			{
				pntScreen.X,
				pntScreen.Y
			});
		}

		public static void SetTool(ToolTip toolTip, IWin32Window win, string text, int type, Point pnt)
		{
			if (ReflectionUtil.miSetTool == null)
			{
				ReflectionUtil.miSetTool = typeof(ToolTip).GetMethod("SetTool", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.miSetTool.Invoke(toolTip, new object[]
			{
				win,
				text,
				type,
				pnt
			});
		}

		public static void StartTimer(ToolTip toolTip, IWin32Window owner, int interval)
		{
			if (ReflectionUtil.miStartTimer == null)
			{
				ReflectionUtil.miStartTimer = typeof(ToolTip).GetMethod("StartTimer", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.miStartTimer.Invoke(toolTip, new object[]
			{
				owner,
				interval
			});
		}

		public static IntPtr GetToolTipHandle(ToolTip toolTip)
		{
			if (ReflectionUtil.piTooltipHandle == null)
			{
				ReflectionUtil.piTooltipHandle = typeof(ToolTip).GetProperty("Handle", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			return (IntPtr)ReflectionUtil.piTooltipHandle.GetValue(toolTip, null);
		}

		public static int ListViewGroupID(ListViewGroup lvg)
		{
			if (ReflectionUtil.fiListViewGrouID == null)
			{
				ReflectionUtil.fiListViewGrouID = typeof(ListViewGroup).GetField("id", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			return (int)ReflectionUtil.fiListViewGrouID.GetValue(lvg);
		}

		public static void SetShowToolTip(Label label, bool showToolTip)
		{
			FieldInfo field = typeof(Label).GetField("showToolTip", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(label, showToolTip);
			}
		}

		public static void ScaleDockPadding(ScrollableControl sc, float scaling)
		{
			if (ReflectionUtil.miScaleDockPadding == null)
			{
				ReflectionUtil.miScaleDockPadding = typeof(ScrollableControl).GetMethod("ScaleDockPadding", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.miScaleDockPadding.Invoke(sc, new object[]
			{
				scaling,
				scaling
			});
		}

		public static void ScaleChildControls(SizeF factor, Control requestingControl)
		{
			if (ReflectionUtil.miScaleChildControls == null)
			{
				ReflectionUtil.miScaleChildControls = typeof(Control).GetMethod("ScaleChildControls", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			ReflectionUtil.miScaleChildControls.Invoke(requestingControl, new object[]
			{
				factor,
				factor,
				requestingControl
			});
		}

		const string TYPESTR_MOUSEHOVERTIMER = "System.Windows.Forms.MouseHoverTimer, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";

		const string TYPESTR_MODALMENUFILTER = "System.Windows.Forms.ToolStripManager+ModalMenuFilter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";

		const string TYPESTR_INTERNALLAYOUT = "System.Windows.Forms.ToolStripItemInternalLayout, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";

		const string TYPESTR_MENUTIMER = "System.Windows.Forms.MenuTimer, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";

		static MethodInfo miSetActiveToolStrip;

		static MethodInfo miExitMenuMode;

		static MethodInfo miGetDropDownBounds;

		static MethodInfo miUnselect;

		static MethodInfo miChangeSelection;

		static MethodInfo miClearAllSelectionsExcept;

		static MethodInfo miScroll;

		static MethodInfo miSetTrackPosition;

		static MethodInfo miSetTool;

		static MethodInfo miStartTimer;

		static MethodInfo miUpdateToolTip;

		static MethodInfo miCancel;

		static MethodInfo miSuspendMenuMode;

		static MethodInfo miResumeMenuMode;

		static MethodInfo miScaleDockPadding;

		static MethodInfo miScaleChildControls;

		static MethodInfo miVisualStyleRendererRefreshCache;

		static PropertyInfo piInMenuMode;

		static PropertyInfo piMouseHoverTimer;

		static PropertyInfo piToolTip;

		static PropertyInfo piRequiresScrollButtons;

		static PropertyInfo piUpScrollButton;

		static PropertyInfo piDownScrollButton;

		static PropertyInfo piInternalLayout;

		static PropertyInfo piImageRectangle;

		static PropertyInfo piTooltipHandle;

		static PropertyInfo piModalMenuFilterInstance;

		static PropertyInfo piShowUnderlines;

		static FieldInfo fiCurrentlyActiveTooltipItem;

		static FieldInfo fiLastMouseActiveItem;

		static FieldInfo fiListViewGrouID;

		static FieldInfo fiCachedTextSize;

		static FieldInfo fiToolStripMenuTimer;

		static FieldInfo fiToolStripMenuTimerSlowShow;
	}
}
