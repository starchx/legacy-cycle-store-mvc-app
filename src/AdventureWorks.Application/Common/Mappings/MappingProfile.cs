using AdventureWorks.Application.Common.Models;
using AdventureWorks.Domain.Entities;
using AutoMapper;

namespace AdventureWorks.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>();
        CreateMap<ProductCategory, ProductCategoryDto>();
        CreateMap<ProductSubcategory, ProductSubcategoryDto>();
    }
}
