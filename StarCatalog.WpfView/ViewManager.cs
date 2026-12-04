using System;
using StarCatalog.Shared;

namespace StarCatalog.WpfView
{
    /// <summary>
    /// Создаёт окна для уже подготовленных моделей представления.
    /// </summary>
    public sealed class ViewManager
    {
        /// <summary>
        /// Создаёт окно каталога и подключает модель экрана каталога.
        /// </summary>
        /// <param name="screen">Подготовленная модель экрана каталога.</param>
        /// <returns>Окно каталога с установленным контекстом данных.</returns>
        public CatalogWindow CreateCatalogWindow(ICatalogScreen screen)
        {
            return CreateWindow(screen, _ => new CatalogWindow());
        }

        /// <summary>
        /// Создаёт окно через типизированную фабрику и задаёт ему контекст данных
        /// </summary>
        /// <typeparam name="TScreen">Тип модели или контракта экрана</typeparam>
        /// <typeparam name="TView">Тип создаваемого окна</typeparam>
        /// <param name="screen">Готовая модель экрана</param>
        /// <param name="createView">Фабрика окна для указанного экрана.</param>
        /// <returns>Созданное окно с установленным контекстом данных</returns>
        /// <exception cref="ArgumentNullException">
        /// Модель экрана или фабрика не передана
        /// </exception>
        public TView CreateWindow<TScreen, TView>(
            TScreen screen,
            Func<TScreen, TView> createView)
            where TScreen : class
            where TView : ViewBase
        {
            if (screen == null)
                throw new ArgumentNullException(nameof(screen));

            if (createView == null)
                throw new ArgumentNullException(nameof(createView));

            TView window = createView(screen);
            window.DataContext = screen;
            return window;
        }
    }
}