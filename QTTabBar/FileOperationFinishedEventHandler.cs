using System;

namespace QTTabBarLib
{
	delegate void FileOperationFinishedEventHandler(long success, long skipped, long numItem, DateTime startTime, object operationdata);
}
