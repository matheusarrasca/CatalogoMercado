using Asp.Versioning;
using CatalogoMercado.Application.DTOs;
using CatalogoMercado.Application.Interfaces;
using CatalogoMercado.Domain.Entities;
using CatalogoMercado.Domain.Exceptions;
using CatalogoMercado.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoApi.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriaController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<CategoriaDTO>>> Get([FromQuery] PaginationFilterDto filter)
        {
            var result = await _categoriaService.GetCategorias(filter);
            if (!result.Items.Any())
                return NotFound("Nenhuma categoria encontrada");
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaDTO>> GetById(int id)
        {
            var result = await _categoriaService.GetById(id);
            if(result == null)
            {
                return NotFound("Categoria não encontrada");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] CategoriaDTO categoriaDTO)
        {
            await _categoriaService.Add(categoriaDTO);
            return StatusCode(StatusCodes.Status201Created, categoriaDTO);
        }
        [HttpPut]
        public async Task<ActionResult> Put(int id, [FromBody] CategoriaDTO categoriaDTO)
        {
            categoriaDTO.Id = id;
            await _categoriaService.Update(categoriaDTO);
            return Ok(categoriaDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete (int id)
        {
            await _categoriaService.Delete(id);
            return NoContent();
        }
    }
}
