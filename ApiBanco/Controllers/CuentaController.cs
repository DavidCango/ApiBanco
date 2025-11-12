using ApiBanco.Dominio.Entities;
using ApiBanco.Dominio.Interfaces;
using ApiBanco.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ApiBanco.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuentaController : ControllerBase
    {
        private readonly ICuentaRepository _repo;

        public CuentaController(ICuentaRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var cuentas = await _repo.GetAll();

            var result = cuentas.Select(c => new {
                c.Id_Cuenta,
                c.Numero_Cuenta,
                c.Tipo_Cuenta,
                c.Estado,
                c.Saldo_Inicial,
                Cliente = new
                {
                    c.Cliente.Id_Cliente,
                    c.Cliente.Estado,
                    Persona = new
                    {
                        c.Cliente.Persona.Nombre,
                        c.Cliente.Persona.Identificacion,
                        c.Cliente.Persona.Direccion
                    }
                },
                Movimientos = c.Movimientos.Select(m => new {
                    m.Id_Movimiento,
                    m.Tipo_Movimiento,
                    m.Fecha,
                    m.Valor,
                    m.Saldo
                })
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id) => Ok(await _repo.GetById(id));

        [HttpPost]
        public async Task<IActionResult> Post(CuentaDto dto)
        {
            Cuenta cuenta = new()
            {
                Numero_Cuenta = dto.Numero_Cuenta,
                Tipo_Cuenta = dto.Tipo_Cuenta,
                Estado = dto.Estado,
                Saldo_Inicial = dto.Saldo_Inicial,
                Id_Cliente = dto.Id_Cliente
            };

            await _repo.Add(cuenta);
            return Ok("Cuenta creada");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, CuentaDto dto)
        {
            Cuenta cuenta = await _repo.GetById(id);
            if (cuenta == null) return NotFound();

            cuenta.Numero_Cuenta = dto.Numero_Cuenta;
            cuenta.Tipo_Cuenta = dto.Tipo_Cuenta;
            cuenta.Estado = dto.Estado;
            cuenta.Saldo_Inicial = dto.Saldo_Inicial;
            cuenta.Id_Cliente = dto.Id_Cliente;

            await _repo.Update(cuenta);
            return Ok("Cuenta actualizada");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.Delete(id);
            return Ok("Cuenta eliminada");
        }
    }
}