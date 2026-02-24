using AutoMapper;
using StockWise.Application.DTOs.Catergory;
using StockWise.Application.DTOs.Product;
using StockWise.Application.DTOs.Purchase;
using StockWise.Application.DTOs.PurchaseDetail;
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
            // 1. PRODUCTOS (Entidad: Product)
            // ==========================================================
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                // Aquí le decimos que saque los proveedores de la tabla intermedia
                .ForMember(dest => dest.Suppliers, opt => opt.MapFrom(src =>
                    src.ProductSuppliers.Select(ps => ps.Supplier)));

            CreateMap<Product, ProductSummaryDto>();
            CreateMap<Product, ProductAutocompleteDto>();

            CreateMap<CreateProductDto, Product>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.ProductSuppliers, opt => opt.Ignore());

            CreateMap<ProductUpdateDto, Product>()
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.ProductSuppliers, opt => opt.Ignore());

            // ==========================================================
            // 2. CATEGORÍAS Y PROVEEDORES
            // ==========================================================
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();

            CreateMap<Supplier, SupplierDto>();
            CreateMap<Supplier, SupplierRelationshipDto>();
            CreateMap<Supplier, SupplierByIdDto>()
                .ForMember(dest => dest.Products, opt => opt.MapFrom(src =>
                    src.ProductSuppliers.Select(ps => ps.Product)));
            CreateMap<CreateSupplierDto, Supplier>();

            // ==========================================================
            // 3. COMPRAS Y FACTURACIÓN
            // ==========================================================
            CreateMap<PurchaseCreateDto, Purchase>();
            CreateMap<PurchaseDetailCreateDto, PurchaseDetail>();
            CreateMap<Purchase, PurchaseDto>()
                .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name));
            CreateMap<Purchase, PurchaseDetailDto>()
                .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name))
                .ForMember(dest => dest.Details, opt => opt.MapFrom(src => src.Details));
            CreateMap<PurchaseDetail, PurchaseDetailItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));

            // ==========================================================
            // 4. USUARIOS
            // ==========================================================
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));

            CreateMap<UserUpdateDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.Username, opt => opt.Ignore())
                .ForMember(dest => dest.Role, opt => opt.MapFrom((src, dest) =>
                {
                    if (!string.IsNullOrEmpty(src.Role) && Enum.TryParse<UserRole>(src.Role, out var roleEnum))
                        return roleEnum;
                    return dest.Role;
                }));
        }

    }
}