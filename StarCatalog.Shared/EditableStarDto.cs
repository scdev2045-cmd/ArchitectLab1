using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace StarCatalog.Shared
{
    /// <summary>
    /// Передаёт данные звезды в WPF и уведомляет об изменении полей.
    /// </summary>
    public sealed class EditableStarDto : INotifyPropertyChanged
    {
        private string _name;
        private string _discoverer;
        private string _starType;
        private string _radiusText;

        /// <summary>Возникает после изменения свойства DTO.</summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Создаёт DTO существующей звезды или черновик новой записи.
        /// </summary>
        /// <param name="id">Идентификатор записи; 0 для новой звезды.</param>
        public EditableStarDto(int id)
        {
            Id = id;
        }

        /// <summary>Идентификатор записи; 0 для новой звезды.</summary>
        public int Id { get; }

        /// <summary>Название звезды.</summary>
        public string Name
        {
            get { return _name; }
            set { SetText(ref _name, value, nameof(Name)); }
        }

        /// <summary>Сведения о первооткрывателе.</summary>
        public string Discoverer
        {
            get { return _discoverer; }
            set { SetText(ref _discoverer, value, nameof(Discoverer)); }
        }

        /// <summary>Тип звезды.</summary>
        public string StarType
        {
            get { return _starType; }
            set { SetText(ref _starType, value, nameof(StarType)); }
        }

        /// <summary>
        /// Радиус в виде текста, чтобы поле могло хранить незавершённый ввод.
        /// </summary>
        public string RadiusText
        {
            get { return _radiusText; }
            set { SetText(ref _radiusText, value, nameof(RadiusText)); }
        }

        private void SetText(ref string field, string value, string propertyName)
        {
            if (field == value)
            {
                return;
            }

            // Сначала меняем значение, затем сообщаем привязке об изменении.
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}