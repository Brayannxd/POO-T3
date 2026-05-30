using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

public partial class FormTitles : Form
{
    string cn = "Server=BRAYAN\\SQLEXPRESS;Database=pubs;Integrated Security=True;";

    public FormTitles() { InitializeComponent(); Cargar(); }

    private void Cargar()
    {
        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM titles", cn);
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
                "INSERT INTO titles VALUES(@id,@title,@type,@pubid,@price,@advance,@royalty,@ytd,@notes,@date)", con);
            cmd.Parameters.AddWithValue("@id", txtId.Text);
            cmd.Parameters.AddWithValue("@title", txtTitle.Text);
            cmd.Parameters.AddWithValue("@type", txtType.Text);
            cmd.Parameters.AddWithValue("@pubid", txtPubId.Text);
            cmd.Parameters.AddWithValue("@price", txtPrice.Text == "" ? (object)DBNull.Value : decimal.Parse(txtPrice.Text));
            cmd.Parameters.AddWithValue("@advance", txtAdvance.Text == "" ? (object)DBNull.Value : decimal.Parse(txtAdvance.Text));
            cmd.Parameters.AddWithValue("@royalty", txtRoyalty.Text == "" ? (object)DBNull.Value : int.Parse(txtRoyalty.Text));
            cmd.Parameters.AddWithValue("@ytd", txtYtd.Text == "" ? (object)DBNull.Value : int.Parse(txtYtd.Text));
            cmd.Parameters.AddWithValue("@notes", txtNotes.Text);
            cmd.Parameters.AddWithValue("@date", DateTime.Now);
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
            new SqlCommand($"DELETE FROM titles WHERE title_id='{txtId.Text}'", con).ExecuteNonQuery();
        }
        Cargar();
    }

    private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        DataGridViewRow r = dgv.Rows[e.RowIndex];
        txtId.Text = r.Cells[0].Value?.ToString();
        txtTitle.Text = r.Cells[1].Value?.ToString();
        txtType.Text = r.Cells[2].Value?.ToString();
        txtPubId.Text = r.Cells[3].Value?.ToString();
        txtPrice.Text = r.Cells[4].Value?.ToString();
        txtAdvance.Text = r.Cells[5].Value?.ToString();
        txtRoyalty.Text = r.Cells[6].Value?.ToString();
        txtYtd.Text = r.Cells[7].Value?.ToString();
        txtNotes.Text = r.Cells[8].Value?.ToString();
    }
}