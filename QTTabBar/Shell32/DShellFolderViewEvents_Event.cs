using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	[CompilerGenerated]
	[ComEventInterface(typeof(DShellFolderViewEvents), typeof(DShellFolderViewEvents))]
	[TypeIdentifier("50a7e9b0-70ef-11d1-b75a-00a0c90564fe", "Shell32.DShellFolderViewEvents_Event")]
	[ComImport]
	public interface DShellFolderViewEvents_Event
	{
		event DShellFolderViewEvents_SelectionChangedEventHandler SelectionChanged;

		event DShellFolderViewEvents_EnumDoneEventHandler EnumDone;

		void _VtblGap1_4();

		event DShellFolderViewEvents_BeginDragEventHandler BeginDrag;
	}
}
