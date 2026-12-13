using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using check_in_WinForms.Models;

namespace check_in_WinForms.Services
{
    internal class CheckInService
    {
        private string caminhoArquivo =
            Path.Combine(Application.StartupPath, "checkins.json");

        private JavaScriptSerializer serializer =
            new JavaScriptSerializer();

        public List<CheckIn> Carregar()
        {
            if (!File.Exists(caminhoArquivo))
                return new List<CheckIn>();

            string json = File.ReadAllText(caminhoArquivo);

            return serializer.Deserialize<List<CheckIn>>(json)
                   ?? new List<CheckIn>();
        }

        public void Salvar(List<CheckIn> checkIns)
        {
            string json = serializer.Serialize(checkIns);
            File.WriteAllText(caminhoArquivo, json);
        }
    }
}