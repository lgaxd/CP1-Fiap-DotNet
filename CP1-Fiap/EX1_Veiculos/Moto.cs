using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX1_Veiculos
{
    public class Moto : Veiculo
    {

        public Moto(string marca, string modelo)
        {
            this.Marca = marca;
            this.Modelo = modelo;
            Console.WriteLine("Moto criada: " + Marca + " " + Modelo);
        }

        public override void Mover()
        {
            Console.WriteLine("A moto está acelerando em 2 rodas.");
        }
    }

}
