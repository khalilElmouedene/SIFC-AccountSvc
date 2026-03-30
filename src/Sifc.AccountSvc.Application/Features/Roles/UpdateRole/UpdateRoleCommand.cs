using Sifc.AccountSvc.Domain.RoleAggregate;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.AccountSvc.Application.Features.Roles.UpdateRole;
public record UpdateRoleCommand(
    Guid Id,
    string Portee,
    string Workflow,
    string[] Groupe,
    string TypedActeur,
    string[] Permissions) : ICommand;

internal class UpdateRoleCommandHandler(
    IRoleRepository roleRepository,
    IKeycloakService keycloakService) : IRequestHandler<UpdateRoleCommand>
{
    public async Task Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await roleRepository.FindByIdAsync(RoleId.FromValue(request.Id), cancellationToken) ?? throw new KeyNotFoundException($"Role with ID {request.Id} not found.");

        role.Update(Portee.FromValue(request.Portee), request.Workflow, request.Groupe, request.Permissions, TypedActeur.FromValue(request.TypedActeur));

        var (success, message) = await keycloakService.UpdateCompositeRoleAsync(
            role.Code,
            string.Empty,
            request.Permissions);

        if (!success)
        {
            throw new InvalidOperationException($"Failed to update role in Keycloak: {message}");
        }
    }
}
