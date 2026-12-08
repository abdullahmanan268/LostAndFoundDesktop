namespace LostAndFoundDesktop.Models;


public class Item
{
    private int itemId;
    private string itemName = "";
    private string description = "";
    private string itemType = "Lost";
    private string status = "Open";
    private DateTime reportDate = DateTime.Today;
    private int categoryId;
    private int locationId;
    private int reportedBy;

    public int ItemId
    {
        get {
            return itemId; }
        set { 
            itemId = value; }
    }

    public string ItemName
    {
        get { 
            return itemName; }
        set { 
            itemName = value; }
    }

    public string Description
    {
        get {
            return description; }
        set { 
            description = value; }
    }

    public string ItemType
    {
        get { 
            return itemType; }
        set { 
            itemType = value; }
    }

    public string Status
    {
        get { 
            return status; }
        set { 
            status = value; }
    }

    public DateTime ReportDate
    {
        get { 
            return reportDate; }
        set { 
            reportDate = value; }
    }

    public int CategoryId
    {
        get { 
            return categoryId; }
        set { 
            categoryId = value; }
    }

    public int LocationId
    {
        get { 
            return locationId; }
        set { 
            locationId = value; }
    }

    public int ReportedBy
    {
        get { 
            return reportedBy; }
        set { 
            reportedBy = value; }
    }
}
