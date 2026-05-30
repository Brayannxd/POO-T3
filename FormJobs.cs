using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

public partial class FormJobs : Form
{
    string cn = "Server=BRAYAN\\SQLEXPRESS;Database=pubs;Integrated Security=True;";

    public FormJobs() { InitializeComponent(); Cargar(); }

    private void Cargar()
    {
        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM jobs", cn);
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
                "INSERT INTO jobs(job_desc,min_lvl,max_lvl) VALUES(@desc,@min,@max)", con);
            cmd.Parameters.AddWithValue("@desc", txtDesc.Text);
            cmd.Parameters.AddWithValue("@min", byte.Parse(txtMin.Text));
            cmd.Parameters.AddWithValue("@max", byte.Parse(txtMax.Text));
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
            new SqlCommand($"DELETE FROM jobs WHERE job_id={txtId.Text}", con).ExecuteNonQuery();
        }
        Cargar();
    }

    private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        DataGridViewRow r = dgv.Rows[e.RowIndex];
        txtId.Text = r.Cells[0].Value?.ToString();
        txtDesc.Text = r.Cells[1].Value?.ToString();
        txtMin.Text = r.Cells[2].Value?.ToString();
        txtMax.Text = r.Cells[3].Value?.ToString();
    }
}