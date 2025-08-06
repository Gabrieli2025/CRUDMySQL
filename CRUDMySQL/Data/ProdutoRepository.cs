using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrudMySQL.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace CrudMySQL.Data
{
    public class ProdutoRepository
    {
        private int rowsAffected;

        public List<Produto> GetAll()
        {
            List<Produto> produto = new List<Produto>();
            string query = "SELECT Id, Nome, Preco, Quantidade, Marca, Modelo, Descricao, Peso FROM Produto";

            using (MySqlConnection connection = Database.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                produto.Add(new Produto
                                {
                                    Id = reader.GetInt32("Id"),
                                    Nome = reader.GetString("Nome"),
                                    Preco = reader.GetString("Preco"),
                                    Quantidade = reader.GetInt32("Quantidade"),
                                    Marca = reader.IsDBNull(reader.GetOrdinal("Marca")) ? null : reader.GetString("Marca"),
                                    Modelo = reader.IsDBNull(reader.GetOrdinal("Modelo")) ? null : reader.GetString("Modelo"),
                                    Descricao = reader.IsDBNull(reader.GetOrdinal("Descricao")) ? null : reader.GetString("Descricao"),
                                    Peso = reader.GetDecimal("Peso")
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao encontrar produto: " + ex.Message);
                }
            }
            return produto;
        }
        public Produto GetById(int id)
        {
            Produto produto = null;
            string query = "SELECT Id, Nome, Preco, Quantidade, Marca, Modelo, Descricao, Peso FROM Produto WHERE Id = @Id";
            using (MySqlConnection connection = Database.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                produto = new Produto
                                {
                                    Id = reader.GetInt32("Id"),
                                    Nome = reader.GetString("Nome"),
                                    Preco = reader.GetString("Preco"),
                                    Quantidade = reader.GetInt32("Quantidade"),
                                    Marca = reader.IsDBNull(reader.GetOrdinal("Marca")) ? null : reader.GetString("Marca"),
                                    Modelo = reader.IsDBNull(reader.GetOrdinal("Modelo")) ? null : reader.GetString("Modelo"),
                                    Descricao = reader.IsDBNull(reader.GetOrdinal("Descricao")) ? null : reader.GetString("Descricao"),
                                    Peso = reader.GetDecimal("Peso")
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao encontrar produto: " + ex.Message);
                }
            }
            return produto;
        }
        public void Add(Produto produto)
        {
            string query = "INSERT INTO Produto (Nome, Preco, Quantidade, Marca, Modelo, Descricao, Peso) VALUES (@Nome, @Preco, @Quantidade, @Marca, @Modelo, @Descricao, @Peso)";
            using (MySqlConnection connection = Database.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nome", produto.Nome);
                        cmd.Parameters.AddWithValue("@Preco", produto.Preco);
                        cmd.Parameters.AddWithValue("@Quantidade", produto.Quantidade);
                        cmd.Parameters.AddWithValue("@Marca", produto.Marca ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Modelo", produto.Modelo ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Descricao", produto.Descricao ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Peso", produto.Peso);

                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao adicionar produto: " + ex.Message);
                }
            }
            return rowsAffected > 0;
        }
        public bool Delete(int id)
        {
            int rowsAffected = 0;
            string query = "DELETE FROM produto WHERE Id = @Id";
            using (MySqlConnection connection = Database.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao excluir produto: " + ex.Message);
                }
            }

            return rowsAffected > 0;
        }
    }
}
