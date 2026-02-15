using CycleStore.Application.Common.Models;
using MediatR;

namespace CycleStore.Application.Features.Categories.Queries.GetSubcategoryByName;

/// <summary>
/// Query to get a subcategory by its name.
/// </summary>
public class GetSubcategoryByNameQuery : IRequest<SubcategoryDto?>
{
    public string Name { get; set; }

    public GetSubcategoryByNameQuery(string name)
    {
        Name = name;
    }
}
