using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX5_Funcionarios
{
    public abstract class Funcionario
    {
        public string Nome { get; set; }
        public double SalarioBase { get; set; }

        public abstract double CalcularSalarioFinal();
    }
}
