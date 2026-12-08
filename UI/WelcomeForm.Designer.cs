namespace LostAndFoundDesktop.UI;

partial class WelcomeForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Label lblMessage;
    private Button btnAdmin;
    private Button btnUser;
    private Button btnExit;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label(); lblMessage = new Label(); btnAdmin = new Button(); btnUser = new Button(); btnExit = new Button();
        SuspendLayout();
        lblTitle.AutoSize = true; lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblTitle.Location = new Point(105, 45); lblTitle.Name = "lblTitle"; lblTitle.Size = new Size(390, 46); lblTitle.Text = "LOST AND FOUND SYSTEM";
        lblMessage.AutoSize = true; lblMessage.Font = new Font("Segoe UI", 11F); lblMessage.Location = new Point(165, 112); lblMessage.Name = "lblMessage"; lblMessage.Size = new Size(270, 25); lblMessage.Text = "Welcome! Please select your role.";
        btnAdmin.Location = new Point(190, 180); btnAdmin.Name = "btnAdmin"; btnAdmin.Size = new Size(220, 42); btnAdmin.Text = "Admin"; btnAdmin.UseVisualStyleBackColor = true; btnAdmin.Click += btnAdmin_Click;
        btnUser.Location = new Point(190, 240); btnUser.Name = "btnUser"; btnUser.Size = new Size(220, 42); btnUser.Text = "User"; btnUser.UseVisualStyleBackColor = true; btnUser.Click += btnUser_Click;
        btnExit.Location = new Point(190, 300); btnExit.Name = "btnExit"; btnExit.Size = new Size(220, 42); btnExit.Text = "Exit"; btnExit.UseVisualStyleBackColor = true; btnExit.Click += btnExit_Click;
        AutoScaleDimensions = new SizeF(8F, 20F); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(600, 390); Controls.Add(lblTitle); Controls.Add(lblMessage); Controls.Add(btnAdmin); Controls.Add(btnUser); Controls.Add(btnExit); Name = "WelcomeForm"; StartPosition = FormStartPosition.CenterScreen; Text = "Welcome - Lost and Found";
        ResumeLayout(false); PerformLayout();
    }
}
