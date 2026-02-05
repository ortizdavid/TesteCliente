using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models; // Certifique-se que o namespace da sua model está correto

namespace Controllers;

[ApiController]
[Route("clientes")]
public class ClientesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClientesController(AppDbContext context)
    {
        _context = context;
    }

    //Listar clientes: GET /clientes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
    {
        return await _context.Clientes.ToListAsync();
    }

    // Cadastrar cliente: POST /clientes
    [HttpPost]
    public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
    {
        // O [ApiController] já valida automaticamente o [EmailAddress] da Model.
        // Só precisamos validar a regra de negócio de e-mail duplicado:
        
        var emailExiste = await _context.Clientes
            .AnyAsync(c => c.Email.ToLower() == cliente.Email.ToLower());

        if (emailExiste)
        {
            return Conflict(new { mensagem = "Este e-mail já está cadastrado." });
        }

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetClientes), new { id = cliente.Id }, cliente);
    }
}