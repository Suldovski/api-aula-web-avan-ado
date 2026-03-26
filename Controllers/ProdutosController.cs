using Microsoft.AspNetCore.Mvc; //Faltou Import
using Microsoft.EntityFrameworkCore; //Faltou Import


namespace ProdutosApi;
[ApiController] //Indico que a classe vai ser uma API
[Route("api/[controller]")] // Defino a rota base
public class ProdutosController : ControllerBase{
    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context){
        _context = context;
    }

    [HttpGet]   //api/produtos
    public async Task<ActionResult<IEnumerable<Produto>>> GetAllAsync(){
        var produtos = await _context.Produtos.AsNoTracking().ToListAsync();
        return Ok(produtos);
    }

    [HttpGet("{id:int}", Name = "GetProdByID")] //api/produtos/1
    public async Task<ActionResult<Produto>> GetByIdAsync(int id){
        var produto = await _context.Produtos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        if (produto is null){
            return NotFound(); // Erro 404
        }

        return Ok(produto);
    }

    [HttpPost]
    public async Task<ActionResult<Produto>> CreateAsync(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        return CreatedAtRoute("GetProdByID", new { id = produto.Id }, produto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, Produto produto)
    {
        if (id != produto.Id) return BadRequest(); // Erro 400 - Requisição inválida

        var existe = await _context.Produtos.FindAsync(id);
        if (existe is null) return NotFound(); // Erro 404 - Não encontrado

        _context.Entry(produto).State = EntityState.Modified;

        await _context.SaveChangesAsync();

        return NoContent(); // Erro 204 - Sem conteúdo, mas a requisição foi bem sucedida
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteAsync(int id)
    {
        var Produto = await _context.Produtos.FindAsync(id);
        if (Produto is null) return NotFound(); // Erro 404 - Não encontrado

        _context.Produtos.Remove(Produto);
        await _context.SaveChangesAsync();

        return NoContent(); // Erro 204 - Sem conteúdo, mas a requisição foi bem sucedida
    }
}