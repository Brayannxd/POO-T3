partial class FormEmployee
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
        this.txtFname = new System.Windows.Forms.TextBox();
        this.txtMinit = new System.Windows.Forms.TextBox();
        this.txtLname = new System.Windows.Forms.TextBox();
        this.txtJobId = new System.Windows.Forms.TextBox();
        this.txtJobLvl = new System.Windows.Forms.TextBox();
        this.txtPubId = new System.Windows.Forms.TextBox();
        this.txtHireDate = new System.Windows.Forms.TextBox();
        this.btnGuardar = new System.Windows.Forms.Button();
        this.btnEliminar = new System.Windows.Forms.Button();
        this.dgv = new System.Windows.Forms.DataGridView();
        this.SuspendLayout();

        string[] labels = { "ID:", "Nombre:", "Inicial:", "Apellido:", "Job ID:", "Job Nivel:", "Pub ID:", "Fecha Contrato:" };
        System.Windows.Forms.TextBox[] txts = { txtId, txtFname, txtMinit, txtLname, txtJobId, txtJobLvl, txtPubId, txtHireDate };

        for (int i = 0; i < labels.Length; i++)
        {
            var lbl = new System.Windows.Forms.Label();
            lbl.Text = labels[i];
            lbl.Location = new System.Drawing.Point(10, 15 + i * 30);
            lbl.Size = new System.Drawing.Size(90, 20);
            this.Controls.Add(lbl);

            txts[i].Location = new System.Drawing.Point(105, 12 + i * 30);
            txts[i].Size = new System.Drawing.Size(180, 23);
            this.Controls.Add(txts[i]);
        }

        this.btnGuardar.Text = "Guardar";
        this.btnGuardar.Location = new System.Drawing.Point(105, 255);
        this.btnGuardar.Size = new System.Drawing.Size(85, 30);
        this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

        this.btnEliminar.Text = "Eliminar";
        this.btnEliminar.Location = new System.Drawing.Point(200, 255);
        this.btnEliminar.Size = new System.Drawing.Size(85, 30);
        this.btnEliminar.BackColor = System.Drawing.Color.LightCoral;
        this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

        this.dgv.Location = new System.Drawing.Point(10, 300);
        this.dgv.Size = new System.Drawing.Size(560, 200);
        this.dgv.ReadOnly = true;
        this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);

        this.Controls.AddRange(new System.Windows.Forms.Control[] { btnGuardar, btnEliminar, dgv });
        this.ClientSize = new System.Drawing.Size(580, 515);
        this.Text = "Employee";
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.TextBox txtId, txtFname, txtMinit, txtLname, txtJobId, txtJobLvl, txtPubId, txtHireDate;
    private System.Windows.Forms.Button btnGuardar, btnEliminar;
    private System.Windows.Forms.DataGridView dgv;
}