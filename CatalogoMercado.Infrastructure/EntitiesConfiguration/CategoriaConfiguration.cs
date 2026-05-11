//using CatalogoMercado.Domain.Entities;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CatalogoMercado.Infrastructure.EntitiesConfiguration
//{
//    public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
//    {
//        public void Configure(EntityTypeBuilder<Categoria> builder)
//        {
            
//            builder.Property(p => p.Nome).HasMaxLength(100).IsRequired();
//            builder.Property(p => p.ImagemUrl).HasMaxLength(100).IsRequired();

//            builder.HasData(
//                            new Categoria(-1, "Material Escolar", "material.jpg"),
//                            new Categoria(-2, "Eletrônicos", "eletronicos.jpg"),
//                            new Categoria(-3, "Acessórios", "acessorios.jpg"),
//                            new Categoria(-4, "Móveis", "moveis.jpg"),
//                            new Categoria(-5, "Eletrodomésticos", "eletrodomesticos.jpg"),
//                            new Categoria(-6, "Beleza", "beleza.jpg"),
//                            new Categoria(-7, "Saúde", "saude.jpg"),
//                            new Categoria(-8, "Esportes", "esportes.jpg"),
//                            new Categoria(-9, "Brinquedos", "brinquedos.jpg"),
//                            new Categoria(-10, "Automotivo", "automotivo.jpg"),
//                            new Categoria(-11, "Ferramentas", "ferramentas.jpg"),
//                            new Categoria(-12, "Pet Shop", "petshop.jpg"),
//                            new Categoria(-13, "Construção", "construcao.jpg"),
//                            new Categoria(-14, "Decoração", "decoracao.jpg"),
//                            new Categoria(-15, "Jardinagem", "jardinagem.jpg"),
//                            new Categoria(-16, "Livros", "livros.jpg"),
//                            new Categoria(-17, "Games", "games.jpg"),
//                            new Categoria(-18, "Moda", "moda.jpg"),
//                            new Categoria(-19, "Cama, Mesa e Banho", "cama_mesa_banho.jpg"),
//                            new Categoria(-20, "Iluminação", "iluminacao.jpg")
//            );
//        }
//    }
//}
