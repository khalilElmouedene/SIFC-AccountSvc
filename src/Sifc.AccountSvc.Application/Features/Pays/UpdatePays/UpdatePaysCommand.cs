using Sifc.AccountSvc.Domain.PaysAggregate;

namespace Sifc.AccountSvc.Application.Features.Pays.UpdatePays;
public record UpdatePaysCommand(Guid Id, string Libelle, string Nationalite, string Code) : ICommand;

internal class UpdatePaysCommandValidator : AbstractValidator<UpdatePaysCommand>
{
    public UpdatePaysCommandValidator()
    {
        RuleFor(x => x.Id)
                 .NotEmpty().WithMessage("Id  est obligatoire."); RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Libelle)
                  .NotEmpty().WithMessage("Libelle  est obligatoire."); RuleFor(x => x.Libelle).NotEmpty();
        RuleFor(x => x.Code)
                   .NotEmpty().WithMessage("Code  est obligatoire."); RuleFor(x => x.Code).NotEmpty();
        RuleFor(x => x.Nationalite)
                  .NotEmpty().WithMessage("Nationalite  est obligatoire."); RuleFor(x => x.Nationalite).NotEmpty();
    }
}

internal class UpdatePaysCommandHandler(IPaysRepository paysRepository) : IRequestHandler<UpdatePaysCommand>
{
    public async Task Handle(UpdatePaysCommand request, CancellationToken cancellationToken)
    {
        var pays = await paysRepository.FindByIdAsync(PaysId.FromValue(request.Id), cancellationToken);
        if (pays is null)
        {
            throw new NotFoundException(nameof(Domain.PaysAggregate.Pays), request.Id);
        }
        pays.Edit(request.Libelle, request.Code, request.Nationalite);
    }
}

