namespace PcManagementEFCore.DTOs;

public class PcComponentResponseDto
{
    public int Amount { get; set; }
    public ComponentResponseDto Component { get; set; } = null!;
}