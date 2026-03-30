using RazorLight;

namespace Sifc.MailingSvc.Services;

public class EmailTemplate : IEmailTemplate
{
    private readonly RazorLightEngine _razorEngine;

    public EmailTemplate()
    {
        var templateRoot = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates");
        _razorEngine = new RazorLightEngineBuilder()
            .UseMemoryCachingProvider()
            .UseFileSystemProject(templateRoot)
            .Build();
    }

    public async Task<string> RenderTemplateAsync(string viewPath, object model)
    {
        string resourcePath = $"{viewPath}.cshtml";
        return await _razorEngine.CompileRenderAsync(resourcePath, model);
    }
}