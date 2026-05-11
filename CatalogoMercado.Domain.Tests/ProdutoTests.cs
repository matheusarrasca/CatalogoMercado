using CatalogoMercado.Domain.Entities;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Domain.Tests
{
    public class ProdutoTests
    {
        [Fact]
        public void Deve_Criar_Instancia_De_Produto()
        {
            // Act
            var produto = new Produto();

            // Assert
            produto.Should().NotBeNull();
        }
    }
}
