using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using QTPlugin;
using QTPlugin.Interop;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class PluginManager
	{
		public PluginManager(ExplorerManager explorerManager)
		{
			this.pluginServer = new PluginServer(explorerManager, this);
		}

		public static void Initialize()
		{
			try
			{
				PluginManager.ClearStaticPluginInstances();
				PluginManager.lstPluginButtonsOrder.Clear();
				KeyboardShortcutManager.Clear(KeyboardShortcutType.Plugin);
				foreach (PluginAssembly pluginAssembly in PluginManager.dicPluginAssemblies.Values)
				{
					pluginAssembly.Dispose();
				}
				PluginManager.dicPluginAssemblies.Clear();
				using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar\\Plugins"))
				{
					if (registryKey != null)
					{
						string[] array = RegistryUtil.Deserialize<string>("ButtonOrder", registryKey);
						string[] array2 = RegistryUtil.Deserialize<string>("Enabled", registryKey);
						PluginKey[] array3 = RegistryUtil.Deserialize<PluginKey>("KeyboardShortcuts", registryKey);
						using (RegistryKey registryKey2 = registryKey.CreateSubKey("Paths"))
						{
							bool flag = array2 != null && array2.Length != 0;
							foreach (string name in registryKey2.GetValueNames())
							{
								string text = registryKey2.GetValue(name, string.Empty) as string;
								if (!string.IsNullOrEmpty(text))
								{
									PluginAssembly pluginAssembly2 = PluginAssembly.CreateFromPath(text, true);
									if (pluginAssembly2 != null && pluginAssembly2.PluginInfosExist)
									{
										if (flag)
										{
											foreach (PluginInformation pluginInformation in pluginAssembly2.PluginInformations)
											{
												if (Array.IndexOf<string>(array2, pluginInformation.PluginID) != -1)
												{
													pluginInformation.Enabled = true;
													pluginAssembly2.Enabled = true;
													if (pluginInformation.PluginType == PluginType.Static)
													{
														PluginManager.LoadStatics(pluginInformation, pluginAssembly2);
													}
												}
											}
										}
										PluginManager.dicPluginAssemblies[text] = pluginAssembly2;
									}
								}
							}
						}
						if (array != null && array.Length != 0)
						{
							foreach (string text2 in array)
							{
								using (Dictionary<string, PluginAssembly>.ValueCollection.Enumerator enumerator = PluginManager.dicPluginAssemblies.Values.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										PluginInformation pluginInformation2;
										if (enumerator.Current.TryGetPluginInformation(text2, out pluginInformation2))
										{
											if (pluginInformation2.Enabled)
											{
												PluginManager.lstPluginButtonsOrder.Add(text2);
												break;
											}
											break;
										}
									}
								}
							}
						}
						if (array3 != null)
						{
							foreach (PluginKey pluginKey in array3)
							{
								if (pluginKey.Keys != null)
								{
									for (int j = 0; j < pluginKey.Keys.Length; j++)
									{
										KeyboardShortcutManager.Register(new KeyboardShortcutItem(pluginKey.Keys[j], pluginKey.PluginID, j), false);
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "PluginManager.Initialize");
			}
		}

		public void LoadStartupPlugins()
		{
			foreach (PluginInformation pluginInformation in PluginManager.PluginInformations)
			{
				if (pluginInformation.Enabled)
				{
					if (pluginInformation.PluginType == PluginType.Background)
					{
						Plugin plugin = this.Load(pluginInformation, null);
						if (plugin == null)
						{
							pluginInformation.Enabled = false;
						}
						else
						{
							if (this.plgIFilter == null)
							{
								this.plgIFilter = (plugin.Instance as IFilter);
							}
							if (this.plgFilterCore == null)
							{
								this.plgFilterCore = (plugin.Instance as IFilterCore);
							}
						}
					}
					else if (pluginInformation.PluginType == PluginType.BackgroundMultiple && this.Load(pluginInformation, null) == null)
					{
						pluginInformation.Enabled = false;
					}
				}
			}
		}

		public void Close(bool fInteractive)
		{
			if (!this.fCloseCalled)
			{
				this.pluginServer.ClearEvents();
			}
			foreach (Plugin plugin in this.dicPluginInstances.Values)
			{
				if (plugin.PluginInformation != null && (fInteractive ^ plugin.PluginInformation.PluginType > PluginType.Interactive))
				{
					plugin.Close(EndCode.WindowClosed);
				}
			}
			if (!fInteractive)
			{
				this.dicPluginInstances.Clear();
				this.pluginServer.Close();
				this.pluginServer = null;
				this.plgIFilter = null;
				this.plgFilterCore = null;
			}
			this.fCloseCalled = true;
		}

		public static void HandlePluginException(Exception ex, IntPtr hwnd, string pluginID, string strCase)
		{
			ErrorDialog.Show(ErrorKind.PluginException, hwnd, string.Concat(new string[]
			{
				"Error : ",
				strCase,
				"\r\nPlugin : \"",
				pluginID,
				"\"\r\nErrorType : ",
				ex.ToString()
			}), "Plugin Error", null);
		}

		public static void OnKeyboardShortcutOverwritten(KeyboardShortcutItem ksi)
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Plugins", true, true))
			{
				PluginKey[] array = RegistryUtil.Deserialize<PluginKey>("KeyboardShortcuts", registryKey);
				if (array != null)
				{
					int i = 0;
					while (i < array.Length)
					{
						if (array[i].PluginID == ksi.PluginID)
						{
							if (array[i].Keys != null && array[i].Keys.Length > ksi.Index)
							{
								array[i].Keys[ksi.Index] = 0;
								RegistryUtil.Serialize<PluginKey>(array, "KeyboardShortcuts", registryKey);
								break;
							}
							break;
						}
						else
						{
							i++;
						}
					}
				}
			}
		}

		public string GetCodebaseFromInstance(IPluginClient instance)
		{
			Plugin plugin = this.dicPluginInstances.Values.FirstOrDefault((Plugin p) => p.Instance == instance);
			if (plugin == null)
			{
				return null;
			}
			return plugin.PluginInformation.Path;
		}

		public Plugin Load(PluginInformation pi, PluginAssembly pa)
		{
			try
			{
				Plugin plugin;
				if (this.dicPluginInstances.TryGetValue(pi.PluginID, out plugin))
				{
					return plugin;
				}
				if (pa == null && !PluginManager.dicPluginAssemblies.TryGetValue(pi.Path, out pa))
				{
					return null;
				}
				plugin = pa.Load(pi.PluginID);
				if (plugin != null)
				{
					this.dicPluginInstances[pi.PluginID] = plugin;
					string[] array;
					if (this.pluginServer.OpenPlugin(plugin.Instance, out array) && array != null && array.Length != 0)
					{
						pi.ShortcutKeyActions = array;
					}
				}
				return plugin;
			}
			catch (Exception ex)
			{
				PluginManager.HandlePluginException(ex, IntPtr.Zero, pi.Name, "Loading plugin.");
			}
			return null;
		}

		static void LoadStatics(PluginInformation pi, PluginAssembly pa)
		{
			if (!PluginManager.dicStaticPluginInstances.ContainsKey(pi.PluginID))
			{
				Plugin plugin = pa.Load(pi.PluginID);
				if (plugin != null && plugin.Instance != null)
				{
					PluginManager.dicStaticPluginInstances[pi.PluginID] = plugin;
					IEncodingDetector encodingDetector = plugin.Instance as IEncodingDetector;
					if (encodingDetector != null)
					{
						if (PluginManager.EncodingDetectorInstance != null)
						{
							return;
						}
						try
						{
							encodingDetector.Open(null, null);
							PluginManager.EncodingDetectorInstance = encodingDetector;
							return;
						}
						catch (Exception ex)
						{
							PluginManager.HandlePluginException(ex, IntPtr.Zero, pi.Name, "Loading static plugin.");
							return;
						}
					}
					IFilter filter = plugin.Instance as IFilter;
					if (filter != null)
					{
						if (PluginManager.FilterInstance != null)
						{
							return;
						}
						try
						{
							filter.Open(null, null);
							PluginManager.FilterInstance = filter;
							return;
						}
						catch (Exception ex2)
						{
							PluginManager.HandlePluginException(ex2, IntPtr.Zero, pi.Name, "Loading static plugin, filter.");
							return;
						}
					}
					IFilterCore filterCore = plugin.Instance as IFilterCore;
					if (filterCore != null)
					{
						if (PluginManager.FilterCoreInstance != null)
						{
							return;
						}
						try
						{
							filterCore.Open(null, null);
							PluginManager.FilterCoreInstance = filterCore;
							return;
						}
						catch (Exception ex3)
						{
							PluginManager.HandlePluginException(ex3, IntPtr.Zero, pi.Name, "Loading static plugin, filterCore.");
							return;
						}
					}
					try
					{
						plugin.Instance.Open(null, null);
					}
					catch (Exception ex4)
					{
						PluginManager.HandlePluginException(ex4, IntPtr.Zero, pi.Name, "Loading static plugin.");
					}
				}
			}
		}

		public static void RefreshProcess(bool fPrimaryProcess)
		{
			PluginManager.ClearStaticPluginInstances();
			PluginManager.lstPluginButtonsOrder.Clear();
			KeyboardShortcutManager.Clear(KeyboardShortcutType.Plugin);
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar\\Plugins"))
			{
				if (registryKey != null)
				{
					string[] array = RegistryUtil.Deserialize<string>("ButtonOrder", registryKey);
					string[] enabled = RegistryUtil.Deserialize<string>("Enabled", registryKey);
					PluginKey[] array2 = RegistryUtil.Deserialize<PluginKey>("KeyboardShortcuts", registryKey);
					bool flag = enabled != null && enabled.Length != 0;
					List<string> lstPathAlive = new List<string>();
					List<string> lstPathToBeCreated = new List<string>();
					List<PluginAssembly> list = new List<PluginAssembly>();
					using (RegistryKey registryKey2 = registryKey.CreateSubKey("Paths"))
					{
						foreach (string name in registryKey2.GetValueNames())
						{
							string text = registryKey2.GetValue(name, string.Empty) as string;
							if (!string.IsNullOrEmpty(text))
							{
								lstPathAlive.Add(text);
							}
						}
					}
					foreach (PluginAssembly pluginAssembly in PluginManager.dicPluginAssemblies.Values)
					{
						if (!lstPathAlive.Contains(pluginAssembly.Path))
						{
							list.Add(pluginAssembly);
						}
					}
					foreach (string text2 in lstPathAlive)
					{
						if (!PluginManager.dicPluginAssemblies.ContainsKey(text2))
						{
							lstPathToBeCreated.Add(text2);
						}
					}
					bool fPrimaryThread = true;
					IList<ExplorerManager> explorerManagerInstances = InstanceManager.ExplorerManagerInstances;
					using (IEnumerator<ExplorerManager> enumerator3 = explorerManagerInstances.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							ExplorerManager em = enumerator3.Current;
							if (em != null && !em.IsClosing && !em.IsDisposed)
							{
								em.Invoke(new Action(delegate
								{
									em.PluginManager.ClearFilterEngines();
									foreach (PluginAssembly pluginAssembly5 in PluginManager.dicPluginAssemblies.Values)
									{
										if (lstPathAlive.Contains(pluginAssembly5.Path, StringComparer.CurrentCultureIgnoreCase))
										{
											bool fAssemblyEnabled = false;
											foreach (PluginInformation pluginInformation3 in pluginAssembly5.PluginInformations)
											{
												if (enabled.Contains(pluginInformation3.PluginID))
												{
													fAssemblyEnabled = true;
													PluginManager.LoadPluginsOnRefresh(em, pluginAssembly5, pluginInformation3, fPrimaryThread);
												}
												else
												{
													pluginInformation3.Enabled = false;
													if (pluginInformation3.PluginType == PluginType.Static)
													{
														if (fPrimaryThread)
														{
															PluginManager.UnloadStaticPluginInstance(pluginInformation3.PluginID);
														}
													}
													else
													{
														em.PluginManager.UnloadPluginInstance(pluginInformation3.PluginID, EndCode.Unloaded);
													}
												}
											}
											pluginAssembly5.Enabled = fAssemblyEnabled;
										}
										else
										{
											em.PluginManager.UnloadPluginInstancesFromPluginAssembly(pluginAssembly5, fPrimaryThread);
										}
									}
								}), null);
								fPrimaryThread = false;
							}
						}
					}
					foreach (PluginAssembly pluginAssembly2 in list)
					{
						PluginManager.dicPluginAssemblies.Remove(pluginAssembly2.Path);
						pluginAssembly2.Uninstall();
						pluginAssembly2.Dispose();
					}
					if (PluginManager.dicPluginAssemblies.Count == 0)
					{
						PluginManager.dicPluginAssemblies.Clear();
					}
					foreach (string text3 in lstPathToBeCreated)
					{
						try
						{
							PluginAssembly pluginAssembly3 = PluginAssembly.CreateFromPath(text3, false);
							if (pluginAssembly3 != null && pluginAssembly3.PluginInfosExist)
							{
								PluginManager.dicPluginAssemblies[text3] = pluginAssembly3;
							}
						}
						catch (ThirdPartyPluginNotAllowedException ex)
						{
							if (fPrimaryProcess)
							{
								ErrorDialog.Show(ErrorKind.PluginException, ex);
							}
						}
					}
					if (flag)
					{
						fPrimaryThread = true;
						using (IEnumerator<ExplorerManager> enumerator3 = explorerManagerInstances.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								ExplorerManager em = enumerator3.Current;
								if (em != null && !em.IsClosing && !em.IsDisposed)
								{
									em.Invoke(new Action(delegate
									{
										foreach (string key in lstPathToBeCreated)
										{
											PluginAssembly pluginAssembly5;
											if (PluginManager.dicPluginAssemblies.TryGetValue(key, out pluginAssembly5) && pluginAssembly5.PluginInfosExist)
											{
												foreach (PluginInformation pluginInformation3 in pluginAssembly5.PluginInformations)
												{
													if (enabled.Contains(pluginInformation3.PluginID))
													{
														pluginAssembly5.Enabled = true;
														PluginManager.LoadPluginsOnRefresh(em, pluginAssembly5, pluginInformation3, fPrimaryThread);
													}
												}
											}
										}
									}), null);
									fPrimaryThread = false;
								}
							}
						}
					}
					if (explorerManagerInstances.Count == 0)
					{
						foreach (PluginAssembly pluginAssembly4 in PluginManager.dicPluginAssemblies.Values)
						{
							bool flag2 = false;
							foreach (PluginInformation pluginInformation in pluginAssembly4.PluginInformations)
							{
								pluginInformation.Enabled = enabled.Contains(pluginInformation.PluginID);
								flag2 |= pluginInformation.Enabled;
							}
							pluginAssembly4.Enabled = flag2;
						}
					}
					if (array != null)
					{
						foreach (string text4 in array)
						{
							using (Dictionary<string, PluginAssembly>.ValueCollection.Enumerator enumerator = PluginManager.dicPluginAssemblies.Values.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									PluginInformation pluginInformation2;
									if (enumerator.Current.TryGetPluginInformation(text4, out pluginInformation2))
									{
										if (pluginInformation2.Enabled)
										{
											PluginManager.lstPluginButtonsOrder.Add(text4);
											break;
										}
										break;
									}
								}
							}
						}
						registryKey.DeleteValue("ButtonOrder", false);
					}
					if (array2 != null && array2.Length != 0)
					{
						foreach (PluginKey pluginKey in array2)
						{
							if (pluginKey.Keys != null)
							{
								for (int j = 0; j < pluginKey.Keys.Length; j++)
								{
									KeyboardShortcutManager.Register(new KeyboardShortcutItem(pluginKey.Keys[j], pluginKey.PluginID, j), false);
								}
							}
						}
					}
				}
			}
			if (fPrimaryProcess)
			{
				InstanceManager.SyncProcesses(32771, IntPtr.Zero, IntPtr.Zero, true);
			}
		}

		static void LoadPluginsOnRefresh(ExplorerManager em, PluginAssembly pa, PluginInformation pi, bool fPrimary)
		{
			pi.Enabled = true;
			if (pi.PluginType == PluginType.Background)
			{
				Plugin plugin;
				if (!em.PluginManager.TryGetPlugin(pi.PluginID, out plugin))
				{
					plugin = em.PluginManager.Load(pi, pa);
				}
				if (plugin == null)
				{
					pi.Enabled = false;
					return;
				}
				if (em.PluginManager.plgIFilter == null)
				{
					em.PluginManager.plgIFilter = (plugin.Instance as IFilter);
				}
				if (em.PluginManager.plgFilterCore == null)
				{
					em.PluginManager.plgFilterCore = (plugin.Instance as IFilterCore);
					return;
				}
			}
			else if (pi.PluginType == PluginType.BackgroundMultiple)
			{
				Plugin plugin2;
				if (!em.PluginManager.TryGetPlugin(pi.PluginID, out plugin2))
				{
					plugin2 = em.PluginManager.Load(pi, pa);
				}
				if (plugin2 == null)
				{
					pi.Enabled = false;
					return;
				}
			}
			else if (pi.PluginType == PluginType.Static && fPrimary)
			{
				Plugin plugin3;
				if (!PluginManager.dicStaticPluginInstances.TryGetValue(pi.PluginID, out plugin3))
				{
					PluginManager.LoadStatics(pi, pa);
					return;
				}
				if (PluginManager.EncodingDetectorInstance == null)
				{
					PluginManager.EncodingDetectorInstance = (plugin3.Instance as IEncodingDetector);
				}
				if (PluginManager.FilterInstance == null)
				{
					PluginManager.FilterInstance = (plugin3.Instance as IFilter);
				}
				if (PluginManager.FilterCoreInstance == null)
				{
					PluginManager.FilterCoreInstance = (plugin3.Instance as IFilterCore);
				}
			}
		}

		public void UnloadPluginInstancesFromPluginAssembly(PluginAssembly pa, bool fPrimary)
		{
			foreach (PluginInformation pluginInformation in pa.PluginInformations)
			{
				if (pluginInformation.PluginType == PluginType.Static)
				{
					if (fPrimary)
					{
						PluginManager.UnloadStaticPluginInstance(pluginInformation.PluginID);
					}
				}
				else
				{
					this.UnloadPluginInstance(pluginInformation.PluginID, EndCode.Removed);
				}
			}
		}

		public void UnloadPluginInstance(string pluginID, EndCode code)
		{
			this.dicRegisteredMenu_Sys.Remove(pluginID);
			this.dicRegisteredMenu_Tab.Remove(pluginID);
			Plugin plugin;
			if (this.dicPluginInstances.TryGetValue(pluginID, out plugin))
			{
				this.pluginServer.RemoveEvents(plugin.Instance);
				this.dicPluginInstances.Remove(pluginID);
				plugin.Close(code);
			}
		}

		public static void UnloadStaticPluginInstance(string pluginID)
		{
			Plugin plugin;
			if (PluginManager.dicStaticPluginInstances.TryGetValue(pluginID, out plugin))
			{
				plugin.Close(EndCode.Removed);
				PluginManager.dicStaticPluginInstances.Remove(pluginID);
			}
		}

		public void ClearBackgroundMultiples()
		{
			this.dicMultiplePluginCounter.Clear();
		}

		public void ClearBackgroundMultipleOrders()
		{
			this.dicMultiplePluginOrders.Clear();
		}

		public static void ClearStaticPluginInstances()
		{
			PluginManager.EncodingDetectorInstance = null;
			PluginManager.FilterInstance = null;
			PluginManager.FilterCoreInstance = null;
		}

		public void ClearFilterEngines()
		{
			this.plgIFilter = null;
			this.plgFilterCore = null;
		}

		public int IncrementBackgroundMultiple(PluginInformation pi)
		{
			int num;
			if (this.dicMultiplePluginCounter.TryGetValue(pi.PluginID, out num))
			{
				this.dicMultiplePluginCounter[pi.PluginID] = num + 1;
				return num + 1;
			}
			this.dicMultiplePluginCounter[pi.PluginID] = 0;
			return 0;
		}

		public bool TryGetMultipleOrder(string pluginID, out List<int> order)
		{
			return this.dicMultiplePluginOrders.TryGetValue(pluginID, out order);
		}

		public bool TryGetPlugin(string pluginID, out Plugin plugin)
		{
			return this.dicPluginInstances.TryGetValue(pluginID, out plugin);
		}

		public static bool TryGetStaticPlugin(string pluginID, out Plugin plgin)
		{
			return PluginManager.dicStaticPluginInstances.TryGetValue(pluginID, out plgin);
		}

		public static IEnumerable<PluginInformation> PluginInformations
		{
			get
			{
				foreach (PluginAssembly pluginAssembly in PluginManager.dicPluginAssemblies.Values)
				{
					foreach (PluginInformation pluginInformation in pluginAssembly.PluginInformations)
					{
						yield return pluginInformation;
					}
					List<PluginInformation>.Enumerator enumerator2 = default(List<PluginInformation>.Enumerator);
				}
				Dictionary<string, PluginAssembly>.ValueCollection.Enumerator enumerator = default(Dictionary<string, PluginAssembly>.ValueCollection.Enumerator);
				yield break;
				yield break;
			}
		}

		public static bool TryGetPluginInformation(string pluginID, out PluginInformation info)
		{
			info = null;
			using (Dictionary<string, PluginAssembly>.ValueCollection.Enumerator enumerator = PluginManager.dicPluginAssemblies.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.TryGetPluginInformation(pluginID, out info))
					{
						return true;
					}
				}
			}
			return false;
		}

		public static List<PluginAssembly> PluginAssemblies
		{
			get
			{
				return new List<PluginAssembly>(PluginManager.dicPluginAssemblies.Values);
			}
		}

		public List<Plugin> Plugins
		{
			get
			{
				return new List<Plugin>(this.dicPluginInstances.Values);
			}
		}

		public bool PluginInstantialized(string pluginID)
		{
			return this.dicPluginInstances.ContainsKey(pluginID);
		}

		public static List<string> ActivatedButtonsOrder
		{
			get
			{
				return PluginManager.lstPluginButtonsOrder;
			}
		}

		public bool IFilterCoreAvailable
		{
			get
			{
				return this.plgFilterCore != null;
			}
		}

		public static IEncodingDetector IEncodingDetector
		{
			get
			{
				return PluginManager.EncodingDetectorInstance;
			}
		}

		public void FireEvent(PluginEventInfo info)
		{
			try
			{
				switch (info.PluginEvents)
				{
				case PluginEvents.TabChanged:
					this.pluginServer.OnTabChanged(info);
					break;
				case PluginEvents.TabAdded:
					this.pluginServer.OnTabAdded(info);
					break;
				case PluginEvents.TabRemoved:
					this.pluginServer.OnTabRemoved(info);
					break;
				case PluginEvents.NavigationComplete:
					this.pluginServer.OnNavigationComplete(info);
					break;
				case PluginEvents.SettingsChanged:
					this.pluginServer.OnSettingsChanged(info.Index);
					break;
				case PluginEvents.SelectionChanged:
					this.pluginServer.OnSelectionChanged(info);
					break;
				case PluginEvents.ExplorerStateChanged:
					this.pluginServer.OnExplorerStateChanged(info.ExplorerWindowActions);
					break;
				case PluginEvents.MouseEnter:
					this.pluginServer.OnMouseEnter(info);
					break;
				case PluginEvents.PointedTabChanged:
					this.pluginServer.OnPointedTabChanged(info);
					break;
				case PluginEvents.MouseLeave:
					this.pluginServer.OnMouseLeave(info);
					break;
				case PluginEvents.MenuRendererChanged:
					this.pluginServer.OnMenuRendererChanged();
					break;
				case PluginEvents.ShortcutKeyPressed:
					this.pluginServer.OnShortcutKeyPressed(info);
					break;
				case PluginEvents.ButtonItemAddedToBar:
					this.pluginServer.OnButtonItemAddedToBar(info);
					break;
				case PluginEvents.ActiveViewChanged:
					this.pluginServer.OnActiveViewChanged(info);
					break;
				}
			}
			catch (Exception)
			{
			}
		}

		public void RegisterMenu(IPluginClient pluginClient, MenuType menuType, string menuText, bool fRegister)
		{
			foreach (Plugin plugin in this.dicPluginInstances.Values)
			{
				if (plugin.Instance == pluginClient)
				{
					menuText = PathString.MakeMenuEllipsis(menuText);
					if (fRegister)
					{
						if ((menuType & MenuType.Bar) == MenuType.Bar)
						{
							if (!this.dicRegisteredMenu_Sys.ContainsKey(plugin.PluginInformation.PluginID))
							{
								this.dicRegisteredMenu_Sys[plugin.PluginInformation.PluginID] = new List<string>();
							}
							this.dicRegisteredMenu_Sys[plugin.PluginInformation.PluginID].Add(menuText);
						}
						if ((menuType & MenuType.Tab) == MenuType.Tab)
						{
							if (!this.dicRegisteredMenu_Tab.ContainsKey(plugin.PluginInformation.PluginID))
							{
								this.dicRegisteredMenu_Tab[plugin.PluginInformation.PluginID] = new List<string>();
							}
							this.dicRegisteredMenu_Tab[plugin.PluginInformation.PluginID].Add(menuText);
							break;
						}
						break;
					}
					else
					{
						if ((menuType & MenuType.Bar) == MenuType.Bar)
						{
							this.dicRegisteredMenu_Sys.Remove(plugin.PluginInformation.PluginID);
						}
						if ((menuType & MenuType.Tab) == MenuType.Tab)
						{
							this.dicRegisteredMenu_Tab.Remove(plugin.PluginInformation.PluginID);
							break;
						}
						break;
					}
				}
			}
		}

		public bool IFilterQueryRegex(string strQuery, out Regex re)
		{
			try
			{
				if (PluginManager.FilterInstance != null)
				{
					return PluginManager.FilterInstance.QueryRegex(strQuery, out re);
				}
				if (this.plgIFilter != null)
				{
					return this.plgIFilter.QueryRegex(strQuery, out re);
				}
			}
			catch
			{
			}
			re = null;
			return false;
		}

		public bool IFilterCoreIsMatch(QTTabBarLib.Interop.IShellFolder shellFolder, IntPtr pIDLChild, Regex reQurey)
		{
			try
			{
				if (PluginManager.FilterCoreInstance != null)
				{
					return PluginManager.FilterCoreInstance.IsMatch((QTPlugin.Interop.IShellFolder)shellFolder, pIDLChild, reQurey);
				}
				if (this.plgFilterCore != null)
				{
					return this.plgFilterCore.IsMatch((QTPlugin.Interop.IShellFolder)shellFolder, pIDLChild, reQurey);
				}
			}
			catch
			{
			}
			return false;
		}

		public static bool Certificate(byte[] publicKey, byte[] bin)
		{
			return PluginManager.ArePublicKeysIdentical(PluginManager.PublicKey, publicKey) || PluginManager.OldPluginHashes.Contains(QHash.GetForBytes(bin, HashAlgorithms.MD5));
		}

		static bool ArePublicKeysIdentical(byte[] pk1, byte[] pk2)
		{
			return pk2 != null && pk1 != null && pk1.SequenceEqual(pk2);
		}

		public static byte[] PublicKey
		{
			get
			{
				return new byte[]
				{
					0,
					36,
					0,
					0,
					4,
					128,
					0,
					0,
					148,
					0,
					0,
					0,
					6,
					2,
					0,
					0,
					0,
					36,
					0,
					0,
					82,
					83,
					65,
					49,
					0,
					4,
					0,
					0,
					1,
					0,
					1,
					0,
					53,
					208,
					62,
					32,
					145,
					1,
					87,
					53,
					48,
					173,
					159,
					214,
					38,
					242,
					253,
					80,
					byte.MaxValue,
					186,
					1,
					230,
					105,
					188,
					231,
					29,
					213,
					11,
					83,
					71,
					218,
					31,
					195,
					168,
					191,
					120,
					88,
					223,
					224,
					118,
					114,
					225,
					210,
					139,
					118,
					187,
					180,
					21,
					218,
					128,
					220,
					89,
					254,
					249,
					116,
					15,
					146,
					225,
					173,
					83,
					11,
					132,
					190,
					125,
					6,
					25,
					90,
					221,
					37,
					46,
					199,
					252,
					17,
					57,
					156,
					77,
					48,
					76,
					190,
					234,
					131,
					177,
					59,
					219,
					189,
					43,
					6,
					238,
					19,
					211,
					183,
					163,
					174,
					235,
					131,
					99,
					155,
					123,
					162,
					26,
					156,
					125,
					140,
					61,
					218,
					104,
					187,
					227,
					44,
					241,
					191,
					201,
					5,
					209,
					149,
					20,
					147,
					84,
					20,
					87,
					244,
					20,
					194,
					116,
					13,
					208,
					91,
					144,
					91,
					176
				};
			}
		}

		public static string[] OldPluginHashes
		{
			get
			{
				return new string[]
				{
					"423E87DD092DEDC2AE76C0700898EBA5",
					"AB746BC8AD02A82CBAB285A2F2810DB6",
					"B9971F13F4AB9C59E2FEEDDC88A287F1",
					"12E6BAD45028C70C8FA020C2CD869F28",
					"9BEF6C5774EF5C4566D71A64B1F19037",
					"FBC08D55C0682982DD0C9A75C4258582",
					"ACB43FA37F7B488A2D53C21AB812A863",
					"6B77E8E21FA1161421929FF8B0987E0A",
					"629CBFF5EE21C495F8550FF3D8FF9DC4"
				};
			}
		}

		[Conditional("DEBUG")]
		public void Debug()
		{
		}

		PluginServer pluginServer;

		bool fCloseCalled;

		static Dictionary<string, PluginAssembly> dicPluginAssemblies = new Dictionary<string, PluginAssembly>();

		Dictionary<string, Plugin> dicPluginInstances = new Dictionary<string, Plugin>();

		static List<string> lstPluginButtonsOrder = new List<string>();

		Dictionary<string, int> dicMultiplePluginCounter = new Dictionary<string, int>();

		Dictionary<string, List<int>> dicMultiplePluginOrders = new Dictionary<string, List<int>>();

		static Dictionary<string, Plugin> dicStaticPluginInstances = new Dictionary<string, Plugin>();

		public Dictionary<string, List<string>> dicRegisteredMenu_Sys = new Dictionary<string, List<string>>();

		public Dictionary<string, List<string>> dicRegisteredMenu_Tab = new Dictionary<string, List<string>>();

		static IEncodingDetector EncodingDetectorInstance;

		IFilter plgIFilter;

		IFilterCore plgFilterCore;

		public static IFilter FilterInstance;

		public static IFilterCore FilterCoreInstance;
	}
}
