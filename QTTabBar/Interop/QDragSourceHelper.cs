using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	static class QDragSourceHelper
	{
		public static DragDropEffects DoDragDrop(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, Control control, DragDropEffects allowedEffects)
		{
			QDragSourceHelper.RegisterSource(dataObject, control);
			DragDropEffects result;
			try
			{
				result = control.DoDragDrop(dataObject, allowedEffects);
			}
			finally
			{
				QDragSourceHelper.UnregisterSource(control);
			}
			return result;
		}

		static void RegisterSource(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, Control control)
		{
			FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.DropDescription, TYMED.TYMED_HGLOBAL);
			DropDescriptionAdviseSink dropDescriptionAdviseSink = new DropDescriptionAdviseSink(dataObject);
			int num;
			if (MCR.SUCCEEDED(dataObject.DAdvise(ref formatetc, (ADVF)0, dropDescriptionAdviseSink, out num)) && num != 0)
			{
				dropDescriptionAdviseSink.ConnectionToken = num;
				QDragSourceHelper.dicAdvisory[control] = Tuple.Create<System.Runtime.InteropServices.ComTypes.IDataObject, DropDescriptionAdviseSink>(dataObject, dropDescriptionAdviseSink);
				control.GiveFeedback += QDragSourceHelper.control_GiveFeedback;
				control.QueryContinueDrag += QDragSourceHelper.control_QueryContinueDrag;
			}
		}

		static void UnregisterSource(Control control)
		{
			Tuple<System.Runtime.InteropServices.ComTypes.IDataObject, DropDescriptionAdviseSink> tuple;
			if (QDragSourceHelper.dicAdvisory.TryGetValue(control, out tuple))
			{
				System.Runtime.InteropServices.ComTypes.IDataObject item = tuple.Item1;
				DropDescriptionAdviseSink item2 = tuple.Item2;
				item.DUnadvise(item2.ConnectionToken);
				control.GiveFeedback -= QDragSourceHelper.control_GiveFeedback;
				control.QueryContinueDrag -= QDragSourceHelper.control_QueryContinueDrag;
				QDragSourceHelper.dicAdvisory.Remove(control);
				QDragSourceHelper.dicFlags.Remove(item);
			}
		}

		static void control_GiveFeedback(object sender, GiveFeedbackEventArgs e)
		{
			Tuple<System.Runtime.InteropServices.ComTypes.IDataObject, DropDescriptionAdviseSink> tuple;
			if (QDragSourceHelper.dicAdvisory.TryGetValue((Control)sender, out tuple))
			{
				QDragSourceHelper.DefaultGiveFeedBack(tuple.Item1, e);
			}
		}

		static void control_QueryContinueDrag(object sender, QueryContinueDragEventArgs e)
		{
			if (e.EscapePressed)
			{
				e.Action = DragAction.Cancel;
			}
		}

		public static void OnDataChanged(System.Runtime.InteropServices.ComTypes.IDataObject dataObject)
		{
			QDragSourceHelper.DropDescriptionFlags dropDescriptionFlags;
			if (QDragSourceHelper.dicFlags.TryGetValue(dataObject, out dropDescriptionFlags))
			{
				dropDescriptionFlags |= QDragSourceHelper.DropDescriptionFlags.InvalidateRequired;
				QDragSourceHelper.dicFlags[dataObject] = dropDescriptionFlags;
			}
		}

		static void DefaultGiveFeedBack(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, GiveFeedbackEventArgs e)
		{
			try
			{
				e.UseDefaultCursors = true;
				if (dataObject != null)
				{
					using (GlobalMemoryObject globalMemoryObject = dataObject.Extract(ClipboardFormats.IsShowingLayered))
					{
						if (globalMemoryObject != null && globalMemoryObject.Pointer != IntPtr.Zero)
						{
							int size = globalMemoryObject.Size;
							byte[] array = new byte[size];
							Marshal.Copy(globalMemoryObject.Pointer, array, 0, size);
							using (MemoryStream memoryStream = new MemoryStream(array))
							{
								using (BinaryReader binaryReader = new BinaryReader(memoryStream))
								{
									if (binaryReader.ReadBoolean())
									{
										e.UseDefaultCursors = false;
										if (e.Effect == DragDropEffects.None || e.Effect == DragDropEffects.Scroll)
										{
											Cursor.Current = QDragSourceHelper.CursorNone;
										}
										else
										{
											Cursor.Current = Cursors.Arrow;
										}
									}
								}
							}
						}
					}
					bool flag = false;
					QDragSourceHelper.DropDescriptionFlags dropDescriptionFlags = QDragSourceHelper.GetFlagsFor(dataObject);
					DROPDESCRIPTION dropdescription;
					if (!dataObject.TryGetDropDescription(out dropdescription))
					{
						dropDescriptionFlags |= QDragSourceHelper.DropDescriptionFlags.IsDefault;
					}
					if (dropDescriptionFlags.HasFlag(QDragSourceHelper.DropDescriptionFlags.IsDefault))
					{
						flag = true;
					}
					if (dropDescriptionFlags.HasFlag(QDragSourceHelper.DropDescriptionFlags.InvalidateRequired) || !dropDescriptionFlags.HasFlag(QDragSourceHelper.DropDescriptionFlags.IsDefault))
					{
						dataObject.InvalidateDragWindow();
						dropDescriptionFlags &= ~QDragSourceHelper.DropDescriptionFlags.InvalidateRequired;
						QDragSourceHelper.SetFlagsFor(dataObject, dropDescriptionFlags);
					}
					if (flag && e.Effect != (DragDropEffects)dropdescription.type)
					{
						DragDropEffects effect = e.Effect;
						if (effect != DragDropEffects.Scroll)
						{
							switch (effect)
							{
							case DragDropEffects.None:
								dataObject.SetDropDescription(new DROPDESCRIPTION
								{
									type = DROPIMAGETYPE.NONE
								});
								break;
							case DragDropEffects.Copy:
								dataObject.SetDropDescription(new DROPDESCRIPTION
								{
									type = DROPIMAGETYPE.COPY,
									szMessage = StringResources.Copy,
									szInsert = string.Empty
								});
								break;
							case DragDropEffects.Move:
								dataObject.SetDropDescription(new DROPDESCRIPTION
								{
									type = DROPIMAGETYPE.MOVE,
									szMessage = StringResources.Move,
									szInsert = string.Empty
								});
								break;
							case DragDropEffects.Link:
								dataObject.SetDropDescription(new DROPDESCRIPTION
								{
									type = DROPIMAGETYPE.LINK,
									szMessage = StringResources.Link,
									szInsert = string.Empty
								});
								break;
							}
						}
						else
						{
							dataObject.SetDropDescription(new DROPDESCRIPTION
							{
								type = DROPIMAGETYPE.INVALID
							});
						}
						dropDescriptionFlags |= (QDragSourceHelper.DropDescriptionFlags.IsDefault | QDragSourceHelper.DropDescriptionFlags.InvalidateRequired);
						QDragSourceHelper.SetFlagsFor(dataObject, dropDescriptionFlags);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		static void SetFlagsFor(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, QDragSourceHelper.DropDescriptionFlags flags)
		{
			QDragSourceHelper.dicFlags[dataObject] = flags;
		}

		static QDragSourceHelper.DropDescriptionFlags GetFlagsFor(System.Runtime.InteropServices.ComTypes.IDataObject dataObject)
		{
			QDragSourceHelper.DropDescriptionFlags result;
			if (QDragSourceHelper.dicFlags.TryGetValue(dataObject, out result))
			{
				return result;
			}
			return QDragSourceHelper.DropDescriptionFlags.None;
		}

		public static bool NotFileDragDrop { get; set; }

		static Cursor CursorNone
		{
			get
			{
				if (QDragSourceHelper.cursorNone == null)
				{
					using (Bitmap bitmap = Resources_Image.cursorNone)
					{
						QDragSourceHelper.cursorNone = new Cursor(Graphic.CreateCursor(bitmap, 0, 0));
					}
				}
				return QDragSourceHelper.cursorNone;
			}
		}

		static IDictionary<Control, Tuple<System.Runtime.InteropServices.ComTypes.IDataObject, DropDescriptionAdviseSink>> dicAdvisory = new Dictionary<Control, Tuple<System.Runtime.InteropServices.ComTypes.IDataObject, DropDescriptionAdviseSink>>();

		static IDictionary<System.Runtime.InteropServices.ComTypes.IDataObject, QDragSourceHelper.DropDescriptionFlags> dicFlags = new Dictionary<System.Runtime.InteropServices.ComTypes.IDataObject, QDragSourceHelper.DropDescriptionFlags>();

		static Cursor cursorNone;

		[Flags]
		enum DropDescriptionFlags
		{
			None = 0,
			IsDefault = 1,
			InvalidateRequired = 2
		}
	}
}
