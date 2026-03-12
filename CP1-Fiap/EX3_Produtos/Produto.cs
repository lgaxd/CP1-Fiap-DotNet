using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX3_Produtos
{
    public abstract class Produto
    {
        private double precoBase;

        public string Nome { get; set; }

        public double PrecoBase
        {
            get { return precoBase; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Preço não pode ser negativo");

                precoBase = value;
            }
        }

        public abstract double CalcularDesconto();
    }
}
