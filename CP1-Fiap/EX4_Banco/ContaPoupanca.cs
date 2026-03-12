using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX4_Banco
{
    public class ContaPoupanca : ContaBancaria
    {
        public override void Sacar(double valor)
        {
            if (valor <= Saldo)
                Saldo -= valor;
        }
    }
}
