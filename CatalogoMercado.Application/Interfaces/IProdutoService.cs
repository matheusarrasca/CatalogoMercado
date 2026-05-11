using CatalogoMercado.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Application.Interfaces
{
    public interface IProdutoService
    {
        Task<PagedResultDto<ProdutoDTO>> GetProdutos(PaginationFilterDto filter);
        //Task<IEnumerable<ProdutoDTO>> GetProdutos();
        Task<ProdutoDTO> GetById(int? id);
        Task Add(ProdutoDTO produtoDTO);
        Task Update(ProdutoDTO produtoDTO);
        Task Delete(int? id);
    }
}
