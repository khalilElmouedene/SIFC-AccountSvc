namespace Sifc.AccountSvc.Application.Common;
public class CodeGenerator
{
    public static string GenerateUniqueCode()
    {
        var random = new Random();

        // Get the current date and time components
        int day = DateTime.Now.Day;
        int month = DateTime.Now.Month;
        int year = DateTime.Now.Year;
        int hour = DateTime.Now.Hour;
        int minute = DateTime.Now.Minute;
        int second = DateTime.Now.Second;
        int randomNum = random.Next(1000, 9999);

        // Using string interpolation to create the code
        var code = $"{day}{month}_{year}{hour}{minute}{second}_{randomNum}";

        return code;
    }
}