using System.Data;
using Microsoft.Data.SqlClient;
using LostAndFoundDesktop.Models;

namespace LostAndFoundDesktop.Repo;

public class ItemRepository
{
    private readonly DatabaseConnection db;
    public ItemRepository(DatabaseConnection db)
    { this.db = db; }

    
    public DataTable GetAll()
    {
        using SqlConnection con = db.GetConnection();
        using SqlDataAdapter da = new SqlDataAdapter(
            "SELECT ItemID, ItemName, Description, ItemType, Status, ReportDate, CategoryID, LocationID, ReportedBy FROM Items ORDER BY ItemID DESC", con);
        DataTable table = new DataTable();
        da.Fill(table);
        return table;
    }

    
    public DataTable Search(string text)
    {
        using SqlConnection con = db.GetConnection();
        using SqlCommand cmd = new SqlCommand(
            "SELECT ItemID, ItemName, Description, ItemType, Status, ReportDate, CategoryID, LocationID, ReportedBy FROM Items WHERE ItemName LIKE @search OR Status LIKE @search ORDER BY ItemID DESC", con);
        cmd.Parameters.Add("@search", SqlDbType.NVarChar, 120).Value = "%" + text + "%";
        using SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable table = new DataTable();
        da.Fill(table);
        return table;
    }

    public void Add(Item item)
    {
        using SqlConnection con = db.GetConnection(); 
        con.Open();
        using SqlCommand cmd = new SqlCommand(@"INSERT INTO Items(ItemName,Description,ItemType,Status,ReportDate,CategoryID,LocationID,ReportedBy)
            VALUES(@name,@description,@type,@status,@date,@category,@location,@user)", con);
        AddParameters(cmd,item); 
        cmd.ExecuteNonQuery();
    }

    public void Update(Item item)
    {
        using SqlConnection con = db.GetConnection();
        con.Open();
        using SqlCommand cmd = new SqlCommand(@"UPDATE Items SET ItemName=@name,Description=@description,ItemType=@type,
            Status=@status,ReportDate=@date,CategoryID=@category,LocationID=@location WHERE ItemID=@id", con);
        AddParameters(cmd,item); cmd.Parameters.Add("@id",SqlDbType.Int).Value=item.ItemId; 
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using SqlConnection con = db.GetConnection(); 
        con.Open();
        using SqlCommand cmd = new SqlCommand("DELETE FROM Items WHERE ItemID=@id",con);
        cmd.Parameters.Add("@id",SqlDbType.Int).Value=id; 
        cmd.ExecuteNonQuery();
    }

    private static void AddParameters(SqlCommand cmd, Item item)
    {
        cmd.Parameters.Add("@name",SqlDbType.NVarChar,100).Value=item.ItemName;
        cmd.Parameters.Add("@description",SqlDbType.NVarChar,500).Value=item.Description;
        cmd.Parameters.Add("@type",SqlDbType.NVarChar,10).Value=item.ItemType;
        cmd.Parameters.Add("@status",SqlDbType.NVarChar,20).Value=item.Status;
        cmd.Parameters.Add("@date",SqlDbType.Date).Value=item.ReportDate.Date;
        cmd.Parameters.Add("@category",SqlDbType.Int).Value=item.CategoryId;
        cmd.Parameters.Add("@location",SqlDbType.Int).Value=item.LocationId;
        if (item.ReportedBy > 0) cmd.Parameters.Add("@user",SqlDbType.Int).Value=item.ReportedBy;
    }

    public DataTable GetCategories()
    {
        using SqlConnection con=db.GetConnection(); 
        using SqlDataAdapter da=new SqlDataAdapter("SELECT CategoryID,CategoryName FROM Categories ORDER BY CategoryName",con);
        DataTable t=new DataTable();
        da.Fill(t); 
        return t;
    }
    public DataTable GetLocations()
    {
        using SqlConnection con=db.GetConnection(); 
        using SqlDataAdapter da=new SqlDataAdapter("SELECT LocationID,LocationName FROM Locations ORDER BY LocationName",con);
        DataTable t=new DataTable();
        da.Fill(t); 
        return t;
    }

   
    public DataTable GetHistory()
    {
        using SqlConnection con = db.GetConnection();
        using SqlDataAdapter da = new SqlDataAdapter(
            "SELECT HistoryID, UserID, ActionText, ActionDate FROM History ORDER BY ActionDate DESC", con);
        DataTable table = new DataTable();
        da.Fill(table);
        return table;
    }

    public int GetDefaultUserId()
    {
        using SqlConnection con=db.GetConnection();
        con.Open();
        using SqlCommand cmd=new SqlCommand("SELECT TOP 1 UserID FROM Users ORDER BY UserID",con);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
    public void AddHistory(int? userId,string action)
    {
        using SqlConnection con=db.GetConnection();
        con.Open();
        using SqlCommand cmd=new SqlCommand("INSERT INTO History(UserID,ActionText) VALUES(@user,@action)",con);
        cmd.Parameters.Add("@user",SqlDbType.Int).Value=(object?)userId ?? DBNull.Value;
        cmd.Parameters.Add("@action",SqlDbType.NVarChar,250).Value=action;
        cmd.ExecuteNonQuery();
    }
}
