using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace check_in_WinForms.Models
{
    public class Paciente
    {
        public int Codigo { get; set; }

        public string Nome { get; set; }

        public string CPF { get; set; }

        public string Telefone { get; set; }

        public DateTime DataNascimento { get; set; }
    }
}
