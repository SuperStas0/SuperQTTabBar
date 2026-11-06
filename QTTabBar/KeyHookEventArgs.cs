using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class KeyHookEventArgs : KeyEventArgs
	{
		public KeyHookEventArgs(Keys keyData, bool fRepeat, KeyboardShortcutItem ksi = null) : base(keyData)
		{
			this.Repeat = fRepeat;
			this.KeyboardShortcutItem = ksi;
		}

		public bool Repeat { get; set; }

		public KeyboardShortcutItem KeyboardShortcutItem { get; set; }
	}
}
