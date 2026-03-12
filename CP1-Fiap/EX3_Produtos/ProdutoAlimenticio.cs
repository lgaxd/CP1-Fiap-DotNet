using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX3_Produtos
{
    public class ProdutoAlimenticio : Produto
    {
        public override double CalcularDesconto()
        {
            double PrecoFinal = PrecoBase * 0.95;
            Console.WriteLine($"Desconto de 5% aplicado para produto alimentício. Preço final: R$ {PrecoFinal}" );
            return  PrecoFinal;
        }
    }
}
