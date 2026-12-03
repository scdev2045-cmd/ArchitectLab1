using System;
using System.Collections.Generic;
using System.Text;

namespace StarCatalog.WpfView
{
    /// <summary>Отображает каталог и редактор звёзд через привязки XAML.</summary>
    public partial class CatalogWindow : ViewBase
    {
        /// <summary>Загружает разметку окна каталога.</summary>
        public CatalogWindow()
        {
            InitializeComponent();
        }
    }
}