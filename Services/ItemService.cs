using System.Data;
using LostAndFoundDesktop.Models;
using LostAndFoundDesktop.Repo;

namespace LostAndFoundDesktop.Services;

public class ItemService
{
    private ItemRepository repo;

    public ItemService(ItemRepository repository)
    {
        repo = repository;
    }

    public DataTable GetAll()
    {
        return repo.GetAll();
    }

    public DataTable Search(string text)
    {
        return repo.Search(text);
    }

    public DataTable GetCategories()
    {
        return repo.GetCategories();
    }

    public DataTable GetLocations()
    {
        return repo.GetLocations();
    }

    public DataTable GetHistory()
    {
        return repo.GetHistory();
    }

    public void Add(Item item)
    {
        Validate(item);
        repo.Add(item);
        repo.AddHistory(item.ReportedBy, "Added item: " + item.ItemName);
    }

    public void Update(Item item)
    {
        if (item.ItemId <= 0)
        {
            throw new Exception("Select an item first.");
        }

        Validate(item);
        repo.Update(item);
        repo.AddHistory(item.ReportedBy, "Updated item: " + item.ItemName);
    }

    public void Delete(int id, int userId)
    {
        if (id <= 0)
        {
            throw new Exception("Select an item first.");
        }

        repo.Delete(id);
        repo.AddHistory(userId, "Deleted item ID: " + id);
    }

    private void Validate(Item item)
    {
        if (item.ItemName == "" || item.ItemName == null)
        {
            throw new Exception("Item name is required.");
        }

        if (item.CategoryId <= 0 || item.LocationId <= 0)
        {
            throw new Exception("Select a category and location.");
        }
    }
}
