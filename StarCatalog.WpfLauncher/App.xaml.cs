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
    /// <summary>Собирает зависимости и запускает приложение WPF.</summary>
    public partial class App : Application
    {
        private IKernel _kernel;

        /// <summary>Создаёт ViewModel и только после неё — главное окно.</summary>
        /// <param name="e">Аргументы запуска WPF.</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Используем прежние привязки ЛР №3, включая Singleton-репозиторий.
                _kernel = new StandardKernel(new SimpleConfigModule());
                ILogic logic = _kernel.Get<ILogic>();

                var viewModels = new ViewModelManager(logic);
                ICatalogScreen screen = viewModels.CreateCatalog();

                var views = new ViewManager();
                MainWindow = views.CreateCatalogWindow(screen);
                MainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Ошибка запуска",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
            }
        }

        /// <summary>Освобождает контейнер при завершении работы приложения.</summary>
        /// <param name="e">Аргументы завершения WPF.</param>
        protected override void OnExit(ExitEventArgs e)
        {
            _kernel?.Dispose();
            base.OnExit(e);
        }
    }
}