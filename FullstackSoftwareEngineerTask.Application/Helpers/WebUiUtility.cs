namespace FullstackSoftwareEngineerTask.Application.Helpers;

public static class WebUiUtility
{
    public static string CombineUrl(string? baseUrl, string? path)
    {
        if (string.IsNullOrWhiteSpace(baseUrl)) return path ?? string.Empty;
        if (string.IsNullOrWhiteSpace(path)) return baseUrl;
        return $"{baseUrl.TrimEnd('/')}/{path.TrimStart('/')}";
    }
}
