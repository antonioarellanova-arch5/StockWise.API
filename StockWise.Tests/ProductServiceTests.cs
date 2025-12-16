using AutoMapper;
using Moq;
using StockWise.Application.DTOs.Product;
using StockWise.Application.Exceptions;
using StockWise.Application.Services;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;

namespace StockWise.Tests
{
    public class ProductServiceTests
    {
        // Declarar los mocks que usaremos en todos los tests de esta clase
        private readonly Mock<IProductRepository> _mockProductRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ProductService _productService;
        private readonly Mock<ICategoryRepository> _mockCategoryRepo;

        public ProductServiceTests()
        {
            // Instanciar los mocks
            _mockProductRepo = new Mock<IProductRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockCategoryRepo = new Mock<ICategoryRepository>();

            // Instanciar el servicio inyectando los mocks
            _productService = new ProductService(
                _mockProductRepo.Object,
                _mockCategoryRepo.Object,
                _mockMapper.Object
            );
        }


        [Fact]
        public async Task GetAllProductsAsync_ShouldCallRepositoryAndMapper_Once()
        {
            // --- ARRANGE ---

            // 1. DATO DE ENTRADA (Lo que el Repositorio va a devolver: Entidades)
            var mockEntities = new List<Product>
            {
                new Product { Id = 1, Name = "Product A" },
                new Product { Id = 2, Name = "Product B" }
            };

            // 2. DATO DE SALIDA ESPERADO (Lo que el Mapper va a devolver: DTOs)
            var expectedDtos = new List<ProductDto>
            {
                new ProductDto { Id = 1, Name = "Product A" },
                new ProductDto { Id = 2, Name = "Product B" }
            };

            // 3. Configurar el Mock del REPOSITORIO:
            _mockProductRepo
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(mockEntities);

            // 4. Configurar el Mock del MAPPER
            _mockMapper
                .Setup(m => m.Map<IEnumerable<ProductDto>>(mockEntities))
                .Returns(expectedDtos);

            // --- ACT ---
            var result = await _productService.GetAllProductsAsync();

            // --- ASSERT ---

            // 1. Verificar Llamada al REPOSITORIO
            _mockProductRepo.Verify(
                repo => repo.GetAllAsync(),
                Times.Once,
                "El método GetAllAsync del repositorio debería haber sido llamado exactamente una vez por el servicio.");

            // 2. Verificar Llamada al MAPPER
            _mockMapper.Verify(
                m => m.Map<IEnumerable<ProductDto>>(It.IsAny<IEnumerable<Product>>()),
                Times.Once,
                "El mapeador debe ser llamado exactamente una vez para convertir las entidades a DTOs.");

            // 3. Verificar Resultado
            Assert.NotNull(result);
            Assert.Equal(expectedDtos.Count, result.Count());
            Assert.IsType<List<ProductDto>>(result);

            var firstResult = result.First();
            Assert.Equal(expectedDtos.First().Id, firstResult.Id);
            Assert.Equal(expectedDtos.First().Name, firstResult.Name);
        }

        [Fact]
        public async Task GetProductByIdAsync_ProductExists_ShouldReturnProduct()
        {
            // --- ARRANGE 
            const int productId = 10;

            var mockEntity = new Product 
            {
                Id = productId,
                Name = "Televisor OLED",
                StockQuantity = 5
            };

            var expectedDto = new ProductDto
            {
                Id = productId,
                Name = mockEntity.Name,
                StockQuantity = mockEntity.StockQuantity
            };

            _mockProductRepo
                .Setup(repo => repo.GetByIdAsync(productId))
                .ReturnsAsync(mockEntity); 

            _mockMapper
                .Setup(m => m.Map<ProductDto>(mockEntity))
                .Returns(expectedDto); 

            // --- ACT 
            var result = await _productService.GetProductByIdAsync(productId);

            // --- ASSERT

            _mockProductRepo.Verify(
                repo => repo.GetByIdAsync(productId),
                Times.Once,
                "El repositorio GetByIdAsync debe ser llamado exactamente una vez.");

            _mockMapper.Verify(
                m => m.Map<ProductDto>(It.IsAny<Product>()),
                Times.Once,
                "El mapeador debe ser llamado exactamente una vez para convertir la entidad a DTO.");

            Assert.NotNull(result);
            Assert.IsType<ProductDto>(result);
            Assert.Equal(expectedDto.Id, result.Id);
            Assert.Equal(expectedDto.Name, result.Name);
        }


