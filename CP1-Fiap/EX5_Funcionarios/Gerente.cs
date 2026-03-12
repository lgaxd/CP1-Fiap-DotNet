using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX5_Funcionarios
{
    public class Gerente : Funcionario
    {
        public override double CalcularSalarioFinal()
        {
            double SalarioFinal = SalarioBase * 1.20;
            Console.WriteLine($"Gerente: Salário base aumentado em 20%. Salário final: R$ {SalarioFinal}");
            return SalarioFinal;
        }
    }
}
