using AdventureWorks.Application.Features.Products.Queries.Common;
using AdventureWorks.Domain.Entities;
using AutoMapper;

namespace AdventureWorks.Application.Common.Mappings;

public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.ProductSubcategoryName, 
                opt => opt.MapFrom(s => s.ProductSubcategory != null ? s.ProductSubcategory.Name : null));
    }
}
