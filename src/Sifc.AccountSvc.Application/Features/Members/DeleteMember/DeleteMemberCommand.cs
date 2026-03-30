using Sifc.AccountSvc.Application.IntegrationEvents.Events.Members;
using Sifc.AccountSvc.Domain.MembersAggregate;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.AccountSvc.Application.Features.Members.DeleteMember;
public record DeleteMemberCommand(Guid Id) : ICommand;

internal class DeleteMemberCommandHandler(
    IMemberRepository memberRepository,
    IKeycloakService keycloakService,
     ITopicProducer<MemberDeletedEvent> topicProducer) : IRequestHandler<DeleteMemberCommand>
{
    public async Task Handle(DeleteMemberCommand request, CancellationToken cancellationToken)
    {
        var aggentsCommunal = await memberRepository.FindByIdAsync(MemberId.FromValue(request.Id), cancellationToken) ?? throw new NotFoundException(nameof(Member), request.Id);
        await memberRepository.DeleteAsync(aggentsCommunal, cancellationToken);
        await keycloakService.DeleteUserAsync(aggentsCommunal.KeycloakAccountId);
        var addedEvent = new MemberDeletedEvent(aggentsCommunal.Id.Value);
       await topicProducer.Produce(addedEvent, cancellationToken);

    }
}

