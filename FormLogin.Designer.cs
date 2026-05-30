partial class FormLogin
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.txtUsuario = new System.Windows.Forms.TextBox();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.btnIngresar = new System.Windows.Forms.Button();
        this.lblUsuario = new System.Windows.Forms.Label();
        this.lblPassword = new System.Windows.Forms.Label();
        this.SuspendLayout();

        this.lblUsuario.Text = "Usuario:";
        this.lblUsuario.Location = new System.Drawing.Point(20, 20);
        this.lblUsuario.Size = new System.Drawing.Size(60, 20);

        this.txtUsuario.Location = new System.Drawing.Point(90, 17);
        this.txtUsuario.Size = new System.Drawing.Size(180, 23);

        this.lblPassword.Text = "Contraseña:";
        this.lblPassword.Location = new System.Drawing.Point(20, 55);
        this.lblPassword.Size = new System.Drawing.Size(70, 20);

        this.txtPassword.Location = new System.Drawing.Point(90, 52);
        this.txtPassword.Size = new System.Drawing.Size(180, 23);
        this.txtPassword.PasswordChar = '*';

        this.btnIngresar.Text = "Ingresar";
        this.btnIngresar.Location = new System.Drawing.Point(90, 90);
        this.btnIngresar.Size = new System.Drawing.Size(180, 30);
        this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);

        this.ClientSize = new System.Drawing.Size(300, 150);
        this.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.lblUsuario, this.txtUsuario,
            this.lblPassword, this.txtPassword,
            this.btnIngresar
        });
        this.Text = "Login";
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.TextBox txtUsuario, txtPassword;
    private System.Windows.Forms.Button btnIngresar;
    private System.Windows.Forms.Label lblUsuario, lblPassword;
}