namespace PcManagementEFCore.DTOs;

public class PcComponentsResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public List<PcComponentResponseDto> Components { get; set; } = new();
}