using CatalogoMercado.Domain.Entities;
using CatalogoMercado.Domain.Interfaces;
using CatalogoMercado.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Infrastructure.Repositores
{
    public class ProdutoRepository : IProdutoRepository
    {
        private ApplicationDbContext _produtoContext;

        public ProdutoRepository(ApplicationDbContext context)
        {
            _produtoContext = context;
        }
        public async Task<(IEnumerable<Produto> Items, int Total)> GetProdutosAsync(
            int page, int pageSize, string? search)
        {
            var query = _produtoContext.Produtos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Nome.Contains(search));

            var total = await query.CountAsync();

            var items = await query
                .OrderBy(p => p.Nome)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }
        public async Task<Produto> GetByIdAsync(int? id)
        {
            return await _produtoContext.Produtos.FindAsync(id);
            
        }
        public async Task<Produto> CreateAsync(Produto produto)
        {
            _produtoContext.Add(produto);
            await _produtoContext.SaveChangesAsync();
            return produto;
        }
        public async Task<Produto> UpdateAsync(Produto produto)
        {
            _produtoContext.Update(produto);
            await _produtoContext.SaveChangesAsync();
            return produto;
        }
        public async Task<Produto> DeleteAsync(Produto produto)
        {
            _produtoContext.Remove(produto);
            await _produtoContext.SaveChangesAsync();
            return produto;
        }

    }
}
