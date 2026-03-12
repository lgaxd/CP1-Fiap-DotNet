using System;
using System.Collections.Generic;
using System.Text;

namespace CP1_Fiap.EX2_Animais
{
    public class Animal
    {
        public string Nome { get; }

        public Animal(string nome)
        {
            Nome = nome;
        }

        public virtual void EmitirSom()
        {
            Console.WriteLine("O animal faz um som.");
        }
    }
}
