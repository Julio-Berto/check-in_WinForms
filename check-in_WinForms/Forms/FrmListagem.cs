
using System;
using System.Windows.Forms;
using check_in_WinForms.Services;

namespace check_in_WinForms.Forms
{
    public partial class FrmListagem : Form
    {
        private PacienteService pacienteService =
            new PacienteService();

        public FrmListagem()
        {
            InitializeComponent();

            CarregarPacientes();
        }

        private void CarregarPacientes()
        {
            var pacientes = pacienteService.Carregar();

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = pacientes;
        }
    }
}
