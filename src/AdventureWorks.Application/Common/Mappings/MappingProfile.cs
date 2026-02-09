using AdventureWorks.Application.Common.Models;
using AdventureWorks.Domain.Entities;
using AutoMapper;

namespace AdventureWorks.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ProductCategory mappings
        CreateMap<ProductCategory, ProductCategoryDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id))
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.Name))
            .ForMember(d => d.RowGuid, opt => opt.MapFrom(s => s.RowGuid))
            .ForMember(d => d.ModifiedDate, opt => opt.MapFrom(s => s.ModifiedDate));

        // Product mappings
        CreateMap<Product, ProductDto>();
        CreateMap<Product, ProductDetailDto>();
    }
}
