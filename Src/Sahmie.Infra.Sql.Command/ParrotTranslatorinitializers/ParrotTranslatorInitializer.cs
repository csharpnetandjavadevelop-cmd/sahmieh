using System.Data.SqlClient;
using System.Text;
using Dapper;
using Sahmie.Core.Domain.Common.Translators;

namespace Sahmie.Infra.Sql.Command.ParrotTranslatorinitializers;

public class ParrotTranslatorInitializer
{

    public static void Initialize(string connectionString, string schemaName, string tableName)
    {
        var translatorKeyFieldInfo = typeof(TranslatorKeys).GetFields();
        var translatorValueFieldInfo = typeof(TranslatorValues).GetFields();

        if (!translatorKeyFieldInfo.Any())
            throw new ArgumentNullException("TranslatorKeys is empty.");

        if (!translatorKeyFieldInfo.Any())
            throw new ArgumentNullException("TranslatorValues is empty.");

        var notExistsValueFieldInfo = translatorKeyFieldInfo.Where(k => !translatorValueFieldInfo.Any(v => v.Name == k.Name)).Select(q => q.Name).ToList();
        if (notExistsValueFieldInfo.Any())
            throw new ArgumentNullException($"Not found value for below keys:\n{string.Join("\n", notExistsValueFieldInfo)}");

        StringBuilder queryBuilder = new StringBuilder();

        queryBuilder.AppendLine("IF(EXISTS(SELECT* FROM sys.tables AS T WHERE  SCHEMA_NAME(T.schema_id) = @SchemaName AND T.name = @TableName))");
        queryBuilder.AppendLine("BEGIN");
        queryBuilder.AppendLine("SET XACT_ABORT ON");
        queryBuilder.AppendLine("SET NOCOUNT ON");
        queryBuilder.AppendLine("BEGIN TRANSACTION");
        queryBuilder.AppendLine($"Delete From [{schemaName}].[{tableName}]");
        queryBuilder.AppendLine($"INSERT INTO [{schemaName}].[{tableName}]([Key], [Value], [Culture]) VALUES");

        List<string> values = new();
        foreach (var keyFieldInfo in translatorKeyFieldInfo)
        {
            var valueFieldInfo = translatorValueFieldInfo.First(q => q.Name == keyFieldInfo.Name);
            values.Add($"(N'{keyFieldInfo.GetValue(null)}', N'{valueFieldInfo.GetValue(null)}', N'en-US')");
        }
        queryBuilder.AppendLine(string.Join(",\n", values));
        queryBuilder.AppendLine("COMMIT TRANSACTION");
        queryBuilder.AppendLine("END");

        using var connection = new SqlConnection(connectionString);
        connection.Execute(queryBuilder.ToString(), new
        {
            schemaName,
            tableName
        });
    }
}