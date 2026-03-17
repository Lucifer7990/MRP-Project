using FluentValidation;
using MediatR;
using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.API.Features.Projects;

public record CreateProjectCommand(CreateProjectRequest Request) : IRequest<ProjectResponse>;

public class CreateProjectValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.ClientName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.StartDate).NotEmpty();
        RuleFor(x => x.Request.ContractValue).GreaterThanOrEqualTo(0);
    }
}

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ProjectResponse>
{
    private readonly AppDbContext _db;

    public CreateProjectCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ProjectResponse> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var req = request.Request;
        
        var project = new Project
        {
            Name = req.Name,
            ClientName = req.ClientName,
            ClientContact = req.ClientContact,
            Location = req.Location,
            StartDate = req.StartDate,
            EndDate = req.EndDate,
            ContractValue = req.ContractValue,
            Description = req.Description,
            Code = req.Code,
            Status = ProjectStatus.Active,
            IsBOQLocked = false
        };

        _db.Projects.Add(project);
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
