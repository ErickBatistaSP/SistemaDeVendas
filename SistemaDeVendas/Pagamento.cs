using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeVendas;
abstract class Pagamento // CLASSE ABSTRATADA, NAO PODE SER INSTANCIADA DIRETAMENTE
{
    // METODO OBRIGATORIO QUE TODAS AS SUBCLASSES DEVEM IMPLEMENTAR
    public abstract bool Pagar(double total); // BOOL INDICA SE FOI BEM SUCEDIDO OU NAO
}

class PagamentoPix : Pagamento // PAGAMENTO HERDA DE PAGAMENTO
{
    public override bool Pagar(double total) // override IMPLEMENTA O METODO PAGAR
    {
        Console.WriteLine($"Pagamento {total:C} via PIX");
        return true;
    }
}

class PagamentoCartao : Pagamento // HERDA DO PAGAMENTO
{
    private static Random rnd = new Random();

    public override bool Pagar(double total)  // override IMPLEMENTA O METODO PAGAR
    {
        Console.WriteLine($"Tetando pagar {total:C} no cartao");
        return rnd.Next(0, 100) < 90;
    }
}
