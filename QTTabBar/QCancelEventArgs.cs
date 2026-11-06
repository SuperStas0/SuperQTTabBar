using System;
using System.ComponentModel;

namespace QTTabBarLib
{
	sealed class QCancelEventArgs : CancelEventArgs
	{
		public QCancelEventArgs(QMenuItem qmi)
		{
			this.qmi = qmi;
		}

		public QMenuItem QMenuItem
		{
			get
			{
				return this.qmi;
			}
		}

		public string DisplayName { get; set; }

		QMenuItem qmi;
	}
}
