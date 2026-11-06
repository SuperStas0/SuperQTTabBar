using System;
using System.Drawing;

namespace QTTabBarLib
{
	interface IPreviewContent
	{
		Rectangle Start(PreviewInfoBucket infoBucket);

		void Stop();

		Size RecalculateBounds(Size size);

		void Widen(int delta, bool fRepeat);

		void FullSize();

		bool FullSized { get; }

		bool CanFullScreen { get; }
	}
}
