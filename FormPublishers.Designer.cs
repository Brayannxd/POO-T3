partial class FormPublishers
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
        this.txtName = new System.Windows.Forms.TextBox();
        this.txtCity = new System.Windows.Forms.TextBox();
        this.txtState = new System.Windows.Forms.TextBox();
        this.txtCountry = new System.Windows.Forms.TextBox();
        this.btnGuardar = new System.Windows.Forms.Button();
        this.btnEliminar = new System.Windows.Forms.Button();
        this.dgv = new System.Windows.Forms.DataGridView();
        this.SuspendLayout();

        string[] labels = { "ID:", "Nombre:", "Ciudad:", "Estado:", "País:" };
        System.Windows.Forms.TextBox[] txts = { txtId, txtName, txtCity, txtState, txtCountry };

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

        this.btnGuardar.Text = "Guardar";
        this.btnGuardar.Location = new System.Drawing.Point(85, 165);
        this.btnGuardar.Size = new System.Drawing.Size(90, 30);
        this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

        this.btnEliminar.Text = "Eliminar";
        this.btnEliminar.Location = new System.Drawing.Point(185, 165);
        this.btnEliminar.Size = new System.Drawing.Size(90, 30);
        this.btnEliminar.BackColor = System.Drawing.Color.LightCoral;
        this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

        this.dgv.Location = new System.Drawing.Point(10, 210);
        this.dgv.Size = new System.Drawing.Size(560, 200);
        this.dgv.ReadOnly = true;
        this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);

        this.Controls.AddRange(new System.Windows.Forms.Control[] { btnGuardar, btnEliminar, dgv });
        this.ClientSize = new System.Drawing.Size(580, 425);
        this.Text = "Publishers";
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.TextBox txtId, txtName, txtCity, txtState, txtCountry;
    private System.Windows.Forms.Button btnGuardar, btnEliminar;
    private System.Windows.Forms.DataGridView dgv;
}