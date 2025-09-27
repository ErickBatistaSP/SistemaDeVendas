namespace SistemaDeVendas;
class Program
{
    static void Main()
    {
        Produto p1 = new Produto(1, "Notebook", 5000, 10);
        Produto p2 = new Produto(2, "Mouse", 100, 50);
        Produto p3 = new Produto(3, "HeadSet", 150, 100);

        ClientePF c1 = new ClientePF(1, "João", "123.456.789-00");

        Pedido pedido = new Pedido(c1);
        pedido.AdicionarItem(new ItemPedido(p1, 2));
        pedido.AdicionarItem(new ItemPedido(p2, 5));
        pedido.AdicionarItem(new ItemPedido(p3, 1));


        Pagamento pagamento = new PagamentoPix();
        pedido.Finalizar(pagamento);

        Console.WriteLine($"Estado do pedido: {pedido.Estado}");
        Console.WriteLine($"Estoque restante do notebook: {p1.quantidadeEstq}");
    }
}