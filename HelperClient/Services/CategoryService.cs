using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HelperClient.Models.DTO.CategoryDto;

namespace HelperClient.Services
{
    /// <summary>
    /// Клиент справочника /HelperAPI/Category с поддержкой дерева категорий
    /// (GET /Category/GetAll, GET /Category/Search).
    /// </summary>
    public class CategoryService
    {
        private const string Base = "/Category";

        private readonly ApiClient _api;

        public CategoryService(ApiClient api) => _api = api;

        /// <summary>
        /// GET /HelperAPI/Category/GetAll — полный список категорий в плоском формате
        /// (id, name, parentId, hasChildren, ConcurrencyStamp). Доступен всем пользователям.
        /// Путь формируется через ApiClient (BaseUrl + RoutePrefix из appsettings.json).
        /// </summary>
        public async Task<IReadOnlyList<CategoryResponseDto>> GetCategoriesAsync(CancellationToken ct = default)
        {
            var list = await _api.GetListAsync<CategoryResponseDto>(Base + "/GetAll", ct);
            return list.AsReadOnly();
        }

        /// <summary>
        /// GET /HelperAPI/Category/GetAll — категории в древовидном формате
        /// (используется HomeViewModel для отображения «категория → элементы»).
        /// </summary>
        public async Task<IReadOnlyList<CategoryTreeResponseDto>> GetCategoryTreeAsync(CancellationToken ct = default)
        {
            var list = await _api.GetListAsync<CategoryTreeResponseDto>(Base + "/GetAll", ct);
            return list.AsReadOnly();
        }

        /// <summary>
        /// GET /HelperAPI/Category/Search?searchString=… — поиск по вхождению подстроки в name.
        /// searchString: 1–255 символов, не null/пусто/пробелы.
        /// </summary>
        public async Task<IReadOnlyList<CategoryResponseDto>> SearchCategoriesAsync(string searchString, CancellationToken ct = default)
        {
            Validation.EnsureRequiredText(searchString, "searchString");
            var query = ApiClient.BuildQuery(("searchString", searchString.Trim()));
            var list = await _api.GetListAsync<CategoryResponseDto>(Base + "/Search" + query, ct);
            return list.AsReadOnly();
        }
    }
}
