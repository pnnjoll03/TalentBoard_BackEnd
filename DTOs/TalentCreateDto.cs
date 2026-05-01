using Microsoft.EntityFrameworkCore;

namespace TalentBoard.API.DTOs;
public class TalentCreateDto
{
    public string fullName { get; set; } = string.Empty;
    public string birthPlace { get; set; } = string.Empty;
    public DateTime birthDate { get; set; }
    public string major { get; set; } = string.Empty;
    public string skills { get; set; } = string.Empty;
    public string githubUrl { get; set; } = string.Empty;
    public string bio { get; set; } = string.Empty;
    public int campusId { get; set; }
}