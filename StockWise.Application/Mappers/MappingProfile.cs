using AutoMapper;
using StockWise.Application.DTOs.Catergory;
using StockWise.Application.DTOs.Product;
using StockWise.Domain.Entities;

namespace StockWise.Application.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //*******  PRODUCT  ********//

            // Mapeo de SALIDA (Entity -> DTO)
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

            // Mapeo de ENTRADA (DTO -> Entity)
            CreateMap<CreateProductDto, Product>()
                // Ignoramos el ID, ya que la DB lo genera
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                // Ignoramos la Entidad Category, ya que solo necesitamos CategoryId
                .ForMember(dest => dest.Category, opt => opt.Ignore());

            CreateMap<ProductUpdateDto, Product>()
                .ForMember(dest => dest.Category, opt => opt.Ignore()); // Ignoramos la navegación Category



            //*******  CATEGROY  ********//
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();
        }


    }
}