        [Fact]
        public async Task GetProductByIdAsync_ProductNotFound_ShouldThrowNotFoundException()
        {
            const int nonExistentId = 999;

            // Configurar el Mock del REPOSITORIO para devolver NULL
            _mockProductRepo
                .Setup(repo => repo.GetByIdAsync(nonExistentId))
                .ReturnsAsync((Product)null!);

            // --- ACT ---

            // 2. Usamos Assert.ThrowsAsync para verificar que la excepción correcta es lanzada.
            await Assert.ThrowsAsync<NotFoundException>(
                () => _productService.GetProductByIdAsync(nonExistentId)
            );

            // --- ASSERT  ---

            _mockProductRepo.Verify(
                repo => repo.GetByIdAsync(nonExistentId),
                Times.Once,
                "El repositorio GetByIdAsync debe ser llamado exactamente una vez.");

            _mockMapper.Verify(
                m => m.Map<ProductDto>(It.IsAny<Product>()),
                Times.Never,
                "El mapeador NO debe ser llamado si la entidad no fue encontrada y se lanzó una excepción.");
        }

        [Fact]
        public async Task CreateProductAsync_ValidData_ShouldCreateAndReturnProductDto()
        {
            var createDto = new CreateProductDto
            {
                Name = "Nuevo Producto X",
                Price = 100.00m,
                CategoryId = 5 
            };

            var productEntity = new Product
            {
                Name = createDto.Name,
                Price = createDto.Price,
                CategoryId = createDto.CategoryId
            };

            var createdEntityWithId = new Product
            {
                Id = 15,
                Name = createDto.Name,
                Price = createDto.Price,
                CategoryId = createDto.CategoryId,
                Category = new Category { Id = 5, Name = "Electronics" } 
            };

            var expectedDto = new ProductDto
            {
                Id = createdEntityWithId.Id,
                Name = createdEntityWithId.Name,
                Price = createdEntityWithId.Price,
                CategoryName = createdEntityWithId.Category.Name
            };

            _mockMapper.Setup(m => m.Map<Product>(createDto))
                       .Returns(productEntity);

            _mockCategoryRepo.Setup(r => r.GetByIdAsync(createDto.CategoryId))
                             .ReturnsAsync(new Category { Id = createDto.CategoryId });

            _mockProductRepo.Setup(r => r.GetByNameAsync(createDto.Name))
                            .ReturnsAsync((Product)null!);

            _mockProductRepo.Setup(r => r.GetByIdAsync(productEntity.Id))
                            .ReturnsAsync(createdEntityWithId);

            _mockMapper.Setup(m => m.Map<ProductDto>(createdEntityWithId))
                       .Returns(expectedDto);

            var result = await _productService.CreateProductAsync(createDto);

            _mockMapper.Verify(m => m.Map<Product>(createDto), Times.Once, 
                "El mapeo DTO -> Entidad debe ocurrir una vez.");
            _mockCategoryRepo.Verify(r => r.GetByIdAsync(createDto.CategoryId), Times.Once, 
                "La validación de categoría debe ocurrir una vez.");
            _mockProductRepo.Verify(r => r.GetByNameAsync(createDto.Name), Times.Once, 
                "La validación de nombre único debe ocurrir una vez.");

            _mockProductRepo.Verify(r => r.AddAsync(productEntity), Times.Once, "El producto debe ser añadido al repositorio.");
            _mockProductRepo.Verify(r => r.SaveChangesAsync(), Times.Once, "Se deben guardar los cambios.");
            _mockProductRepo.Verify(r => r.GetByIdAsync(productEntity.Id), Times.Once, "La entidad debe ser recargada después de guardar.");
            _mockMapper.Verify(m => m.Map<ProductDto>(createdEntityWithId), Times.Once, "El mapeo Entidad -> DTO de salida debe ocurrir una vez.");

            Assert.NotNull(result);
            Assert.Equal(expectedDto.Id, result.Id);
            Assert.Equal(expectedDto.Name, result.Name);
            Assert.IsType<ProductDto>(result);
        }

