using AutoMapper;
using CatalogoMercado.Application.DTOs;
using CatalogoMercado.Application.Interfaces;
using CatalogoMercado.Domain.Entities;
using CatalogoMercado.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Application.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IMemoryCache _cache;
        private readonly ILogger<CategoriaService> _logger;
        private const string CacheKey = "categorias";

        public CategoriaService(IUnitOfWork uow, IMapper mapper, IMemoryCache cache, ILogger<CategoriaService> logger)
        {
            _uow = uow;
            _mapper = mapper;
            _cache = cache;
            _logger = logger;
        }
        public async Task<PagedResultDto<CategoriaDTO>> GetCategorias(PaginationFilterDto filter)
        {
            var cacheKey = $"{CacheKey}_p{filter.Page}_s{filter.PageSize}_q{filter.Search}";

            if (_cache.TryGetValue(cacheKey, out PagedResultDto<CategoriaDTO>? cached))
            {
                _logger.LogInformation("Cache HIT para categorias — chave: {CacheKey}", cacheKey);
                return cached!;
            }

            _logger.LogWarning("Cache MISS para categorias — buscando no banco");


            var (items, total) = await _uow.Categoria.GetCategoriasAsync(
                filter.Page, filter.PageSize, filter.Search);

            var result = new PagedResultDto<CategoriaDTO>
            {
                Items = _mapper.Map<IEnumerable<CategoriaDTO>>(items),
                TotalItems = total,
                TotalPages = (int)Math.Ceiling(total / (double)filter.PageSize),
                CurrentPage = filter.Page,
                PageSize = filter.PageSize
            };

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                Size = 1
            };

            _cache.Set(cacheKey, result, cacheOptions);

            return result;
        }
        public async Task<CategoriaDTO> GetById(int? id)
        {
            var categoriaEntity = await _uow.Categoria.GetByIdAsync(id);
            if(categoriaEntity is null)
            {
                _logger.LogWarning($"Categoria de ID {id} não encontrada");
            }

            return _mapper.Map<CategoriaDTO>(categoriaEntity);
        }

        public async Task Add(CategoriaDTO categoriaDTO)
        {
            var categoriaEntity = _mapper.Map<Categoria>(categoriaDTO);
            await _uow.Categoria.CreateAsync(categoriaEntity);
            await _uow.CommitAsync();
            _cache.Remove(CacheKey);
            _logger.LogInformation("Categoria criada: {Nome}", categoriaDTO.Nome);
            
        }

        public async Task Update(CategoriaDTO categoriaDTO)
        {
            var categoriaEntity = _mapper.Map<Categoria>(categoriaDTO);
            await _uow.Categoria.UpdateAsync(categoriaEntity);
            await _uow.CommitAsync();
            _cache.Remove(CacheKey);
            _logger.LogInformation("Categoria atualizada: {Id}", categoriaDTO.Id);
        }

        public async Task Delete(int? id)
        {
            var categoriaEntity = await _uow.Categoria.GetByIdAsync(id);
            await _uow.Categoria.DeleteAsync(categoriaEntity);
            await _uow.CommitAsync();
            _cache.Remove(CacheKey);
            _logger.LogInformation("Categoria deletada: {Id}", id);
        }

    }
}
