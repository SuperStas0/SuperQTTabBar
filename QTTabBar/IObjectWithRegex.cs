using System;
using System.Text.RegularExpressions;

namespace QTTabBarLib
{
	interface IObjectWithRegex
	{
		Regex Regex(string input);
	}
}
