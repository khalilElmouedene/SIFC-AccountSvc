
using Sifc.AccountSvc.Domain.PaysAggregate;

namespace Sifc.AccountSvc.Application.Features.Pays.CreatePays;
public record CreatePaysCommand(Guid Id,string Libelle, string Code, string Nationalite) : ICommand<Guid>;

internal class CreatePaysCommandValidator : AbstractValidator<CreatePaysCommand>
{
    public CreatePaysCommandValidator()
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

internal class CreatePaysCommandHandler(IPaysRepository paysRepository) : IRequestHandler<CreatePaysCommand, Guid>
{

    public async Task<Guid> Handle(CreatePaysCommand request, CancellationToken cancellationToken)
    {
        var paysId = new PaysId(request.Id);

        var entity = await paysRepository.FindByIdAsync(paysId, cancellationToken);

    
        if (entity is null)
        {
            var newPays = Domain.PaysAggregate.Pays.CreateNew(paysId,
           request.Libelle, request.Code, request.Nationalite);
            await paysRepository.AddAsync(newPays, cancellationToken);
        }
        return paysId.Value;
    }
}
