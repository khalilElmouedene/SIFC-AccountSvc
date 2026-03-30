namespace Sifc.KeyCloakSvc.Common;

public class UserCreationResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string UserId { get; set; }
    public string TempPassword { get; set; }
}