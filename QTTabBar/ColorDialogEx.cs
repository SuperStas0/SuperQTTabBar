using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace QTTabBarLib
{
	sealed class ColorDialogEx : ColorDialog
	{
		public ColorDialogEx(Color colorInit)
		{
			this.FullOpen = true;
			this.AnyColor = true;
			base.Color = colorInit;
		}

		public new DialogResult ShowDialog()
		{
			return this.ShowDialog(null);
		}

		public new DialogResult ShowDialog(IWin32Window window)
		{
			this.LoadColors();
			DialogResult result = (window == null) ? base.ShowDialog() : base.ShowDialog(window);
			this.SaveColors();
			return result;
		}

		void LoadColors()
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\Colors", false, false))
			{
				if (registryKey != null)
				{
					List<int> list = new List<int>();
					foreach (string valName in registryKey.GetValueNames())
					{
						if (list.Count == 16)
						{
							break;
						}
						list.Add(RegistryUtil.GetValueSafe<int>(registryKey, valName, 16777215) & 16777215);
					}
					base.CustomColors = list.ToArray();
				}
			}
		}

		void SaveColors()
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\Colors", true, true))
			{
				if (registryKey != null)
				{
					int[] customColors = base.CustomColors;
					for (int i = 0; i < customColors.Length; i++)
					{
						registryKey.SetValue(i.ToString(), customColors[i]);
					}
				}
			}
		}
	}
}
