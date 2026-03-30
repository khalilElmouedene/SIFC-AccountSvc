using System.Text.Json;

namespace Sifc.AccountSvc.Application.Common;
public class BuildOrderBySql
{
    public static string BuildOrderBySqlUsingIntepolation(string nameOfTable, string? sort)
    {
        if (string.IsNullOrEmpty(sort))
        {
            return $@" ORDER BY ""{nameOfTable}"".""Created"" DESC";
        }
        List<string> formatedSortingList = new();
        try
        {
            var sortList = JsonSerializer.Deserialize<List<string>>(sort);
            if (sortList != null)
            {
                foreach (var item in sortList)
                {
                    // Escaping double quotes around the column name
                    var parts = item.Split(' ');
                    var columnName = parts[0];
                    var direction = parts.Length > 1 ? parts[1] : "ASC";
                    var columnNameFormatted = char.ToUpper(columnName[0]) + columnName.Substring(1);
                    var formattedItem = $@"""{columnNameFormatted}"" {direction}";
                    formatedSortingList.Add(formattedItem);
                }
            }
            return " ORDER BY " + string.Join(',', formatedSortingList);
        }
        catch
        {
            return $@" ORDER BY ""{nameOfTable}"".""Created"" DESC";
        }
    }

}
