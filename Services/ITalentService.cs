using TalentBoard.API.DTOs;
using TalentBoard.API.Models;

namespace TalentBoard.API.Services;

public interface ITalentService
{
    Task <List<Talent>> GetAllTalentsAsync();
    Task <Talent?> GetTalentByIdAsync(int id);
    Task <Talent> CreateTalentAsync(TalentCreateDto dto);
    Task <Talent?> UpdateTalentAsync(int id, TalentCreateDto dto);
    Task <bool> DeleteTalentAsync(int id);
}