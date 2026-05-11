using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Domain.Exceptions
{
    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message) { }
    }
    public class NotFoundException : DomainException
    {
        public NotFoundException(string entity, object key) : base($"{entity} com id '{key}' não foi encontrado") { }
    }
    public class ValidationException : DomainException
    {
        public IReadOnlyDictionary<string, string[]> Errors { get; }

        public ValidationException(string message) : base(message)
            => Errors = new Dictionary<string, string[]>();

        public ValidationException(IDictionary<string, string[]> errors)
            : base("Um ou mais erros de validação ocorreram.")
            => Errors = new ReadOnlyDictionary<string, string[]>(errors);
    }

}
