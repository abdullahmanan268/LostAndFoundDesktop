using LostAndFoundDesktop.Services;

namespace LostAndFoundDesktop.UI;

public partial class HistoryForm : Form
{
    private ItemService service;

    public HistoryForm(ItemService itemService)
    {
        InitializeComponent();
        service = itemService;
        LoadHistory();
    }

    private void LoadHistory()
    {
        try
        {
            gridHistory.DataSource = service.GetHistory();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        LoadHistory();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
