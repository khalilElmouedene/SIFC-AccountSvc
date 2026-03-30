using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;

namespace Sifc.AccountSvc.Api.ConfigurationOptions;

public class AppSettings
{
    public AppConfig AppConfig { get; set; }
    public LoggingOptions Logging { get; set; }
    public TokenOptions JWT { get; set; }
}
public class AppConfig
{
    public string CorsOrigins { get; set; }
    public string ApiVirtualPath { get; set; }
}