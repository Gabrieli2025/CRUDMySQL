using CrudMySQL.Models;
using CrudMYSQL.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace CrudMySQL.Data
{
    public class VendaRepository
    {
        public List<Venda> GetAll()
        {
            List<Venda> vendas = new List<Venda>();
            string query = "SELECT * FROM Venda";

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        vendas.Add(new Venda
                        {
                            Id = reader.GetInt32("Id"),
                            DataVenda = reader.GetDateTime("DataVenda"),
                            TotalVenda = reader.GetDecimal("TotalVenda"),
                            FormaPagamento = reader.GetString("FormaPagamento"),
                            ProdutoId = reader.GetInt32("ProdutoId"),
                            Quantidade = reader.GetInt32("Quantidade"),
                            PrecoUnitario = reader.GetDecimal("PrecoUnitario")
                        });
                    }
                }
            }

            return vendas;
        }

        public Venda GetById(int id)
        {
            Venda venda = null;
            string query = "SELECT * FROM Venda WHERE Id = @Id";

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            venda = new Venda
                            {
                                Id = reader.GetInt32("Id"),
                                DataVenda = reader.GetDateTime("DataVenda"),
                                TotalVenda = reader.GetDecimal("TotalVenda"),
                                FormaPagamento = reader.GetString("FormaPagamento"),
                                ProdutoId = reader.GetInt32("ProdutoId"),
                                Quantidade = reader.GetInt32("Quantidade"),
                                PrecoUnitario = reader.GetDecimal("PrecoUnitario")
                            };
                        }
                    }
                }
            }

            return venda;
        }

        public void Add(Venda venda)
        {
            string query = @"INSERT INTO Venda 
                (DataVenda, TotalVenda, FormaPagamento, VendaId, ProdutoId, Quantidade, PrecoUnitario)
                VALUES 
                (@DataVenda, @TotalVenda, @FormaPagamento, @VendaId, @ProdutoId, @Quantidade, @PrecoUnitario)";

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@DataVenda", venda.DataVenda);
                    cmd.Parameters.AddWithValue("@TotalVenda", venda.TotalVenda);
                    cmd.Parameters.AddWithValue("@FormaPagamento", venda.FormaPagamento);
                    cmd.Parameters.AddWithValue("@ProdutoId", venda.ProdutoId);
                    cmd.Parameters.AddWithValue("@Quantidade", venda.Quantidade);
                    cmd.Parameters.AddWithValue("@PrecoUnitario", venda.PrecoUnitario);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Venda venda)
        {
            string query = @"UPDATE Venda SET 
                DataVenda = @DataVenda,
                TotalVenda = @TotalVenda,
                FormaPagamento = @FormaPagamento,
                ProdutoId = @ProdutoId,
                Quantidade = @Quantidade,
                PrecoUnitario = @PrecoUnitario
                WHERE Id = @Id";

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Id", venda.Id);
                    cmd.Parameters.AddWithValue("@DataVenda", venda.DataVenda);
                    cmd.Parameters.AddWithValue("@TotalVenda", venda.TotalVenda);
                    cmd.Parameters.AddWithValue("@FormaPagamento", venda.FormaPagamento);
                    cmd.Parameters.AddWithValue("@ProdutoId", venda.ProdutoId);
                    cmd.Parameters.AddWithValue("@Quantidade", venda.Quantidade);
                    cmd.Parameters.AddWithValue("@PrecoUnitario", venda.PrecoUnitario);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            string query = "DELETE FROM Venda WHERE Id = @Id";

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

