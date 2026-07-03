using MySql.Data.MySqlClient;
using SistemaWebCRUD.Models;
using System.Collections.Generic;

namespace SistemaWebCRUD.Data;

public class ProdutoDAO
{
    public List<Produto> ListarTodos()
    {
        var listaDeProdutos = new List<Produto>();
        using (var conexao = Conexao.ObterConexao())
        {
            string sql = "SELECT * FROM Produto";
            using (var comando = new MySqlCommand(sql, conexao))
            {
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var produto = new Produto();
                        if (!reader.IsDBNull(reader.GetOrdinal("codigo"))) produto.Codigo = reader.GetInt32("codigo");
                        if (!reader.IsDBNull(reader.GetOrdinal("nomeproduto"))) produto.Nome = reader.GetString("nomeproduto");
                        if (!reader.IsDBNull(reader.GetOrdinal("preco"))) produto.Preco = reader.GetDouble("preco");
                        if (!reader.IsDBNull(reader.GetOrdinal("quantidade"))) produto.Quantidade = reader.GetInt32("quantidade");
                        if (!reader.IsDBNull(reader.GetOrdinal("valortotal"))) produto.ValorTotal = reader.GetDouble("valortotal");

                        listaDeProdutos.Add(produto);
                    }
                }
            }
        } 
        return listaDeProdutos;
    }

    public void Salvar(Produto produto)
    {
        using (var conexao = Conexao.ObterConexao())
        {
            string sql = "INSERT INTO Produto (codigo, nomeproduto, preco, quantidade, valortotal) VALUES (@codigo, @nomeproduto, @preco, @quantidade, @valortotal)";
            
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@codigo", produto.Codigo);
                comando.Parameters.AddWithValue("@nomeproduto", produto.Nome);
                comando.Parameters.AddWithValue("@preco", produto.Preco);
                comando.Parameters.AddWithValue("@quantidade", produto.Quantidade);
                comando.Parameters.AddWithValue("@valortotal", produto.ValorTotal);

                comando.ExecuteNonQuery();
            }
        }
    } 
    
    public void Excluir(int id)
    {
        using (var conexao = Conexao.ObterConexao())
        {
            string sql = "DELETE FROM Produto WHERE codigo = @codigo";
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@codigo", id);
                comando.ExecuteNonQuery();
            }
        }
    } 

    public Produto BuscarPorId(int id)
    {
        Produto produto = null;
        using (var conexao = Conexao.ObterConexao())
        {
            string sql = "SELECT * FROM Produto WHERE codigo = @codigo";
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@codigo", id);
                using (var reader = comando.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        produto = new Produto();
                        if (!reader.IsDBNull(reader.GetOrdinal("codigo"))) produto.Codigo = reader.GetInt32("codigo");
                        if (!reader.IsDBNull(reader.GetOrdinal("nomeproduto"))) produto.Nome = reader.GetString("nomeproduto");
                        if (!reader.IsDBNull(reader.GetOrdinal("preco"))) produto.Preco = reader.GetDouble("preco");
                        if (!reader.IsDBNull(reader.GetOrdinal("quantidade"))) produto.Quantidade = reader.GetInt32("quantidade");
                        if (!reader.IsDBNull(reader.GetOrdinal("valortotal"))) produto.ValorTotal = reader.GetDouble("valortotal");
                    }
                }
            }
        } 
        return produto;
    }

    public void Atualizar(Produto produto)
    {
        using (var conexao = Conexao.ObterConexao())
        {
            string sql = "UPDATE Produto SET nomeproduto = @nomeproduto, preco = @preco, quantidade = @quantidade, valortotal = @valortotal WHERE codigo = @codigo";
            
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@nomeproduto", produto.Nome);
                comando.Parameters.AddWithValue("@preco", produto.Preco);
                
                comando.Parameters.AddWithValue("@quantidade", produto.Quantidade);
                comando.Parameters.AddWithValue("@valortotal", produto.ValorTotal);
                
                comando.Parameters.AddWithValue("@codigo", produto.Codigo);
                comando.ExecuteNonQuery();
            }
        }
    }
}