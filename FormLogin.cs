using Semana3;
using System;
using System.Windows.Forms;

public partial class FormLogin : Form
{
    private int intentos = 0;

    public FormLogin()
    {
        InitializeComponent();
    }

    private void btnIngresar_Click(object sender, EventArgs e)
    {
        if (txtUsuario.Text == "admin" && txtPassword.Text == "1234")
        {
            new FormMenu().Show();
            this.Hide();
        }
        else
        {
            intentos++;
            if (intentos >= 3)
            {
                MessageBox.Show("Superó el número de intentos. El programa se cerrará.");
                Application.Exit();
            }
            else
            {
                MessageBox.Show($"Credenciales incorrectas. Intento {intentos} de 3.");
            }
        }
    }
}