namespace FullstackSoftwareEngineerTask.Application.DTOs.EnumDTO;

public class EnumDto
{
    public string EnumName { get; set; } = string.Empty;
    public List<EnumValueDto> Values { get; set; } = [];
}
