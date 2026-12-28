using Eto.Drawing;
using Eto.Forms;
using Observatory.Framework;
using Observatory.Framework.Interfaces;
using System;

namespace Observatory.UI
{
    internal class FormsManager
    {
        public static CoreForm? FindCoreForm()
        {
            foreach (var f in Application.Instance.Windows)
            {
                if (f is CoreForm form)
                {
                    return form;
                }
            }
            return null;
        }

        public static Form? GetFormByTitle(string title)
        {
            foreach (var form in Application.Instance.Windows)
            {
                if (form.Title == title)
                    return (Form)form;
            }
            return null;
        }

        public static void PopoutPlugin(IObservatoryPlugin plugin, TabPage tabPage)
        {
            var openForm = FormsManager.GetFormByTitle(plugin.Name);
            if (openForm?.Visible ?? false)
            {
                openForm.BringToFront();
                openForm.Focus();
            }
            else
            {
                var popoutForm = new PopoutForm(tabPage, plugin);
                // TODO: Re-apply saved position, if any.
                CentreOnSameScreen(popoutForm);
                popoutForm.Show();
            }

        }

        public static void OpenAboutForm(AboutInfo aboutInfo, Icon? icon = null)
        {
            if (aboutInfo is null) return;

            var form = GetFormByTitle($"About {aboutInfo.FullName}");

            if (form?.Visible ?? false)
            {
                form.BringToFront();
                form.Focus();
            }
            else
            {
                var aboutForm = new AboutForm(aboutInfo)
                {
                    Icon = icon ?? Application.Instance.MainForm.Icon,
                };
                CentreOnSameScreen(aboutForm);
                aboutForm.Show();
            }
        }

        public static void OpenSettingsForm(IObservatoryPlugin? plugin = null)
        {
            var mainSettings = Settings.MainSettings.GetMainSettingsWindow();
            if (mainSettings.Visible)
            {
                mainSettings.BringToFront();
                mainSettings.Focus();
            }
            else
            {
                CentreOnSameScreen(mainSettings);
                mainSettings.Show();
            }

            if (plugin is not null)
                mainSettings.ShowPluginSettings(plugin);
            else
                mainSettings.ShowMainSettings();
        }

        public static void FocusPluginTabOrWindow(IObservatoryPlugin plugin)
        {
            // Check first if the plugin is popped out and activate/raise that window.
            Form? pluginPopout = GetFormByTitle(plugin.Name);
            if (pluginPopout != null)
            {
                pluginPopout.BringToFront();
                pluginPopout.Focus();
            }
            else
            {
                // Otherwise, switch the main window to that tab.
                FindCoreForm()?.FocusPlugin(plugin.ShortName);
            }
        }

        private static void CentreOnSameScreen(Window window)
        {
            if (window is null) return;

            Screen parentScreen = Application.Instance?.MainForm?.Screen ?? Screen.PrimaryScreen;
            if (parentScreen is null) return;

            RectangleF workArea = parentScreen.WorkingArea;
            if (workArea.Width <= 0 || workArea.Height <= 0) return;

            (int winW, int winH, bool hasKnownSize) = EstimateWindowSize(window);

            if (hasKnownSize)
            {
                window.Location = ComputeCenteredLocation(workArea, winW, winH);
            }
            else
            {
                // Place on the target monitor first so the window never flashes on the primary display,
                // then refine centering once native layout produces real bounds.
                window.Location = new Point((int)Math.Round(workArea.X + 40), (int)Math.Round(workArea.Y + 40));

                void OnShown(object? sender, EventArgs e)
                {
                    window.Shown -= OnShown;
                    if (window.IsDisposed) return;

                    (int actualW, int actualH, bool known) = EstimateWindowSize(window);
                    if (known)
                        window.Location = ComputeCenteredLocation(workArea, actualW, actualH);
                }

                window.Shown += OnShown;
            }
        }

        private static (int Width, int Height, bool HasKnownSize) EstimateWindowSize(Window window)
        {
            int w = window.Width;
            int h = window.Height;

            if (w <= 0)
            {
                if (window.ClientSize.Width > 0)
                    w = window.ClientSize.Width + 16;
                else if (window.MinimumSize.Width > 0)
                    w = window.MinimumSize.Width;
            }

            if (h <= 0)
            {
                if (window.ClientSize.Height > 0)
                    h = window.ClientSize.Height + 38;
                else if (window.MinimumSize.Height > 0)
                    h = window.MinimumSize.Height;
            }

            return (w, h, w > 0 && h > 0);
        }

        private static Point ComputeCenteredLocation(RectangleF workArea, int windowWidth, int windowHeight)
        {
            int minX = (int)Math.Ceiling(workArea.X);
            int minY = (int)Math.Ceiling(workArea.Y);
            int maxX = Math.Max(minX, (int)Math.Floor(workArea.Right - windowWidth));
            int maxY = Math.Max(minY, (int)Math.Floor(workArea.Bottom - windowHeight));

            int x = (int)Math.Round(workArea.X + (workArea.Width - windowWidth) / 2f);
            int y = (int)Math.Round(workArea.Y + (workArea.Height - windowHeight) / 2f);

            return new Point(Math.Clamp(x, minX, maxX), Math.Clamp(y, minY, maxY));
        }
    }
}
