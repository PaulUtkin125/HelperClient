using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HelperClient.Services;

namespace HelperClient.ViewModels
{
    /// <summary>Корневая модель окна: страницы Home/Update + команда открытия авторизации.</summary>
    public partial class MainWindowViewModel : ObservableObject
    {
        public HomeViewModel Home { get; }
        public UpdateViewModel Update { get; }
        public AuthService Auth { get; }

        /// <summary>Текущая отображаемая страница (Home/Update/Menu и т.п.).</summary>
        [ObservableProperty]
        private object? _currentPage;

        /// <summary>Заголовок текущей страницы.</summary>
        [ObservableProperty]
        private string _pageHeadTitle = "С какой проблемой Вы столкнулись?";

        /// <summary>Открывает окно входа (вызывается из code-behind MainWindow).</summary>
        public event Action? OpenAuthRequested;

        public MainWindowViewModel(HomeViewModel home, UpdateViewModel update, AuthService auth, ApiClient api)
        {
            Home = home;
            Update = update;
            Auth = auth;
            CurrentPage = home;

            // токен истёк/невалиден (401) — предлагаем войти заново
            api.Unauthorized += () =>
            {
                Home.IsAuthenticated = false;
                OpenAuthRequested?.Invoke();
            };
        }

        [RelayCommand]
        private void OpenAuth() => OpenAuthRequested?.Invoke();

        /// <summary>Навигация в меню (совместимо со старой схемой страниц).</summary>
        [RelayCommand]
        private void GoToMenu()
        {
            if (CurrentPage is MenuViewModel)
            {
                PageHeadTitle = "С какой проблемой Вы столкнулись?";
                CurrentPage = Home;
            }
            else
            {
                PageHeadTitle = "Меню";
                CurrentPage = new MenuViewModel(this);
            }
        }

        /// <summary>После успешного входа обновляем состояние страниц.</summary>
        public void OnAuthorizationSuccess()
        {
            Home.IsAuthenticated = true;
            _ = Home.RefreshCategories();
            _ = Update.Refresh();
        }
    }
}
