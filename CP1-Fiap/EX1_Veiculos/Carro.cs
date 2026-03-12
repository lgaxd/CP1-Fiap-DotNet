using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX1_Veiculos
{
    public class Carro : Veiculo
    {

        public Carro(string marca, string modelo)
        {
            this.Marca = marca;
            this.Modelo = modelo;
            Console.WriteLine("Carro criado: " + Marca + " " + Modelo);
        }

        public override void Mover()
        {
            Console.WriteLine("O carro está dirigindo nas 4 rodas.");
        }
    }
}
