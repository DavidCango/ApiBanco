using ApiBanco.Dominio.Entities;
using ApiBanco.Dominio.Interfaces;
using ApiBanco.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ApiBanco.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteRepository _repo;

        public ClienteController(IClienteRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _repo.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id) => Ok(await _repo.GetById(id));

        [HttpPost]
        public async Task<IActionResult> Post(ClienteDto dto)
        {
            Cliente cliente = new()
            {
                Contrasena = dto.Contrasena,
                Estado = dto.Estado,
                Id_Persona = dto.Id_Persona
            };

            await _repo.Add(cliente);
            return Ok("Cliente creado");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, ClienteDto dto)
        {
            Cliente cliente = await _repo.GetById(id);
            if (cliente == null) return NotFound();

            cliente.Contrasena = dto.Contrasena;
            cliente.Estado = dto.Estado;
            cliente.Id_Persona = dto.Id_Persona;

            await _repo.Update(cliente);
            return Ok("Cliente actualizado");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.Delete(id);
            return Ok("Cliente eliminado");
        }
    }
}