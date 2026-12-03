using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;
using StarCatalog.Core;
using StarCatalog.Shared;
using Prism.Commands;

namespace StarCatalog.ViewModels
{
    /// <summary>Управляет командами и состоянием экрана каталога.</summary>
    public sealed class StarCatalogViewModel : ViewModelBase, ICatalogScreen
    {
        private readonly ILogic _logic;
        private readonly DelegateCommand _editCommand;
        private readonly DelegateCommand _saveCommand;
        private readonly DelegateCommand _cancelCommand;
        private readonly DelegateCommand _deleteCommand;

        private EditableStarDto _selectedStar;
        private EditableStarDto _draft;
        private string _status;
        private string _averageRadius = "—";

        /// <summary>Создаёт ViewModel и подключает команды экрана.</summary>
        /// <param name="logic">Бизнес-операции каталога.</param>
        /// <exception cref="ArgumentNullException">Параметр logic равен null.</exception>
        public StarCatalogViewModel(ILogic logic)
        {
            _logic = logic ?? throw new ArgumentNullException(nameof(logic));
            FilterType = StarTypes[0];

            LoadCommand = new DelegateCommand(Load);
            NewCommand = new DelegateCommand(NewDraft);
            FilterCommand = new DelegateCommand(Filter);
            AverageCommand = new DelegateCommand(CalculateAverage);

            // Доступность кнопок зависит от выбора строки или наличия черновика.
            _editCommand = new DelegateCommand(EditSelected, () => SelectedStar != null);
            _saveCommand = new DelegateCommand(Save, () => Draft != null);
            _cancelCommand = new DelegateCommand(Cancel, () => Draft != null);
            _deleteCommand = new DelegateCommand(DeleteSelected, () => SelectedStar != null);
        }

        /// <inheritdoc />
        public BindingList<EditableStarDto> Stars { get; } =
            new BindingList<EditableStarDto>();

        /// <inheritdoc />
        public EditableStarDto SelectedStar
        {
            get { return _selectedStar; }
            set
            {
                if (_selectedStar == value)
                {
                    return;
                }

                _selectedStar = value;
                Notify(nameof(SelectedStar));
                _editCommand.RaiseCanExecuteChanged();
                _deleteCommand.RaiseCanExecuteChanged();
            }
        }

