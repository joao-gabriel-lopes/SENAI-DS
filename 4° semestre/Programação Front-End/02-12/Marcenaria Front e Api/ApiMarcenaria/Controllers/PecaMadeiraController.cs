using ApiMarcenaria.Dtos;
using ApiMarcenaria.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.PortableExecutable;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApiMarcenaria.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PecaMadeiraController
{
    private readonly string _connectionString = 
        "Data Source = (localdb)\\MSSQLLocalDB;" +
        "Initial Catalog=MARCENARIABD;" +
        "Integrated Security=True;";

    [HttpGet]
    public async Task<ActionResult<List<GetPecasMadeiraResponse>>> GetPecasMadeira(string termo)
    {
        using SqlConnection conexao = new();
        conexao.ConnectionString = _connectionString;
        conexao.Open();
        try
        {
            termo = "%" + termo + "%";

            using SqlCommand comando = new();
            comando.Connection = conexao;
            comando.CommandText =
                " SELECT " +
                "   TIPO.Nome AS Tipo, " +
                "   PECA.Nome, " +
                "   PECA.Altura, " +
                "   PECA.Comprimento, " +
                "   PECA.Espessura " +

                " FROM PecaMadeira PECA " +
                " JOIN TipoMadeira TIPO" +
                " ON PECA.TipoMadeiraId = TIPO.Id " +

                " WHERE " +
                "   PECA.Nome LIKE @TERMO" +
                "   OR TIPO.Nome LIKE @TERMO";
            
            comando.Parameters.AddWithValue("@TERMO", termo);
            using SqlDataReader dados = await comando.ExecuteReaderAsync();

            List<GetPecasMadeiraResponse> resposta = new();
            while (dados.Read())
            {
                GetPecasMadeiraResponse peca = new();
                peca.Tipo = dados.GetString(0);
                peca.Nome = dados.GetString(1);
                peca.Altura = dados.GetDecimal(2);
                peca.Comprimento = dados.GetDecimal(3);
                peca.Espessura = dados.GetDecimal(4);
                resposta.Add(peca);
            }

            dados.Close();
            return resposta;
        }
        finally
        {
            conexao.Close();
        }
    }

    [HttpPost]
    public async Task<ActionResult<PecaMadeira>> PostPecaMadeira(PecaMadeira pecaMadeira)
    {
        using SqlConnection conexao = new();
        conexao.ConnectionString = _connectionString;
        conexao.Open(); 
        try
        {
            using SqlCommand comando = new();
            comando.Connection = conexao;
            comando.CommandText =
                " INSERT INTO PECAMADEIRA (ID, NOME, ALTURA, COMPRIMENTO, ESPESSURA, TIPOMADEIRAID) " +
                " VALUES(@P1, @P2, @P3, @P4, @P5, @P6)";

            comando.Parameters.AddWithValue("@P1", pecaMadeira.Id);
            comando.Parameters.AddWithValue("@P2", pecaMadeira.Nome);
            comando.Parameters.AddWithValue("@P3", pecaMadeira.Altura);
            comando.Parameters.AddWithValue("@P4", pecaMadeira.Comprimento);
            comando.Parameters.AddWithValue("@P5", pecaMadeira.Espessura);
            comando.Parameters.AddWithValue("@P6", pecaMadeira.TipoMadeiraId);
            
            await comando.ExecuteNonQueryAsync();

            return pecaMadeira;
        }
        finally
        {
            conexao.Close();
        }           
    }
}
