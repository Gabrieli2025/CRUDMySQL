using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudMySQL.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Preco { get; set; }
        public int Quantidade { get; set; }
        public string Descricao { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public decimal Peso { get; set; }

        public Produto()
        {
            // Construtor padrão
        }
        public Produto(string nome, string preco, int quantidade, string descricao, string marca, string modelo, decimal peso)
        {
            Nome = nome;
            Preco = preco;
            Quantidade = quantidade;
            Descricao = descricao;
            Marca = marca;
            Modelo = modelo;
            Peso = peso;
        }

    }
}
