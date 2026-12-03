using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StarCatalog.Core;
using StarCatalog.Shared;

namespace StarCatalog.ViewModels
{
    /// <summary>Создаёт и подготавливает модели представления приложения.</summary>
    public sealed class ViewModelManager
    {
        private readonly ILogic _logic;

        /// <summary>Получает бизнес-логику для создаваемых ViewModel.</summary>
        /// <param name="logic">Контракт бизнес-логики каталога.</param>
        /// <exception cref="ArgumentNullException">Параметр logic равен null.</exception>
        public ViewModelManager(ILogic logic)
        {
            _logic = logic ?? throw new ArgumentNullException(nameof(logic));
        }

        /// <summary>Создаёт ViewModel каталога до создания окна.</summary>
        /// <returns>Готовая модель экрана.</returns>
        public ICatalogScreen CreateCatalog()
        {
            var viewModel = new StarCatalogViewModel(_logic);

            // Начальный список загружается до того, как окно получит DataContext.
            viewModel.LoadCommand.Execute(null);
            return viewModel;
        }
    }
}