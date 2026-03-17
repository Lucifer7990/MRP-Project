using ClosedXML.Excel;
using ConstructionMRP.API.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.Materials;

public record ExportMaterialsQuery() : IRequest<byte[]>;

public class ExportMaterialsQueryHandler : IRequestHandler<ExportMaterialsQuery, byte[]>
{
    private readonly AppDbContext _db;

    public ExportMaterialsQueryHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<byte[]> Handle(ExportMaterialsQuery request, CancellationToken cancellationToken)
    {
        var materials = await _db.Materials.AsNoTracking().OrderBy(m => m.Name).ToListAsync(cancellationToken);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Material Master");

        worksheet.Cell(1, 1).Value = "Material Code";
        worksheet.Cell(1, 2).Value = "Name";
        worksheet.Cell(1, 3).Value = "Category";
        worksheet.Cell(1, 4).Value = "Unit";
        worksheet.Cell(1, 5).Value = "HSN Code";
        worksheet.Cell(1, 6).Value = "Reorder Level";
        worksheet.Cell(1, 7).Value = "Description";

        var headerRow = worksheet.Row(1);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

        for (int i = 0; i < materials.Count; i++)
        {
            var row = i + 2;
            var m = materials[i];

            worksheet.Cell(row, 1).Value = m.Code;
            worksheet.Cell(row, 2).Value = m.Name;
            worksheet.Cell(row, 3).Value = m.Category.ToString();
            worksheet.Cell(row, 4).Value = m.Unit;
            worksheet.Cell(row, 5).Value = m.HSNCode ?? "";
            worksheet.Cell(row, 6).Value = m.ReorderLevel;
            worksheet.Cell(row, 7).Value = m.Description ?? "";
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
