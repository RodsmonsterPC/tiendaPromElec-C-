using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductApi.Models;
using TiendaPromElec.Controllers;
using ProductApi.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TiendaPromElec.UnitTests
{
    public class ProductControllerTests
    {
        private readonly DbContextOptions<AppDbContext> _dbOptions;

        public ProductControllerTests()
        {

            _dbOptions = new DbContextOptionsBuilder<AppDbContext>()
              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
              .Options;
        }

        private DbContextOptions<AppDbContext> CreateNewContextOptions()
        {
            return new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        //  Prueba positiva: obtiene productos
        [Fact]
        public async Task GetProducts_ReturnsOk()
        {
            using var context = new AppDbContext(_dbOptions);
            context.Products.Add(new Product { Id = 1, Name = "Test", Description = "Desc", Brand = "Brand", Price = 100, Stock = 5, CategoryId = 1 });
            context.SaveChanges();

            var logger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(context, logger.Object);

            var result = await controller.GetProducts();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
        }

        //  Prueba positiva: crear producto
        [Fact]
        public async Task PostProduct_CreatesSuccessfully()
        {
            using var context = new AppDbContext(_dbOptions);
            var logger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(context, logger.Object);

            var dto = new ProductCreateDto
            {
                Name = "Nuevo",
                Description = "Descripción",
                Brand = "Marca",
                Price = 500,
                Stock = 10,
                CategoryId = 1,
                ImageUrl = "https://example.com/test.jpg"
            };
            var result = await controller.PostProduct(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.NotNull(created.Value);
        }

        //  Prueba positiva: obtener un producto existente
        [Fact]
        public async Task GetProduct_ReturnsProduct()
        {
            using var context = new AppDbContext(CreateNewContextOptions());
            var product = new Product
            {
                Id = 1,
                Name = "TestProd",
                Description = "Descripción",
                Brand = "Marca",
                Price = 100,
                Stock = 5,
                CategoryId = 1,
                ImageUrl = "https://example.com/img.jpg"
            };
            context.Products.Add(product);
            context.SaveChanges();

            var logger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(context, logger.Object);

            var result = await controller.GetProduct(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedProduct = Assert.IsType<Product>(okResult.Value);
            Assert.Equal(product.Name, returnedProduct.Name);
        }

        //  Prueba positiva: actualizar un producto existente
        [Fact]
        public async Task PutProduct_UpdatesSuccessfully()
        {
            using var context = new AppDbContext(CreateNewContextOptions());
            var product = new Product
            {
                Id = 1,
                Name = "OldName",
                Description = "Descripción",
                Brand = "Marca",
                Price = 100,
                Stock = 5,
                CategoryId = 1,
                ImageUrl = "https://example.com/img.jpg"
            };
            context.Products.Add(product);
            context.SaveChanges();

            var logger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(context, logger.Object);

            var dto = new ProductCreateDto
            {
                Name = "NewName",
                Description = "Descripción",
                Brand = "Marca",
                Price = 150,
                Stock = 10,
                CategoryId = 1,
                ImageUrl = "https://example.com/newimg.jpg"
            };
            var result = await controller.PutProduct(1, dto);

            var noContent = Assert.IsType<NoContentResult>(result);
            var updatedProduct = await context.Products.FindAsync(1L);
            Assert.Equal("NewName", updatedProduct.Name);
            Assert.Equal(150, updatedProduct.Price);
        }

        //  Prueba positiva: eliminar un producto existente
        [Fact]
        public async Task DeleteProduct_DeletesSuccessfully()
        {
            using var context = new AppDbContext(CreateNewContextOptions());
            var product = new Product
            {
                Id = 1,
                Name = "ToDelete",
                Description = "Descripción",
                Brand = "Marca",
                Price = 100,
                Stock = 5,
                CategoryId = 1,
                ImageUrl = "https://example.com/img.jpg"
            };
            context.Products.Add(product);
            context.SaveChanges();

            var logger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(context, logger.Object);

            var result = await controller.DeleteProduct(1);

            Assert.IsType<NoContentResult>(result);
            Assert.Null(await context.Products.FindAsync(1L));
        }


        // Prueba negativa: producto no existe
        [Fact]
        public async Task GetProduct_NotFound()
        {
            using var context = new AppDbContext(_dbOptions);
            var logger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(context, logger.Object);

            var result = await controller.GetProduct(999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        // Prueba negativa: Crear producto sin nombre
        [Fact]
        public async Task PostProduct_FailsWithoutName()
        {
            using var context = new AppDbContext(CreateNewContextOptions());
            var logger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(context, logger.Object);

            var dto = new ProductCreateDto
            {
                Description = "Descripción",
                Brand = "Marca",
                Price = 500,
                Stock = 10,
                CategoryId = 1,
                ImageUrl = "https://example.com/test.jpg"
            };

            var result = await controller.PostProduct(dto);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Name is required", badRequest.Value);
        }

        // Prueba negativa: Fallo de crear producto sin imagen
        [Fact]
        public async Task PostProduct_FailsWithoutImageUrl()
        {
            using var context = new AppDbContext(CreateNewContextOptions());
            var logger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(context, logger.Object);

            var dto = new ProductCreateDto
            {
                Name = "ProductoFail",
                Description = "Descripción",
                Brand = "Marca",
                Price = 100,
                Stock = 1,
                CategoryId = 1
                // ImageUrl está vacío
            };

            var result = await controller.PostProduct(dto);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("ImageUrl is required", badRequest.Value);
        }



        // Prueba negativa: actualizar producto que no existe
        [Fact]
        public async Task PutProduct_ProductNotFound()
        {
            using var context = new AppDbContext(CreateNewContextOptions());
            var logger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(context, logger.Object);

            var dto = new ProductCreateDto
            {
                Name = "NewName",
                Description = "Descripción",
                Brand = "Marca",
                Price = 150,
                Stock = 10,
                CategoryId = 1,
                ImageUrl = "https://example.com/newimg.jpg"
            };
            var result = await controller.PutProduct(999, dto);

            Assert.IsType<NotFoundResult>(result);
        }

        //  Prueba negativa: eliminar producto que no existe
        [Fact]
        public async Task DeleteProduct_ProductNotFound()
        {
            using var context = new AppDbContext(CreateNewContextOptions());
            var logger = new Mock<ILogger<ProductController>>();
            var controller = new ProductController(context, logger.Object);

            var result = await controller.DeleteProduct(999);

            Assert.IsType<NotFoundResult>(result);
        }


    }
}