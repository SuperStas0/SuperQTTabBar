using System;

namespace QTTabBarLib
{
	[Flags]
	enum ArgumentConcatenationOptions
	{
		NoQuotation = 0,
		DoubleQuoted = 1,
		SingleQuoted = 2,
		NoSeparation = 0,
		SpaceSeparated = 16,
		CommaSeparated = 32,
		CRLF = 64
	}
}
