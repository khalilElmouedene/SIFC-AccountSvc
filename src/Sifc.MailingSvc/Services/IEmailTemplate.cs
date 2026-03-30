namespace Sifc.MailingSvc.Services;
public interface IEmailTemplate
{
    Task<string> RenderTemplateAsync(string viewPath, object model);
}
