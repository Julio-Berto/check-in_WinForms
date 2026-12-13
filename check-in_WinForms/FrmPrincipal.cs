
using System;
using System.Windows.Forms;
using check_in_WinForms.Forms;

namespace check_in_WinForms
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        // Cadastro de pacientes
        private void cadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCadastro formulario = new FrmCadastro();
            formulario.MdiParent = this;
            formulario.Show();
        }

        // Listagem de pacientes
        private void listagemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmListagem formulario = new FrmListagem();
            formulario.MdiParent = this;
            formulario.Show();
        }

        // Cadastro de médicos
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmCadastroMedico formulario = new FrmCadastroMedico();
            formulario.MdiParent = this;
            formulario.Show();
        }

        // Sair do sistema
        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCheckIn form = new FrmCheckIn();

            form.MdiParent = this;

            form.Show();
        }
    }
}
