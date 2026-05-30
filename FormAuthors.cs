using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.NetworkInformation;
using System.Windows.Forms;

public partial class FormAuthors : Form
{
    string cn = "Server=BRAYAN\\SQLEXPRESS;Database=pubs;Integrated Security=True;";

    public FormAuthors() { InitializeComponent(); Cargar(); }

    private void Cargar()
    {
        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM authors", cn);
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
                "INSERT INTO authors VALUES(@id,@lname,@fname,@phone,@address,@city,@state,@zip,@contract)", con);
            cmd.Parameters.AddWithValue("@id", txtId.Text);
            cmd.Parameters.AddWithValue("@lname", txtLname.Text);
            cmd.Parameters.AddWithValue("@fname", txtFname.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@address", txtAddress.Text);
            cmd.Parameters.AddWithValue("@city", txtCity.Text);
            cmd.Parameters.AddWithValue("@state", txtState.Text);
            cmd.Parameters.AddWithValue("@zip", txtZip.Text);
            cmd.Parameters.AddWithValue("@contract", chkContract.Checked ? 1 : 0);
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
            new SqlCommand($"DELETE FROM authors WHERE au_id='{txtId.Text}'", con).ExecuteNonQuery();
        }
        Cargar();
    }

    private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        DataGridViewRow r = dgv.Rows[e.RowIndex];
        txtId.Text = r.Cells[0].Value?.ToString();
        txtLname.Text = r.Cells[1].Value?.ToString();
        txtFname.Text = r.Cells[2].Value?.ToString();
        txtPhone.Text = r.Cells[3].Value?.ToString();
        txtAddress.Text = r.Cells[4].Value?.ToString();
        txtCity.Text = r.Cells[5].Value?.ToString();
        txtState.Text = r.Cells[6].Value?.ToString();
        txtZip.Text = r.Cells[7].Value?.ToString();
        chkContract.Checked = (bool)r.Cells[8].Value;
    }
}