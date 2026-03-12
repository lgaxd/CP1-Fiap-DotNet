using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX2_Animais
{
    public class Gato : Animal
    {
        public Gato(string nome) : base(nome) { }

        public override void EmitirSom()
        {
            Console.WriteLine($"{Nome}: Miau!");
        }
    }
}
