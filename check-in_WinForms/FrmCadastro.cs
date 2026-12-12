
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using check_in_WinForms.Models;
using check_in_WinForms.Services;

namespace check_in_WinForms
{
    public partial class FrmCadastro : Form
    {
        private PacienteService pacienteService = new PacienteService();

        private List<Paciente> pacientes;

        public FrmCadastro()
        {
            InitializeComponent();
            pacientes = pacienteService.Carregar();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Verificar campos obrigatórios
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtCPF.Text) ||
                string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MessageBox.Show(
                    "Preencha todos os campos!",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Criar um novo paciente
            Paciente paciente = new Paciente();

            paciente.Codigo = pacientes.Count + 1;
            paciente.Nome = txtNome.Text;
            paciente.CPF = txtCPF.Text;
            paciente.Telefone = txtTelefone.Text;
            paciente.DataNascimento = dtpNascimento.Value.Date;

            // Adicionar à lista
            pacientes.Add(paciente);
            pacienteService.Salvar(pacientes);

            // Mostrar o código
            txtCodigo.Text = paciente.Codigo.ToString();

            MessageBox.Show(
                "Paciente cadastrado com sucesso!",
                "Cadastro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Limpar os campos
            txtNome.Clear();
            txtCPF.Clear();
            txtTelefone.Clear();
            dtpNascimento.Value = DateTime.Today;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void lblCodigo_Click(object sender, EventArgs e)
        {

        }
    }
}
