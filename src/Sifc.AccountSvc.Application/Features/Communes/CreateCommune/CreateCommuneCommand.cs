using Sifc.AccountSvc.Domain.CommuneAggregate;

namespace Sifc.AccountSvc.Application.Features.Communes.CreateCommune;
public record CreateCommuneCommand(
    Guid Id,
    string Libelle
) : ICommand<Guid>;

internal class CreateCommuneCommandHandler(ICommuneRepository communeRepository) : IRequestHandler<CreateCommuneCommand, Guid>
{
    public async Task<Guid> Handle(CreateCommuneCommand request, CancellationToken cancellationToken)
    {
        var communeId = CommuneId.FromValue(request.Id);

        var entity = await communeRepository.FindByIdAsync(communeId, cancellationToken);
        if (entity is null)
        {
            var commune = Commune.CreateNew(
                new CommuneId(request.Id),
                request.Libelle
            );

            await communeRepository.AddAsync(commune, cancellationToken);
        }

        return communeId.Value;
    }
}

