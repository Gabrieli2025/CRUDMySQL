using CrudMySQL.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace CrudMySQL.Data
{
    public class FornecedorRepository
    {
        // Buscar todos os fornecedores
        public List<Fornecedor> GetAll()
        {
            List<Fornecedor> fornecedores = new List<Fornecedor>();
            string query = "SELECT * FROM Fornecedor";

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        fornecedores.Add(new Fornecedor
                        {
                            Id = reader.GetInt32("Id"),
                            Nome = reader.GetString("Nome"),
                            Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString("Email"),
                            Telefone = reader.IsDBNull(reader.GetOrdinal("Telefone")) ? null : reader.GetString("Telefone"),
                            Cnpj = reader.IsDBNull(reader.GetOrdinal("CNPJ")) ? null : reader.GetString("CNPJ"),
                            Endereco = reader.IsDBNull(reader.GetOrdinal("Enderecos")) ? null : reader.GetString("Enderecos")
                        });
                    }
                }
            }

            return fornecedores;
        }

        // Buscar fornecedor por ID
        public Fornecedor GetById(int id)
        {
            Fornecedor fornecedor = null;
            string query = "SELECT * FROM Fornecedor WHERE Id = @Id";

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
                            fornecedor = new Fornecedor
                            {
                                Id = reader.GetInt32("Id"),
                                Nome = reader.GetString("Nome"),
                                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString("Email"),
                                Telefone = reader.IsDBNull(reader.GetOrdinal("Telefone")) ? null : reader.GetString("Telefone"),
                                Cnpj = reader.IsDBNull(reader.GetOrdinal("CNPJ")) ? null : reader.GetString("CNPJ"),
                                Endereco = reader.IsDBNull(reader.GetOrdinal("Enderecos")) ? null : reader.GetString("Enderecos")
                            };
                        }
                    }
                }
            }

            return fornecedor;
        }

        // Adicionar fornecedor
        public void Add(Fornecedor fornecedor)
        {
            string query = @"INSERT INTO Fornecedor (Nome, Email, Telefone, CNPJ, Enderecos)
                             VALUES (@Nome, @Email, @Telefone, @CNPJ, @Enderecos)";

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Nome", fornecedor.Nome);
                    cmd.Parameters.AddWithValue("@Email", fornecedor.Email);
                    cmd.Parameters.AddWithValue("@Telefone", fornecedor.Telefone);
                    cmd.Parameters.AddWithValue("@CNPJ", fornecedor.Cnpj);
                    cmd.Parameters.AddWithValue("@Enderecos", fornecedor.Endereco);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Atualizar fornecedor
        public void Update(Fornecedor fornecedor)
        {
            string query = @"UPDATE Fornecedor 
                             SET Nome = @Nome, Email = @Email, Telefone = @Telefone, 
                                 CNPJ = @CNPJ, Enderecos = @Enderecos 
                             WHERE Id = @Id";

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Id", fornecedor.Id);
                    cmd.Parameters.AddWithValue("@Nome", fornecedor.Nome);
                    cmd.Parameters.AddWithValue("@Email", fornecedor.Email);
                    cmd.Parameters.AddWithValue("@Telefone", fornecedor.Telefone);
                    cmd.Parameters.AddWithValue("@CNPJ", fornecedor.Cnpj);
                    cmd.Parameters.AddWithValue("@Enderecos", fornecedor.Endereco);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Deletar fornecedor
        public void Delete(int id)
        {
            string query = "DELETE FROM Fornecedor WHERE Id = @Id";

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