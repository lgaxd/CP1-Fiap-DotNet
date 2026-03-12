using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX3_Produtos
{
    public class ProdutoEletronico : Produto
    {
        public override double CalcularDesconto()
        {
            double PrecoFinal = PrecoBase * 0.90;
            Console.WriteLine($"Desconto de 10% aplicado para produto eletrônico. Preço final: R$ {PrecoFinal}");
            return PrecoFinal;
        }
    }
}
