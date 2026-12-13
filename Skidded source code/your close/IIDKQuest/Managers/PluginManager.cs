// Ported from JupiterX 3.1.0 | Managers/PluginManager.cs

using IIDKQuest.Classes;
using IIDKQuest.Menu;
using IIDKQuest.Notifications;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace IIDKQuest.Managers
{
    public class PluginManager
    {
        public class Plugin
        {
            public string FileName;
            public bool Enabled;
            public string Name;
            public string Description;
            public Assembly Assembly;
            public List<MelonLoader.MelonMod> Instances = new List<MelonLoader.MelonMod>();
        }
        public interface IMenuExtension
        {
            ButtonInfo[] GetButtons();
        }
        public static readonly List<Plugin> Plugins = new List<Plugin>();
        private static string PluginsPath => Path.Combine(Application.persistentDataPath, "Bread", "Plugins");
        public static void ReloadPlugins()
        {
            NotificationManager.SendNotification("Reloading plugins...", 500);
            try
            {
                LoadPlugins();
                UnityEngine.Debug.Log("Reloaded plugins.");
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError("Reload failed: " + e);
            }
            Buttons.CurrentCategoryName = "Main";
        }
        public static void EnterPluginSettings()
        {
            LoadPlugins();
            Buttons.CurrentCategoryName = "Plugin Settings";
        }
        public static void LoadPlugins()
        {
            if (!Directory.Exists(PluginsPath))
                Directory.CreateDirectory(PluginsPath);
            foreach (var p in Plugins)
            {
                foreach (var mod in p.Instances)
                {
                    try { mod.GetType().GetMethod("OnUnload")?.Invoke(mod, null); } catch { }
                }
                p.Instances.Clear();
            }
            Plugins.Clear();
            int category = Buttons.GetCategory("Plugin Settings");
            Buttons.buttons[category] = new ButtonInfo[]
            {
                new ButtonInfo
                {
                    buttonText = "Exit Plugin Settings",
                    method = () => Buttons.CurrentCategoryName = "Settings",
                    isTogglable = false,
                    toolTip = "Return to settings"
                }
            };
            string[] files = Directory.GetFiles(PluginsPath, "*.dll");
            foreach (string file in files)
            {
                try
                {
                    Assembly assembly = Assembly.Load(File.ReadAllBytes(file));
                    var modTypes = assembly.GetTypes().Where(t => typeof(MelonLoader.MelonMod).IsAssignableFrom(t) && !t.IsAbstract);
                    Plugin plugin = new Plugin()
                    {
                        FileName = Path.GetFileName(file),
                        Assembly = assembly,
                        Enabled = true
                    };
                    foreach (var type in modTypes)
                    {
                        MelonLoader.MelonMod mod = (MelonLoader.MelonMod)Activator.CreateInstance(type);

                        mod.OnInitializeMelon();
                        plugin.Instances.Add(mod);

                        var attr = type.Assembly.GetCustomAttribute<MelonLoader.MelonInfoAttribute>();
                        plugin.Name = attr?.Name ?? type.Name;
                        plugin.Description = attr?.Author ?? "No description";
                        if (mod is IMenuExtension ext)
                        {
                            foreach (var btn in ext.GetButtons())
                                Buttons.AddButton(category, btn);
                        }
                    }
                    Plugins.Add(plugin);
                }
                catch (Exception e)
                {
                    UnityEngine.Debug.LogError($"Failed loading {file}: {e}");
                }
            }
            foreach (var plugin in Plugins)
            {
                Buttons.AddButton(category, new ButtonInfo
                {
                    buttonText = plugin.FileName,
                    overlapText = GetStatus(plugin),
                    method = () => TogglePlugin(plugin),
                    isTogglable = false,
                    toolTip = plugin.Description
                });
            }
            Buttons.AddButton(category, new ButtonInfo
            {
                buttonText = "Reload Plugins",
                method = ReloadPlugins,
                isTogglable = false,
                toolTip = "Reload all plugins"
            });
        }
        private static string GetStatus(Plugin p)
        {
            return (p.Enabled ? "<color=grey>[</color><color=cyan>ON</color><color=grey>]</color> " : "<color=grey>[</color><color=red>OFF</color><color=grey>]</color> ") + p.Name;
        }
        public static void TogglePlugin(Plugin plugin)
        {
            plugin.Enabled = !plugin.Enabled;
            foreach (var mod in plugin.Instances)
            {
                try
                {
                    if (plugin.Enabled)
                        mod.OnInitializeMelon();
                    else
                        mod.GetType().GetMethod("OnUnload")?.Invoke(mod, null);
                }
                catch (Exception e)
                {
                    UnityEngine.Debug.LogError("Toggle error: " + e);
                }
            }
            var btn = Main.GetIndex(plugin.FileName);
            if (btn != null)
                btn.overlapText = GetStatus(plugin);
        }
        public static void ExecuteUpdate()
        {
            foreach (var plugin in Plugins.Where(p => p.Enabled))
            {
                foreach (var mod in plugin.Instances)
                {
                    try { mod.OnUpdate(); } catch { }
                }
            }
        }
        public static void ExecuteOnGUI()
        {
            foreach (var plugin in Plugins.Where(p => p.Enabled))
            {
                foreach (var mod in plugin.Instances)
                {
                    try { mod.OnGUI(); } catch { }
                }
            }
        }
    }
}
