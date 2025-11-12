using ApiBanco.Dominio.Entities;
using ApiBanco.Dominio.Interfaces;
using ApiBanco.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ApiBanco.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovimientoController : ControllerBase
    {
        private readonly IMovimientoRepository _repo;

        public MovimientoController(IMovimientoRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _repo.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id) => Ok(await _repo.GetById(id));

        [HttpPost]
        public async Task<IActionResult> Post(MovimientoDto dto)
        {
            Movimiento movimiento = new()
            {
                Fecha = dto.Fecha,
                Tipo_Movimiento = dto.Tipo_Movimiento,
                Valor = dto.Valor,
                Saldo = dto.Saldo,
                Id_Cuenta = dto.Id_Cuenta
            };

            await _repo.Add(movimiento);
            return Ok("Movimiento registrado");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, MovimientoDto dto)
        {
            Movimiento movimiento = await _repo.GetById(id);
            if (movimiento == null) return NotFound();

            movimiento.Fecha = dto.Fecha;
            movimiento.Tipo_Movimiento = dto.Tipo_Movimiento;
            movimiento.Valor = dto.Valor;
            movimiento.Saldo = dto.Saldo;
            movimiento.Id_Cuenta = dto.Id_Cuenta;

            await _repo.Update(movimiento);
            return Ok("Movimiento actualizado");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.Delete(id);
            return Ok("Movimiento eliminado");
        }
    }
}