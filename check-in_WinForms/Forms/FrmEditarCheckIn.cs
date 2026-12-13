
using System;
using System.Linq;
using System.Windows.Forms;
using check_in_WinForms.Models;
using check_in_WinForms.Services;

namespace check_in_WinForms.Forms
{
    public partial class FrmEditarCheckIn : Form
    {
        private CheckIn checkIn;

        private CheckInService checkInService =
            new CheckInService();

        private PacienteService pacienteService =
            new PacienteService();

        private MedicoService medicoService =
            new MedicoService();

        public FrmEditarCheckIn(CheckIn checkInSelecionado)
        {
            InitializeComponent();

            checkIn = checkInSelecionado;

            cmbPaciente.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbMedico.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbMedico.SelectedIndexChanged +=
                cmbMedico_SelectedIndexChanged;

            CarregarDados();
        }

        // Carregar dados do formulário
        private void CarregarDados()
        {
            var pacientes = pacienteService.Carregar();
            var medicos = medicoService.Carregar();

            cmbPaciente.DataSource = pacientes;
            cmbPaciente.DisplayMember = "Nome";
            cmbPaciente.ValueMember = "Codigo";

            cmbMedico.DataSource = medicos;
            cmbMedico.DisplayMember = "Nome";
            cmbMedico.ValueMember = "Codigo";

            if (pacientes.Any(p =>
                p.Codigo == checkIn.CodigoPaciente))
            {
                cmbPaciente.SelectedValue =
                    checkIn.CodigoPaciente;
            }

            if (medicos.Any(m =>
                m.Codigo == checkIn.CodigoMedico))
            {
                cmbMedico.SelectedValue =
                    checkIn.CodigoMedico;
            }

            dtpDataCheckIn.Value =
                checkIn.DataCheckIn;

            cmbStatus.Items.Clear();

            if (!string.IsNullOrWhiteSpace(checkIn.Status))
            {
                cmbStatus.Items.Add(checkIn.Status);
            }

            string[] statusDisponiveis =
            {
                "Aguardando",
                "Em atendimento",
                "Finalizado",
                "Cancelado"
            };

            foreach (string status in statusDisponiveis)
            {
                if (!cmbStatus.Items.Contains(status))
                {
                    cmbStatus.Items.Add(status);
                }
            }

            if (cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }

            var medicoSelecionado =
                cmbMedico.SelectedItem as Medico;

            if (medicoSelecionado != null)
            {
                txtEspecialidade.Text =
                    medicoSelecionado.Especialidade;
            }
            else
            {
                txtEspecialidade.Text =
                    checkIn.Especialidade;
            }
        }

        // Atualizar especialidade ao trocar médico
        private void cmbMedico_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            var medico = cmbMedico.SelectedItem as Medico;

            if (medico != null)
            {
                txtEspecialidade.Text =
                    medico.Especialidade;
            }
        }

        // Salvar alterações
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (cmbPaciente.SelectedValue == null ||
                cmbMedico.SelectedValue == null ||
                cmbStatus.SelectedItem == null)
            {
                MessageBox.Show(
                    "Preencha todos os campos.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int codigoPaciente =
                Convert.ToInt32(cmbPaciente.SelectedValue);

            int codigoMedico =
                Convert.ToInt32(cmbMedico.SelectedValue);

            var medico = medicoService.Carregar()
                .FirstOrDefault(m => m.Codigo == codigoMedico);

            if (medico == null)
            {
                MessageBox.Show(
                    "Médico não encontrado.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            var checkIns = checkInService.Carregar();

            var registro = checkIns.FirstOrDefault(
                c => c.Codigo == checkIn.Codigo
            );

            if (registro == null)
            {
                MessageBox.Show(
                    "Check-in não encontrado.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            registro.CodigoPaciente = codigoPaciente;
            registro.CodigoMedico = codigoMedico;
            registro.Medico = medico.Nome;
            registro.Especialidade = medico.Especialidade;
            registro.DataCheckIn = dtpDataCheckIn.Value;
            registro.Status = cmbStatus.SelectedItem.ToString();

            checkInService.Salvar(checkIns);

            MessageBox.Show(
                "Check-in atualizado com sucesso!",
                "ClinicCheck",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void lblPaciente_Click(object sender, EventArgs e)
        {

        }
    }
}
