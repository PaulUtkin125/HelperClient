using System;
using System.Collections.Generic;
using System.Linq;

namespace HelperClient.Models.FormModel
{
    public class ProblemCategory
    {
        public string Title { get; set; }
        public List<ProblemItem> Items { get; set; }

        /// <summary>Отмечена ли категория целиком (используется формой заявки).</summary>
        public bool IsChecked { get; set; }

        public ProblemCategory(string title, IEnumerable<string> itemNames)
        {
            Title = title;
            Items = itemNames.Select(n => new ProblemItem { Name = n }).ToList();
        }
    }

    /// <summary>Локальный демо-набор категорий (используется до загрузки данных с сервера).</summary>
    public static class ProblemRepository
    {
        public static System.Collections.ObjectModel.ObservableCollection<ProblemCategory> GetProblems() =>
            new System.Collections.ObjectModel.ObservableCollection<ProblemCategory>();
    }
}
