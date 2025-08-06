using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudMySQL.Models
{
    public class Fornecedor
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Cnpj { get; set; }
        public string Endereco { get; set; }

        public Fornecedor()
        {
            // Construtor padrão
        }
        public Fornecedor(string nome, string email, string telefone, string cnpj, string endereco)
        {
            Nome = nome;
            Email = email;
            Telefone = telefone;
            this.Cnpj = cnpj;
            Endereco = endereco;
        }
    }
}