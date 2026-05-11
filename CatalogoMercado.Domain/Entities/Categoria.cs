using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Domain.Entities
{
    public sealed class Categoria : Entity
    {

        public string Nome { get; set; }
        public string ImagemUrl { get; set; } 
        public ICollection<Produto> Produtos { get; set; }

    }
}
