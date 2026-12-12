namespace FullstackSoftwareEngineerTask.Application.Communications;

public class PaginationMetadata
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
}
