using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MiriamSqlServer
{
    public partial class Form1 : Form
    {
        string conexao = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MinhaBaseDeDados;Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void CriarTabela(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexao))
            {
                string stringDoComando = "CREATE TABLE Cadastro(Id int, Nome nchar(100), Telefone nchar(9), Idade int)";
                SqlCommand cmd = new SqlCommand(stringDoComando, conn);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Tabela 'Cadastro' criada com sucesso!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao criar tabela: " + ex.Message);
                }
            }
        }

        private void InserirItem(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexao))
            {
                string query = "INSERT INTO Cadastro(Id, Nome, Telefone, Idade) VALUES (1, 'Miriam', '123456789', 18)";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cadastro inserido com sucesso!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao inserir cadastro: " + ex.Message);
                }
            }
        }

        private void AtualizarItem(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexao))
            {
                string query = "UPDATE Cadastro SET Nome = 'Miriam Atualizada', Idade = 19 WHERE Id = 1";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cadastro atualizado com sucesso!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar cadastro: " + ex.Message);
                }
            }
        }

        private void PegarItens(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexao))
            {
                string query = "SELECT * FROM Cadastro";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    string resultado = "";
                    while (reader.Read())
                    {
                        resultado += $"Id: {reader["Id"]} | Nome: {reader["Nome"]} | Telefone: {reader["Telefone"]} | Idade: {reader["Idade"]}\n";
                    }

                    MessageBox.Show(resultado == "" ? "Nenhum cadastro encontrado" : resultado);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao buscar cadastros: " + ex.Message);
                }
            }
        }

        private void ApagarItem(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexao))
            {
                string query = "DELETE FROM Cadastro WHERE Id = 1";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cadastro apagado com sucesso!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao apagar cadastro: " + ex.Message);
                }
            }
        }

        private void DeletarTabela(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexao))
            {
                string query = "DROP TABLE Cadastro";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Tabela 'Cadastro' deletada com sucesso!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao deletar tabela: " + ex.Message);
                }
            }
        }

        private void Variaveis(object sender, EventArgs e)
        {
            int Id = 1;
            string Nome = "Miriam";
            string Telefone = "123456789";
            int Idade = 18;

            MessageBox.Show($"Id: {Id}\nNome: {Nome}\nTelefone: {Telefone}\nIdade: {Idade}",
                            "Variáveis", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
