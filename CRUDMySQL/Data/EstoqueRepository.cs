using CrudMySQL.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace CrudMySQL.Data
{
    public class EstoqueRepository
    {
        // Buscar todos
        public List<Estoque> GetAll()
        {
            List<Estoque> estoques = new List<Estoque>();
            string query = "SELECT * FROM Estoque";

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        estoques.Add(new Estoque
                        {
                            Id = reader.GetInt32("Id"),
                            Quantidade = reader.GetInt32("Quantidade"),
                            DataEntrada = reader.GetDateTime("DataEntrada"),
                            DataSaida = reader.GetDateTime("DataSaida"),
                            Localizacao = reader.IsDBNull(reader.GetOrdinal("Localizacao")) ? null : reader.GetString("Localizacao"),
                            Observacoes = reader.IsDBNull(reader.GetOrdinal("Observacoes")) ? null : reader.GetString("Observacoes"),
                            FornecedorId = reader.GetInt32("FornecedorId")
                        });
                    }
                }
            }

            return estoques;
        }

        // Buscar por ID
        public Estoque GetById(int id)
        {
            Estoque estoque = null;
            string query = "SELECT * FROM Estoque WHERE Id = @Id";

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
                            estoque = new Estoque
                            {
                                Id = reader.GetInt32("Id"),
                                Quantidade = reader.GetInt32("Quantidade"),
                                DataEntrada = reader.GetDateTime("DataEntrada"),
                                DataSaida = reader.GetDateTime("DataSaida"),
                                Localizacao = reader.IsDBNull(reader.GetOrdinal("Localizacao")) ? null : reader.GetString("Localizacao"),
                                Observacoes = reader.IsDBNull(reader.GetOrdinal("Observacoes")) ? null : reader.GetString("Observacoes"),
                                FornecedorId = reader.GetInt32("FornecedorId")
                            };
                        }
                    }
                }
            }

            return estoque;
        }

        // Adicionar novo
        public void Add(Estoque estoque)
        {
            string query = @"INSERT INTO Estoque (Quantidade, DataEntrada, DataSaida, Localizacao, Observacoes, FornecedorId)
                             VALUES (@Quantidade, @DataEntrada, @DataSaida, @Localizacao, @Observacoes, @FornecedorId)";

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Quantidade", estoque.Quantidade);
                    cmd.Parameters.AddWithValue("@DataEntrada", estoque.DataEntrada);
                    cmd.Parameters.AddWithValue("@DataSaida", estoque.DataSaida);
                    cmd.Parameters.AddWithValue("@Localizacao", estoque.Localizacao);
                    cmd.Parameters.AddWithValue("@Observacoes", estoque.Observacoes);
                    cmd.Parameters.AddWithValue("@FornecedorId", estoque.FornecedorId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Atualizar
        public void Update(Estoque estoque)
        {
            string query = @"UPDATE Estoque 
                             SET Quantidade = @Quantidade, DataEntrada = @DataEntrada, DataSaida = @DataSaida,
                                 Localizacao = @Localizacao, Observacoes = @Observacoes, FornecedorId = @FornecedorId
                             WHERE Id = @Id";

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Id", estoque.Id);
                    cmd.Parameters.AddWithValue("@Quantidade", estoque.Quantidade);
                    cmd.Parameters.AddWithValue("@DataEntrada", estoque.DataEntrada);
                    cmd.Parameters.AddWithValue("@DataSaida", estoque.DataSaida);
                    cmd.Parameters.AddWithValue("@Localizacao", estoque.Localizacao);
                    cmd.Parameters.AddWithValue("@Observacoes", estoque.Observacoes);
                    cmd.Parameters.AddWithValue("@FornecedorId", estoque.FornecedorId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Deletar
        public void Delete(int id)
        {
            string query = "DELETE FROM Estoque WHERE Id = @Id";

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