using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ConstructionMRP.API.Infrastructure.Persistence;

namespace ConstructionMRP.API.Features.Projects.BOQ;

public record LockBOQCommand(Guid ProjectId) : IRequest<bool>;

public class LockBOQValidator : AbstractValidator<LockBOQCommand>
{
    public LockBOQValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty();
    }
}

public class LockBOQCommandHandler : IRequestHandler<LockBOQCommand, bool>
{
    private readonly AppDbContext _db;

    public LockBOQCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> Handle(LockBOQCommand request, CancellationToken cancellationToken)
    {
        var project = await _db.Projects.FindAsync(new object[] { request.ProjectId }, cancellationToken);
        if (project == null) return false;

        if (project.IsBOQLocked) return true; // Already locked

        project.IsBOQLocked = true;
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }
}
