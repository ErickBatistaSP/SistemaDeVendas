using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeVendas;
class Pedido
{
    public Cliente Cliente { get; set; }
    public List<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    public string Estado { get; private set; } = "aberto";

    public Pedido(Cliente cliente)
    {
        Cliente = cliente;
    }
    public void AdicionarItem(ItemPedido item) 
    {
        if (Estado != "aberto")
            throw new Exception("Nao é possivel adicionar itens a pedidos finalizados ou cancelados");
        Itens.Add(item); // ADICIONA ITENS A LISTA
    }
    public double CalcularTotal()
    {
        // Itens.sum (SOMA TODOS OS VALORES DA LISTA)
        return Itens.Sum(i => i.Subtotal()); // lambda (para cada item da lista pegue o i.subtotal(calcula preco * qtde))
    }

    public void Finalizar(Pagamento pagamento)
    {
        if (Estado != "aberto")
            throw new Exception("Pedido nao esta aberto.");

        foreach (var item in Itens)
        {
            if (item.Quantidade > item.Produto.quantidadeEstq)
                throw new Exception($"Estoque insuficiente para {item.Produto.nome}");
        }

        double total = CalcularTotal();
        if (pagamento.Pagar(total))
        {
            foreach (var item in Itens)
            {
                item.Produto.ReduzirEstoque(item.Quantidade);
            }
            Estado = "finalizado";
            Console.WriteLine("Pedido finalizado com sucesso!");
        }
        else 
        {
            Console.WriteLine("Falha no pagamento. Pedido nao finalizado");
        }
    }

    public void Cancelar()
    {
        if (Estado == "aberto")
            Estado = "cancelado";
        else
            throw new Exception("Só é possivel cancelar pedidos abertos");
    }
}
