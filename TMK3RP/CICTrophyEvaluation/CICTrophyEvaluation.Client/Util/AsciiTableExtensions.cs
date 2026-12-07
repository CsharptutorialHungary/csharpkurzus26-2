using System.Data;

using CICTrophyEvaluation.Core.Models;

namespace CICTrophyEvaluation.Client.Util;

internal static class AsciiTableExtensions
{
    public static string ToAsciiTable(this IEnumerable<TrophyRecord> records)
    {
        var table = new DataTable();
        table.Columns.Add("#", typeof(int));
        table.Columns.Add("Species", typeof(string));
        table.Columns.Add("Score", typeof(string));
        table.Columns.Add("Medal", typeof(string));
        table.Columns.Add("Evaluated At", typeof(string));

        int index = 1;
        foreach (TrophyRecord record in records)
        {
            table.Rows.Add(
                index++,
                record.Species,
                record.Score.ToString("F2"),
                record.Medal.ToString(),
                record.EvaluatedAt.ToString("yyyy-MM-dd HH:mm"));
        }

        return AsciiTableGenerator.CreateAsciiTableFromDataTable(table).ToString();
    }
}