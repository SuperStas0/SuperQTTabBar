using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SHDocVw
{
	[CompilerGenerated]
	[ComEventInterface(typeof(DWebBrowserEvents2), typeof(DWebBrowserEvents2))]
	[TypeIdentifier("eab22ac0-30c1-11cf-a7eb-0000c05bae0b", "SHDocVw.DWebBrowserEvents2_Event")]
	[ComImport]
	public interface DWebBrowserEvents2_Event
	{
		void _VtblGap1_18();

		event DWebBrowserEvents2_NavigateComplete2EventHandler NavigateComplete2;

		void _VtblGap2_34();

		event DWebBrowserEvents2_NavigateErrorEventHandler NavigateError;
	}
}
