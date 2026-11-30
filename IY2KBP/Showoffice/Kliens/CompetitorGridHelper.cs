using System.ComponentModel;
using System.Reflection;

using Event;
using Event.Evaluation;

namespace Kliens;

public static class CompetitorGridHelper
{
    public static void Setup(DataGridView grid, CompetitionNumber competition)
    {
        grid.DataSource = competition.Competitors;

        Type resultType = GetResultType(competition.Evaluation);

        foreach (PropertyInfo property in resultType.GetProperties())
        {
            AddResultColumn(grid, property);
        }

        // Result értékek megjelenítése
        grid.CellFormatting -= Grid_CellFormatting;
        grid.CellFormatting += Grid_CellFormatting;

        // Result értékek módosítása
        grid.CellParsing -= Grid_CellParsing;
        grid.CellParsing += Grid_CellParsing;


        // A versenyzők betöltése
        
    }
    private static void AddResultColumn(DataGridView grid, PropertyInfo property)
    {
        DisplayNameAttribute? displayName = property.GetCustomAttribute<DisplayNameAttribute>();

        grid.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = $"Result_{property.Name}",
                HeaderText = displayName?.DisplayName ?? property.Name,
                ReadOnly = !property.CanWrite
            });
    }


    private static void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (sender is not DataGridView grid)
            return;

        if (e.RowIndex < 0)
            return;

        DataGridViewColumn column =
            grid.Columns[e.ColumnIndex];

        if (!column.Name.StartsWith("Result_"))
            return;

        Competitor? competitor =
            grid.Rows[e.RowIndex].DataBoundItem as Competitor;

        // Nincs még eredménye
        if (competitor?.Result == null)
        {
            e.Value = null;
            return;
        }

        string propertyName =
            column.Name.Substring("Result_".Length);

        PropertyInfo? property =
            competitor.Result
                .GetType()
                .GetProperty(propertyName);

        if (property == null)
            return;

        e.Value = property.GetValue(
            competitor.Result);
    }


    private static void Grid_CellParsing(object? sender, DataGridViewCellParsingEventArgs e)
    {
        if (sender is not DataGridView grid)
            return;

        if (e.RowIndex < 0)
            return;

        DataGridViewColumn column =
            grid.Columns[e.ColumnIndex];

        if (!column.Name.StartsWith("Result_"))
            return;

        Competitor? competitor =
            grid.Rows[e.RowIndex].DataBoundItem as Competitor;

        if (competitor?.Result == null)
            return;

        string propertyName =
            column.Name.Substring("Result_".Length);

        PropertyInfo? property =
            competitor.Result
                .GetType()
                .GetProperty(propertyName);

        if (property == null || !property.CanWrite)
            return;

        try
        {
            object? value = Convert.ChangeType(
                e.Value,
                property.PropertyType);

            property.SetValue(
                competitor.Result,
                value);

            e.Value = value;
            e.ParsingApplied = true;
        }
        catch
        {
            e.ParsingApplied = false;
        }
    }

    public static Type GetResultType(EvaluationType type)
    {
        return type switch
        {
            EvaluationType.FaultTime => typeof(FaultTimeResult),
            EvaluationType.IdealTime => typeof(IdealTimeResult),
            EvaluationType.Style => typeof(StyleResult),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }
}