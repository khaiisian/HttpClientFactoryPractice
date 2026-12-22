using HttpClientFactoryPractice.Console.Model;

namespace HttpClientFactoryPractice.Console.Service
{
    public interface IItemService
    {
        Task<string?> CreateItem(CreateItemDto item);
        Task<string?> DeleteItem(int id);
        Task<List<ItemDto>?> GetAllItem();
        Task<ItemDto?> GetDetail(int id);
        Task<string?> UpdateItem(int id, UpdateItemDto item);
    }
}