        /// <inheritdoc />
        public EditableStarDto Draft
        {
            get { return _draft; }
            private set
            {
                _draft = value;
                Notify(nameof(Draft));
                _saveCommand.RaiseCanExecuteChanged();
                _cancelCommand.RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// Возвращает типы звёзд для списков выбора на экране.
        /// </summary>
        public string[] StarTypes { get; } = new string[]
        {
            "Красный гигант",
            "Желтый карлик",
            "Белый карлик",
            "Нейтронная звезда"
        };

        /// <inheritdoc />
        public string FilterType { get; set; }

        /// <inheritdoc />
        public string Status
        {
            get { return _status; }
            private set { _status = value; Notify(nameof(Status)); }
        }

        /// <inheritdoc />
        public string AverageRadius
        {
            get { return _averageRadius; }
            private set { _averageRadius = value; Notify(nameof(AverageRadius)); }
        }

        /// <inheritdoc />
        public ICommand LoadCommand { get; }

        /// <inheritdoc />
        public ICommand NewCommand { get; }

        /// <inheritdoc />
        public ICommand EditCommand { get { return _editCommand; } }

        /// <inheritdoc />
        public ICommand SaveCommand { get { return _saveCommand; } }

        /// <inheritdoc />
        public ICommand CancelCommand { get { return _cancelCommand; } }

        /// <inheritdoc />
        public ICommand DeleteCommand { get { return _deleteCommand; } }

        /// <inheritdoc />
        public ICommand FilterCommand { get; }

        /// <inheritdoc />
        public ICommand AverageCommand { get; }

        private void NewDraft()
        {
            Draft = new EditableStarDto(0) { StarType = StarTypes[0] };
            Status = "Заполните данные новой звезды.";
        }

        private void EditSelected()
        {
            try
            {
                // Берём актуальную запись по Id, а не редактируем строку таблицы.
                Star star = _logic.FindById(SelectedStar.Id);
                if (star == null)
                {
                    Status = "Звезда не найдена. Обновите список.";
                    return;
                }

                Draft = StarDtoMapper.ToDto(star);
                Status = "Измените данные и нажмите «Сохранить».";
            }
            catch (Exception ex)
            {
                Status = "Не удалось загрузить звезду: " + ex.Message;
            }
        }

        private void Cancel()
        {
            // Отбрасываем копию, не записывая ничего в хранилище.
            Draft = null;
            Status = "Редактирование отменено.";
        }

        private void Save()
        {
            EditableStarDto draft = Draft;
            double radius;

            // Разбираем ввод; правила предметной области остаются в ILogic.
            if (!double.TryParse(draft.RadiusText, NumberStyles.Float,
                CultureInfo.CurrentCulture, out radius))
            {
                Status = "Введите число в поле «Радиус».";
                return;
            }

            bool isNew = draft.Id == 0;
            bool saved;

            try
            {
                if (isNew)
                {
                    saved = _logic.AddStar(
                        draft.Name, draft.Discoverer, draft.StarType, radius);
                }
                else
                {
                    saved = _logic.UpdateStar(
                        draft.Id, draft.Name, draft.Discoverer, draft.StarType, radius);
                }
            }
            catch (Exception ex)
            {
                Status = "Не удалось выполнить сохранение: " + ex.Message;
                return;
            }

            if (!saved)
            {
                Status = "Проверьте данные звезды и наличие записи в каталоге.";
                return;
            }

            Draft = null;
            AverageRadius = "—";
            RefreshAfterChange(isNew ? "Звезда добавлена." : "Звезда изменена.");
        }

        private void DeleteSelected()
        {
            int id = SelectedStar.Id;
            bool deleted;

            try
            {
                deleted = _logic.DeleteStar(id);
            }
            catch (Exception ex)
            {
                Status = "Не удалось выполнить удаление: " + ex.Message;
                return;
            }

            if (!deleted)
            {
                Status = "Звезда не найдена.";
                return;
            }

            if (Draft != null && Draft.Id == id)
            {
                Draft = null;
            }

            AverageRadius = "—";
            RefreshAfterChange("Звезда удалена.");
        }

        /// <summary>
        /// Загружает полный список звёзд и обновляет состояние экрана.
        /// </summary>
        internal void Load()
        {
            ReadList(_logic.GetAllStars, "Загружен полный список.", "Не удалось загрузить список");
        }

        private void Filter()
        {
            if (string.IsNullOrWhiteSpace(FilterType))
            {
                Status = "Сначала выберите тип звезды.";
                return;
            }

            ReadList(() => _logic.GetStarsByType(FilterType),
                "Фильтр применён.", "Не удалось применить фильтр");
        }

        private void RefreshAfterChange(string success)
        {
            // Повторное чтение — отдельный шаг: сбой чтения не отменяет запись.
            ReadList(_logic.GetAllStars, success,
                success + " Не удалось обновить список; нажмите «Все звёзды»");
        }

        private void ReadList(Func<List<Star>> read, string success, string failure)
        {
            List<Star> source;
            try
            {
                source = read();
            }
            catch (Exception ex)
            {
                Status = failure + ": " + ex.Message;
                return;
            }

            // Сначала готовим DTO, затем заменяем содержимое привязанного списка.
            var rows = new List<EditableStarDto>();
            foreach (Star star in source)
            {
                rows.Add(StarDtoMapper.ToDto(star));
            }

            SelectedStar = null;
            Stars.RaiseListChangedEvents = false;
            try
            {
                Stars.Clear();
                foreach (EditableStarDto row in rows)
                {
                    Stars.Add(row);
                }
            }
            finally
            {
                Stars.RaiseListChangedEvents = true;
                Stars.ResetBindings();
            }

            Status = success;
        }

        private void CalculateAverage()
        {
            try
            {
                double radius = _logic.CalculateAverageRadius();
                AverageRadius = radius.ToString("F2", CultureInfo.CurrentCulture) + " R☉";
                Status = "Средний радиус рассчитан по всему каталогу.";
            }
            catch (Exception ex)
            {
                Status = "Не удалось рассчитать средний радиус: " + ex.Message;
            }
        }
    }
}