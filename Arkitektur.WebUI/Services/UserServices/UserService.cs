using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.UserDtos;

namespace Arkitektur.WebUI.Services.UserServices
{
    public class UserService(HttpClient _client): IUserService
    {
        public async Task<BaseResult<List<ResultUserDto>>> GetAllUsersAsync()
        {
            return await _client.GetFromJsonAsync<BaseResult<List<ResultUserDto>>>("users");
        }

        public async Task<BaseResult<List<AssignRoleDto>>> GetUserForRoleAssignAsync(int id)
        {
            return await _client.GetFromJsonAsync<BaseResult<List<AssignRoleDto>>>("roleAssigns/" + id);
        }

        public async Task<BaseResult<object>> AssignRoleAsync(List<AssignRoleDto> assignRoleDtos)
        {
            var response = await _client.PostAsJsonAsync("roleAssigns", assignRoleDtos);
            return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        }
    }
}
