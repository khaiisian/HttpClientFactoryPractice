using HttpClientFactoryPractice.Console.Model;
using HttpClientFactoryPractice.Console.Service;
using System.Net.Http.Json;

#region CURD Client Call Sample
//using var client = new HttpClient();

//Console.WriteLine("Starts calling client.");

#region GetLst
//string url = "https://localhost:7212/api/Item/List";
//var response = await client.GetAsync(url);
//Console.WriteLine(response);

//var json = await response.Content.ReadAsStringAsync();
//Console.WriteLine(json);

//var lst = await response.Content
//            .ReadFromJsonAsync<List<ItemDto>>();

//Console.WriteLine(lst);

//foreach(var item in lst)
//{
//    Console.WriteLine("Item ID: "+ item.ItemId);
//    Console.WriteLine("Item Name: "+ item.ItemName);
//    Console.WriteLine("Item Price: "+ item.ItemPrice);
//    Console.WriteLine("Delete Flag: " + item.DeleteFlag);
//    Console.WriteLine("-----------------------------------");
//}
#endregion

#region GetDetail
//Console.WriteLine("Detail--------------------------------------------------------------------");
//var detailResponse = await client.GetAsync("https://localhost:7212/api/Item/Detail/1");

//var detil = await detailResponse.Content.ReadFromJsonAsync<ItemDto>();
//Console.WriteLine("Item ID: " + detil.ItemId);
//Console.WriteLine("Item Name: " + detil.ItemName);
//Console.WriteLine("Item Price: " + detil.ItemPrice);
//Console.WriteLine("Delete Flag: " + detil.DeleteFlag);
//Console.WriteLine("-----------------------------------");
#endregion

#region Create
//var newItem = new CreateItemDto
//{
//    ItemName = "New Item",
//    ItemPrice = 1000
//};

//var postResponse = await client.PostAsJsonAsync(
//    "https://localhost:7212/api/Item/Create",
//    newItem
//);

//string message = await postResponse.Content.ReadAsStringAsync();
//Console.WriteLine(message);
#endregion

#region Update
//var updateItem = new UpdateItemDto
//{
//    ItemName = "Update Item",
//    ItemPrice = 5
//};

//var updateResponse = await client.PutAsJsonAsync(
//    "https://localhost:7212/api/Item/Update/6",
//    updateItem
//);

//string message = await updateResponse.Content.ReadAsStringAsync();
//Console.WriteLine(message);
#endregion

#region Delete
//var deleteResponse = await client.DeleteAsync(
//    "https://localhost:7212/api/Item/Delete/6"
//    );

//string message = await deleteResponse.Content.ReadAsStringAsync();
//Console.WriteLine(message);
#endregion

#endregion


var httpClient = new HttpClient()
{
    BaseAddress = new Uri("https://localhost:7212/")
};

IItemService itemService = new ItemService(httpClient);

#region ItemList
var lst = await itemService.GetAllItem();

if (lst is null)
{
    Console.WriteLine("No Items");
} else
{
    foreach (var item in lst)
    {
        Console.WriteLine("Item ID: " + item.ItemId);
        Console.WriteLine("Item Name: " + item.ItemName);
        Console.WriteLine("Item Price: " + item.ItemPrice);
        Console.WriteLine("Delete Flag: " + item.DeleteFlag);
    }
}
#endregion

#region Detail
var detail = await itemService.GetDetail(1);
if (detail is null)
{
    Console.WriteLine("No Items");
}
else
{
    Console.WriteLine("Item ID: " + detail.ItemId);
    Console.WriteLine("Item Name: " + detail.ItemName);
    Console.WriteLine("Item Price: " + detail.ItemPrice);
    Console.WriteLine("Delete Flag: " + detail.DeleteFlag);
}
#endregion

#region Create
var newItem = new CreateItemDto
{
    ItemName = "New",
    ItemPrice = 5000,
};
var createMessage = await itemService.CreateItem(newItem);
Console.WriteLine(createMessage);
#endregion

#region Update
var updateItem = new UpdateItemDto
{
    ItemName = "Update",
    ItemPrice = 2000,
};
var updateMessage = await itemService.UpdateItem(7, updateItem);
Console.WriteLine(updateMessage);
#endregion

#region Delete
var deleteMessage = await itemService.DeleteItem(5);
Console.WriteLine(deleteMessage);
#endregion

Console.ReadKey();