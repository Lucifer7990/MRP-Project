using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.Materials;

public record GetMaterialsQuery(string? SearchTerm, int Page = 1, int PageSize = 20) : IRequest<PagedResult<MaterialDto>>;

public class GetMaterialsQueryHandler : IRequestHandler<GetMaterialsQuery, PagedResult<MaterialDto>>
{
    private readonly AppDbContext _db;

    public GetMaterialsQueryHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<MaterialDto>> Handle(GetMaterialsQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Materials.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm.ToLower();
            query = query.Where(m =>
                m.Code.ToLower().Contains(search) ||
                m.Name.ToLower().Contains(search) ||
                (m.Description != null && m.Description.ToLower().Contains(search))
            );
        }

        var totalCount = await query.CountAsync(cancellationToken);
        
        var items = await query
            .OrderBy(m => m.Name)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(m => new MaterialDto
            {
                Id = m.Id,
                Code = m.Code,
                Name = m.Name,
                Category = m.Category,
                Unit = m.Unit,
                HSNCode = m.HSNCode,
                ReorderLevel = m.ReorderLevel,
                Description = m.Description,
                CreatedAt = m.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<MaterialDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
