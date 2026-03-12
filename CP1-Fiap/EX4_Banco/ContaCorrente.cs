using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX4_Banco
{
    public class ContaCorrente : ContaBancaria
    {
        public override void Sacar(double valor)
        {
            double taxa = 5;

            if (valor + taxa <= Saldo)
                Saldo -= (valor + taxa);
        }
    }
}
