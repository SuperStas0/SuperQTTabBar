using System;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	delegate void FileOperationEventHandler(FileOperationVerb verb, int flags, int hresult, bool fFirst, IShellItem psiOld, IShellItem psiNew, object operationData);
}
