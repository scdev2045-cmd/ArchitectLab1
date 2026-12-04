using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Ninject;
using StarCatalog.Core;
using StarCatalog.Shared;
using StarCatalog.ViewModels;
using StarCatalog.WpfView;


namespace StarCatalog.WpfLauncher
{
    /// <summary>
    /// Запускает WPF-приложение и управляет временем жизни менеджера ViewModel.
    /// </summary>
    public partial class App : Application
    {
        private ViewModelManager _viewModels;

        /// <summary>
        /// Сначала подготавливает модель представления, затем открывает главное окно.
        /// </summary>
        /// <param name="e">Аргументы запуска WPF.</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                _viewModels = new ViewModelManager();
                ICatalogScreen screen = _viewModels.CreateCatalog();

                var views = new ViewManager();
                MainWindow = views.CreateCatalogWindow(screen);
                MainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message,
                    "Ошибка запуска",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown(1);
            }
        }

        /// <summary>
        /// Освобождает менеджер и его зависимости при завершении работы.
        /// </summary>
        /// <param name="e">Аргументы завершения WPF.</param>
        protected override void OnExit(ExitEventArgs e)
        {
            _viewModels?.Dispose();
            base.OnExit(e);
        }
    }
}