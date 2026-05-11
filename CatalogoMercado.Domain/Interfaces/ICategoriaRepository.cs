using CatalogoMercado.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Domain.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<(IEnumerable<Categoria> Items, int Total)> GetCategoriasAsync(
                int page, int pageSize, string? search);
        Task<Categoria> GetByIdAsync(int? id);
        Task<Categoria> CreateAsync(Categoria categoria);
        Task<Categoria> UpdateAsync(Categoria categoria);
        Task<Categoria> DeleteAsync(Categoria categoria);
    }
}
