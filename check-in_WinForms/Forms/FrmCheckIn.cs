using System;
using System.Linq;
using System.Windows.Forms;
using check_in_WinForms.Models;
using check_in_WinForms.Services;
namespace check_in_WinForms.Forms
{
    public partial class FrmCheckIn : Form
    {
        private MedicoService medicoService = new MedicoService();

        private PacienteService pacienteService = new PacienteService();
        private CheckInService checkInService = new CheckInService();


        public FrmCheckIn()
        {
            InitializeComponent();

            this.Load += FrmCheckIn_Load;
            cmbMedico.SelectedIndexChanged += cmbMedico_SelectedIndexChanged;
            btnLimpar.Click += btnLimpar_Click;
        }

        private void CarregarPacientes()
        {
            var pacientes = pacienteService.Carregar();

            cmbPaciente.DataSource = null;
            cmbPaciente.DisplayMember = "Nome";
            cmbPaciente.ValueMember = "Codigo";
            cmbPaciente.DataSource = pacientes;
        }

        private void FrmCheckIn_Load(object sender, EventArgs e)
        {
            CarregarPacientes();
            CarregarMedicos();
            ConfigurarStatus();

            dtpDataCheckIn.Value = DateTime.Now;
        }

        // Carregar médicos cadastrados
        private void CarregarMedicos()
        {
            var medicos = medicoService.Carregar();

            cmbMedico.DataSource = null;
            cmbMedico.DisplayMember = "Nome";
            cmbMedico.ValueMember = "Codigo";
            cmbMedico.DataSource = medicos;
        }

        // Preencher especialidade automaticamente
        private void cmbMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMedico.SelectedItem is Medico medico)
            {
                txtEspecialidade.Text = medico.Especialidade;
            }
            else
            {
                txtEspecialidade.Clear();
            }
        }

        // Configurar opções de status
        private void ConfigurarStatus()
        {
            cmbStatus.Items.Clear();

            cmbStatus.Items.Add("Aguardando");
            cmbStatus.Items.Add("Em atendimento");
            cmbStatus.Items.Add("Finalizado");
            cmbStatus.Items.Add("Cancelado");

            cmbStatus.SelectedIndex = 0;
        }

        // Limpar formulário
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            cmbPaciente.SelectedIndex = -1;
            cmbMedico.SelectedIndex = -1;
            txtEspecialidade.Clear();
            dtpDataCheckIn.Value = DateTime.Now;
            cmbStatus.SelectedIndex = 0;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            // Verificar se um paciente foi selecionado
            if (cmbPaciente.SelectedItem == null)
            {
                MessageBox.Show("Selecione um paciente.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Verificar se um médico foi selecionado
            if (cmbMedico.SelectedItem == null)
            {
                MessageBox.Show("Selecione um médico.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Verificar se existe um status selecionado
            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Selecione um status.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Recuperar paciente e médico selecionados
            Paciente paciente = (Paciente)cmbPaciente.SelectedItem;
            Medico medico = (Medico)cmbMedico.SelectedItem;

            // Carregar check-ins já cadastrados
            var checkIns = checkInService.Carregar();

            // Gerar código automático
            int novoCodigo = checkIns.Count > 0
                ? checkIns.Max(c => c.Codigo) + 1
                : 1;

            // Criar novo check-in
            CheckIn novoCheckIn = new CheckIn
            {
                Codigo = novoCodigo,
                CodigoPaciente = paciente.Codigo,
                CodigoMedico = medico.Codigo,
                Especialidade = medico.Especialidade,
                Medico = medico.Nome,
                DataCheckIn = dtpDataCheckIn.Value,
                Status = cmbStatus.SelectedItem.ToString()
            };

            // Adicionar à lista
            checkIns.Add(novoCheckIn);

            // Salvar no arquivo JSON
            checkInService.Salvar(checkIns);

            MessageBox.Show("Check-in cadastrado com sucesso!",
                "ClinicCheck",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Limpar formulário
            btnLimpar_Click(sender, e);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
