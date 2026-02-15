using AutoMapper;
using CycleStore.Application.Common.Models;
using CycleStore.Domain.Entities;

namespace CycleStore.Application.Common.Mappings;

/// <summary>
/// AutoMapper profile for mapping between domain entities and DTOs.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product mappings
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.ProductNumber, opt => opt.MapFrom(s => s.ProductNumber.Value))
            .ForMember(d => d.StandardCost, opt => opt.MapFrom(s => s.Price.StandardCost))
            .ForMember(d => d.ListPrice, opt => opt.MapFrom(s => s.Price.ListPrice))
            .ForMember(d => d.Size, opt => opt.MapFrom(s => s.Dimensions.Size))
            .ForMember(d => d.SizeUnitMeasureCode, opt => opt.MapFrom(s => s.Dimensions.SizeUnitMeasureCode))
            .ForMember(d => d.Weight, opt => opt.MapFrom(s => s.Dimensions.Weight))
            .ForMember(d => d.WeightUnitMeasureCode, opt => opt.MapFrom(s => s.Dimensions.WeightUnitMeasureCode))
            .ForMember(d => d.ProductLine, opt => opt.MapFrom(s => s.ProductLine.HasValue ? s.ProductLine.ToString() : null))
            .ForMember(d => d.Class, opt => opt.MapFrom(s => s.Class.HasValue ? s.Class.ToString() : null))
            .ForMember(d => d.Style, opt => opt.MapFrom(s => s.Style.HasValue ? s.Style.ToString() : null))
            .ForMember(d => d.ProductSubcategoryName, opt => opt.Ignore()) // Set by query handler if needed
            .ForMember(d => d.IsActive, opt => opt.MapFrom(s => s.IsActive))
            .ForMember(d => d.IsDiscontinued, opt => opt.MapFrom(s => s.IsDiscontinued));

        // Category mappings
        CreateMap<ProductCategory, CategoryDto>()
            .ForMember(d => d.SubcategoryCount, opt => opt.MapFrom(s => s.SubcategoryCount));

        // Subcategory mappings
        CreateMap<ProductSubcategory, SubcategoryDto>()
            .ForMember(d => d.ProductCount, opt => opt.MapFrom(s => s.ProductCount))
            .ForMember(d => d.ProductCategoryName, opt => opt.Ignore()); // Set by query handler if needed
    }
}
