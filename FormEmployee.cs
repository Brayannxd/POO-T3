using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

public partial class FormEmployee : Form
{
    string cn = "Server=BRAYAN\\SQLEXPRESS;Database=pubs;Integrated Security=True;";

    public FormEmployee() { InitializeComponent(); Cargar(); }

    private void Cargar()
    {
        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM employee", cn);
        DataTable dt = new DataTable();
        da.Fill(dt);
        dgv.DataSource = dt;
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        using (SqlConnection con = new SqlConnection(cn))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO employee VALUES(@id,@fname,@minit,@lname,@jobid,@joblvl,@pubid,@hiredate)", con);
            cmd.Parameters.AddWithValue("@id", txtId.Text);
            cmd.Parameters.AddWithValue("@fname", txtFname.Text);
            cmd.Parameters.AddWithValue("@minit", txtMinit.Text);
            cmd.Parameters.AddWithValue("@lname", txtLname.Text);
            cmd.Parameters.AddWithValue("@jobid", short.Parse(txtJobId.Text));
            cmd.Parameters.AddWithValue("@joblvl", byte.Parse(txtJobLvl.Text));
            cmd.Parameters.AddWithValue("@pubid", txtPubId.Text);
            cmd.Parameters.AddWithValue("@hiredate", DateTime.Parse(txtHireDate.Text));
            cmd.ExecuteNonQuery();
        }
        Cargar();
    }

    private void btnEliminar_Click(object sender, EventArgs e)
    {
        if (txtId.Text == "") return;
        using (SqlConnection con = new SqlConnection(cn))
        {
            con.Open();
            new SqlCommand($"DELETE FROM employee WHERE emp_id='{txtId.Text}'", con).ExecuteNonQuery();
        }
        Cargar();
    }

    private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        DataGridViewRow r = dgv.Rows[e.RowIndex];
        txtId.Text = r.Cells[0].Value?.ToString();
        txtFname.Text = r.Cells[1].Value?.ToString();
        txtMinit.Text = r.Cells[2].Value?.ToString();
        txtLname.Text = r.Cells[3].Value?.ToString();
        txtJobId.Text = r.Cells[4].Value?.ToString();
        txtJobLvl.Text = r.Cells[5].Value?.ToString();
        txtPubId.Text = r.Cells[6].Value?.ToString();
        txtHireDate.Text = r.Cells[7].Value?.ToString();
    }
}