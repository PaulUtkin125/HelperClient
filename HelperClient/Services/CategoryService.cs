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
        /// GET /HelperAPI/Category/GetAll — категории в древовидном формате CategoryTreeResponseDto
        /// (id, name, parentId, ConcurrencyStamp, children[]). Доступен всем пользователям.
        /// Путь формируется через ApiClient (BaseUrl + RoutePrefix из appsettings.json).
        /// </summary>
        public async Task<IReadOnlyList<CategoryTreeResponseDto>> GetCategoriesAsync(CancellationToken ct = default)
        {
            var list = await _api.GetListAsync<CategoryTreeResponseDto>(Base + "/GetAll", ct);
            return list.AsReadOnly();
        }

        /// <summary>
        /// Плоский список всех узлов дерева (корни + потомки рекурсивно),
        /// если потребителю нужен формат CategoryResponseDto.
        /// </summary>
        public async Task<IReadOnlyList<CategoryResponseDto>> GetFlatCategoriesAsync(CancellationToken ct = default)
        {
            var tree = await GetCategoriesAsync(ct);
            var flat = new List<CategoryResponseDto>();
            foreach (var node in tree)
                Flatten(node, null, flat);
            return flat.AsReadOnly();
        }

        private static void Flatten(CategoryTreeResponseDto node, int? parentId, List<CategoryResponseDto> target)
        {
            target.Add(new CategoryResponseDto
            {
                Id = node.Id,
                Name = node.Name,
                ParentId = parentId ?? node.ParentId,
                HasChildren = node.Children.Count > 0,
                ConcurrencyStamp = node.ConcurrencyStamp
            });
            foreach (var child in node.Children)
                Flatten(child, node.Id, target);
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
