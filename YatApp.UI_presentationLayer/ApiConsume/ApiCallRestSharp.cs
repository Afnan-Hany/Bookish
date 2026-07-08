
using RestSharp;

namespace ApiConsume;

// Alternative IApiCall implementation using RestSharp.
// Not registered in DI (ApiCall is the active one) — kept as a working reference.
public class ApiCallRestSharp : IApiCall
{
    private readonly RestClient _client;
    private readonly string baseAddress;

    public ApiCallRestSharp(IConfiguration configuration)
    {
        baseAddress = configuration.GetSection("api")["baseUrl"]
            ?? throw new InvalidOperationException("Missing configuration: api:baseUrl");
        _client = new RestClient(baseAddress);
    }

    public async Task<IEnumerable<T>> GetAllAsync<T>(string url)
    {
        var request = new RestRequest(url, Method.Get);
        var response = await _client.ExecuteAsync<List<T>>(request);
        return response.IsSuccessful ? response.Data ?? new List<T>() : new List<T>();
    }

    public async Task<T?> GetByIdAsync<T>(string url, int id)
    {
        var request = new RestRequest($"{url}/{id}", Method.Get);
        var response = await _client.ExecuteAsync<T>(request);
        return response.IsSuccessful ? response.Data : default;
    }

    public async Task<IEnumerable<T>> GetByRoleAsync<T>(string url, int roleId)
    {
        var request = new RestRequest($"{url}/{roleId}", Method.Get);
        var response = await _client.ExecuteAsync<List<T>>(request);
        return response.IsSuccessful ? response.Data ?? new List<T>() : new List<T>();
    }

    public async Task<T?> GetMemberByUsernameAsync<T>(string url, string username)
    {
        var request = new RestRequest($"{url}/{Uri.EscapeDataString(username)}", Method.Get);
        var response = await _client.ExecuteAsync<T>(request);
        return response.IsSuccessful ? response.Data : default;
    }

    public async Task<bool> CreateAsync<T>(string url, T entity)
    {
        var request = new RestRequest(url, Method.Post);
        request.AddJsonBody((object)entity!);
        var response = await _client.ExecuteAsync(request);
        return response.IsSuccessful;
    }

    public async Task<bool> UpdateAsync<T>(string url, int id, T entity)
    {
        var request = new RestRequest($"{url}/{id}", Method.Put);
        request.AddJsonBody((object)entity!);
        var response = await _client.ExecuteAsync(request);
        return response.IsSuccessful;
    }

    public async Task<bool> DeleteAsync<T>(string url, int id)
    {
        var request = new RestRequest($"{url}/{id}", Method.Delete);
        var response = await _client.ExecuteAsync(request);
        return response.IsSuccessful;
    }
}
