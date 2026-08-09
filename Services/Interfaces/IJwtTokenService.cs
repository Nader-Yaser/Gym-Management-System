using GymManagement.Entities;

namespace GymManagement.Services.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(ApplicationUser user, IList<string> roles);
}
