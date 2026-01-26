using AutoMapper;
using StockWise.Application.DTOs.Catergory;
using StockWise.Application.DTOs.Product;
using StockWise.Application.DTOs.Supplier;
using StockWise.Application.DTOs.User;
using StockWise.Domain.Entities;
using StockWise.Domain.Entities.Enums;

namespace StockWise.Application.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ==========================================================
            // 1. MAPEOS DE ENTIDAD A DTO (SALIDA DE API)
            // ==========================================================

            // A. MAPEADO DE PRODUCTO (incluyendo 1:N y N:M)
            CreateMap<Product, ProductDto>()
                // Mapeo 1:N (Category)
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                // Mapeo N:M (Suppliers, a través de la tabla de unión ProductSuppliers)
                .ForMember(dest => dest.Suppliers, opt => opt.MapFrom(src =>
                    src.ProductSuppliers.Select(ps => ps.Supplier).ToList()));

            // B. MAPEADO DE CATEGORY
            CreateMap<Category, CategoryDto>();

            // C. MAPEADO DE SUPPLIER (Completo y Relacional)
            CreateMap<Supplier, SupplierDto>();

            // D. MAPEADO DE SUPPLIER (Ligero para colecciones N:M en otros DTOs)
            CreateMap<Supplier, SupplierRelationshipDto>();


            // ==========================================================
            // 2. MAPEOS DE DTO A ENTIDAD (ENTRADA DE API)
            // ==========================================================

            // E. MAPEADO DE ENTRADA (Creación)
            CreateMap<CreateProductDto, Product>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                // Ignoramos la Entidad Category y la relación N:M, se gestionan aparte.
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.ProductSuppliers, opt => opt.Ignore());

            CreateMap<ProductUpdateDto, Product>()
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.ProductSuppliers, opt => opt.Ignore());

            // F. MAPEADO DE CATEGORY (Entrada)
            CreateMap<CreateCategoryDto, Category>();

            // G. MAPEADO DE SUPPLIER (Entrada)
            CreateMap<CreateSupplierDto, Supplier>();

            // DENTRO DE: 1. MAPEOS DE ENTIDAD A DTO (SALIDA DE API)
            CreateMap<User, UserDto>()
                // Convertimos el Enum Role a string para que el Front lo lea fácil
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));

            CreateMap<UserUpdateDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.Username, opt => opt.Ignore())
                .ForMember(dest => dest.Role, opt => opt.MapFrom((src, dest) =>
                {
                    // Si el DTO trae un rol, intentamos convertirlo al Enum
                    if (!string.IsNullOrEmpty(src.Role) && Enum.TryParse<UserRole>(src.Role, out var roleEnum))
                    {
                        return roleEnum;
                    }
                    // Si viene nulo o vacío, mantenemos el que ya tenía el usuario
                    return dest.Role;
                }));
        }
    }
}





////*******  PRODUCT  ********//

//// Mapeo de SALIDA (Entity -> DTO)
//CreateMap<Product, ProductDto>()
//    .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

////  Mapeo de Product a DTO
//CreateMap<Product, ProductDto>()
//    // Asume que también tienes mapeo para Category, si no, añádelo
//    // .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))

//    // 💡 Lógica N:M: Mapear la colección de relaciones a la colección de DTOs de Supplier
//    .ForMember(dest => dest.Suppliers, opt => opt.MapFrom(src =>
//        // Navegamos por ProductSuppliers, seleccionamos la propiedad Supplier de cada elemento de unión,
//        // y la mapeamos al DTO ligero.
//        src.ProductSuppliers.Select(ps => ps.Supplier).ToList()));



//// Mapeo de ENTRADA (DTO -> Entity)
//CreateMap<CreateProductDto, Product>()
//    // Ignoramos el ID, ya que la DB lo genera
//    .ForMember(dest => dest.Id, opt => opt.Ignore())
//    // Ignoramos la Entidad Category, ya que solo necesitamos CategoryId
//    .ForMember(dest => dest.Category, opt => opt.Ignore());

//CreateMap<ProductUpdateDto, Product>()
//    .ForMember(dest => dest.Category, opt => opt.Ignore()); // Ignoramos la navegación Category

////*******  CATEGROY  ********//
//CreateMap<Category, CategoryDto>();
//CreateMap<CreateCategoryDto, Category>();

////*******  SUPPLIER  ********//

//CreateMap<CreateSupplierDto, Supplier>();
//CreateMap<Supplier, SupplierDto>();


//// 🆕 Mapeo de Supplier (la entidad completa) a DTO ligero
//CreateMap<Supplier, SupplierRelationshipDto>();