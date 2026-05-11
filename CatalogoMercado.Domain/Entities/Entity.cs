using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Domain.Entities
{
    public abstract class Entity // Ela serve como um modelo/base para outras classes.
    {
        public int Id { get; protected set; }
    }
}
