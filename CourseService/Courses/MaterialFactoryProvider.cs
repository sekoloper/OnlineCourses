namespace CourseService.Courses;

public class MaterialFactoryProvider
{
    private readonly Dictionary<string, MaterialFactory> _factories = new()
    {
                    ["video"] = new VideoMaterialFactory(),
                    ["photo"] = new PhotoMaterialFactory(),
                    ["link"] = new LinkMaterialFactory(),
    };
    
    public MaterialFactory GetFactory(string type)
    {
        if (_factories.TryGetValue(type.ToLowerInvariant(), out var factory))
            return factory;
        throw new ArgumentException($"Неизвестный тип материала: {type}");
    }
}