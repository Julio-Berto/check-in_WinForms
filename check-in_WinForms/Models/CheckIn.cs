
using System;

namespace check_in_WinForms.Models
{
    public class CheckIn
    {
        public int Codigo { get; set; }

        public int CodigoPaciente { get; set; }

        public int CodigoMedico { get; set; }

        public string Especialidade { get; set; }

        public string Medico { get; set; }

        public DateTime DataCheckIn { get; set; }

        public string Status { get; set; }
    }
}
