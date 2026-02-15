using CycleStore.Application.Common.Models;
using MediatR;

namespace CycleStore.Application.Features.Categories.Queries.GetCategoryByName;

/// <summary>
/// Query to get a category by its name.
/// </summary>
public class GetCategoryByNameQuery : IRequest<CategoryDto?>
{
    public string Name { get; set; }

    public GetCategoryByNameQuery(string name)
    {
        Name = name;
    }
}
