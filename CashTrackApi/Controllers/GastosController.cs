using CashTrackApi.Data;
using CashTrackApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Threading.Tasks;

namespace CashTrackApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GastosController : ControllerBase
    {
        private readonly AppDBContext _context;

        public GastosController(AppDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            using var cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "sp_Gastos_ObtenerTodos";
            cmd.CommandType = CommandType.StoredProcedure;

            await _context.Database.OpenConnectionAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            var gastos = new List<object>();

            while (await reader.ReadAsync())
            {
                gastos.Add(new
                {
                    IdGasto = reader.GetInt32(0),
                    Descripcion = reader.GetString(1),
                    Monto = reader.GetDecimal(2),
                    Fecha = reader.GetDateTime(3),
                    Categoria = reader.GetString(4),
                    Detalle = reader.GetString(5),
                    FechaRegistro = reader.GetDateTime(6)
                });
            }

            await _context.Database.CloseConnectionAsync();
            return Ok(gastos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            using var cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "sp_Gastos_ObtenerPorId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@IdGasto", id));

            await _context.Database.OpenConnectionAsync();

            using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                await _context.Database.CloseConnectionAsync();
                return NotFound();
            }

            var gasto = new
            {
                IdGasto = reader.GetInt32(0),
                Descripcion = reader.GetString(1),
                Monto = reader.GetDecimal(2),
                Fecha = reader.GetDateTime(3),
                Categoria = reader.GetString(4),
                CategoriaId = reader.GetInt32(5),
                Detalle = reader.GetString(6),
                DetalleId = reader.GetInt32(7),
                FechaRegistro = reader.GetDateTime(8)
            };

            await _context.Database.CloseConnectionAsync();
            return Ok(gasto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateGastoDto gastoDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            using var cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "sp_Gastos_Crear";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@Descripcion", gastoDto.Descripcion));
            cmd.Parameters.Add(new SqlParameter("@Monto", gastoDto.Monto));
            cmd.Parameters.Add(new SqlParameter("@Fecha", gastoDto.Fecha ?? DateTime.Now));
            cmd.Parameters.Add(new SqlParameter("@CategoriaNombre",
                string.IsNullOrWhiteSpace(gastoDto.CategoriaNombre) ? "General" : gastoDto.CategoriaNombre));
            cmd.Parameters.Add(new SqlParameter("@DetalleDescripcion",
                string.IsNullOrWhiteSpace(gastoDto.DetalleDescripcion) ? gastoDto.Descripcion : gastoDto.DetalleDescripcion));

            await _context.Database.OpenConnectionAsync();

            using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                await _context.Database.CloseConnectionAsync();
                return StatusCode(500, "Error al crear el gasto");
            }

            var resultado = new
            {
                IdGasto = reader.GetInt32(0),
                Descripcion = reader.GetString(1),
                Monto = reader.GetDecimal(2),
                Fecha = reader.GetDateTime(3),
                Categoria = reader.GetString(4),
                Detalle = reader.GetString(5),
                FechaRegistro = reader.GetDateTime(6)
            };

            await _context.Database.CloseConnectionAsync();

            return CreatedAtAction(nameof(GetById), new { id = resultado.IdGasto }, resultado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateGastoDto gastoDto)
        {
            using var cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "sp_Gastos_Actualizar";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@IdGasto", id));
            cmd.Parameters.Add(new SqlParameter("@Descripcion", gastoDto.Descripcion));
            cmd.Parameters.Add(new SqlParameter("@Monto", gastoDto.Monto));
            cmd.Parameters.Add(new SqlParameter("@Fecha", gastoDto.Fecha ?? DateTime.Now));
            cmd.Parameters.Add(new SqlParameter("@CategoriaNombre",
                string.IsNullOrWhiteSpace(gastoDto.CategoriaNombre) ? "General" : gastoDto.CategoriaNombre));
            cmd.Parameters.Add(new SqlParameter("@DetalleDescripcion",
                string.IsNullOrWhiteSpace(gastoDto.DetalleDescripcion) ? gastoDto.Descripcion : gastoDto.DetalleDescripcion));

            await _context.Database.OpenConnectionAsync();

            using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                await _context.Database.CloseConnectionAsync();
                return NotFound();
            }

            var resultado = new
            {
                IdGasto = reader.GetInt32(0),
                Descripcion = reader.GetString(1),
                Monto = reader.GetDecimal(2),
                Fecha = reader.GetDateTime(3),
                Categoria = reader.GetString(4),
                Detalle = reader.GetString(5)
            };

            await _context.Database.CloseConnectionAsync();
            return Ok(resultado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "sp_Gastos_Eliminar";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@IdGasto", id));

            await _context.Database.OpenConnectionAsync();
            var rowsAffected = await cmd.ExecuteNonQueryAsync();
            await _context.Database.CloseConnectionAsync();

            if (rowsAffected == 0)
                return NotFound();

            return NoContent();
        }

        [HttpGet("total")]
        public async Task<IActionResult> GetTotalGeneral()
        {
            using var cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "sp_Gastos_ObtenerTotalGeneral";
            cmd.CommandType = CommandType.StoredProcedure;

            await _context.Database.OpenConnectionAsync();
            var total = Convert.ToDecimal(await cmd.ExecuteScalarAsync());
            await _context.Database.CloseConnectionAsync();

            return Ok(new
            {
                total = total,
                mensaje = "Total de todos los gastos",
                fechaConsulta = DateTime.Now
            });
        }

        [HttpGet("resumen")]
        public async Task<IActionResult> GetResumen([FromQuery] DateTime? fechaInicio, [FromQuery] DateTime? fechaFin)
        {
            var inicio = fechaInicio ?? DateTime.Now.AddMonths(-1);
            var fin = fechaFin ?? DateTime.Now;

            using var cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "sp_Gastos_ObtenerResumen";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@FechaInicio", inicio));
            cmd.Parameters.Add(new SqlParameter("@FechaFin", fin));

            await _context.Database.OpenConnectionAsync();

            using var reader = await cmd.ExecuteReaderAsync();

            // Leer primer resultado (totales generales)
            await reader.ReadAsync();
            var totalGeneral = reader.GetDecimal(2);
            var totalGastos = reader.GetInt32(3);
            var gastoPromedio = reader.GetDecimal(4);
            var gastoMaximo = reader.GetDecimal(5);
            var gastoMinimo = reader.GetDecimal(6);

            // Leer segundo resultado (gastos por categoría)
            await reader.NextResultAsync();
            var porCategoria = new List<object>();
            while (await reader.ReadAsync())
            {
                porCategoria.Add(new
                {
                    Categoria = reader.GetString(0),
                    Total = reader.GetDecimal(1),
                    Cantidad = reader.GetInt32(2),
                    Porcentaje = totalGeneral > 0 ? (reader.GetDecimal(1) / totalGeneral) * 100 : 0
                });
            }

            // Leer tercer resultado (gastos por mes)
            await reader.NextResultAsync();
            var porMes = new List<object>();
            while (await reader.ReadAsync())
            {
                porMes.Add(new
                {
                    Mes = reader.GetString(0),
                    Total = reader.GetDecimal(1),
                    Cantidad = reader.GetInt32(2)
                });
            }

            await _context.Database.CloseConnectionAsync();

            return Ok(new
            {
                FechaInicio = inicio,
                FechaFin = fin,
                TotalGeneral = totalGeneral,
                TotalGastos = totalGastos,
                GastoPromedio = gastoPromedio,
                GastoMaximo = gastoMaximo,
                GastoMinimo = gastoMinimo,
                GastosPorCategoria = porCategoria,
                GastosPorMes = porMes
            });
        }
    }
}