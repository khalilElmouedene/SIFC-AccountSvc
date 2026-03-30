using Sifc.AccountSvc.Domain.PaysAggregate;
namespace Sifc.AccountSvc.Application.Features.Pays.DeletePays;
public record DeletePaysCommand(Guid Id) : ICommand;

internal class DeletePaysCommandHandler : IRequestHandler<DeletePaysCommand>
{
    private readonly IPaysRepository _paysRepository;

    public DeletePaysCommandHandler(IPaysRepository paysRepository)
    {
        _paysRepository = paysRepository;
    }

    public async Task Handle(DeletePaysCommand request, CancellationToken cancellationToken)
    {
        var pays = await _paysRepository.FindByIdAsync(PaysId.FromValue(request.Id), cancellationToken);
        if (pays is null)
        {
            throw new NotFoundException(nameof(pays), request.Id);
        }

        await _paysRepository.DeleteAsync(pays, cancellationToken);
    }
}

