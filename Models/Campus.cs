using Microsoft.EntityFrameworkCore;

namespace TalentBoard.API.Models;

public class Campus
{
    public int id { get; set; }
    public string campusName { get; set; } = string.Empty;
    public string websiteUrl { get; set; } = string.Empty;
    public int TalentCount { get; set; }

    public List<Talent> Talents { get; set; } = new();
}