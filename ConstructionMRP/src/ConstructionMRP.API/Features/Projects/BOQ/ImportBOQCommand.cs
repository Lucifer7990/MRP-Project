using ClosedXML.Excel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using System.Text.Json;

namespace ConstructionMRP.API.Features.Projects.BOQ;

public record ImportBOQCommand(Guid ProjectId, IFormFile File, Guid UserId) : IRequest<bool>;

public class ImportBOQCommandHandler : IRequestHandler<ImportBOQCommand, bool>
{
    private readonly AppDbContext _db;

    public ImportBOQCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> Handle(ImportBOQCommand request, CancellationToken cancellationToken)
    {
        var project = await _db.Projects.FindAsync(new object[] { request.ProjectId }, cancellationToken);
        if (project == null || project.IsBOQLocked) return false;

        using var stream = request.File.OpenReadStream();
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheets.FirstOrDefault();
        if (worksheet == null) return false;

        var existingItems = await _db.BOQItems
            .Where(b => b.ProjectId == request.ProjectId)
            .ToDictionaryAsync(b => b.ItemCode, cancellationToken);

        var rows = worksheet.RowsUsed().Skip(1); // Skip header
        int order = 1;

        foreach (var row in rows)
        {
            var itemCode = row.Cell(1).GetString().Trim();
            if (string.IsNullOrEmpty(itemCode)) continue;

            var description = row.Cell(2).GetString().Trim();
            var unit = row.Cell(3).GetString().Trim();
            var quantity = row.Cell(4).GetValue<decimal>();
            var rate = row.Cell(5).GetValue<decimal>();
            var remarks = row.Cell(6).GetString().Trim();

            if (existingItems.TryGetValue(itemCode, out var existingItem))
            {
                // Check if changed to log revision
                if (existingItem.QuantityBOQ != quantity || existingItem.Rate != rate)
                {
                    var oldValues = JsonSerializer.Serialize(new { existingItem.QuantityBOQ, existingItem.Rate });
                    var newValues = JsonSerializer.Serialize(new { QuantityBOQ = quantity, Rate = rate });

                    _db.BOQRevisionLogs.Add(new BOQRevisionLog
                    {
                        BOQItemId = existingItem.Id,
                        Action = "Updated",
                        OldValues = oldValues,
                        NewValues = newValues,
                        UserId = request.UserId
                    });

                    existingItem.QuantityBOQ = quantity;
                    existingItem.Rate = rate;
                }

                existingItem.Description = description;
                existingItem.Unit = unit;
                existingItem.Remarks = string.IsNullOrEmpty(remarks) ? null : remarks;
                existingItem.DisplayOrder = order++;
            }
            else
            {
                // New Item
                var newItem = new BOQItem
                {
                    ProjectId = request.ProjectId,
                    ItemCode = itemCode,
                    Description = description,
                    Unit = unit,
                    QuantityBOQ = quantity,
                    Rate = rate,
                    Remarks = string.IsNullOrEmpty(remarks) ? null : remarks,
                    DisplayOrder = order++
                };
                
                _db.BOQItems.Add(newItem);
                
                // We need the ID for the revision log, but it's Guid, so it's generated locally by EF/constructor
                _db.BOQRevisionLogs.Add(new BOQRevisionLog
                {
                    BOQItem = newItem, // Use navigation property since ID might be empty depending on EF version, but Guid is usually safe
                    Action = "Created",
                    NewValues = JsonSerializer.Serialize(new { QuantityBOQ = quantity, Rate = rate }),
                    UserId = request.UserId
                });
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
