using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using QTPlugin;

namespace QTTabBarLib
{
	sealed class PluginAssembly : IDisposable
	{
		public static PluginAssembly CreateFromPath(string path, bool fInit = true)
		{
			try
			{
				return new PluginAssembly(path, fInit);
			}
			catch (ReflectionTypeLoadException ex)
			{
				foreach (Exception ex2 in ex.LoaderExceptions)
				{
				}
			}
			catch (ThirdPartyPluginNotAllowedException)
			{
				throw;
			}
			catch (Exception)
			{
			}
			return null;
		}

		PluginAssembly(string path, bool fInit)
		{
			this.Path = path;
			this.Title = (this.Version = (this.Name = string.Empty));
			if (!File.Exists(path))
			{
				throw new FileNotFoundException(path);
			}
			byte[] array = File.ReadAllBytes(path);
			this.assembly = Assembly.Load(array);
			AssemblyName name = this.assembly.GetName();
			try
			{
				this.PublicKey = name.GetPublicKey();
			}
			catch
			{
			}
			this.Certificated = PluginManager.Certificate(this.PublicKey, array);
			if (!this.Certificated && !Config.Bool(Scts.AllowThirdPartyPlugin))
			{
				if (fInit)
				{
					if (PluginAssembly.FailureFiles == null)
					{
						PluginAssembly.FailureFiles = new List<string>();
					}
					PluginAssembly.FailureFiles.Add(path);
				}
				throw new ThirdPartyPluginNotAllowedException(path);
			}
			AssemblyTitleAttribute assemblyTitleAttribute = (AssemblyTitleAttribute)Attribute.GetCustomAttribute(this.assembly, typeof(AssemblyTitleAttribute));
			this.Title = (((assemblyTitleAttribute != null) ? assemblyTitleAttribute.Title : null) ?? string.Empty);
			this.Version = name.Version.ToString();
			string[] array2 = new string[5];
			array2[0] = this.Title;
			array2[1] = this.Version;
			array2[2] = "(";
			int num = 3;
			int i = path.GetHashCode();
			array2[num] = i.ToString("X");
			array2[4] = ")";
			this.Name = string.Concat(array2);
			foreach (Type type in this.assembly.GetTypes())
			{
				try
				{
					if (PluginAssembly.ValidateType(type))
					{
						PluginAttribute pluginAttribute = Attribute.GetCustomAttribute(type, PluginAssembly.T_PLUGINATTRIBUTE) as PluginAttribute;
						if (pluginAttribute != null)
						{
							string text = this.Name + "+" + type.FullName;
							PluginInformation pluginInformation = new PluginInformation(pluginAttribute, path, text, type.FullName, this.Version)
							{
								Certificated = this.Certificated
							};
							PluginAssembly.GetImageFromAssembly(this.assembly, type, pluginInformation);
							this.dicPluginInformations[text] = pluginInformation;
						}
					}
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}

		public Plugin Load(string pluginID)
		{
			if (!File.Exists(this.Path))
			{
				return null;
			}
			try
			{
				PluginInformation pluginInformation;
				if (this.dicPluginInformations.TryGetValue(pluginID, out pluginInformation))
				{
					IPluginClient pluginClient = this.assembly.CreateInstance(pluginInformation.TypeFullName) as IPluginClient;
					if (pluginClient != null)
					{
						Plugin result = new Plugin(pluginClient, pluginInformation);
						IBarButton barButton = pluginClient as IBarButton;
						if (barButton != null)
						{
							Image imageLarge = pluginInformation.ImageLarge;
							Image imageSmall = pluginInformation.ImageSmall;
							try
							{
								Image imageEnsureSize = barButton.GetImageEnsureSize(24);
								Image imageEnsureSize2 = barButton.GetImageEnsureSize(16);
								if (imageEnsureSize != null)
								{
									pluginInformation.ImageLarge = imageEnsureSize;
									if (imageLarge != null)
									{
										imageLarge.Dispose();
									}
								}
								if (imageEnsureSize2 != null)
								{
									pluginInformation.ImageSmall = imageEnsureSize2;
									if (imageSmall != null)
									{
										imageSmall.Dispose();
									}
								}
							}
							catch (Exception ex)
							{
								PluginManager.HandlePluginException(ex, IntPtr.Zero, pluginInformation.Name, "Getting image from pluging.");
								throw ex;
							}
						}
						return result;
					}
				}
			}
			catch (Exception)
			{
			}
			return null;
		}

		public void Uninstall()
		{
			try
			{
				foreach (Type type in this.assembly.GetTypes())
				{
					try
					{
						if (PluginAssembly.ValidateType(type))
						{
							MethodInfo method = type.GetMethod("Uninstall", BindingFlags.Static | BindingFlags.Public);
							if (method != null)
							{
								method.Invoke(null, null);
							}
						}
					}
					catch
					{
					}
				}
			}
			catch (Exception)
			{
			}
		}

		public void Dispose()
		{
			if (!this.disposed)
			{
				this.assembly = null;
				foreach (PluginInformation pluginInformation in this.dicPluginInformations.Values)
				{
					pluginInformation.Dispose();
				}
				this.dicPluginInformations.Clear();
				this.disposed = true;
			}
		}

		public bool TryGetPluginInformation(string pluginID, out PluginInformation info)
		{
			return this.dicPluginInformations.TryGetValue(pluginID, out info);
		}

		public List<PluginInformation> PluginInformations
		{
			get
			{
				return new List<PluginInformation>(this.dicPluginInformations.Values);
			}
		}

		public bool PluginInfosExist
		{
			get
			{
				return this.dicPluginInformations.Count > 0;
			}
		}

		public bool Certificated { get; set; }

		public byte[] PublicKey { get; set; }

		static void GetImageFromAssembly(Assembly asm, Type type, PluginInformation info)
		{
			try
			{
				Type type2 = asm.GetType(type.Namespace + ".Resource");
				if (type2 != null)
				{
					PropertyInfo property = type2.GetProperty(type.Name + "_large", BindingFlags.Static | BindingFlags.NonPublic);
					PropertyInfo property2 = type2.GetProperty(type.Name + "_small", BindingFlags.Static | BindingFlags.NonPublic);
					if (property != null)
					{
						info.ImageLarge = (Image)property.GetValue(null, null);
					}
					if (property2 != null)
					{
						info.ImageSmall = (Image)property2.GetValue(null, null);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		static bool ValidateType(Type t)
		{
			return t.IsClass && t.IsPublic && !t.IsAbstract && t.GetInterface(PluginAssembly.TYPENAME_PLUGINCLIENT) != null;
		}

		static IList<string> FailureFiles { get; set; }

		static readonly string TYPENAME_PLUGINCLIENT = typeof(IPluginClient).FullName;

		const string RESNAME = "Resource";

		const string IMGLARGE = "_large";

		const string IMGSMALL = "_small";

		static readonly Type T_PLUGINATTRIBUTE = typeof(PluginAttribute);

		Dictionary<string, PluginInformation> dicPluginInformations = new Dictionary<string, PluginInformation>();

		Assembly assembly;

		bool disposed;

		public string Path;

		public string Title;

		public string Version;

		public string Name;

		public bool Enabled;
	}
}
