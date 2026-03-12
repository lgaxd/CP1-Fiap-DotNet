using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX5_Funcionarios
{
    public class Estagiario : Funcionario
    {
        public override double CalcularSalarioFinal()
        {
            return SalarioBase + 150;
        }
    }
}
