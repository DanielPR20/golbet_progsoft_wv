// GolBet.Services/Interfaces/IMatchService.cs
using GolBet.Entities.Enums;
using GolBet.Services.DTOs;

namespace GolBet.Services.Interfaces;

public interface IMatchService
{
    /// <summary>Match board: all active matches ordered by date.</summary>
    Task<IEnumerable<MatchDto>> GetBoardAsync(MatchStatus? status = null, string? search = null); //Se agrega parametro search en la cartelera, para que reciba un string.
    Task<MatchDetailDto?> GetDetailAsync(int id);
    Task<MatchFormDto?> GetForEditAsync(int id);
    Task CreateAsync(MatchFormDto dto);
    Task UpdateAsync(MatchFormDto dto);
    Task DeactivateAsync(int id);
    Task StartMatchAsync(int id);
    Task<ResolutionSummaryDto> CloseMatchAsync(MatchResultFormDto dto);

}

