using System;
using System.Linq;
using FoldNyilvantarto.Models;

namespace FoldNyilvantarto.Services;

public class FieldService
{
    private readonly List<Field> _fields = new()
    {
        new Field(1, "Alsó-tábla", 12.5, "Búza", 6, "Elvetve"),
        new Field(2, "Felső-tábla", 8, "Kukorica", 9, "Elvetve"),
        new Field(3, "Nagy-rét", 5, "Napraforgó", 3, "Betakarítva")
    };

    public void AddField(Field field)
    {
        _fields.Add(field);
    }

    public bool UpdateField(Field updatedField)
    {
        for (int i = 0; i < _fields.Count; i++)
        {
            if (_fields[i].Id == updatedField.Id)
            {
                _fields[i] = updatedField;
                return true;
            }
        }

        return false;
    }

    public IReadOnlyList<Field> GetAllFields()
    {
        return new List<Field>(_fields);
    }

    public int GetNextId()
    {
        if (_fields.Count == 0)
        {
            return 1;
        }

        int maxId = _fields[0].Id;
        foreach (Field field in _fields)
        {
            if (field.Id > maxId)
            {
                maxId = field.Id;
            }
        }

        return checked(maxId + 1);
    }

    public List<Field> SearchFieldsByCrop(string cropType)
    {
        string normalizedCropType = cropType.Trim();

        return _fields
            .Where(field => string.Equals(field.CropType, normalizedCropType, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Field> GetFieldsOrderedByArea()
    {
        return _fields
            .OrderByDescending(field => field.AreaHectares)
            .ToList();
    }

    public double CalculateExpectedYield(Field field)
    {
        return field.AreaHectares * field.ExpectedYieldPerHectare;
    }

    public double CalculateTotalExpectedYield()
    {
        return _fields.Sum(field => CalculateExpectedYield(field));
    }

    public double GetTotalArea()
    {
        return _fields.Sum(field => field.AreaHectares);
    }

    public double GetAverageArea()
    {
        if (_fields.Count == 0)
        {
            return 0;
        }

        return _fields.Average(field => field.AreaHectares);
    }

    public Field? GetLargestField()
    {
        return _fields.MaxBy(field => field.AreaHectares);
    }

    public void ReplaceAllFields(IEnumerable<Field> fields)
    {
        List<Field> replacement = new(fields);
        _fields.Clear();
        _fields.AddRange(replacement);
    }
}
