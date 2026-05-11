using CatalogoMercado.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Application.Interfaces
{
    public interface ICategoriaService
    {
        Task<PagedResultDto<CategoriaDTO>> GetCategorias(PaginationFilterDto filter);
        //Task<IEnumerable<CategoriaDTO>> GetCategorias();
        Task<CategoriaDTO> GetById(int? id);
        Task Add(CategoriaDTO categoriaDTO);
        Task Update(CategoriaDTO categoriaDTO);
        Task Delete(int? id);
    }
}
