
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;
using check_in_WinForms.Models;
using System.Windows.Forms;

namespace check_in_WinForms.Services
{
    public class PacienteService
    {
        private string caminhoArquivo =
            Path.Combine(Application.StartupPath, "pacientes.json");

        private JavaScriptSerializer serializer =
            new JavaScriptSerializer();

        public List<Paciente> Carregar()
        {
            if (!File.Exists(caminhoArquivo))
            {
                return new List<Paciente>();
            }

            string json = File.ReadAllText(caminhoArquivo);

            return serializer.Deserialize<List<Paciente>>(json)
                   ?? new List<Paciente>();
        }

        public void Salvar(List<Paciente> pacientes)
        {
            string json = serializer.Serialize(pacientes);

            File.WriteAllText(caminhoArquivo, json);
        }
    }
}
