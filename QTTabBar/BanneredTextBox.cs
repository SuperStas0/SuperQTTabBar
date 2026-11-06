using System;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	class BanneredTextBox : TextBoxWithButton
	{
		public BanneredTextBox()
		{
		}

		public BanneredTextBox(string defaultText)
		{
			this.defaultText = defaultText;
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			this.SetCueBanner();
			base.OnHandleCreated(e);
		}

		void SetCueBanner()
		{
			IntPtr intPtr = Marshal.StringToCoTaskMemUni(this.BannerText);
			PInvoke.SendMessage(base.Handle, 5377, IntPtr.Zero, intPtr);
			Marshal.FreeCoTaskMem(intPtr);
		}

		string BannerText
		{
			get
			{
				if (string.IsNullOrEmpty(this.defaultText))
				{
					this.defaultText = StringResources.LoadIndirectString("@explorerframe.dll,-13824", " Search", false);
				}
				return this.defaultText;
			}
			set
			{
				this.defaultText = value;
				if (base.IsHandleCreated)
				{
					this.SetCueBanner();
				}
			}
		}

		public void SetSearchLocation(string location)
		{
			try
			{
				if (string.IsNullOrEmpty(location))
				{
					this.BannerText = null;
				}
				else
				{
					this.BannerText = string.Format(StringResources.LoadIndirectString("@explorerframe.dll,-13830", " Search %1", false).Replace("%1", "{0}"), location);
				}
			}
			catch
			{
			}
		}

		string defaultText;
	}
}
