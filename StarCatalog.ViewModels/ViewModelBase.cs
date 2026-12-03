using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace StarCatalog.ViewModels
{
    /// <summary>Уведомляет представление об изменении свойств ViewModel.</summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        /// <summary>Возникает после изменения свойства ViewModel.</summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>Сообщает подписчикам, какое свойство нужно перечитать.</summary>
        /// <param name="propertyName">Имя изменённого свойства.</param>
        protected void Notify(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}