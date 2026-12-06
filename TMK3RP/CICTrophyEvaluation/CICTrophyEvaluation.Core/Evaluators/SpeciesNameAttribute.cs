namespace CICTrophyEvaluation.Core.Evaluators;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
internal sealed class SpeciesNameAttribute : Attribute
{
    public SpeciesNameAttribute(string name)
    {
        Name = name;
    }
    public string Name { get; } 
}