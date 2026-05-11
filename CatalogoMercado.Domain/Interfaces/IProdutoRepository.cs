using CatalogoMercado.Domain.Entities;


namespace CatalogoMercado.Domain.Interfaces
{
    public interface IProdutoRepository
    {
        Task<(IEnumerable<Produto> Items, int Total)> GetProdutosAsync(
        int page, int pageSize, string? search);
        // A linha de cima é o codigo com paginação
        // Task<IEnumerable<Produto>> GetProdutosAsync();
        Task<Produto> GetByIdAsync(int? id);
        Task<Produto> CreateAsync(Produto produto);
        Task<Produto> UpdateAsync(Produto produto);
        Task<Produto> DeleteAsync(Produto produto);
    }
}
