using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace StarCatalog.ViewModels
{
    /// <summary>Связывает кнопку WPF с действием без параметров.</summary>
    internal sealed class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        /// <summary>Уведомляет WPF, что доступность команды изменилась.</summary>
        public event EventHandler CanExecuteChanged;

        /// <summary>Создаёт команду с действием и необязательной проверкой.</summary>
        /// <param name="execute">Выполняемое действие.</param>
        /// <param name="canExecute">Проверка доступности или null.</param>
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>Проверяет доступность действия.</summary>
        /// <param name="parameter">Параметр WPF; не используется.</param>
        /// <returns>True, если действие можно выполнить.</returns>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute();
        }

        /// <summary>Выполняет действие, если оно доступно.</summary>
        /// <param name="parameter">Параметр WPF; не используется.</param>
        public void Execute(object parameter)
        {
            if (CanExecute(parameter))
            {
                _execute();
            }
        }

        /// <summary>Просит WPF заново проверить доступность кнопки.</summary>
        public void Refresh()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}