        [Fact]
        public async Task CreateProductAsync_InvalidCategoryId_ShouldThrowNotFoundException()
        {
            const int invalidCategoryId = 999;

            var createDto = new CreateProductDto
            {
                Name = "Producto Fantasma",
                CategoryId = invalidCategoryId
            };

            var productEntity = new Product { CategoryId = invalidCategoryId };

            _mockMapper.Setup(m => m.Map<Product>(createDto))
                       .Returns(productEntity);

            _mockCategoryRepo.Setup(r => r.GetByIdAsync(invalidCategoryId))
                             .ReturnsAsync((Category)null!);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _productService.CreateProductAsync(createDto)
            );

            _mockMapper.Verify(m => m.Map<Product>(createDto), Times.Once, 
                "El mapeo DTO -> Entidad debe ocurrir una vez.");
            _mockCategoryRepo.Verify(r => r.GetByIdAsync(invalidCategoryId), Times.Once, 
                "Se debe verificar la existencia de la Categoría.");

            _mockProductRepo.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never, 
                "No se debe intentar añadir el producto si la categoría no existe.");
            _mockProductRepo.Verify(r => r.SaveChangesAsync(), Times.Never, "No se deben guardar los cambios.");
        }

        [Fact]
        public async Task CreateProductAsync_ProductNameExists_ShouldThrowConflictException()
        {
            const int categoryId = 5;
            const string duplicateName = "Producto Ya Existente";

            var createDto = new CreateProductDto
            {
                Name = duplicateName,
                CategoryId = categoryId
            };

            var productEntity = new Product
            {
                Name = duplicateName,
                CategoryId = categoryId
            };

            _mockMapper.Setup(m => m.Map<Product>(createDto))
                       .Returns(productEntity);

            _mockCategoryRepo.Setup(r => r.GetByIdAsync(categoryId))
                             .ReturnsAsync(new Category { Id = categoryId });

            _mockProductRepo.Setup(r => r.GetByNameAsync(duplicateName))
                            .ReturnsAsync(new Product { Id = 1, Name = duplicateName });

            await Assert.ThrowsAsync<ConflictException>(
                () => _productService.CreateProductAsync(createDto)
            );

            _mockMapper.Verify(m => m.Map<Product>(createDto), Times.Once, "El mapeo DTO -> Entidad debe ocurrir una vez.");
            _mockCategoryRepo.Verify(r => r.GetByIdAsync(categoryId), Times.Once, "Se debe verificar la existencia de la Categoría.");
            _mockProductRepo.Verify(r => r.GetByNameAsync(duplicateName), Times.Once, "Se debe verificar el nombre único.");

            _mockProductRepo.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never, "No se debe intentar añadir el producto si hay conflicto de nombre.");
            _mockProductRepo.Verify(r => r.SaveChangesAsync(), Times.Never, "No se deben guardar los cambios.");
            _mockProductRepo.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never, "No se debe intentar recargar la entidad.");
        }

        [Fact]
        public async Task CreateProductAsync_ReloadFailsAfterSave_ShouldThrowInvalidOperationException()
        {
            const int categoryId = 5;
            const string uniqueName = "Producto Unico";

            var createDto = new CreateProductDto { Name = uniqueName, CategoryId = categoryId };

            var productEntity = new Product
            {
                Id = 20,
                Name = uniqueName,
                CategoryId = categoryId
            };

            _mockMapper.Setup(m => m.Map<Product>(createDto))
                       .Returns(productEntity);

            _mockCategoryRepo.Setup(r => r.GetByIdAsync(categoryId))
                             .ReturnsAsync(new Category { Id = categoryId });

            _mockProductRepo.Setup(r => r.GetByNameAsync(uniqueName))
                            .ReturnsAsync((Product)null!);

            _mockProductRepo.Setup(r => r.GetByIdAsync(productEntity.Id))
                            .ReturnsAsync((Product)null!);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _productService.CreateProductAsync(createDto)
            );

            _mockProductRepo.Verify(r => r.AddAsync(productEntity), Times.Once, "El producto debe ser añadido.");
            _mockProductRepo.Verify(r => r.SaveChangesAsync(), Times.Once, "Se deben guardar los cambios.");
            _mockProductRepo.Verify(r => r.GetByIdAsync(productEntity.Id), Times.Once, "Se debe intentar recargar la entidad.");
            _mockMapper.Verify(m => m.Map<ProductDto>(It.IsAny<Product>()), Times.Never, "El mapeo de salida NO debe ocurrir.");
        }

        [Fact]
        public async Task UpdateProductAsync_ValidData_ShouldUpdateAndReturnDto()
        {
            const int productId = 10;
            const int newCategoryId = 5;
            const string oldName = "Nombre Antiguo";
            const string newName = "Producto Actualizado";

            var updateDto = new ProductUpdateDto
            {
                Name = newName,
                Price = 200.00m,
                CategoryId = newCategoryId
            };

            var existingEntity = new Product
            {
                Id = productId,
                Name = oldName,       
                Price = 150.00m,
                CategoryId = 1          
            };

            var updatedEntityRecargada = new Product
            {
                Id = productId,
                Name = newName,
                Price = 200.00m,
                CategoryId = newCategoryId,
                Category = new Category { Id = newCategoryId, Name = "Electronics" } 
            };

            var expectedDto = new ProductDto
            {
                Id = productId,
                Name = newName,
                Price = 200.00m,
                CategoryName = "Electronics"
            };

            _mockProductRepo.SetupSequence(r => r.GetByIdAsync(productId))
                .ReturnsAsync(existingEntity)
                .ReturnsAsync(updatedEntityRecargada);

            _mockProductRepo.Setup(r => r.GetByNameAsync(newName))
                            .ReturnsAsync((Product)null!);

            _mockCategoryRepo.Setup(r => r.GetByIdAsync(newCategoryId))
                             .ReturnsAsync(new Category { Id = newCategoryId });

            _mockMapper.Setup(m => m.Map(updateDto, existingEntity));

            _mockMapper.Setup(m => m.Map<ProductDto>(updatedEntityRecargada))
                       .Returns(expectedDto);

            var result = await _productService.UpdateProductAsync(productId, updateDto);

            _mockProductRepo.Verify(r => r.GetByIdAsync(productId),
                                    Times.Exactly(2),
                                    "El producto debe ser buscado inicialmente y recargado.");

            _mockProductRepo.Verify(r => r.GetByNameAsync(newName),
                                    Times.Once,
                                    "La verificación de nombre único debe ocurrir.");

            _mockCategoryRepo.Verify(r => r.GetByIdAsync(newCategoryId), Times.Once, "La validación de Categoría debe ocurrir.");

            _mockMapper.Verify(m => m.Map(updateDto, existingEntity), Times.Once, "El mapeo de actualización DTO->Entidad debe ocurrir.");
            _mockProductRepo.Verify(r => r.Update(existingEntity), Times.Once, "Se debe llamar al método Update del repositorio.");
            _mockProductRepo.Verify(r => r.SaveChangesAsync(), Times.Once, "Se deben guardar los cambios.");
            _mockMapper.Verify(m => m.Map<ProductDto>(updatedEntityRecargada), Times.Once, "El mapeo Entidad->DTO de salida debe ocurrir.");

            Assert.NotNull(result);
            Assert.Equal(expectedDto.Id, result.Id);
            Assert.Equal(expectedDto.Name, result.Name);
            Assert.IsType<ProductDto>(result);
        }


        [Fact]
        public async Task UpdateProductAsync_ProductToUpdateNotFound_ShouldThrowNotFoundException()
        {
            const int nonExistentId = 999;
            var updateDto = new ProductUpdateDto { Name = "Test", CategoryId = 1 };

            _mockProductRepo.Setup(r => r.GetByIdAsync(nonExistentId))
                            .ReturnsAsync((Product)null!);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _productService.UpdateProductAsync(nonExistentId, updateDto)
            );

            _mockProductRepo.Verify(r => r.GetByIdAsync(nonExistentId), Times.Once);
            _mockProductRepo.Verify(r => r.GetByNameAsync(It.IsAny<string>()), Times.Never);
            _mockCategoryRepo.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
            _mockProductRepo.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateProductAsync_NameConflict_ShouldThrowConflictException()
        {
            const int targetId = 10;
            const int conflictingId = 20; 
            const string duplicateName = "Nombre Duplicado";
            const int categoryId = 5;

            var updateDto = new ProductUpdateDto { Name = duplicateName, CategoryId = categoryId };

            var existingEntity = new Product { Id = targetId, Name = "Original", CategoryId = 1 };

            var conflictingEntity = new Product { Id = conflictingId, Name = duplicateName };

            _mockProductRepo.Setup(r => r.GetByIdAsync(targetId))
                            .ReturnsAsync(existingEntity);

            _mockProductRepo.Setup(r => r.GetByNameAsync(duplicateName))
                            .ReturnsAsync(conflictingEntity);

            _mockCategoryRepo.Setup(r => r.GetByIdAsync(categoryId))
                             .ReturnsAsync(new Category { Id = categoryId });

            await Assert.ThrowsAsync<ConflictException>(
                () => _productService.UpdateProductAsync(targetId, updateDto)
            );

            _mockProductRepo.Verify(r => r.GetByNameAsync(duplicateName), Times.Once);
            _mockProductRepo.Verify(r => r.Update(It.IsAny<Product>()), Times.Never);
            _mockProductRepo.Verify(r => r.SaveChangesAsync(), Times.Never);
            _mockMapper.Verify(m => m.Map(It.IsAny<ProductUpdateDto>(), It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public async Task UpdateProductAsync_InvalidCategoryId_ShouldThrowNotFoundException()
        {
            const int targetId = 10;
            const int invalidCategoryId = 999;

            var updateDto = new ProductUpdateDto { Name = "Nuevo Nombre Único", CategoryId = invalidCategoryId };

            var existingEntity = new Product { Id = targetId, Name = "Original", CategoryId = 1 };

            _mockProductRepo.Setup(r => r.GetByIdAsync(targetId))
                            .ReturnsAsync(existingEntity);

            _mockProductRepo.Setup(r => r.GetByNameAsync(updateDto.Name))
                            .ReturnsAsync((Product)null!);

            _mockCategoryRepo.Setup(r => r.GetByIdAsync(invalidCategoryId))
                             .ReturnsAsync((Category)null!);


            await Assert.ThrowsAsync<NotFoundException>(
                () => _productService.UpdateProductAsync(targetId, updateDto)
            );

            _mockProductRepo.Verify(r => r.GetByIdAsync(targetId), Times.Once);
            _mockProductRepo.Verify(r => r.GetByNameAsync(updateDto.Name), Times.Once);

            _mockCategoryRepo.Verify(r => r.GetByIdAsync(invalidCategoryId), Times.Once);

            _mockMapper.Verify(m => m.Map(It.IsAny<ProductUpdateDto>(), It.IsAny<Product>()), Times.Never);
            _mockProductRepo.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteProductAsync_ProductExists_ShouldCallRepositoryDeleteAndSaveChanges()
        {
            const int productId = 10;

            var productToDelete = new Domain.Entities.Product { Id = productId, Name = "Producto a Eliminar" };

            _mockProductRepo.Setup(r => r.GetByIdAsync(productId))
                            .ReturnsAsync(productToDelete);

            await _productService.DeleteProductAsync(productId);

            _mockProductRepo.Verify(r => r.GetByIdAsync(productId), Times.Once,
                                    "Se debe buscar el producto antes de eliminar.");

            _mockProductRepo.Verify(r => r.Delete(productToDelete), Times.Once,
                                    "Se debe llamar al método Delete del repositorio con la entidad correcta.");

            _mockProductRepo.Verify(r => r.SaveChangesAsync(), Times.Once,
                                    "Se deben guardar los cambios después de la eliminación.");
        }

        [Fact]
        public async Task DeleteProductAsync_ProductNotFound_ShouldThrowNotFoundException()
        {
            const int nonExistentId = 999;

            _mockProductRepo.Setup(r => r.GetByIdAsync(nonExistentId))
                            .ReturnsAsync((Product)null!);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _productService.DeleteProductAsync(nonExistentId)
            );

            _mockProductRepo.Verify(r => r.GetByIdAsync(nonExistentId), Times.Once,
                                    "Solo debe ocurrir la búsqueda.");

            _mockProductRepo.Verify(r => r.Delete(It.IsAny<Product>()), Times.Never,
                                    "El método Delete no debe ser llamado.");
            _mockProductRepo.Verify(r => r.SaveChangesAsync(), Times.Never,
                                    "El SaveChangesAsync no debe ser llamado.");
        }
    }
}





