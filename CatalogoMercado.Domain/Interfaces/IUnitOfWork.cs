using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Domain.Interfaces
{
     public interface IUnitOfWork : IDisposable
    {
        IProdutoRepository Produto { get; }
        ICategoriaRepository Categoria { get; }
        Task<int> CommitAsync(CancellationToken cancellationToken = default);
    }
}
