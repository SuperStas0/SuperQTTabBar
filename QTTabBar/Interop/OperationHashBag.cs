using System;
using System.Collections.Generic;

namespace QTTabBarLib.Interop
{
	sealed class OperationHashBag
	{
		public OperationHashBag()
		{
			this.Paths = new List<OperationHashBag.PathAndHash>();
			this.Errors = new List<OperationHashBag.PathAndHash>();
		}

		public List<OperationHashBag.PathAndHash> Paths { get; set; }

		public List<OperationHashBag.PathAndHash> Errors { get; set; }

		public class PathAndHash
		{
			public string NewPath { get; set; }

			public string OldPath { get; set; }

			public string NewHash { get; set; }

			public string OldHash { get; set; }
		}
	}
}
