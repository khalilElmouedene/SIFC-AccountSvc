using Sifc.AccountSvc.Domain.CommuneAggregate;

namespace Sifc.AccountSvc.Application.Features.Communes.DeleteCommune;
public record DeleteCommuneCommand(
    Guid Id
) : ICommand;

internal class DeleteCommuneCommandHandler(ICommuneRepository communeRepository) : IRequestHandler<DeleteCommuneCommand>
{
    public async Task Handle(DeleteCommuneCommand request, CancellationToken cancellationToken)
    {
        var commune = await communeRepository.FindByIdAsync(new CommuneId(request.Id), cancellationToken)
            ?? throw new NotFoundException($"Commune with ID {request.Id} not found.");

        await communeRepository.DeleteAsync(commune, cancellationToken);
    }
}
