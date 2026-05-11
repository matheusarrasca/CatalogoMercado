using CatalogoMercado.Domain.Entities;
using CatalogoMercado.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Infrastructure.Context
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IProdutoRepository Produto { get; }
        public ICategoriaRepository Categoria { get; }

        public UnitOfWork(ApplicationDbContext context, IProdutoRepository produto, ICategoriaRepository categoria)
        {
            _context = context;
            Produto = produto;
            Categoria = categoria;
        }
        public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
                     => await _context.SaveChangesAsync(cancellationToken);

        public void Dispose() => _context.Dispose();
    }
}
