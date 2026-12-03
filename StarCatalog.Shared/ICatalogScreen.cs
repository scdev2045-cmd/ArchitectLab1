using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Windows.Input;

namespace StarCatalog.Shared
{
    /// <summary>
    /// Описывает данные и команды экрана каталога без зависимости от WPF-окна.
    /// </summary>
    public interface ICatalogScreen : INotifyPropertyChanged
    {
        /// <summary>Строки, которые отображаются в таблице.</summary>
        BindingList<EditableStarDto> Stars { get; }

        /// <summary>Строка, выбранная в таблице, или null.</summary>
        EditableStarDto SelectedStar { get; set; }

        /// <summary>Отдельный черновик для добавления или редактирования.</summary>
        EditableStarDto Draft { get; }

        /// <summary>Поддерживаемые типы звёзд для списков выбора.</summary>
        string[] StarTypes { get; }

        /// <summary>Тип звезды для фильтрации таблицы.</summary>
        string FilterType { get; set; }

        /// <summary>Последнее сообщение о результате операции.</summary>
        string Status { get; }

        /// <summary>Отображаемое значение среднего радиуса.</summary>
        string AverageRadius { get; }

        /// <summary>Загружает полный список звёзд.</summary>
        ICommand LoadCommand { get; }

        /// <summary>Подготавливает пустой черновик новой звезды.</summary>
        ICommand NewCommand { get; }

        /// <summary>Копирует выбранную звезду в черновик.</summary>
        ICommand EditCommand { get; }

        /// <summary>Сохраняет текущий черновик.</summary>
        ICommand SaveCommand { get; }

        /// <summary>Отменяет редактирование без записи в базу.</summary>
        ICommand CancelCommand { get; }

        /// <summary>Удаляет выбранную звезду.</summary>
        ICommand DeleteCommand { get; }

        /// <summary>Показывает звёзды выбранного типа.</summary>
        ICommand FilterCommand { get; }

        /// <summary>Рассчитывает средний радиус по всему каталогу.</summary>
        ICommand AverageCommand { get; }
    }
}