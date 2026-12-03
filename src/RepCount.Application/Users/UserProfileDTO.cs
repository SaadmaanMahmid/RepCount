using RepCount.Domain.Users;   

namespace RepCount.Application.Users
{
    public sealed record UserProfileDTO(
        Guid Id,
        string DisplayName,
        FitnessFocus FitnessFocus
    );
}
