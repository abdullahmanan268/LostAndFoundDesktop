using System.Data;
using LostAndFoundDesktop.Models;
using LostAndFoundDesktop.Services;

namespace LostAndFoundDesktop.UI;

public partial class MainForm : Form
{
    private User currentUser;
    private ItemService service;
    private int selectedId = 0;

    public MainForm(User user, ItemService itemService)
    {
        InitializeComponent();
        currentUser = user;
        service = itemService;
        lblWelcome.Text = "Welcome, " + currentUser.FullName + " (" + currentUser.RoleName + ")";

        if (currentUser.CanDeleteItems == false)
        {
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnHistory.Visible = false;
        }

        LoadLookups();
        LoadItems();
    }

    private void LoadLookups()
    {
        cmbCategory.DataSource = service.GetCategories();
        cmbCategory.DisplayMember = "CategoryName";
        cmbCategory.ValueMember = "CategoryID";

        cmbLocation.DataSource = service.GetLocations();
        cmbLocation.DisplayMember = "LocationName";
        cmbLocation.ValueMember = "LocationID";
    }

    private void LoadItems()
    {
        try
        {
            gridItems.DataSource = service.GetAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private Item ReadForm()
    {
        Item item = new Item();
        item.ItemId = selectedId;
        item.ItemName = txtItemName.Text.Trim();
        item.Description = txtDescription.Text.Trim();
        item.ItemType = cmbType.Text;
        item.Status = cmbStatus.Text;
        item.ReportDate = dateReport.Value;
        item.CategoryId = Convert.ToInt32(cmbCategory.SelectedValue);
        item.LocationId = Convert.ToInt32(cmbLocation.SelectedValue);
        item.ReportedBy = currentUser.UserId;
        return item;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            service.Add(ReadForm());
            MessageBox.Show("Item added successfully.");
            ClearFields();
            LoadItems();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selectedId == 0) { MessageBox.Show("Please select an item first."); return; }
        try
        {
            service.Update(ReadForm());
            MessageBox.Show("Item updated successfully.");
            LoadItems();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedId == 0) { MessageBox.Show("Please select an item first."); return; }
        DialogResult answer = MessageBox.Show("Do you want to delete this item?", "Confirm Delete", MessageBoxButtons.YesNo);
        if (answer == DialogResult.Yes)
        {
            try
            {
                service.Delete(selectedId, currentUser.UserId);
                MessageBox.Show("Item deleted successfully.");
                ClearFields();
                LoadItems();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        try { gridItems.DataSource = service.Search(txtSearch.Text.Trim()); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void btnShowAll_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        LoadItems();
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
    }

    private void ClearFields()
    {
        selectedId = 0;
        txtItemName.Clear();
        txtDescription.Clear();
        txtSearch.Clear();
        cmbType.SelectedIndex = 0;
        cmbStatus.SelectedIndex = 0;
        if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        if (cmbLocation.Items.Count > 0) cmbLocation.SelectedIndex = 0;
        dateReport.Value = DateTime.Today;
        gridItems.ClearSelection();
    }

    private void btnHistory_Click(object sender, EventArgs e)
    {
        HistoryForm history = new HistoryForm(service);
        history.ShowDialog();
    }

    private void gridItems_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        DataGridViewRow row = gridItems.Rows[e.RowIndex];
        selectedId = Convert.ToInt32(row.Cells["ItemID"].Value);
        txtItemName.Text = row.Cells["ItemName"].Value.ToString();
        txtDescription.Text = row.Cells["Description"].Value.ToString();
        cmbType.Text = row.Cells["ItemType"].Value.ToString();
        cmbStatus.Text = row.Cells["Status"].Value.ToString();
        dateReport.Value = Convert.ToDateTime(row.Cells["ReportDate"].Value);
        cmbCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryID"].Value);
        cmbLocation.SelectedValue = Convert.ToInt32(row.Cells["LocationID"].Value);
    }
}
