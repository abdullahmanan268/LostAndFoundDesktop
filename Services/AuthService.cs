using Microsoft.Data.SqlClient;
using System.Data;
using LostAndFoundDesktop.Models;
using LostAndFoundDesktop.Repo;

namespace LostAndFoundDesktop.Services;

public class AuthService
{
    private readonly DatabaseConnection db;
    public AuthService(DatabaseConnection db)
    { this.db = db; }

    public User? Login(string username,string password)
    {
        using SqlConnection con=db.GetConnection();
        con.Open();
        using SqlCommand cmd=new SqlCommand("SELECT UserID,FullName,Username,UserRole FROM Users WHERE Username=@username AND PasswordText=@password",con);
        cmd.Parameters.Add("@username",SqlDbType.NVarChar,50).Value=username;
        cmd.Parameters.Add("@password",SqlDbType.NVarChar,100).Value=password;
        using SqlDataReader reader=cmd.ExecuteReader();
        if(!reader.Read())
            return null;
        User user = reader["UserRole"].ToString()=="Admin" ? new Admin() : new User();
        user.UserId=Convert.ToInt32(reader["UserID"]);
        user.FullName=reader["FullName"].ToString()!;
        user.Username=reader["Username"].ToString()!;
        return user;
    }
}
