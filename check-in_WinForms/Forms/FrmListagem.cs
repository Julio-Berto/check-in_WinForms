
using System;
using System.Linq;
using System.Windows.Forms;
using check_in_WinForms.Models;
using check_in_WinForms.Services;

namespace check_in_WinForms.Forms
{
    public partial class FrmListagem : Form
    {
        private CheckInService checkInService = new CheckInService();
        private PacienteService pacienteService = new PacienteService();
        private MedicoService medicoService = new MedicoService();

        public FrmListagem()
        {
            InitializeComponent();

            btnAtualizar.Click += btnAtualizar_Click;
            btnExcluir.Click += btnExcluir_Click;
            btnEditar.Click += btnEditar_Click;
        }

        private void FrmListagem_Load(object sender, EventArgs e)
        {
            ConfigurarTabela();
            CarregarCheckIns();
        }

        private void ConfigurarTabela()
        {
            dgvPacientes.ReadOnly = true;
            dgvPacientes.AllowUserToAddRows = false;
            dgvPacientes.AllowUserToDeleteRows = false;
            dgvPacientes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvPacientes.MultiSelect = false;
            dgvPacientes.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CarregarCheckIns()
        {
            var checkIns = checkInService.Carregar();
            var pacientes = pacienteService.Carregar();
            var medicos = medicoService.Carregar();

            var lista = checkIns.Select(c => new
            {
                Codigo = c.Codigo,

                Paciente = pacientes
                    .FirstOrDefault(p => p.Codigo == c.CodigoPaciente)?.Nome
                    ?? "Paciente não encontrado",

                Medico = !string.IsNullOrWhiteSpace(c.Medico)
                    ? c.Medico
                    : medicos.FirstOrDefault(m =>
                        m.Codigo == c.CodigoMedico)?.Nome
                        ?? "Médico não encontrado",

                Especialidade = c.Especialidade,

                Data = c.DataCheckIn.ToString("dd/MM/yyyy HH:mm"),

                Status = c.Status
            }).ToList();

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = lista;

            dgvPacientes.ClearSelection();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarCheckIns();

            MessageBox.Show(
                "Listagem atualizada com sucesso!",
                "ClinicCheck",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvPacientes.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecione um check-in para excluir.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int codigo = Convert.ToInt32(
                dgvPacientes.SelectedRows[0].Cells["Codigo"].Value
            );

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir este check-in?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta == DialogResult.Yes)
            {
                var checkIns = checkInService.Carregar();

                var registro = checkIns.FirstOrDefault(
                    c => c.Codigo == codigo
                );

                if (registro != null)
                {
                    checkIns.Remove(registro);
                    checkInService.Salvar(checkIns);

                    CarregarCheckIns();

                    MessageBox.Show(
                        "Check-in excluído com sucesso!",
                        "ClinicCheck",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvPacientes.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecione um check-in para editar.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int codigo = Convert.ToInt32(
                dgvPacientes.SelectedRows[0].Cells["Codigo"].Value
            );

            var checkIns = checkInService.Carregar();

            var checkInSelecionado = checkIns.FirstOrDefault(
                c => c.Codigo == codigo
            );

            if (checkInSelecionado != null)
            {
                FrmEditarCheckIn formulario =
                    new FrmEditarCheckIn(checkInSelecionado);

                if (formulario.ShowDialog() == DialogResult.OK)
                {
                    CarregarCheckIns();
                }
            }
        }
    }
}
