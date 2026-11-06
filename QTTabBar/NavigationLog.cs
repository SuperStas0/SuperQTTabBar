using System;
using System.Collections.Generic;
using System.Linq;

namespace QTTabBarLib
{
	sealed class NavigationLog
	{
		public NavigationLog()
		{
			this.lstHistoryBranches.NoLimit = true;
		}

		public NavigationLog(Stack<LogData> stckBackward, Stack<LogData> stckForward, UniqueList<LogData> lstHistoryBranches)
		{
			this.stckBackward = stckBackward;
			this.stckForward = stckForward;
			this.lstHistoryBranches = lstHistoryBranches;
		}

		public void Swap(NavigationLog nl)
		{
			this.stckBackward = nl.stckBackward;
			this.stckForward = nl.stckForward;
			this.lstHistoryBranches = nl.lstHistoryBranches;
			this.Swapped = true;
		}

		public void OnNavigationComplete(byte[] idl, string path = null)
		{
			if (!this.Swapped)
			{
				this.stckBackward.Push(new LogData(idl, path));
				foreach (LogData item in this.stckForward)
				{
					this.lstHistoryBranches.Add(item);
				}
				this.stckForward.Clear();
				foreach (LogData item2 in this.stckBackward)
				{
					this.lstHistoryBranches.Remove(item2);
				}
			}
			this.Swapped = false;
		}

		public void OnNavigationFailed()
		{
			this.Swapped = false;
		}

		public LogData GoBackward(int nCount)
		{
			for (int i = 0; i < nCount; i++)
			{
				if (this.stckBackward.Count > 1)
				{
					this.stckForward.Push(this.stckBackward.Pop());
				}
			}
			return this.stckBackward.Peek();
		}

		public LogData GoForward(int nCount)
		{
			for (int i = 0; i < nCount; i++)
			{
				if (this.stckForward.Count > 0)
				{
					this.stckBackward.Push(this.stckForward.Pop());
				}
			}
			return this.stckBackward.Peek();
		}

		public bool CanTravel(bool fBack)
		{
			if (!fBack)
			{
				return this.CanNavigateForward;
			}
			return this.CanNavigateBackward;
		}

		public bool CanNavigateForward
		{
			get
			{
				return this.stckForward.Count > 0;
			}
		}

		public bool CanNavigateBackward
		{
			get
			{
				return this.stckBackward.Count > 1;
			}
		}

		public LogData Current
		{
			get
			{
				if (this.PendingItemIDList != null)
				{
					return new LogData(this.PendingItemIDList);
				}
				if (this.stckBackward.Count > 0)
				{
					return this.stckBackward.Peek();
				}
				return LogData.Empty;
			}
		}

		public LogData[] GetLogBack()
		{
			return this.stckBackward.ToArray();
		}

		public LogData[] GetLogForward()
		{
			return this.stckForward.ToArray();
		}

		public LogData[] Branches
		{
			get
			{
				return this.lstHistoryBranches.ToArray();
			}
		}

		public LogData GetLogAt(bool fBack, int index)
		{
			LogData[] array = fBack ? this.stckBackward.ToArray() : this.stckForward.ToArray();
			index = (fBack ? index : (index + 1));
			if (array.Length > index && index > -1)
			{
				return array[index];
			}
			return null;
		}

		public NavigationLog Clone()
		{
			NavigationLog navigationLog = new NavigationLog();
			navigationLog.stckBackward = new Stack<LogData>((from l in this.stckBackward
			select l.Clone()).Reverse<LogData>());
			navigationLog.stckForward = new Stack<LogData>((from l in this.stckForward
			select l.Clone()).Reverse<LogData>());
			navigationLog.lstHistoryBranches = new UniqueList<LogData>(this.lstHistoryBranches);
			return navigationLog;
		}

		public int Count
		{
			get
			{
				return this.stckBackward.Count + this.stckForward.Count;
			}
		}

		public ItemIDList PendingItemIDList { get; set; }

		bool Swapped { get; set; }

		Stack<LogData> stckForward = new Stack<LogData>();

		Stack<LogData> stckBackward = new Stack<LogData>();

		UniqueList<LogData> lstHistoryBranches = new UniqueList<LogData>();
	}
}
