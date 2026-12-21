using clean_architecture.application.Abstractions.Data;
using clean_architecture.application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace clean_architecture.application.Features.Notes.Get;

internal sealed class GetNotesQueryHandler(IApplicationDbContext context) : IQueryHandler<GetNotesQuery, List<GetNotesResponse>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<Result<List<GetNotesResponse>>> Handle(GetNotesQuery query, CancellationToken cancellationToken)
    {
        var noteResponse = await _context.Notes
            .Where(n => !n.IsDeleted)
            .AsNoTracking()
            .Select(n => new GetNotesResponse(
                n.Id,
                n.Title.Value,
                n.Content.Value,
                n.CreatedAt,
                n.UpdatedAt,
                n.IsDeleted
            ))
           .ToListAsync(cancellationToken);

        return Result.Success(noteResponse);
    }
}
