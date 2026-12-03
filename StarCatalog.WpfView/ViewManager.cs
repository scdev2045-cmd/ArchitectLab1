using System;
using StarCatalog.Shared;

namespace StarCatalog.WpfView
{
    /// <summary>Создаёт окна для уже подготовленных моделей представления.</summary>
    public sealed class ViewManager
    {
        /// <summary>Создаёт окно каталога и подключает готовую ViewModel.</summary>
        /// <param name="screen">Типизированная модель экрана каталога.</param>
        /// <returns>Окно с установленным DataContext.</returns>
        /// <exception cref="ArgumentNullException">Параметр screen равен null.</exception>
        public ViewBase CreateCatalogWindow(ICatalogScreen screen)
        {
            if (screen == null)
            {
                throw new ArgumentNullException(nameof(screen));
            }

            // Выбор окна задаётся явным методом; поиск типов не нужен.
            var window = new CatalogWindow();
            window.DataContext = screen;
            return window;
        }
    }
}