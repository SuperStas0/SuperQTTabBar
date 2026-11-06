using System;
using System.ComponentModel;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class OperationLogItem
	{
		public OperationLogItem()
		{
			OperationLogItem.counter++;
			this.Index = OperationLogItem.counter;
		}

		public int Index { get; set; }

		public OperationLogger.LogOperation Operation { get; set; }

		public string Result
		{
			get
			{
				return OperationLogItem.CopyEngineResultToString((CopyEngineResult)this.HRESULT);
			}
		}

		public string Path1 { get; set; }

		public string Path2 { get; set; }

		[DisplayName("Time")]
		public string DateTimeFormated
		{
			get
			{
				return this.DateTime.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss'.'ffff");
			}
		}

		public OperationLogger.LogSite Site { get; set; }

		public OperationLogItem Instance
		{
			get
			{
				return this;
			}
		}

		[Browsable(false)]
		public int HRESULT { get; set; }

		[Browsable(false)]
		public DateTime DateTime { get; set; }

		static string CopyEngineResultToString(CopyEngineResult cer)
		{
			switch (cer)
			{
			case CopyEngineResult.S_YES:
				return "Yes";
			case (CopyEngineResult)2555906U:
			case (CopyEngineResult)2555911U:
			case (CopyEngineResult)2555913U:
			case CopyEngineResult.S_CLOSE_PROGRAM:
			case CopyEngineResult.S_COLLISIONRESOLVED:
				break;
			case CopyEngineResult.S_NOT_HANDLED:
				return "Not Handled";
			case CopyEngineResult.S_USER_RETRY:
				return "User Retry";
			case CopyEngineResult.S_USER_IGNORED:
				return "User Ignored";
			case CopyEngineResult.S_MERGE:
				return "Merge";
			case CopyEngineResult.S_DONT_PROCESS_CHILDREN:
				return "OK";
			case CopyEngineResult.S_ALREADY_DONE:
				return "Already Done";
			case CopyEngineResult.S_PENDING:
				return "Pending...";
			case CopyEngineResult.S_KEEP_BOTH:
				return "Keep Both";
			default:
				switch (cer)
				{
				case (CopyEngineResult)2150039552U:
					return "User Cancelled";
				case (CopyEngineResult)2150039553U:
					return "Cancelled";
				case (CopyEngineResult)2150039554U:
					return "Requires Elevation";
				}
				break;
			}
			return cer.ToString();
		}

		public static void ClearCounter()
		{
			OperationLogItem.counter = 0;
		}

		static int counter;
	}
}
