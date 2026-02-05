using AdventureWorks.Application.Common.Models;
using AdventureWorks.Domain.Entities;
using AutoMapper;

namespace AdventureWorks.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id))
            .ForMember(d => d.IsDiscontinued, opt => opt.MapFrom(s => s.IsDiscontinued()))
            .ForMember(d => d.IsAvailableForSale, opt => opt.MapFrom(s => s.IsAvailableForSale()));

        CreateMap<ProductCategory, ProductCategoryDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id));

        CreateMap<ProductSubcategory, ProductSubcategoryDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id));
    }
}
