using AdventureWorks.Application.Features.ProductCategories.Queries.Common;
using AdventureWorks.Application.Features.ProductSubcategories.Queries.Common;
using AdventureWorks.Domain.Entities;
using AutoMapper;

namespace AdventureWorks.Application.Common.Mappings;

public class CategoryMappingProfile : Profile
{
    public CategoryMappingProfile()
    {
        CreateMap<ProductCategory, ProductCategoryDto>();
        
        CreateMap<ProductSubcategory, ProductSubcategoryDto>();
        
        CreateMap<ProductSubcategory, ProductSubcategoryDetailDto>()
            .ForMember(d => d.ProductCategoryName, 
                opt => opt.MapFrom(s => s.ProductCategory != null ? s.ProductCategory.Name : null));
    }
}
