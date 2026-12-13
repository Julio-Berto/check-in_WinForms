using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using check_in_WinForms.Models;
using check_in_WinForms.Services;

namespace check_in_WinForms.Forms
{
    public partial class FrmCadastroMedico : Form

    {
        private MedicoService medicoService = new MedicoService();
        private List<Medico> medicos;

        public FrmCadastroMedico()
        {
            InitializeComponent();

            medicos = medicoService.Carregar();
            cmbEspecialidade.Items.Add("Cardiologia");
            cmbEspecialidade.Items.Add("Dermatologia");
            cmbEspecialidade.Items.Add("Pediatria");
            cmbEspecialidade.Items.Add("Clínica Geral");
            cmbEspecialidade.Items.Add("Ortopedia");
            cmbEspecialidade.Items.Add("Neurologia");
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        
        {
            // Verificar campos obrigatórios, cuidado pra não mexer nisso
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtCRM.Text) ||
                string.IsNullOrWhiteSpace(txtTelefone.Text) ||
                cmbEspecialidade.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Preencha todos os campos!",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Criar o médico
            Medico medico = new Medico();

            medico.Codigo = medicos.Count + 1;
            medico.Nome = txtNome.Text;
            medico.CRM = txtCRM.Text;
            medico.Telefone = txtTelefone.Text;
            medico.Especialidade = cmbEspecialidade.Text;

            // Adicionar à lista e salvar
            medicos.Add(medico);
            medicoService.Salvar(medicos);

            // Mostrar código
            txtCodigo.Text = medico.Codigo.ToString();

            MessageBox.Show(
                "Médico cadastrado com sucesso!",
                "Cadastro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Limpar campos
            txtNome.Clear();
            txtCRM.Clear();
            txtTelefone.Clear();
            cmbEspecialidade.SelectedIndex = -1;
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}

