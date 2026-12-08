namespace LostAndFoundDesktop.UI;

partial class HistoryForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblHeading;
    private DataGridView gridHistory;
    private Button btnRefresh, btnClose;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblHeading = new Label(); gridHistory = new DataGridView(); btnRefresh = new Button(); btnClose = new Button(); ((System.ComponentModel.ISupportInitialize)gridHistory).BeginInit(); SuspendLayout();
        lblHeading.AutoSize = true; lblHeading.Font = new Font("Segoe UI", 17F, FontStyle.Bold); lblHeading.Location = new Point(20, 18); lblHeading.Text = "Admin Activity History";
        gridHistory.AllowUserToAddRows = false; gridHistory.ReadOnly = true; gridHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect; gridHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; gridHistory.Location = new Point(20, 70); gridHistory.Size = new Size(840, 360);
        btnRefresh.Location = new Point(20, 450); btnRefresh.Size = new Size(110, 35); btnRefresh.Text = "Refresh"; btnRefresh.Click += btnRefresh_Click;
        btnClose.Location = new Point(145, 450); btnClose.Size = new Size(110, 35); btnClose.Text = "Close"; btnClose.Click += btnClose_Click;
        AutoScaleDimensions = new SizeF(8F, 20F); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(880, 510); Controls.Add(lblHeading); Controls.Add(gridHistory); Controls.Add(btnRefresh); Controls.Add(btnClose); Name = "HistoryForm"; StartPosition = FormStartPosition.CenterParent; Text = "History";
        ((System.ComponentModel.ISupportInitialize)gridHistory).EndInit(); ResumeLayout(false); PerformLayout();
    }
}
