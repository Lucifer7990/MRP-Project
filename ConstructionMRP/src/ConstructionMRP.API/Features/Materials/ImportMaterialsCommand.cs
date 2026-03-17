using ClosedXML.Excel;
using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.Materials;

public record ImportMaterialsCommand(IFormFile File) : IRequest<bool>;

public class ImportMaterialsCommandHandler : IRequestHandler<ImportMaterialsCommand, bool>
{
    private readonly AppDbContext _db;

    public ImportMaterialsCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> Handle(ImportMaterialsCommand request, CancellationToken cancellationToken)
    {
        if (request.File == null || request.File.Length == 0) return false;

        using var stream = request.File.OpenReadStream();
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheets.FirstOrDefault();
        if (worksheet == null) return false;

        var existingMaterials = await _db.Materials
            .ToDictionaryAsync(m => m.Code.ToLower(), cancellationToken);

        var rows = worksheet.RowsUsed().Skip(1); // Skip header row

        foreach (var row in rows)
        {
            var code = row.Cell(1).GetString()?.Trim();
            if (string.IsNullOrEmpty(code)) continue;

            var name = row.Cell(2).GetString()?.Trim() ?? string.Empty;
            var categoryStr = row.Cell(3).GetString()?.Trim() ?? "Misc";
            var unit = row.Cell(4).GetString()?.Trim() ?? "Nos";
            var hsn = row.Cell(5).GetString()?.Trim();
            var reorder = row.Cell(6).GetValue<decimal>();
            var desc = row.Cell(7).GetString()?.Trim();

            if (!Enum.TryParse<MaterialCategory>(categoryStr, true, out var category))
            {
                category = MaterialCategory.Misc;
            }

            if (existingMaterials.TryGetValue(code.ToLower(), out var material))
            {
                material.Name = name;
                material.Category = category;
                material.Unit = unit;
                material.HSNCode = string.IsNullOrEmpty(hsn) ? null : hsn;
                material.ReorderLevel = reorder;
                material.Description = string.IsNullOrEmpty(desc) ? null : desc;
            }
            else
            {
                _db.Materials.Add(new Material
                {
                    Code = code,
                    Name = name,
                    Category = category,
                    Unit = unit,
                    HSNCode = string.IsNullOrEmpty(hsn) ? null : hsn,
                    ReorderLevel = reorder,
                    Description = string.IsNullOrEmpty(desc) ? null : desc
                });
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
