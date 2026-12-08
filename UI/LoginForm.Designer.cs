namespace LostAndFoundDesktop.UI;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblRole, lblUsername, lblPassword;
    private TextBox txtUsername, txtPassword;
    private Button btnLogin, btnBack;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblRole = new Label(); lblUsername = new Label(); lblPassword = new Label(); txtUsername = new TextBox(); txtPassword = new TextBox(); btnLogin = new Button(); btnBack = new Button(); SuspendLayout();
        lblRole.AutoSize = true; lblRole.Font = new Font("Segoe UI", 17F, FontStyle.Bold); lblRole.Location = new Point(115, 28); lblRole.Name = "lblRole"; lblRole.Size = new Size(150, 40); lblRole.Text = "Login";
        lblUsername.AutoSize = true; lblUsername.Location = new Point(42, 105); lblUsername.Name = "lblUsername"; lblUsername.Size = new Size(75, 20); lblUsername.Text = "Username";
        txtUsername.Location = new Point(145, 100); txtUsername.Name = "txtUsername"; txtUsername.Size = new Size(220, 27);
        lblPassword.AutoSize = true; lblPassword.Location = new Point(42, 155); lblPassword.Name = "lblPassword"; lblPassword.Size = new Size(70, 20); lblPassword.Text = "Password";
        txtPassword.Location = new Point(145, 150); txtPassword.Name = "txtPassword"; txtPassword.PasswordChar = '*'; txtPassword.Size = new Size(220, 27);
        btnLogin.Location = new Point(145, 205); btnLogin.Name = "btnLogin"; btnLogin.Size = new Size(105, 35); btnLogin.Text = "Login"; btnLogin.UseVisualStyleBackColor = true; btnLogin.Click += btnLogin_Click;
        btnBack.Location = new Point(260, 205); btnBack.Name = "btnBack"; btnBack.Size = new Size(105, 35); btnBack.Text = "Back"; btnBack.UseVisualStyleBackColor = true; btnBack.Click += btnBack_Click;
        AcceptButton = btnLogin; AutoScaleDimensions = new SizeF(8F, 20F); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(420, 290); Controls.Add(lblRole); Controls.Add(lblUsername); Controls.Add(txtUsername); Controls.Add(lblPassword); Controls.Add(txtPassword); Controls.Add(btnLogin); Controls.Add(btnBack); Name = "LoginForm"; StartPosition = FormStartPosition.CenterParent; Text = "Login"; ResumeLayout(false); PerformLayout();
    }
}
