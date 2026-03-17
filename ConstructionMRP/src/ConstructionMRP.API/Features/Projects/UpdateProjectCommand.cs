using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ConstructionMRP.API.Infrastructure.Persistence;

namespace ConstructionMRP.API.Features.Projects;

public record UpdateProjectCommand(Guid Id, UpdateProjectRequest Request) : IRequest<ProjectResponse?>;

public class UpdateProjectValidator : AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.ClientName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.StartDate).NotEmpty();
        RuleFor(x => x.Request.ContractValue).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Request.Status).IsInEnum();
    }
}

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, ProjectResponse?>
{
    private readonly AppDbContext _db;

    public UpdateProjectCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ProjectResponse?> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _db.Projects.FindAsync(new object[] { request.Id }, cancellationToken);
        if (project == null) return null;

        var req = request.Request;

        project.Name = req.Name;
        project.ClientName = req.ClientName;
        project.ClientContact = req.ClientContact;
        project.Location = req.Location;
        project.StartDate = req.StartDate;
        project.EndDate = req.EndDate;
        project.ContractValue = req.ContractValue;
        project.Description = req.Description;
        project.Status = req.Status;
        project.Code = req.Code;

        await _db.SaveChangesAsync(cancellationToken);

        return new ProjectResponse(
            project.Id,
            project.Name,
            project.ClientName,
            project.ClientContact,
            project.Location,
            project.StartDate,
            project.EndDate,
            project.ContractValue,
            project.Description,
            project.Status,
            project.IsBOQLocked,
            project.Code,
            project.CreatedAt,
            project.UpdatedAt
        );
    }
}
