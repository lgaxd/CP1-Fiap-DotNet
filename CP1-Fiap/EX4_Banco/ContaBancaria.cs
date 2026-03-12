using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX4_Banco
{
    public class ContaBancaria
    {
        protected double Saldo { get; set; }

        public void Depositar(double valor)
        {
            Saldo += valor;
        }

        public virtual void Sacar(double valor)
        {
            if (valor <= Saldo)
                Saldo -= valor;
        }

        public double ConsultarSaldo()
        {
            Console.WriteLine($"Saldo atual: R$ {Saldo}");
            return Saldo;
        }
    }
}
