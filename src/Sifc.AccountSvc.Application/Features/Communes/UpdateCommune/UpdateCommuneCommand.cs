using Sifc.AccountSvc.Domain.CommuneAggregate;

namespace Sifc.AccountSvc.Application.Features.Communes.UpdateCommune;
public record UpdateCommuneCommand(
    Guid Id,
    string Libelle
) : ICommand;

internal class UpdateCommuneCommandHandler(ICommuneRepository communeRepository) : IRequestHandler<UpdateCommuneCommand>
{
    public async Task Handle(UpdateCommuneCommand request, CancellationToken cancellationToken)
    {
        var commune = await communeRepository.FindByIdAsync(CommuneId.FromValue(request.Id), cancellationToken)
            ?? throw new NotFoundException($"Commune with ID {request.Id} not found.");

        commune.Edit(request.Libelle);
    }
}