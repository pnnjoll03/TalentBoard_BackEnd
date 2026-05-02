using Microsoft.EntityFrameworkCore;
using TalentBoard.API.DTOs;
using TalentBoard.API.Models;
using TalentBoard.API.Data;

namespace TalentBoard.API.Services;
public class TalentService : ITalentService
{
    private readonly AppDbContext _context;

    public TalentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Talent>> GetAllTalentsAsync()
    {
        return await _context.Talents.Include(t => t.Campus).ToListAsync();
    }

    public async Task<Talent?> GetTalentByIdAsync(int id)
    {
        return await _context.Talents.Include(t => t.Campus).FirstOrDefaultAsync(t => t.id == id);
    }

    public async Task<Talent> CreateTalentAsync(TalentCreateDto dto)
    {
        var talent = new Talent
        {
            fullName = dto.fullName,
            birthPlace = dto.birthPlace,
            birthDate = dto.birthDate,
            major = dto.major,
            skills = dto.skills,
            githubUrl = dto.githubUrl,
            bio = dto.bio,
            createdAt = DateTime.UtcNow,
            campusId = dto.campusId
        };

        _context.Talents.Add(talent);

        var campus = await _context.Campuses.FindAsync(dto.campusId);
        if(campus != null)
        {
            campus.TalentCount += 1;
        }

        await _context.SaveChangesAsync();
        return talent;
    }

    public async Task<Talent?> UpdateTalentAsync(int id, TalentCreateDto dto)
    {
        var talent = await _context.Talents.FindAsync(id);
        if(talent == null)
        {
            return null;
        }

        talent.fullName = dto.fullName;
        talent.birthPlace = dto.birthPlace;
        talent.birthDate = dto.birthDate;
        talent.major = dto.major;
        talent.skills = dto.skills;
        talent.githubUrl = dto.githubUrl;
        talent.bio = dto.bio;

        await _context.SaveChangesAsync();
        return talent;
    }

    public async Task<bool> DeleteTalentAsync(int id)
    {
        var talent = await _context.Talents.FindAsync(id);
        if(talent == null)
        {
            return false;
        }

        _context.Talents.Remove(talent);

        var campus = await _context.Campuses.FindAsync(talent.campusId);
        if(campus != null)
        {
            campus.TalentCount -= 1;
        }

        await _context.SaveChangesAsync();
        return true;
    }
}