using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using StarCatalog.Core;
using StarCatalog.Shared;

namespace StarCatalog.ViewModels
{
    /// <summary>Преобразует доменные данные в DTO экрана.</summary>
    internal static class StarDtoMapper
    {
        /// <summary>Создаёт независимую копию данных доменной звезды.</summary>
        /// <param name="star">Доменная звезда из бизнес-логики.</param>
        /// <returns>Новый DTO для экрана.</returns>
        public static EditableStarDto ToDto(Star star)
        {
            return new EditableStarDto(star.Id)
            {
                Name = star.Name,
                Discoverer = star.Discoverer,
                StarType = star.StarType,
                RadiusText = star.Radius.ToString("G17", CultureInfo.CurrentCulture)
            };
        }
    }
}