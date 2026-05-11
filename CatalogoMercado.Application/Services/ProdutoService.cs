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
    public class ProdutoService : IProdutoService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ProdutoService> _logger;
        private const string CacheKey = "produtos";
    

        public ProdutoService(IUnitOfWork uow, IMapper mapper, IMemoryCache cache, ILogger<ProdutoService> logger)
        {
            _uow = uow;
            _mapper = mapper;
            _cache = cache;
            _logger = logger;
        }
        public async Task<PagedResultDto<ProdutoDTO>> GetProdutos(PaginationFilterDto filter)
        {
            var cacheKey = $"{CacheKey}_p{filter.Page}_s{filter.PageSize}_q{filter.Search}";

            if (_cache.TryGetValue(cacheKey, out PagedResultDto<ProdutoDTO>? cached))
            {
                _logger.LogInformation("Cache HIT para produtos — chave: {CacheKey}", cacheKey);
                return cached!;
            }

            _logger.LogWarning("Cache MISS para produtos — buscando no banco");

            var (items, total) = await _uow.Produto.GetProdutosAsync(
                filter.Page, filter.PageSize, filter.Search);

            var result = new PagedResultDto<ProdutoDTO>
            {
                Items = _mapper.Map<IEnumerable<ProdutoDTO>>(items),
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

        public async Task<ProdutoDTO> GetById(int? id)
        {
            var produtoEntity = await _uow.Produto.GetByIdAsync(id);
            if(produtoEntity is null)
            {
                _logger.LogWarning($"Produto de {id} não encontrado");
                throw new KeyNotFoundException($"Produto com ID {id} não encontrado.");
            }

            return _mapper.Map<ProdutoDTO>(produtoEntity);
        }

        public async Task Add(ProdutoDTO produtoDTO)
        {
            var produtoEntity = _mapper.Map<Produto>(produtoDTO);
            await _uow.Produto.CreateAsync(produtoEntity);
            await _uow.CommitAsync();
            _cache.Remove(CacheKey);
            _logger.LogInformation("Produto criado {Nome}", produtoDTO.Nome);
        }

        public async Task Update(ProdutoDTO produtoDTO)
        {
            var produtoEntity = _mapper.Map<Produto>(produtoDTO);
            await _uow.Produto.UpdateAsync(produtoEntity);
            await _uow.CommitAsync();
            _cache.Remove(CacheKey);
            _logger.LogInformation("Produto atualizado {id}", produtoDTO.Id);
        }

        public async Task Delete(int? id)
        {
            var produtoEntity = await _uow.Produto.GetByIdAsync(id);
            await _uow.Produto.DeleteAsync(produtoEntity);
            await _uow.CommitAsync();
            _cache.Remove(CacheKey);
            _logger.LogInformation($"Produto deletado {id}", id);
        }
    }
}
