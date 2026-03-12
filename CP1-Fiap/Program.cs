using CP1_Fiap.EX1_Veiculos;
using CP1_Fiap.EX2_Animais;
using CP1_Fiap.EX3_Produtos;
using CP1_Fiap.EX4_Banco;
using CP1_Fiap.EX5_Funcionarios;

class Program
{
    static void Main()
    {
        Carro carro = new Carro("Honda", "Civic");
        Moto moto = new Moto("Kawasaki", "Ninja");

        carro.Mover();
        moto.Mover();

        Cachorro cachorro = new Cachorro("Rex");
        Gato gato = new Gato("Mimi");

        cachorro.EmitirSom();
        gato.EmitirSom();

        ProdutoEletronico tv = new ProdutoEletronico { Nome = "TV", PrecoBase = 2000 };
        ProdutoAlimenticio arroz = new ProdutoAlimenticio { Nome = "Arroz", PrecoBase = 50 };

        tv.CalcularDesconto();
        arroz.CalcularDesconto();

        ContaCorrente cc = new ContaCorrente();
        cc.Depositar(500);
        cc.Sacar(100);
        cc.ConsultarSaldo();

        Gerente gerente = new Gerente { Nome = "Ana", SalarioBase = 5000 };
        gerente.CalcularSalarioFinal();
    }
}