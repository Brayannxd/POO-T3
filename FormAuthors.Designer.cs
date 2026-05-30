partial class FormAuthors
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.txtId = new System.Windows.Forms.TextBox();
        this.txtLname = new System.Windows.Forms.TextBox();
        this.txtFname = new System.Windows.Forms.TextBox();
        this.txtPhone = new System.Windows.Forms.TextBox();
        this.txtAddress = new System.Windows.Forms.TextBox();
        this.txtCity = new System.Windows.Forms.TextBox();
        this.txtState = new System.Windows.Forms.TextBox();
        this.txtZip = new System.Windows.Forms.TextBox();
        this.chkContract = new System.Windows.Forms.CheckBox();
        this.btnGuardar = new System.Windows.Forms.Button();
        this.btnEliminar = new System.Windows.Forms.Button();
        this.dgv = new System.Windows.Forms.DataGridView();
        this.SuspendLayout();

        string[] labels = { "ID:", "Apellido:", "Nombre:", "Teléfono:", "Dirección:", "Ciudad:", "Estado:", "Zip:" };
        System.Windows.Forms.TextBox[] txts = { txtId, txtLname, txtFname, txtPhone, txtAddress, txtCity, txtState, txtZip };

        for (int i = 0; i < labels.Length; i++)
        {
            var lbl = new System.Windows.Forms.Label();
            lbl.Text = labels[i];
            lbl.Location = new System.Drawing.Point(10, 15 + i * 30);
            lbl.Size = new System.Drawing.Size(70, 20);
            this.Controls.Add(lbl);

            txts[i].Location = new System.Drawing.Point(85, 12 + i * 30);
            txts[i].Size = new System.Drawing.Size(200, 23);
            this.Controls.Add(txts[i]);
        }

        this.chkContract.Text = "Contrato";
        this.chkContract.Location = new System.Drawing.Point(85, 252);
        this.Controls.Add(this.chkContract);

        this.btnGuardar.Text = "Guardar";
        this.btnGuardar.Location = new System.Drawing.Point(85, 285);
        this.btnGuardar.Size = new System.Drawing.Size(90, 30);
        this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

        this.btnEliminar.Text = "Eliminar";
        this.btnEliminar.Location = new System.Drawing.Point(185, 285);
        this.btnEliminar.Size = new System.Drawing.Size(90, 30);
        this.btnEliminar.BackColor = System.Drawing.Color.LightCoral;
        this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

        this.dgv.Location = new System.Drawing.Point(10, 330);
        this.dgv.Size = new System.Drawing.Size(560, 200);
        this.dgv.ReadOnly = true;
        this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);

        this.Controls.AddRange(new System.Windows.Forms.Control[] { btnGuardar, btnEliminar, dgv });
        this.ClientSize = new System.Drawing.Size(580, 545);
        this.Text = "Authors";
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.TextBox txtId, txtLname, txtFname, txtPhone, txtAddress, txtCity, txtState, txtZip;
    private System.Windows.Forms.CheckBox chkContract;
    private System.Windows.Forms.Button btnGuardar, btnEliminar;
    private System.Windows.Forms.DataGridView dgv;
}