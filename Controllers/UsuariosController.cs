using Microsoft.AspNetCore.Mvc;
using ProjetoMaisA.Data;
using ProjetoMaisA.Models;

namespace ProjetoMaisA.Controllers
{
    [ApiController]
    [Route("MaisAEducacao/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;


        //Dependency Injection of AppDbContext
        public UsuariosController(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }


        // New user creation endpoint
        [HttpPost]
        public async Task<IActionResult> CreateUsuario([FromBody] Usuarios usuario)
        {
            if (!ModelState.IsValid) // Validation check for the incoming model
            {
                return BadRequest(ModelState);
            }

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok(usuario);
        }

        // Endpoint to get all users
        [HttpGet]
        public async Task<IActionResult> GetAllUsuarios()
        {
            var usuarios = await Task.FromResult(_context.Usuarios.ToList());
            return Ok(usuarios);
        }


        // Endpoint to get a user by ID
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetUsuarioById(int id)
        {
            var usuario = await Task.FromResult(_context.Usuarios.FirstOrDefault(u => u.Id == id));
            if (usuario == null)
            {
                return NotFound($"Usuário com ID {id} não encontrado.");
            }
            return Ok(usuario);
        }

        // Endpoint to update a user by ID
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateUsuario(int id, [FromBody] Usuarios usuarioAtualizado)
        {
            // Captures the existing user from the database
            var usuario = await Task.FromResult(_context.Usuarios.FirstOrDefault(u => u.Id == id));

            // Validation: Check if the user exists
            if (usuario == null)
            {
                return NotFound($"Usuário com ID {id} não encontrado.");
            }

            // Update the user properties with the new values
            _context.Entry(usuario).CurrentValues.SetValues(usuarioAtualizado);

            // SaveChangesAsync to persist the changes
            await _context.SaveChangesAsync();

            return Ok(usuario);
        }

        // Endpoint to delete a user by ID
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await Task.FromResult(_context.Usuarios.FirstOrDefault(u => u.Id == id));
            if (usuario == null)
            {
                return NotFound($"Usuário com ID {id} não encontrado.");
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return Ok($"Usuário {usuario.NomeUsuario} deletado com sucesso.");
        }
        
    }

}