using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeVendas;
abstract class Cliente // NAO PODE SER INSTANCIADA, SERVE APENAS COMO BASE PARA O CLIENTEpj e CLIENTEpf
{
    public int Id { get; set; }
    public string Nome { get; set; }

    public Cliente(int id, string nome)
    {
        Id = id;
        Nome = nome;
    }
}

class ClientePF : Cliente // CLIENTEpj HERDA CLIENTE
{
    public string Cpf { get; set; } // PROPRIEDADE EXTRA
    public ClientePF(int id, string nome,string cpf) : base(id, nome) // : base CHAMA O CONSTRUTOR DA CLASSE BASE
    {
        Cpf = cpf;
    }

}

class ClientePJ : Cliente // CLIENTEpj HERDA CLIENTE
{
    public string Cnpj { get; set; }
    public ClientePJ(int id, string nome, string cnpj) : base(id, nome) // : base CHAMA O CONSTRUTOR DA CLASSE BASE
    {
        Cnpj = cnpj;
    }

}

