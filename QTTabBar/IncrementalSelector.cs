using System;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class IncrementalSelector
	{
		public IncrementalSelector(IContainer container, IObjectWithRegex objectWithRegex = null)
		{
			this.timerSession = new Timer(container);
			this.timerSession.Tick += this.timer_Tick;
			this.objectWithRegex = objectWithRegex;
		}

		public bool Select(IIncrementalSelectionCollection isc, char ch, bool fRepeat)
		{
			if (IncrementalSelector.IsCharExcluded(ch))
			{
				this.timerSession.Stop();
				this.Clear();
			}
			else
			{
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				if (!this.timerSession.Enabled)
				{
					this.Clear();
				}
				string text = ch.ToString();
				if (!string.IsNullOrEmpty(text))
				{
					if (this.currentStrokes == null)
					{
						this.currentStrokes = text;
						flag2 = true;
					}
					else
					{
						this.currentStrokes += text;
						flag = IncrementalSelector.IsRepeatedSequence(this.currentStrokes);
						if (flag)
						{
							flag3 = (DateTime.Now.Ticks - this.tickRepeatedChar > 500000L);
						}
					}
					this.tickRepeatedChar = DateTime.Now.Ticks;
					if ((fRepeat || !flag3) && flag)
					{
						this.currentStrokes = this.currentStrokes[0].ToString();
						this.Next(isc);
					}
					else
					{
						int startIndex = flag2 ? (isc.FocusedItem + 1) : (flag ? (this.currentIndex + 1) : isc.FocusedItem);
						this.SelectCore(isc, flag2, flag, startIndex, false, true);
					}
					return true;
				}
			}
			return false;
		}

		bool SelectCore(IIncrementalSelectionCollection isc, bool fFirst, bool fInitialWhenSingle, int startIndex = 0, bool fBackward = false, bool fLoop = false)
		{
			Regex regex = this.CreateRegex(this.currentStrokes, fFirst || fInitialWhenSingle);
			if (regex != null)
			{
				this.restartTimer();
				int count = isc.Count;
				if (count > 0)
				{
					foreach (int index in (fBackward ? Enumerable.Range(0, startIndex + 1).Reverse<int>() : Enumerable.Range(startIndex, count - startIndex)))
					{
						IIncrementalSelectionItem incrementalSelectionItem = isc.Item(index);
						if (incrementalSelectionItem != null)
						{
							string text = incrementalSelectionItem.Text;
							if (!string.IsNullOrEmpty(text) && regex.IsMatch(text))
							{
								this.currentIndex = index;
								incrementalSelectionItem.Select(IncrementalSelectionModes.Normal);
								return true;
							}
						}
					}
					if (!fLoop && !fFirst)
					{
						return false;
					}
					if (!fFirst)
					{
						this.SelectCore(isc, false, fInitialWhenSingle, fBackward ? (count - 1) : 0, fBackward, false);
						return false;
					}
					if (!this.PartialMatch)
					{
						this.SelectCore(isc, false, false, 0, false, false);
						return false;
					}
					if (!this.SelectCore(isc, false, false, startIndex, false, false) && startIndex != 0)
					{
						this.SelectCore(isc, false, false, 0, false, false);
						return false;
					}
					return false;
				}
			}
			else
			{
				this.timerSession.Stop();
			}
			return false;
		}

		public void Next(IIncrementalSelectionCollection isc)
		{
			if (!string.IsNullOrEmpty(this.currentStrokes))
			{
				this.SelectCore(isc, false, false, this.currentIndex + 1, false, this.Loop);
			}
		}

		public void Previous(IIncrementalSelectionCollection isc)
		{
			if (!string.IsNullOrEmpty(this.currentStrokes) && this.currentIndex > -1)
			{
				this.SelectCore(isc, false, false, this.currentIndex - 1, true, this.Loop);
			}
		}

		public void SelectAll(IIncrementalSelectionCollection isc)
		{
			if (!string.IsNullOrEmpty(this.currentStrokes))
			{
				Regex regex = this.CreateRegex(this.currentStrokes, false);
				if (regex != null)
				{
					Regex regex2 = this.CreateRegexInitial(IncrementalSelector.IsRepeatedSequence(this.currentStrokes));
					int count = isc.Count;
					if (count > 0)
					{
						bool flag = true;
						isc.ClearSelection();
						foreach (int index in Enumerable.Range(0, count))
						{
							IIncrementalSelectionItem incrementalSelectionItem = isc.Item(index);
							if (incrementalSelectionItem != null)
							{
								string text = incrementalSelectionItem.Text;
								if (!string.IsNullOrEmpty(text) && (regex.IsMatch(text) || (regex2 != null && regex2.IsMatch(text))))
								{
									IncrementalSelectionModes incrementalSelectionModes = IncrementalSelectionModes.All;
									if (flag)
									{
										incrementalSelectionModes |= IncrementalSelectionModes.First;
										flag = false;
									}
									incrementalSelectionItem.Select(incrementalSelectionModes);
								}
							}
						}
					}
				}
			}
		}

		void timer_Tick(object sender, EventArgs e)
		{
			this.timerSession.Stop();
		}

		Regex CreateRegex(string s, bool fInitialWhenSingle = false)
		{
			try
			{
				Regex regex = (this.UseOriginalRegex && this.objectWithRegex != null) ? this.objectWithRegex.Regex(s) : null;
				if (regex == null)
				{
					regex = new Regex(Regex.Escape(s), RegexOptions.IgnoreCase | RegexOptions.Singleline);
				}
				if (regex != null)
				{
					return ((!fInitialWhenSingle || s.Length > 1) && this.PartialMatch) ? regex : new Regex("^" + regex.ToString().TrimStart(new char[]
					{
						'^'
					}), regex.Options);
				}
			}
			catch
			{
			}
			return null;
		}

		Regex CreateRegexInitial(bool fRepeatedStrokes)
		{
			Regex result = null;
			if (fRepeatedStrokes)
			{
				result = this.CreateRegex(this.currentStrokes[0].ToString(), true);
			}
			return result;
		}

		void restartTimer()
		{
			this.timerSession.Enabled = false;
			this.timerSession.Interval = Config.IncrementalSearchTimeout;
			this.timerSession.Enabled = true;
		}

		static bool IsRepeatedSequence(string s)
		{
			if (s == null || s.Length < 2)
			{
				return false;
			}
			char c = s[0];
			for (int i = 1; i < s.Length; i++)
			{
				if (s[i] != c)
				{
					return false;
				}
			}
			return true;
		}

		public void Clear()
		{
			this.currentStrokes = null;
			this.currentIndex = 0;
			this.tickRepeatedChar = 0L;
		}

		bool PartialMatch
		{
			get
			{
				return Config.Bool(Scts.IncrementalSearchPartialMatch);
			}
		}

		bool UseOriginalRegex
		{
			get
			{
				return !Config.Bool(Scts.IncrementalNoUseIFilterPlgin);
			}
		}

		static bool IsCharExcluded(char ch)
		{
			return char.IsControl(ch);
		}

		bool Loop
		{
			get
			{
				return true;
			}
		}

		string currentStrokes;

		int currentIndex;

		Timer timerSession;

		const int THRESHOLD_LENGTH = 1;

		IObjectWithRegex objectWithRegex;

		long tickRepeatedChar;

		const long THRESHOLD_SINGLE = 500000L;
	}
}
