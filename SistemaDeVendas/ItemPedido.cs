using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeVendas;
class ItemPedido
{
    public Produto Produto { get; set; } // VAI ARMAZENAR UM OBJ PRODUTO
    public int Quantidade { get; set; }

    public ItemPedido(Produto produto, int quantidade) 
    {
        if (quantidade <= 0)
            throw new Exception("Quantidade dever > 0");

        Produto = produto;
        Quantidade = quantidade;
    }

    // METODO PARA CALCULAR O VALOR DO ITEM DO PEDIDO
    public double Subtotal()
    {
        return Produto.preco * Quantidade; 
    }
}
