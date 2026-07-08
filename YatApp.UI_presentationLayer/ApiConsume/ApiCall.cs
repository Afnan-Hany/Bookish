using ApiConsume;
using System.Net;
using System.Net.Http.Json;

namespace YatApp.UI_PresentaionLayer.ApiConsume
{
    public class ApiCall : IApiCall
    {
        private readonly HttpClient _client;

        // HttpClient is injected by the typed-client factory (base address set in Program.cs)
        public ApiCall(HttpClient client)
        {
            _client = client;
        }

        #region Get
        public async Task<IEnumerable<T>> GetAllAsync<T>(string apiName)
        {
            var response = await _client.GetAsync(apiName);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<IEnumerable<T>>() ?? Enumerable.Empty<T>();
        }

        public async Task<T?> GetByIdAsync<T>(string url, int id)
        {
            var response = await _client.GetAsync($"{url}/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return default;
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<IEnumerable<T>> GetByRoleAsync<T>(string url, int roleId)
        {
            var response = await _client.GetAsync($"{url}/{roleId}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return Enumerable.Empty<T>();
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<IEnumerable<T>>() ?? Enumerable.Empty<T>();
        }

        public async Task<T?> GetMemberByUsernameAsync<T>(string url, string username)
        {
            var response = await _client.GetAsync($"{url}/{Uri.EscapeDataString(username)}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return default;
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }
        #endregion

        #region Create
        public async Task<bool> CreateAsync<T>(string url, T entity)
        {
            var response = await _client.PostAsJsonAsync(url, entity);
            return response.IsSuccessStatusCode;
        }
        #endregion

        #region Update
        public async Task<bool> UpdateAsync<T>(string url, int id, T entity)
        {
            var response = await _client.PutAsJsonAsync($"{url}/{id}", entity);
            return response.IsSuccessStatusCode;
        }
        #endregion

        #region Delete
        public async Task<bool> DeleteAsync<T>(string url, int id)
        {
            var response = await _client.DeleteAsync($"{url}/{id}");
            return response.IsSuccessStatusCode;
        }
        #endregion
    }
}
