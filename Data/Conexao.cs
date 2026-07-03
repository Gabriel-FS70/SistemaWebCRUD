using MySql.Data.MySqlClient; 
using System;

namespace SistemaWebCRUD.Data;

public class Conexao
{
    public static MySqlConnection ObterConexao()
    {
        string strCon = "server=localhost;user=root;password=root;database=produtodb;";

        try
        {
            MySqlConnection conexao = new MySqlConnection(strCon);
            conexao.Open();
            return conexao;
        } 
        catch (Exception ex)
        {
            throw new Exception("Erro ao conectar ao banco de dados: "+ ex.Message);
        }
    }
}