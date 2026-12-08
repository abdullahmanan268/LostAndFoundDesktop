namespace LostAndFoundDesktop.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblHeading, lblWelcome, lblItemName, lblDescription, lblType, lblStatus, lblCategory, lblLocation, lblDate, lblSearch;
    private TextBox txtItemName, txtDescription, txtSearch;
    private ComboBox cmbType, cmbStatus, cmbCategory, cmbLocation;
    private DateTimePicker dateReport;
    private Button btnAdd, btnUpdate, btnDelete, btnHistory, btnClear, btnSearch, btnShowAll;
    private DataGridView gridItems;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblHeading = new Label(); lblWelcome = new Label(); lblItemName = new Label(); lblDescription = new Label(); lblType = new Label(); lblStatus = new Label(); lblCategory = new Label(); lblLocation = new Label(); lblDate = new Label(); lblSearch = new Label();
        txtItemName = new TextBox(); txtDescription = new TextBox(); txtSearch = new TextBox(); cmbType = new ComboBox(); cmbStatus = new ComboBox(); cmbCategory = new ComboBox(); cmbLocation = new ComboBox(); dateReport = new DateTimePicker();
        btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button(); btnHistory = new Button(); btnClear = new Button(); btnSearch = new Button(); btnShowAll = new Button(); gridItems = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)gridItems).BeginInit(); SuspendLayout();
        lblHeading.AutoSize = true; lblHeading.Font = new Font("Segoe UI", 17F, FontStyle.Bold); lblHeading.Location = new Point(20, 15); lblHeading.Text = "Lost and Found Management System";
        lblWelcome.AutoSize = true; lblWelcome.Location = new Point(790, 25); lblWelcome.Text = "Welcome";
        lblItemName.AutoSize = true; lblItemName.Location = new Point(20, 75); lblItemName.Text = "Item name"; txtItemName.Location = new Point(125, 70); txtItemName.Size = new Size(300, 27);
        lblDescription.AutoSize = true; lblDescription.Location = new Point(470, 75); lblDescription.Text = "Description"; txtDescription.Location = new Point(565, 70); txtDescription.Size = new Size(500, 27);
        lblType.AutoSize = true; lblType.Location = new Point(20, 120); lblType.Text = "Type"; cmbType.DropDownStyle = ComboBoxStyle.DropDownList; cmbType.Items.AddRange(new object[] { "Lost", "Found" }); cmbType.Location = new Point(125, 115); cmbType.Size = new Size(130, 28); cmbType.SelectedIndex = 0;
        lblStatus.AutoSize = true; lblStatus.Location = new Point(280, 120); lblStatus.Text = "Status"; cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList; cmbStatus.Items.AddRange(new object[] { "Open", "Claimed", "Returned" }); cmbStatus.Location = new Point(345, 115); cmbStatus.Size = new Size(130, 28); cmbStatus.SelectedIndex = 0;
        lblCategory.AutoSize = true; lblCategory.Location = new Point(500, 120); lblCategory.Text = "Category"; cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList; cmbCategory.Location = new Point(575, 115); cmbCategory.Size = new Size(170, 28);
        lblLocation.AutoSize = true; lblLocation.Location = new Point(770, 120); lblLocation.Text = "Location"; cmbLocation.DropDownStyle = ComboBoxStyle.DropDownList; cmbLocation.Location = new Point(850, 115); cmbLocation.Size = new Size(215, 28);
        lblDate.AutoSize = true; lblDate.Location = new Point(20, 165); lblDate.Text = "Report date"; dateReport.Location = new Point(125, 160); dateReport.Size = new Size(180, 27);
        lblSearch.AutoSize = true; lblSearch.Location = new Point(500, 165); lblSearch.Text = "Search"; txtSearch.Location = new Point(575, 160); txtSearch.Size = new Size(300, 27);
        btnAdd.Location = new Point(20, 205); btnAdd.Size = new Size(90, 32); btnAdd.Text = "Add Item"; btnAdd.Click += btnAdd_Click;
        btnUpdate.Location = new Point(120, 205); btnUpdate.Size = new Size(90, 32); btnUpdate.Text = "Update"; btnUpdate.Click += btnUpdate_Click;
        btnDelete.Location = new Point(220, 205); btnDelete.Size = new Size(90, 32); btnDelete.Text = "Delete"; btnDelete.Click += btnDelete_Click;
        btnHistory.Location = new Point(320, 205); btnHistory.Size = new Size(90, 32); btnHistory.Text = "History"; btnHistory.Click += btnHistory_Click;
        btnClear.Location = new Point(420, 205); btnClear.Size = new Size(90, 32); btnClear.Text = "Clear"; btnClear.Click += btnClear_Click;
        btnSearch.Location = new Point(520, 205); btnSearch.Size = new Size(90, 32); btnSearch.Text = "Search"; btnSearch.Click += btnSearch_Click;
        btnShowAll.Location = new Point(620, 205); btnShowAll.Size = new Size(90, 32); btnShowAll.Text = "Show All"; btnShowAll.Click += btnShowAll_Click;
        gridItems.AllowUserToAddRows = false; gridItems.ReadOnly = true; gridItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect; gridItems.MultiSelect = false; gridItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; gridItems.Location = new Point(20, 255); gridItems.Size = new Size(1045, 390); gridItems.CellClick += gridItems_CellClick;
        AutoScaleDimensions = new SizeF(8F, 20F); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(1090, 670); Controls.AddRange(new Control[] { lblHeading, lblWelcome, lblItemName, txtItemName, lblDescription, txtDescription, lblType, cmbType, lblStatus, cmbStatus, lblCategory, cmbCategory, lblLocation, cmbLocation, lblDate, dateReport, lblSearch, txtSearch, btnAdd, btnUpdate, btnDelete, btnHistory, btnClear, btnSearch, btnShowAll, gridItems }); Name = "MainForm"; StartPosition = FormStartPosition.CenterScreen; Text = "Lost and Found System";
        ((System.ComponentModel.ISupportInitialize)gridItems).EndInit(); ResumeLayout(false); PerformLayout();
    }
}
