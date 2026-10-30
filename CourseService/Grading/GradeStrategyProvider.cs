namespace CourseService.Grading;

public class GradeStrategyProvider
{
    private readonly Dictionary<string, IGradeStrategy> _strategies = new(StringComparer.OrdinalIgnoreCase)
    {
                    ["dropLowest"] = new DropLowestGradeStrategy(),
                    ["average"] = new AverageGradeStrategy()
    };

    public IGradeStrategy GetStrategy(string name)
    {
        if (_strategies.TryGetValue(name, out var strategy))
        {
            return strategy;
        }
        throw new ArgumentException($"Неизвестное название стратегии: {name}");
    }
    
}