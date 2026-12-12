namespace FullstackSoftwareEngineerTask.Application.Communications;

public sealed record DropDownResponse<T>(T Value, string Label);
