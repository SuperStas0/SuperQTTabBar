using System;
using System.Collections.Generic;

namespace QTTabBarLib
{
	sealed class FileOperationProxy
	{
		public FileOperationProxy(Func<TargetView, IEnumerable<string>> dlgGetSelection, Action dlgUndo, TargetView targetView = TargetView.Default)
		{
			this.dlgGetSelection = dlgGetSelection;
			this.Undo = dlgUndo;
			this.TargetView = targetView;
		}

		public IEnumerable<string> GetSelection()
		{
			return this.dlgGetSelection(this.TargetView);
		}

		public TargetView TargetView { get; set; }

		public Action Undo;

		Func<TargetView, IEnumerable<string>> dlgGetSelection;
	}
}
