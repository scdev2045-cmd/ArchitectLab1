using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StarCatalog.Core;
using StarCatalog.Shared;
using Ninject;

namespace StarCatalog.ViewModels
{
    /// <summary>
    /// Создаёт модели представления и управляет их общими зависимостями.
    /// </summary>
    public sealed class ViewModelManager : IDisposable
    {
        private readonly IKernel _kernel;
        private readonly ILogic _logic;

        /// <summary>
        /// Создаёт контейнер и получает бизнес-логику по существующей регистрации.
        /// </summary>
        public ViewModelManager()
        {
            _kernel = new StandardKernel(new SimpleConfigModule());

            try
            {
                _logic = _kernel.Get<ILogic>();
            }
            catch
            {
                _kernel.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Создаёт модель представления каталога и загружает начальные данные.
        /// </summary>
        /// <returns>Подготовленная модель экрана каталога.</returns>
        public ICatalogScreen CreateCatalog()
        {
            var viewModel = new StarCatalogViewModel(_logic);
            viewModel.Load();
            return viewModel;
        }

        /// <summary>
        /// Освобождает контейнер и управляемые им зависимости.
        /// </summary>
        public void Dispose()
        {
            _kernel.Dispose();
        }
    }
}