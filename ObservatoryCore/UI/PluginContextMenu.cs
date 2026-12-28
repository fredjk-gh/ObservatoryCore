using System.IO;
using Eto.Forms;
using Observatory.Framework.Interfaces;
using Observatory.PluginManagement;

namespace Observatory.UI
{
    internal class PluginContextMenu : ContextMenu
    {
        public PluginContextMenu(IObservatoryPlugin plugin, TabPage tabPage)
        {
            ButtonMenuItem settings = new() { Text = $"{plugin.ShortName} Settings" };
            settings.Click += (_, _) =>
            {
                FormsManager.OpenSettingsForm(plugin);
            };

            ButtonMenuItem about = new() { Text = $"About {plugin.ShortName}" };
            about.Click += (_, _) => {
                FormsManager.OpenAboutForm(plugin.AboutInfo);
            };

            ButtonMenuItem folder = new() { Text = $"Open {plugin.ShortName} Data Folder" };
            folder.Click += (_, _) =>
            {
                var storageDir = PluginManager.GetInstance.Core.GetStorageFolderForPlugin(plugin);
                if (!string.IsNullOrWhiteSpace(storageDir) && Directory.Exists(storageDir))
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = storageDir,
                            UseShellExecute = true,
                            Verb = "open",
                        }
                    );
                }
            };

            ButtonMenuItem popout = new() { Text = $"Popout {plugin.ShortName}" };
            popout.Click += (_, _) =>
            {
                var openForm = FormsManager.GetFormByTitle(plugin.Name);
                if (openForm == null)
                {
                    var popoutForm = new PopoutForm(tabPage, plugin);
                    popoutForm.Show();
                }
                else
                {
                    openForm.BringToFront();
                    openForm.Focus();
                }
            };

            Items.Add(popout);

            Items.Add(settings);
            Items.Add(about);
            Items.Add(folder);
        }
    }
}
