using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.CategoryDtos;

namespace Arkitektur.WebUI.Services.CategoryServices
{
    public class CategoryService(HttpClient _client): ICategoryService
    {
        public async Task<BaseResult<List<ResultCategoryDto>>> GetAllAsync()
        {
            return await _client.GetFromJsonAsync<BaseResult<List<ResultCategoryDto>>>("categories");
        }

        public async Task<BaseResult<ResultCategoryDto>> GetByIdAsync(int id)
        {
            return await _client.GetFromJsonAsync<BaseResult<ResultCategoryDto>>("categories/" + id);
        }

        public async Task<BaseResult<object>> CreateAsync(CreateCategoryDto categoryDto)
        {
            var response = await _client.PostAsJsonAsync("categories", categoryDto);
            return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateCategoryDto categoryDto)
        {
            var response = await _client.PutAsJsonAsync("categories", categoryDto);
            return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        }

        public async Task<BaseResult<object>> DeleteAsync(int id)
        {
            var response = await _client.DeleteAsync("categories/" + id);
            return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        }
    }
}
