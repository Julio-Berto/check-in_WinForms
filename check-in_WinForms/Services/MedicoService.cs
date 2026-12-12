
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using check_in_WinForms.Models;

namespace check_in_WinForms.Services
{
    internal class MedicoService
    {
        private string caminhoArquivo =
            Path.Combine(Application.StartupPath, "medicos.json");

        private JavaScriptSerializer serializer =
            new JavaScriptSerializer();

        public List<Medico> Carregar()
        {
            if (!File.Exists(caminhoArquivo))
            {
                return new List<Medico>();
            }

            string json = File.ReadAllText(caminhoArquivo);

            return serializer.Deserialize<List<Medico>>(json)
                   ?? new List<Medico>();
        }

        public void Salvar(List<Medico> medicos)
        {
            string json = serializer.Serialize(medicos);

            File.WriteAllText(caminhoArquivo, json);
        }
    }
}
