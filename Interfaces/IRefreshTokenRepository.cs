using DataTransferObjects;

namespace Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task SaveAsync(RefreshTokenDto token);
        Task<RefreshTokenDto?> GetByHashAsync(string hash);
        Task RevokeAsync(string hash);
        Task RevokeAllForUserAsync(int userId);
        Task RotateAsync(string oldHash, RefreshTokenDto newToken);
    }
}
