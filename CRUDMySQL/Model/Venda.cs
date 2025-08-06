using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudMYSQL.Model;
public class Venda
{
    public int Id { get; set; }
    public DateTime DataVenda { get; set; }
    public decimal TotalVenda { get; set; }
    public string FormaPagamento { get; set; }
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }

    public Venda()
    {
        DataVenda = DateTime.Now;
    }
    public Venda(int clientId, decimal totalVenda, string formaPagamento, int produtoId, int quantidade, decimal precoUnitario)
    {

        DataVenda = DateTime.Now;
        TotalVenda = totalVenda;
        FormaPagamento = formaPagamento;
        ProdutoId = produtoId;
        Quantidade = quantidade;
        PrecoUnitario = precoUnitario;
    }
}