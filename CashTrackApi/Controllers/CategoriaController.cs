namespace CashTrackApi.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Threading.Tasks;
using CashTrackApi.Models;
using CashTrackApi.Data;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly AppDBContext _context;

    public CategoriasController(AppDBContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        using var cmd = _context.Database.GetDbConnection().CreateCommand();
        cmd.CommandText = "sp_Categorias_ObtenerTodas";
        cmd.CommandType = CommandType.StoredProcedure;

        await _context.Database.OpenConnectionAsync();

        using var reader = await cmd.ExecuteReaderAsync();
        var categorias = new List<Categoria>();

        while (await reader.ReadAsync())
        {
            categorias.Add(new Categoria
            {
                IdCategoria = reader.GetInt32(0),
                Nombre = reader.GetString(1)
            });
        }

        await _context.Database.CloseConnectionAsync();
        return Ok(categorias);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        using var cmd = _context.Database.GetDbConnection().CreateCommand();
        cmd.CommandText = "sp_Categorias_ObtenerPorId";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add(new SqlParameter("@IdCategoria", id));

        await _context.Database.OpenConnectionAsync();

        using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            await _context.Database.CloseConnectionAsync();
            return NotFound();
        }

        var categoria = new Categoria
        {
            IdCategoria = reader.GetInt32(0),
            Nombre = reader.GetString(1)
        };

        await _context.Database.CloseConnectionAsync();
        return Ok(categoria);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Categoria categoria)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        using var cmd = _context.Database.GetDbConnection().CreateCommand();
        cmd.CommandText = "sp_Categorias_Crear";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add(new SqlParameter("@Nombre", categoria.Nombre));

        // Parámetro de salida para obtener el ID generado
        var idParam = new SqlParameter("@IdCategoria", SqlDbType.Int)
        {
            Direction = ParameterDirection.ReturnValue
        };
        cmd.Parameters.Add(idParam);

        await _context.Database.OpenConnectionAsync();
        await cmd.ExecuteNonQueryAsync();

        var nuevoId = Convert.ToInt32(cmd.Parameters["@IdCategoria"].Value);
        categoria.IdCategoria = nuevoId;

        await _context.Database.CloseConnectionAsync();

        return CreatedAtAction(nameof(GetById), new { id = categoria.IdCategoria }, categoria);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Categoria categoriaActualizada)
    {
        if (id != categoriaActualizada.IdCategoria)
            return BadRequest();

        using var cmd = _context.Database.GetDbConnection().CreateCommand();
        cmd.CommandText = "sp_Categorias_Actualizar";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add(new SqlParameter("@IdCategoria", id));
        cmd.Parameters.Add(new SqlParameter("@Nombre", categoriaActualizada.Nombre));

        await _context.Database.OpenConnectionAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();
        await _context.Database.CloseConnectionAsync();

        if (rowsAffected == 0)
            return NotFound();

        return Ok(categoriaActualizada);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        using var cmd = _context.Database.GetDbConnection().CreateCommand();
        cmd.CommandText = "sp_Categorias_Eliminar";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add(new SqlParameter("@IdCategoria", id));

        await _context.Database.OpenConnectionAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();
        await _context.Database.CloseConnectionAsync();

        if (rowsAffected == 0)
            return NotFound();

        return NoContent();
    }
}