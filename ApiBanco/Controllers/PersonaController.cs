using ApiBanco.Dominio.Entities;
using ApiBanco.Dominio.Interfaces;
using ApiBanco.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ApiBanco.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonaController : ControllerBase
    {
        private readonly IGenericRepository<Persona> _repo;

        public PersonaController(IGenericRepository<Persona> repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _repo.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id) => Ok(await _repo.GetById(id));

        [HttpPost]
        public async Task<IActionResult> Post(PersonaDto dto)
        {
            Persona persona = new()
            {
                Nombre = dto.Nombre,
                Genero = dto.Genero,
                Edad = dto.Edad,
                Identificacion = dto.Identificacion,
                Direccion = dto.Direccion,
                Telefono = dto.Telefono
            };

            await _repo.Add(persona);
            return Ok("Persona creada correctamente");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, PersonaDto dto)
        {
            Persona persona = await _repo.GetById(id);
            if (persona == null) return NotFound();

            persona.Nombre = dto.Nombre;
            persona.Genero = dto.Genero;
            persona.Edad = dto.Edad;
            persona.Identificacion = dto.Identificacion;
            persona.Direccion = dto.Direccion;
            persona.Telefono = dto.Telefono;

            await _repo.Update(persona);
            return Ok("Persona actualizada");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.Delete(id);
            return Ok("Persona eliminada");
        }
    }
}