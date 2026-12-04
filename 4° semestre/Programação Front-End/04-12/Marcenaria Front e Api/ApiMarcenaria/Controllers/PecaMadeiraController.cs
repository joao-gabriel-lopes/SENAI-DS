using ApiMarcenaria.Dtos;
using ApiMarcenaria.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client.NativeInterop;
using System.Data;
using System.Reflection.PortableExecutable;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApiMarcenaria.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PecaMadeiraController : ControllerBase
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
                "   PECA.Id, " +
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
                peca.Id = dados.GetGuid(0);
                peca.Tipo = dados.GetString(1);
                peca.Nome = dados.GetString(2);
                peca.Altura = dados.GetDecimal(3);
                peca.Comprimento = dados.GetDecimal(4);
                peca.Espessura = dados.GetDecimal(5);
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

    [HttpGet("{id}")]
    public async Task<ActionResult<GetPecasMadeiraIdResponse>> GetPecasMadeiraId(Guid id)
    {
        using SqlConnection conexao = new();
        conexao.ConnectionString = _connectionString;
        conexao.Open();
        try
        {
            using SqlCommand comando = new();
            comando.Connection = conexao;
            comando.CommandText =
                " SELECT " +
                "   PECA.Id, " +
                "   TIPO.Id AS TipoId, " +
                "   PECA.Nome, " +
                "   PECA.Altura, " +
                "   PECA.Comprimento, " +
                "   PECA.Espessura " +

                " FROM PecaMadeira PECA " +
                " JOIN TipoMadeira TIPO" +
                " ON PECA.TipoMadeiraId = TIPO.Id " +

                " WHERE PECA.Id = @ID";

            comando.Parameters.AddWithValue("@ID", id);
            using SqlDataReader dados = await comando.ExecuteReaderAsync();

            if (!await dados.ReadAsync())
            {
                return NotFound();
            }

            GetPecasMadeiraIdResponse resposta = new();

            resposta.Id = dados.GetGuid(0);
            resposta.TipoId = dados.GetGuid(1);
            resposta.Nome = dados.GetString(2);
            resposta.Altura = dados.GetDecimal(3);
            resposta.Comprimento = dados.GetDecimal(4);
            resposta.Espessura = dados.GetDecimal(5);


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

    [HttpPatch("{id}")]
    public async Task<ActionResult<PecaMadeira>> PatchPecaMadeira(Guid id, PatchPecaMadeiraRequest pecaMadeira)
    {
        using SqlConnection conexao = new();
        conexao.ConnectionString = _connectionString;
        conexao.Open();
        try
        {
            using SqlCommand comando = new();
            comando.Connection = conexao;

            comando.CommandText =
                " UPDATE PECAMADEIRA SET";

            List<string> Colunas = new List<string>();

            AdicionarColunasUpdate(Colunas, "Nome", comando, pecaMadeira.Nome);
            AdicionarColunasUpdate(Colunas, "Altura", comando, pecaMadeira.Altura);
            AdicionarColunasUpdate(Colunas, "Comprimento", comando, pecaMadeira.Comprimento);
            AdicionarColunasUpdate(Colunas, "Espessura", comando, pecaMadeira.Espessura);
            AdicionarColunasUpdate(Colunas, "TipoMadeiraId", comando, pecaMadeira.TipoId);

            foreach (var item in Colunas)
            {
                comando.CommandText += item;
            }

            comando.CommandText += " WHERE ID = @ID";

            comando.Parameters.AddWithValue("@ID", id);

            await comando.ExecuteNonQueryAsync();

            return Ok();
        }
        finally
        {
            conexao.Close();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePecaMadeira(System.Guid? id)
    {
        using SqlConnection conexao = new();
        conexao.ConnectionString = _connectionString;
        conexao.Open();
        try
        {
            using SqlCommand comando = new();
            comando.Connection = conexao;
            comando.CommandText =
                " DELETE FROM PECAMADEIRA WHERE ID = @P1";

            comando.Parameters.AddWithValue("@P1", id);

            await comando.ExecuteNonQueryAsync();

            return NoContent();
        }
        finally
        {
            conexao.Close();
        }
    }

    private void AdicionarColunasUpdate(List<string> ls, string coluna, SqlCommand comando, object? dado)
    {
        if (dado != null)
        {
            ls.Add(ls.Count == 0 ? $" {coluna} = @{coluna}" : $",{coluna} = @{coluna}");
            comando.Parameters.AddWithValue($"@{coluna}", dado);
        }
    }

}
