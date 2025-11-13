using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrudApp.Models;
using CrudApp.Models;
using System.Net.Http.Json;

namespace CrudApp.Services;

public interface IApiService<T> where T : IEntity
{
    Task<List<T>> GetAllAsync();
    Task<T> GetByIdAsync(int id);
    Task<T> CreateAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task<bool> DeleteAsync(int id);
}


public class ApiService<T> : IApiService<T> where T : IEntity
{
    private readonly HttpClient _httpClient;
    private readonly string _endpoint;

    public ApiService(string baseUrl, string endpoint)
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
        _endpoint = endpoint;
    }

    public async Task<List<T>> GetAllAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(_endpoint);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<T>>() ?? new List<T>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            return new List<T>();
        }
    }

    public async Task<T> GetByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"{_endpoint}/{id}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>() ?? throw new Exception("Item not found");
    }

    public async Task<T> CreateAsync(T entity)
    {
        var response = await _httpClient.PostAsJsonAsync(_endpoint, entity);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>() ?? throw new Exception("Failed to create");
    }

    public async Task<T> UpdateAsync(T entity)
    {
        var response = await _httpClient.PutAsJsonAsync($"{_endpoint}/{entity.Id}", entity);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>() ?? throw new Exception("Failed to update");
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"{_endpoint}/{id}");
        return response.IsSuccessStatusCode;
    }
}