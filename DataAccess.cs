using Microsoft.Data.SqlClient;
using System.Data;
using System;
using System.Windows.Forms; // Adicionado para exibir o MessageBox em caso de erro

namespace FinancasApp
{
    public class DataAccess
    {
        // ATENÇÃO: String de Conexão Corrigida para SSL/Certificado
        private readonly string _conn = "Data Source=DIEGO-PC\\SQLEXPRESS;Initial Catalog=FinancasDB;Integrated Security=True;TrustServerCertificate=True;";

        // 1. MÉTODO PARA INSERIR NOVO LANÇAMENTO (5 Parâmetros)
        public void InserirLancamento(string descricao, decimal valor, string tipo, string categoria, DateTime data)
        {
            using var con = new SqlConnection(_conn);
            // Instrução SQL atualizada para incluir as colunas Tipo e Categoria
            using var cmd = new SqlCommand("INSERT INTO Lancamentos (Descricao, Valor, Tipo, Categoria, Data) VALUES (@d, @v, @t, @c, @dt)", con);

            cmd.Parameters.AddWithValue("@d", descricao);
            cmd.Parameters.AddWithValue("@v", valor);
            cmd.Parameters.AddWithValue("@t", tipo);      // Tipo (Entrada/Saída)
            cmd.Parameters.AddWithValue("@c", categoria); // Categoria (Alimentação, etc.)
            cmd.Parameters.AddWithValue("@dt", data);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // Exibe o erro de restrição CHECK ou outros erros SQL
                MessageBox.Show($"Erro de Banco de Dados ao Inserir: {ex.Message}", "Erro SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. MÉTODO PARA EDITAR LANÇAMENTO (6 Parâmetros: ID + 5 dados)
        public void EditarLancamento(int id, string descricao, decimal valor, string tipo, string categoria, DateTime data)
        {
            using var con = new SqlConnection(_conn);
            // Instrução SQL atualizada para fazer UPDATE nas colunas Tipo e Categoria
            using var cmd = new SqlCommand("UPDATE Lancamentos SET Descricao=@d, Valor=@v, Tipo=@t, Categoria=@c, Data=@dt WHERE Id=@id", con);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@d", descricao);
            cmd.Parameters.AddWithValue("@v", valor);
            cmd.Parameters.AddWithValue("@t", tipo);      // Tipo (Entrada/Saída)
            cmd.Parameters.AddWithValue("@c", categoria); // Categoria (Alimentação, etc.)
            cmd.Parameters.AddWithValue("@dt", data);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Erro de Banco de Dados ao Editar: {ex.Message}", "Erro SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. MÉTODO PARA EXCLUIR LANÇAMENTO (1 Parâmetro)
        public void ExcluirLancamento(int id)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand("DELETE FROM Lancamentos WHERE Id=@id", con);

            cmd.Parameters.AddWithValue("@id", id);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Erro de Banco de Dados ao Excluir: {ex.Message}", "Erro SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. MÉTODO PARA OBTER TODOS OS LANÇAMENTOS (Para o DataGridView)
        public DataTable ObterLancamentos()
        {
            DataTable dt = new DataTable();

            // Certifique-se de selecionar todas as colunas que você precisa
            string query = "SELECT Id, Descricao, Valor, Tipo, Categoria, Data FROM Lancamentos ORDER BY Data DESC";

            using (var con = new SqlConnection(_conn))
            using (var adapter = new SqlDataAdapter(query, con))
            {
                try
                {
                    // A conexão é aberta automaticamente pelo SqlDataAdapter.Fill
                    adapter.Fill(dt);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dt;
        }
    }
}