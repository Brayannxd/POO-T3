partial class FormMenu
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.btnAuthors = new System.Windows.Forms.Button();
        this.btnPublishers = new System.Windows.Forms.Button();
        this.btnTitles = new System.Windows.Forms.Button();
        this.btnStores = new System.Windows.Forms.Button();
        this.btnEmployee = new System.Windows.Forms.Button();
        this.btnJobs = new System.Windows.Forms.Button();
        this.SuspendLayout();

        string[] textos = { "Authors", "Publishers", "Titles", "Stores", "Employee", "Jobs" };
        System.Windows.Forms.Button[] btns = { btnAuthors, btnPublishers, btnTitles, btnStores, btnEmployee, btnJobs };
        System.EventHandler[] eventos = {
            btnAuthors_Click, btnPublishers_Click, btnTitles_Click,
            btnStores_Click, btnEmployee_Click, btnJobs_Click
        };

        for (int i = 0; i < btns.Length; i++)
        {
            btns[i].Text = textos[i];
            btns[i].Size = new System.Drawing.Size(200, 35);
            btns[i].Location = new System.Drawing.Point(50, 20 + i * 45);
            btns[i].Click += eventos[i];
        }

        this.ClientSize = new System.Drawing.Size(300, 300);
        this.Controls.AddRange(btns);
        this.Text = "Menú Principal";
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.Button btnAuthors, btnPublishers, btnTitles, btnStores, btnEmployee, btnJobs;
}