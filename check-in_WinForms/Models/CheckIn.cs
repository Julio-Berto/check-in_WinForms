using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace check_in_WinForms.Models
{
    public class CheckIn
    {
        public int Codigo { get; set; }

        public int CodigoPaciente { get; set; }

        public string Especialidade { get; set; }

        public string Medico { get; set; }

        public DateTime DataCheckIn { get; set; }

        public string Status { get; set; }
    }
}
