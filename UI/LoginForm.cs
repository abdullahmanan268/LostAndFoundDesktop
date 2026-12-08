using LostAndFoundDesktop.Models;
using LostAndFoundDesktop.Services;

namespace LostAndFoundDesktop.UI;

public partial class LoginForm : Form
{
    private AuthService auth;
    private ItemService items;
    private string selectedRole;

    public LoginForm(AuthService authService, ItemService itemService, string role)
    {
        InitializeComponent();
        auth = authService;
        items = itemService;
        selectedRole = role;
        lblRole.Text = role + " Login";
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            User user = auth.Login(txtUsername.Text.Trim(), txtPassword.Text);
            if (user == null || user.RoleName != selectedRole)
            {
                MessageBox.Show("Incorrect username, password or account type.");
                return;
            }

            this.Hide();
            MainForm main = new MainForm(user, items);
            main.ShowDialog();
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Login Error");
        }
    }

    private void btnBack_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
