using System;
using System.Drawing;
using QTPlugin;

namespace QTTabBarLib
{
	sealed class PluginInformation : IDisposable
	{
		public int Index { get; set; }

		public PluginInformation(PluginAttribute pluginAttributes, string path, string pluginID, string typeFullName, string assemblyVersion)
		{
			this.pluginAttributes = pluginAttributes;
			this.path = path;
			this.pluginID = pluginID;
			this.typeFullName = typeFullName;
			this.assemblyVersion = assemblyVersion;
		}

		public void Dispose()
		{
			if (!this.disposed)
			{
				if (this.ImageLarge != null)
				{
					this.ImageLarge.Dispose();
					this.ImageLarge = null;
				}
				if (this.ImageSmall != null)
				{
					this.ImageSmall.Dispose();
					this.ImageSmall = null;
				}
				this.disposed = true;
			}
		}

		public PluginInformation Clone(int index)
		{
			PluginInformation pluginInformation = new PluginInformation(this.pluginAttributes, this.path, this.pluginID, this.typeFullName, this.assemblyVersion);
			try
			{
				if (this.ImageLarge != null)
				{
					pluginInformation.ImageLarge = (Image)this.ImageLarge.Clone();
				}
				if (this.ImageSmall != null)
				{
					pluginInformation.ImageSmall = (Image)this.ImageSmall.Clone();
				}
			}
			catch (Exception)
			{
			}
			pluginInformation.Index = index;
			return pluginInformation;
		}

		public string PluginID
		{
			get
			{
				return this.pluginID;
			}
		}

		public string Path
		{
			get
			{
				return this.path;
			}
		}

		public string TypeFullName
		{
			get
			{
				return this.typeFullName;
			}
		}

		public bool Enabled
		{
			get
			{
				return this.fEnabled;
			}
			set
			{
				this.fEnabled = value;
			}
		}

		public string Author
		{
			get
			{
				return this.pluginAttributes.Author;
			}
		}

		public string Name
		{
			get
			{
				return this.pluginAttributes.Name;
			}
		}

		public string Version
		{
			get
			{
				if (string.IsNullOrWhiteSpace(this.pluginAttributes.Version))
				{
					return this.assemblyVersion;
				}
				return this.pluginAttributes.Version;
			}
		}

		public string Description
		{
			get
			{
				return this.pluginAttributes.Description;
			}
		}

		public PluginType PluginType
		{
			get
			{
				return this.pluginAttributes.PluginType;
			}
		}

		public string SupportURL
		{
			get
			{
				return this.pluginAttributes.SupportURL;
			}
		}

		public DateTime LastUpdate
		{
			get
			{
				return this.pluginAttributes.LastUpdate;
			}
		}

		public Image GetImage(int preferredSize)
		{
			if (preferredSize > 16 && this.ImageLarge != null)
			{
				return this.ImageLarge;
			}
			return this.ImageSmall;
		}

		public PluginOptions Options
		{
			get
			{
				return this.pluginAttributes.Options;
			}
		}

		public bool Certificated { get; set; }

		PluginAttribute pluginAttributes;

		string path;

		string pluginID;

		string typeFullName;

		string assemblyVersion;

		bool fEnabled;

		bool disposed;

		public string[] ShortcutKeyActions;

		public Image ImageLarge;

		public Image ImageSmall;
	}
}
