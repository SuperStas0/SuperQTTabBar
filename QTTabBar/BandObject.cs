using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	public abstract class BandObject : UserControl, IObjectWithSite, IDeskBand, IDockingWindow, IOleWindow, IInputObject, IPersistStream, IDpiAwareObject
	{
		public virtual int GetWindow(out IntPtr phwnd)
		{
			if (BandObject.HostedNotByExplorer)
			{
				if (!this.IsExplorerBar || !BandObject.IEWarned)
				{
					BandObject.IEWarn();
				}
				phwnd = IntPtr.Zero;
				return -2147467259;
			}
			try
			{
				phwnd = base.Handle;
				return 0;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			phwnd = IntPtr.Zero;
			return -2147418113;
		}

		public virtual int ContextSensitiveHelp(bool fEnterMode)
		{
			return 0;
		}

		public virtual int ShowDW(bool fShow)
		{
			try
			{
				this.fShownDW = fShow;
				base.Visible = fShow;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 0;
		}

		public virtual int CloseDW(uint dwReserved)
		{
			try
			{
				this.fShownDW = false;
				base.Dispose();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 0;
		}

		public virtual int ResizeBorderDW(ref RECT prcBorder, object punkToolbarSite, bool fReserved)
		{
			return -2147467263;
		}

		public virtual int GetBandInfo(int dwBandID, uint dwViewMode, ref DESKBANDINFO dbi)
		{
			try
			{
				this.bandID = dwBandID;
				this.fVertical = (dwViewMode == 1U);
				if ((dbi.dwMask & DBIM.MINSIZE) != (DBIM)0)
				{
					dbi.ptMinSize.X = this.minSize.Width;
					dbi.ptMinSize.Y = (this.Shrunken ? 0 : this.minSize.Height);
				}
				if ((dbi.dwMask & DBIM.MAXSIZE) != (DBIM)0)
				{
					dbi.ptMaxSize.X = 0;
					dbi.ptMaxSize.Y = this.maxSize.Height;
				}
				if ((dbi.dwMask & DBIM.INTEGRAL) != (DBIM)0)
				{
					dbi.ptIntegral.X = 0;
					dbi.ptIntegral.Y = 1;
				}
				if ((dbi.dwMask & DBIM.ACTUAL) != (DBIM)0)
				{
					dbi.ptActual.X = base.Width;
					dbi.ptActual.Y = base.Height;
				}
				if ((dbi.dwMask & DBIM.MODEFLAGS) != (DBIM)0)
				{
					dbi.dwModeFlags = DBIMF.NORMAL;
				}
				if ((dbi.dwMask & DBIM.BKCOLOR) != (DBIM)0)
				{
					dbi.dwMask &= ~DBIM.BKCOLOR;
				}
				if ((dbi.dwMask & DBIM.TITLE) != (DBIM)0)
				{
					dbi.wszTitle = new char[256];
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "BandObject.GetBandInfo");
			}
			return 0;
		}

		public virtual int SetSite(object pUnkSite)
		{
			try
			{
				if (this.bandObjectSite != null && pUnkSite == null)
				{
					QMarshal.ReleaseComObject(this.bandObjectSite);
					this.bandObjectSite = null;
				}
				else if (pUnkSite != null)
				{
					this.bandObjectSite = (pUnkSite as IInputObjectSite);
					if (!BandObject.HostedNotByExplorer)
					{
						IOleWindow oleWindow = pUnkSite as IOleWindow;
						if (oleWindow != null)
						{
							oleWindow.GetWindow(out this.hwndRebar);
						}
						this.OnExplorerAttached();
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "SetSite");
			}
			return 0;
		}

		public virtual int GetSite(Guid riid, out IntPtr ppvSite)
		{
			try
			{
				if (this.bandObjectSite != null)
				{
					ppvSite = Marshal.GetIUnknownForObject(this.bandObjectSite);
					return 0;
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			ppvSite = IntPtr.Zero;
			return -2147467259;
		}

		public unsafe virtual int UIActivateIO(bool fActivate, MSG* msg)
		{
			try
			{
				if (fActivate)
				{
					Control nextControl = base.GetNextControl(this, true);
					if (nextControl != null)
					{
						nextControl.Select();
					}
					base.Focus();
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 0;
		}

		public virtual int HasFocusIO()
		{
			try
			{
				return base.ContainsFocus ? 0 : 1;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 1;
		}

		public virtual int TranslateAcceleratorIO(ref MSG msg)
		{
			try
			{
				if (msg.message == 256 && (msg.wParam == (IntPtr)9 || msg.wParam == (IntPtr)117) && base.SelectNextControl(base.ActiveControl, (Control.ModifierKeys & Keys.Shift) != Keys.Shift, true, false, false))
				{
					return 0;
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 1;
		}

		public virtual int GetClassID(out Guid pClassID)
		{
			try
			{
				pClassID = base.GetType().GUID;
				return 0;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			pClassID = Guid.Empty;
			return -2147467259;
		}

		public virtual int IsDirty()
		{
			return 1;
		}

		public virtual int LoadPS(IStream pStm)
		{
			return 0;
		}

		public virtual int SavePS(IStream pStm, bool fClearDirty)
		{
			return 0;
		}

		public virtual int GetSizeMax(out ulong pcbSize)
		{
			pcbSize = 0UL;
			return 0;
		}

		protected virtual void OnExplorerAttached()
		{
		}

		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			if (this.bandObjectSite != null && !base.Disposing && !base.IsDisposed && base.IsHandleCreated)
			{
				this.bandObjectSite.OnFocusChangeIS(this, true);
			}
		}

		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			if (this.bandObjectSite != null && !base.Disposing && !base.IsDisposed && base.IsHandleCreated && base.ActiveControl == null)
			{
				this.bandObjectSite.OnFocusChangeIS(this, false);
			}
		}

		internal void SetExplorer(IntPtr hwndExplorer)
		{
			this.hwndExplorer = hwndExplorer;
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			if (QEnvironment.RightToLeft)
			{
				PInvoke.SetWindowLongPtr(base.Handle, GWL.EXSTYLE, PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(base.Handle, GWL.EXSTYLE), 4290772991U));
			}
			base.OnHandleCreated(e);
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			if (Graphic.IsVisualStyleEnabled)
			{
				try
				{
					new VisualStyleRenderer(VisualStyleElement.Rebar.Band.Normal).DrawParentBackground(e.Graphics, e.ClipRectangle, this);
					return;
				}
				catch
				{
					base.OnPaintBackground(e);
					return;
				}
			}
			if (QEnvironment.InNightMode)
			{
				Graphic.PaintInNightMode(e.Graphics, e.ClipRectangle);
				return;
			}
			if (this.hwndRebar != IntPtr.Zero)
			{
				using (SolidBrush solidBrush = new SolidBrush(MCR.MakeColor((int)((long)PInvoke.SendMessage(this.hwndRebar, 1044, IntPtr.Zero, IntPtr.Zero)))))
				{
					e.Graphics.FillRectangle(solidBrush, e.ClipRectangle);
					return;
				}
			}
			base.OnPaintBackground(e);
		}

		protected void PaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
		}

		internal virtual void RefreshThemeColors()
		{
		}

		internal void Shrink()
		{
			if (!this.Shrunken)
			{
				this.Shrunken = true;
				this.RestoreHeight = base.Height;
				base.Height = 0;
				this.RefreshRebar();
			}
		}

		internal void Expand()
		{
			if (this.Shrunken)
			{
				this.Shrunken = false;
				base.Height = this.RestoreHeight;
				this.RefreshRebar();
			}
			this.Refresh();
		}

		internal bool Shrunken { get; set; }

		internal virtual int RestoreHeight { get; set; }

		internal virtual bool KeepOtherToolbarShrunken
		{
			get
			{
				return false;
			}
		}

		internal IntPtr Rebar
		{
			get
			{
				return this.hwndRebar;
			}
		}

		public unsafe void RefreshRebarBand()
		{
			REBARBANDINFO* ptr = stackalloc REBARBANDINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(REBARBANDINFO))];
			ptr->cbSize = sizeof(REBARBANDINFO);
			ptr->fMask = 32;
			int num = (int)PInvoke.SendMessage(this.hwndRebar, 1040, this.BandID, 0);
			if (num != -1)
			{
				PInvoke.SendMessage(this.hwndRebar, 1052, num, (void*)ptr);
				ptr->cyChild = (this.fVertical ? base.Width : base.Height);
				ptr->cyMinChild = (this.fVertical ? base.Width : base.Height);
				PInvoke.SendMessage(this.hwndRebar, 1035, num, (void*)ptr);
			}
		}

		protected unsafe void RefreshRebar()
		{
			base.SuspendLayout();
			try
			{
				IOleCommandTarget oleCommandTarget = this.bandObjectSite as IOleCommandTarget;
				if (oleCommandTarget != null)
				{
					oleCommandTarget.Exec(COMGUIDS.CGID_DeskBand, 0, 0, IntPtr.Zero, IntPtr.Zero);
				}
				if (this.hwndRebar != IntPtr.Zero && PInvoke.IsWindow(this.hwndRebar))
				{
					IntPtr windowLongPtr = PInvoke.GetWindowLongPtr(this.hwndRebar, GWL.HWNDPARENT);
					if (windowLongPtr != IntPtr.Zero && PInvoke.IsWindow(windowLongPtr))
					{
						NMHDR* ptr = stackalloc NMHDR[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(NMHDR))];
						ptr->hwndFrom = this.hwndRebar;
						ptr->idFrom = (IntPtr)40965;
						ptr->code = -831;
						PInvoke.SendMessage(windowLongPtr, 78, 40965, (void*)ptr);
						PInvoke.RedrawWindow(windowLongPtr, IntPtr.Zero, IntPtr.Zero, RDW.INVALIDATE | RDW.VALIDATE | RDW.ALLCHILDREN | RDW.ERASENOW);
					}
				}
			}
			finally
			{
				base.ResumeLayout();
			}
		}

		internal Rectangle RebarRect
		{
			get
			{
				return PInvoke.GetWindowRect(this.hwndRebar);
			}
		}

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Style &= -268435457;
				createParams.Parent = this.hwndRebar;
				createParams.ExStyle |= 1048576;
				return createParams;
			}
		}

		protected Size MinSize
		{
			get
			{
				return this.minSize;
			}
			set
			{
				this.minSize = value;
			}
		}

		protected Size MaxSize
		{
			get
			{
				return this.maxSize;
			}
			set
			{
				this.maxSize = value;
			}
		}

		public override Color BackColor
		{
			get
			{
				if (QEnvironment.LaterThan10Beta17666)
				{
					return ShellColors.Default;
				}
				if (QEnvironment.LaterThan7)
				{
					return SystemColors.Window;
				}
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		protected virtual bool IsExplorerBar
		{
			get
			{
				return false;
			}
		}

		internal bool Shown
		{
			get
			{
				return this.fShownDW;
			}
		}

		internal int BandID
		{
			get
			{
				return this.bandID;
			}
		}

		static bool IEWarned
		{
			get
			{
				try
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
					{
						if (registryKey != null)
						{
							return 1 == RegistryUtil.GetValueSafe<int>(registryKey, "IEWarned", 0);
						}
					}
				}
				catch
				{
				}
				return false;
			}
		}

		public void NotifyDpiChanged(int oldDpi, int dpiNew)
		{
			this.Dpi = dpiNew;
			Action<Control> act = null;
			Action<Control> __9__1;
			act = delegate(Control control)
			{
				IEnumerable<Control> enumerable = control.Controls.Cast<Control>();
				Action<Control> action;
				if ((action = __9__1) == null)
				{
					action = (__9__1 = delegate(Control c)
					{
						IDpiAwareObject dpiAwareObject = c as IDpiAwareObject;
						if (dpiAwareObject != null)
						{
							dpiAwareObject.NotifyDpiChanged(oldDpi, dpiNew);
						}
						act(c);
					});
				}
				enumerable.ForEach(action);
			};
			act(this);
			this.OnDpiChanged(oldDpi, dpiNew);
		}

		protected virtual void OnDpiChanged(int oldDpi, int newDpi)
		{
		}

		public int Dpi { get; set; } = 96;

		public float Scaling
		{
			get
			{
				return (float)this.Dpi / 96f;
			}
		}

		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (this.Dpi == 0 && base.Visible)
			{
				this.Dpi = DpiManager.GetDpiForWindow(base.Handle);
			}
		}

		static void IEWarn()
		{
			MessageForm.Show(IntPtr.Zero, StringResources.Global.IEWarning[0], "QTTabBar", MessageBoxIcon.Exclamation, 30000);
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
				{
					if (registryKey != null)
					{
						registryKey.SetValue("IEWarned", 1);
					}
				}
			}
			catch
			{
			}
		}

		protected IInputObjectSite bandObjectSite;

		protected IntPtr hwndExplorer;

		protected IntPtr hwndRebar;

		int bandID;

		bool fVertical;

		internal static bool HostedNotByExplorer = Initializer.ProcessName != "explorer";

		protected bool fShownDW;

		protected const int MIN_WIDTH = 16;

		protected const int YPOS_VERTICAL = 15;

		Size minSize = new Size(16, 26);

		Size maxSize = new Size(-1, -1);
	}
}
