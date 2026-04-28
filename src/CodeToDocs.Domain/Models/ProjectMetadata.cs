namespace CodeToDocs.Domain.Models;

public class ProjectMetadata
{
    public string Name { get; set; } = string.Empty;
    public List<string> FileList { get; set; } = new();
    public List<ClassMetadata> Classes { get; set; } = new();
}

public class ClassMetadata
{
    public string Name { get; set; } = string.Empty;
    public string Namespace { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public List<MethodMetadata> Methods { get; set; } = new();
    public List<PropertyMetadata> Properties { get; set; } = new();
}

public class MethodMetadata
{
    public string Name { get; set; } = string.Empty;
    public string ReturnType { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public List<ParameterMetadata> Parameters { get; set; } = new();
}

public class PropertyMetadata
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
}

public class ParameterMetadata
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
