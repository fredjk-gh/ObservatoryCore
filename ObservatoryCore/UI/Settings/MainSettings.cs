using System;
using Eto.Forms;
using Observatory.Framework.Interfaces;

namespace Observatory.UI.Settings
{
    public partial class MainSettings : Form
    {
        private readonly TabControl _tabControl;
        private readonly PluginSettingsTab _pluginSettingsTab;

        private static MainSettings? _instance;

        public static MainSettings GetMainSettingsWindow()
        {
            if (_instance == null)
            {
                _instance = new MainSettings();
                _instance.Closed += (_, _) =>
                {
                    _instance = null;
                };
            }
            return _instance;
        }

        public MainSettings()
        {
            Resizable = true;
            ShowInTaskbar = true;
            WindowStyle = WindowStyle.Utility;
            Title = "Settings";
            AutoSize = true;
            Size = new(725, 600);

            _pluginSettingsTab = new PluginSettingsTab();
            _tabControl = new TabControl
            {
                Pages =
                {
                    new CoreSettingsTab(),
                    new PopupSettingsTab(),
                    new AudioSettingsTab(),
                    _pluginSettingsTab,
                },
            };

            Content = new StackLayout
            {
                Padding = 10,
                Items = { new StackLayoutItem(_tabControl, true), BuildFooter() },
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
            };
        }

        public void ShowPluginSettings(IObservatoryPlugin plugin)
        {
            _tabControl.SelectedPage = _pluginSettingsTab;
            _pluginSettingsTab.ShowPluginSettings(plugin);
        }

        public void ShowMainSettings()
        {
            _tabControl.SelectedIndex = 0;
        }

        private StackLayoutItem BuildFooter()
        {
            return new StackLayoutItem(CloseButton(), HorizontalAlignment.Right, false);
        }

        private Button CloseButton()
        {
            var closeButton = new Button { Text = "Close" };
            closeButton.Click += (_, _) =>
            {
                Close();
            };
            return closeButton;
        }
    }
}
