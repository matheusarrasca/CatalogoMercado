using AutoMapper;
using CatalogoMercado.Application.Services;
using CatalogoMercado.Domain.Entities;
using CatalogoMercado.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogoMercado.Application.Tests
{
    public class ProdutoServiceTests
    {
        [Fact]
        public async Task GetById_DeveLancarExcessao_QuandoNaoExistir()
        {
            //Arrange
            var uowMock = new Mock<IUnitOfWork>();
            var mapperMock = new Mock<IMapper>();
            var cacheMock = new Mock<IMemoryCache>();
            var loggerMock = new Mock<ILogger<ProdutoService>>();

            uowMock.Setup(x =>
            x.Produto.GetByIdAsync(It.IsAny<int?>()))
                .ReturnsAsync((Produto)null);

            var service = new ProdutoService(
                uowMock.Object,
                mapperMock.Object,
                cacheMock.Object,
                loggerMock.Object
                );

            //Act
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.GetById(1));
        }
    }
}
