using Semana3;
using System.Windows.Forms;

public partial class FormMenu : Form
{
    public FormMenu()
    {
        InitializeComponent();
    }

    private void btnAuthors_Click(object sender, System.EventArgs e) { new FormAuthors().Show(); }
    private void btnPublishers_Click(object sender, System.EventArgs e) { new FormPublishers().Show(); }
    private void btnTitles_Click(object sender, System.EventArgs e) { new FormTitles().Show(); }
    private void btnStores_Click(object sender, System.EventArgs e) { new FormStores().Show(); }
    private void btnEmployee_Click(object sender, System.EventArgs e) { new FormEmployee().Show(); }
    private void btnJobs_Click(object sender, System.EventArgs e) { new FormJobs().Show(); }
}