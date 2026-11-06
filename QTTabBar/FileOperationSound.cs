using System;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class FileOperationSound
	{
		public static void Initialize(PersistenceReader pr)
		{
			FileOperationSound.CopySoundPath = pr.Read("WavePath_Copy", string.Empty);
			FileOperationSound.CutSoundPath = pr.Read("WavePath_Cut", string.Empty);
			FileOperationSound.PasteSoundPath = pr.Read("WavePath_Paste", string.Empty);
			FileOperationSound.DeleteSoundPath = pr.Read("WavePath_Delete", string.Empty);
			FileOperationSound.FinishSoundPath = pr.Read("WavePath_Finish", string.Empty);
		}

		public static string CopySoundPath { get; set; }

		public static string CutSoundPath { get; set; }

		public static string PasteSoundPath { get; set; }

		public static string DeleteSoundPath { get; set; }

		public static string FinishSoundPath { get; set; }

		public static void Play(OperationSound sound, bool fSync = false, bool fNeedIntit = false)
		{
			if (fNeedIntit)
			{
				Config.Initialize(false);
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					FileOperationSound.Initialize(new PersistenceReader(registryKey));
				}
			}
			string text = null;
			switch (sound)
			{
			case OperationSound.Copy:
				if (Config.Bool(Scts.PlaySoundOnCopy))
				{
					text = FileOperationSound.CopySoundPath;
				}
				break;
			case OperationSound.Cut:
				if (Config.Bool(Scts.PlaySoundOnCut))
				{
					text = FileOperationSound.CutSoundPath;
				}
				break;
			case OperationSound.Paste:
				if (Config.Bool(Scts.PlaySoundOnPaste))
				{
					text = FileOperationSound.PasteSoundPath;
				}
				break;
			case OperationSound.Delete:
				if (Config.Bool(Scts.PlaySoundOnDelete))
				{
					text = FileOperationSound.DeleteSoundPath;
				}
				break;
			case OperationSound.OperationFinished:
				if (Config.Bool(Scts.PlaySoundOnShellOpComplete))
				{
					text = FileOperationSound.FinishSoundPath;
				}
				break;
			}
			if (!string.IsNullOrEmpty(text))
			{
				SND soundFlags;
				try
				{
					soundFlags = FileOperationSound.makeFlags(fSync, Config.Bool(Scts.PlaySoundsInAppVolume), true);
				}
				catch
				{
					soundFlags = FileOperationSound.makeFlags(fSync, false, true);
				}
				PInvoke.PlaySound(text, IntPtr.Zero, soundFlags);
			}
		}

		public static void Play(string path, bool fSync = false)
		{
			PInvoke.PlaySound(path, IntPtr.Zero, FileOperationSound.makeFlags(fSync, true, false));
		}

		public static void PlayNavSound()
		{
			PInvoke.PlaySound("Navigating", IntPtr.Zero, SND.ASYNC | SND.NODEFAULT | SND.ALIAS | SND.APPLICATION | SND.SYSTEM);
		}

		static SND makeFlags(bool fSync = false, bool fAppVolume = false, bool fDefaultOnFail = false)
		{
			SND snd = SND.FILENAME;
			if (!fSync)
			{
				snd |= SND.ASYNC;
			}
			if (!fAppVolume)
			{
				snd |= SND.SYSTEM;
			}
			if (!fDefaultOnFail)
			{
				snd |= SND.NODEFAULT;
			}
			return snd;
		}
	}
}
