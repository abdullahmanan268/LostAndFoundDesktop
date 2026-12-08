using LostAndFoundDesktop.Services;

namespace LostAndFoundDesktop.UI;

public partial class WelcomeForm : Form
{
    private AuthService auth;
    private ItemService items;

    public WelcomeForm(AuthService authService, ItemService itemService)
    {
        InitializeComponent();
        auth = authService;
        items = itemService;
    }

    private void btnAdmin_Click(object sender, EventArgs e)
    {
        this.Hide();
        LoginForm login = new LoginForm(auth, items, "Admin");
        login.ShowDialog();
        this.Show();
    }

    private void btnUser_Click(object sender, EventArgs e)
    {
        this.Hide();
        LoginForm login = new LoginForm(auth, items, "User");
        login.ShowDialog();
        this.Show();
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        DialogResult result = MessageBox.Show("Do you really want to exit?", "Confirm Exit",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result == DialogResult.Yes)
        {
            Application.Exit();
        }
    }
}
