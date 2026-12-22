using HttpClientFactoryPractice.Console.Model;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace HttpClientFactoryPractice.Console.Service;

public class ItemService : IItemService
{
    private readonly HttpClient _httpClient;

    public ItemService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ItemDto>?> GetAllItem()
    {
        var response = await _httpClient.GetAsync("api/Item/List");
        if (response.IsSuccessStatusCode)
        {
            var lst = await response.Content.ReadFromJsonAsync<List<ItemDto>>();
            return lst;
        }
        else
        {
            return null;
        }
    }

    public async Task<ItemDto?> GetDetail(int id)
    {
        var response = await _httpClient.GetAsync($"api/Item/Detail/{id}");
        if (response.IsSuccessStatusCode)
        {
            var item = await response.Content.ReadFromJsonAsync<ItemDto>();
            return item;
        }
        else
        {
            return null;
        }
    }

    public async Task<string?> CreateItem(CreateItemDto item)
    {
        var response = await _httpClient.PostAsJsonAsync($"api/Item/Create", item);
        if (response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            return message;
        }
        else
        {
            return null;
        }
    }

    public async Task<string?> UpdateItem(int id, UpdateItemDto item)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/Item/Update/{id}", item);
        if (response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            return message;
        }
        else
        {
            return null;
        }
    }

    public async Task<string?> DeleteItem(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/Item/Delete/{id}");
        if (response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            return message;
        }
        else
        {
            return null;
        }
    }
}
