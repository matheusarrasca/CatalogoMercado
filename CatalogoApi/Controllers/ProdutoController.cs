using Asp.Versioning;
using CatalogoMercado.Application.DTOs;
using CatalogoMercado.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoApi.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoService _produtoService;

        public ProdutoController(IProdutoService produtoService)
        {
            _produtoService = produtoService;
        }
        [AllowAnonymous]
        [HttpGet] 
        public async Task<ActionResult<PagedResultDto<ProdutoDTO>>> Get([FromQuery] PaginationFilterDto filter)
        {
            var result = await _produtoService.GetProdutos(filter);
            if (!result.Items.Any())
                return NotFound("Nenhum produto encontrado");
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProdutoDTO>> GetById(int id)
        {
            var result = await _produtoService.GetById(id);
            if(result == null)
            {
                return NotFound("Produto não encontrado");
            }
            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult<ProdutoDTO>> Post([FromBody] ProdutoDTO produtoDTO)
        {
            await _produtoService.Add(produtoDTO);
            return StatusCode(StatusCodes.Status201Created, produtoDTO);
        }
        [HttpPut]
        public async Task<ActionResult<ProdutoDTO>> Put(int id, [FromBody] ProdutoDTO produtoDTO)
        {
            produtoDTO.Id = id;
            await _produtoService.Update(produtoDTO);
            return Ok(produtoDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<ProdutoDTO>> Delete(int id)
        {
            await _produtoService.Delete(id);
            return NoContent(); //OK, mas sem retorno ao cliente
        }
    }
}
