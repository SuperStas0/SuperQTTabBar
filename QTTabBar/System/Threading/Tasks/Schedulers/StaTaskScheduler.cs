using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace System.Threading.Tasks.Schedulers
{
	sealed class StaTaskScheduler : TaskScheduler, IDisposable
	{
		public StaTaskScheduler(int numberOfThreads)
		{
			if (numberOfThreads < 1)
			{
				throw new ArgumentOutOfRangeException("concurrencyLevel");
			}
			this._tasks = new BlockingCollection<Task>();
			this._threads = Enumerable.Range(0, numberOfThreads).Select(delegate(int i)
			{
				Thread thread = new Thread(delegate()
				{
					foreach (Task task in this._tasks.GetConsumingEnumerable())
					{
						base.TryExecuteTask(task);
					}
				});
				thread.IsBackground = true;
				thread.SetApartmentState(ApartmentState.STA);
				return thread;
			}).ToList<Thread>();
			this._threads.ForEach(delegate(Thread t)
			{
				t.Start();
			});
		}

		protected override void QueueTask(Task task)
		{
			this._tasks.Add(task);
		}

		protected override IEnumerable<Task> GetScheduledTasks()
		{
			return this._tasks.ToArray();
		}

		protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
		{
			return Thread.CurrentThread.GetApartmentState() == ApartmentState.STA && base.TryExecuteTask(task);
		}

		public override int MaximumConcurrencyLevel
		{
			get
			{
				return this._threads.Count;
			}
		}

		public void Dispose()
		{
			if (this._tasks != null)
			{
				this._tasks.CompleteAdding();
				foreach (Thread thread in this._threads)
				{
					thread.Join();
				}
				this._tasks.Dispose();
				this._tasks = null;
			}
		}

		public static StaTaskScheduler One
		{
			get
			{
				if (StaTaskScheduler.instance == null)
				{
					StaTaskScheduler.instance = new StaTaskScheduler(1);
				}
				return StaTaskScheduler.instance;
			}
		}

		BlockingCollection<Task> _tasks;

		readonly List<Thread> _threads;

		static StaTaskScheduler instance;
	}
}
