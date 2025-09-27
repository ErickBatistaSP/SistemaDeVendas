using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeVendas;
class Produto
{
    // CRIANDO PROPRIEDADES DA CLASSE
    public int codigo { get; set; }
    public string nome { get; set; }
    public double preco { get; set; }
    public int quantidadeEstq { get; set; }

    // CRIANDO O METODO CONSTRUTOR
    public Produto(int codigo, string nome, double preco, int quantidadeEstq)
    {
    // FAZENDO UMA EXCESSAO CASO O PRECO OU QUANTIDADE SEJA MENOR QUE 0
        if (preco < 0 || quantidadeEstq < 0)
            throw new ArgumentException("Preço e estoque devem ser >= 0");

        this.codigo = codigo;
        this.nome = nome;
        this.preco = preco;
        this.quantidadeEstq = quantidadeEstq;

    }

    // METODO PARA DIMINUIR ESTOQUE QUANDO UMA VENDA FOR EXECUTADA
    public void ReduzirEstoque(int qtd)
    {
    // FAZENDO UMA EXCESSAO CASO A QTDE SEJA MAIOR QUE O ESTOQUE
        if (qtd > quantidadeEstq)
            throw new Exception("Estoque insuficiente");
        quantidadeEstq -= qtd; //QuantidadeEstoque = QuantidadeEstoque - qtd;
    }

    // METODO PARA AUMENTAR O ESTOQUE (RECEBER NOVOS PRODUTOS)
    public void AumentarEstoque(int qtd)
    {
        quantidadeEstq += qtd; //QuantidadeEstoque = QuantidadeEstoque + qtd;
    }
}


