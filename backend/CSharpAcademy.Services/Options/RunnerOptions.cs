namespace CSharpAcademy.Services.Options;

public class RunnerOptions
{
    public const string SectionName = "CodeRunner";
    public string BaseUrl { get; set; } = "http://localhost:5150";
    public string ApiKey { get; set; } = "dev-local-change-in-production";
    public int TimeoutSeconds { get; set; } = 20;
    public int MaxSourceCodeBytes { get; set; } = 65536;
}
