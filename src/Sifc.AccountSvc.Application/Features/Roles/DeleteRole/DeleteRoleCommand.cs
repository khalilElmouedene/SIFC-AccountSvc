using Sifc.AccountSvc.Domain.RoleAggregate;

namespace Sifc.AccountSvc.Application.Features.Roles.DeleteRole;
public record DeleteRoleCommand(Guid Id) : ICommand;

internal class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand>
{
    private readonly IRoleRepository _roleRepository;

    public DeleteRoleCommandHandler(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var roleId = RoleId.FromValue(request.Id);
        var role = await _roleRepository.FindByIdAsync(roleId, cancellationToken)
                   ?? throw new KeyNotFoundException($"Role with ID {request.Id} not found.");

        await _roleRepository.DeleteAsync(role, cancellationToken);
    }
}