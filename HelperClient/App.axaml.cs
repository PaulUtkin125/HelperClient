using System;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HelperClient.Services;
using HelperClient.ViewModels;
using HelperClient.Views;

namespace HelperClient
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow(BuildCompositionRoot());
            }

            base.OnFrameworkInitializationCompleted();
        }

        /// <summary>
        /// Composition root: конфигурация → ApiClient/TokenStorage → сервисы → ViewModel'ы.
        /// </summary>
        private static MainWindowViewModel BuildCompositionRoot()
        {
            var config = AppConfig.Load(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
            var tokens = new TokenStorage();
            var api = new ApiClient(config, tokens);

            var authService = new AuthService(api, tokens);
            var categoryService = new CategoryService(api);
            var referenceService = new ReferenceService(api);
            var requestService = new RequestService(api);
            var machineService = new MachineService(api);
            var versionService = new VersionService(api, config);

            var home = new HomeViewModel(referenceService, categoryService, requestService, machineService, tokens);
            var update = new UpdateViewModel(versionService);

            return new MainWindowViewModel(home, update, authService, api);
        }
    }
}