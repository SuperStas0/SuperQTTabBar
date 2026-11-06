using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Schedulers;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class QConcurrent
	{
		public static void StartMessageLoop()
		{
			Thread thread = new Thread(delegate()
			{
				QConcurrent.c = new SyncControl();
				Application.Run();
			});
			thread.SetApartmentState(ApartmentState.STA);
			thread.IsBackground = true;
			thread.Start();
		}

		public static void Exit()
		{
			if (QConcurrent.Alive)
			{
				QConcurrent.c.Invoke(new Action(delegate()
				{
					QConcurrent.c.Dispose();
					Application.ExitThread();
				}));
				QConcurrent.c = null;
			}
		}

		static bool Alive
		{
			get
			{
				return QConcurrent.c != null && QConcurrent.c.IsHandleCreated;
			}
		}

		static StaTaskScheduler StaTaskScheduler
		{
			get
			{
				if (QConcurrent.staTaskScheduler == null)
				{
					QConcurrent.staTaskScheduler = new StaTaskScheduler(QEnvironment.ProcessorCount);
				}
				return QConcurrent.staTaskScheduler;
			}
		}

		public static void ResolveImageKey(ImageReservationKey key)
		{
			Task.Factory.StartNew(delegate()
			{
				Icon icon;
				if (!ShellMethods.IsIDLNullOrEmpty(key.IDL))
				{
					icon = Graphic.GetIcon(key.ImageKey, key.IDL, SHIL.SMALL);
				}
				else
				{
					icon = Graphic.GetIcon(key.ImageKey, false);
				}
				if (key.Control != null && key.Control.IsHandleCreated)
				{
					key.Control.BeginInvoke(new Action<Icon, ImageReservationKey>(QConcurrent.updateImageList), new object[]
					{
						icon,
						key
					});
				}
			}, CancellationToken.None, TaskCreationOptions.None, QConcurrent.StaTaskScheduler);
		}

		static void updateImageList(Icon icon, ImageReservationKey key)
		{
			if (icon != null)
			{
				key.ImageList.Images.Add(key.ImageKey, icon);
			}
			key.Resolved = true;
			if (key.Control.IsHandleCreated && !key.Control.IsDisposed && !key.Control.Disposing)
			{
				try
				{
					if (key.ToolStripItem != null)
					{
						key.Control.Invalidate(key.ToolStripItem.Bounds);
					}
					else if (key.TreeNode != null)
					{
						int num = key.ImageList.Images.IndexOfKey(key.ImageKey);
						if (num != -1)
						{
							key.TreeNode.ImageIndex = num;
							key.TreeNode.SelectedImageIndex = num;
						}
					}
					else if (key.ListView != null)
					{
						if (key.ListView.VirtualMode)
						{
							int num2 = key.ImageList.Images.IndexOfKey(key.ListViewItem.ImageKey);
							if (num2 != -1)
							{
								key.ListViewItem.ImageIndex = num2;
								key.ListView.Invalidate();
							}
						}
						else
						{
							key.ListViewItem.ImageKey = key.ListViewItem.ImageKey;
						}
					}
				}
				catch
				{
				}
			}
		}

		public static void GetSlowTip(PathData pd, Control ctrl)
		{
			pd.Resolving = true;
			Task.Factory.StartNew(delegate()
			{
				using (ShellItem shellItem = new ShellItem(pd.idl, false))
				{
					pd.strInfo = ShellMethods.GetShellInfoTipText(shellItem, true);
				}
				pd.Resolving = false;
				pd.Resolved = true;
				if (ctrl != null && ctrl.IsHandleCreated && !ctrl.Disposing && !ctrl.IsDisposed)
				{
					ctrl.BeginInvoke(new Action<PathData, Control>(QConcurrent.controlRefresh), new object[]
					{
						pd,
						ctrl
					});
				}
			}, CancellationToken.None, TaskCreationOptions.None, QConcurrent.StaTaskScheduler);
		}

		static void controlRefresh(PathData pd, Control ctrl)
		{
			if (ctrl != null && ctrl.IsHandleCreated && !ctrl.Disposing && !ctrl.IsDisposed && ctrl.Visible)
			{
				if (pd.SetTextOnResolved)
				{
					ctrl.Text = pd.strInfo;
				}
				if (pd.RefreshOnResolved)
				{
					ctrl.Refresh();
				}
			}
		}

		public static void InvokePreview(PreviewAction action, PreviewCommandBucket bucket)
		{
			if (QConcurrent.Alive)
			{
				if (PreviewTip.fHidePending && action != PreviewAction.Hide)
				{
					QConcurrent.previewArgs = null;
					return;
				}
				if (PreviewTip.fBusy)
				{
					QConcurrent.previewArgs = Tuple.Create<PreviewAction, PreviewCommandBucket>(action, bucket);
					return;
				}
				QConcurrent.c.BeginInvoke(new Action<PreviewAction, PreviewCommandBucket>(QConcurrent.handlePreviewAction), new object[]
				{
					action,
					bucket
				});
			}
		}

		static void handlePreviewAction(PreviewAction action, PreviewCommandBucket bucket)
		{
			PreviewTip.InvokePreviewCommand(action, bucket);
			Tuple<PreviewAction, PreviewCommandBucket> tuple = QConcurrent.previewArgs;
			QConcurrent.previewArgs = null;
			if (tuple != null && (!PreviewTip.fHidePending || tuple.Item1 == PreviewAction.Hide))
			{
				QConcurrent.handlePreviewAction(tuple.Item1, tuple.Item2);
			}
		}

		[Conditional("DEBUG")]
		public static void DebugAync(string str, string category)
		{
			Task.Factory.StartNew(delegate()
			{
			}, CancellationToken.None, TaskCreationOptions.None, QConcurrent.StaTaskScheduler);
		}

		static SyncControl c;

		static StaTaskScheduler staTaskScheduler;

		static volatile Tuple<PreviewAction, PreviewCommandBucket> previewArgs;
	}
}
