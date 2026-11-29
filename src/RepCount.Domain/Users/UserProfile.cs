using RepCount.Domain.Common;

namespace RepCount.Domain.Users
{
    public class UserProfile : Entity
    {
        public string IdentityUserId { get; private set; } = string.Empty;
        public string DisplayName { get; private set; } = string.Empty;
        public FitnessFocus FitnessFocus { get; private set; }

        private UserProfile()
        { 
        }

        public UserProfile(string identityUserId, string displayName, FitnessFocus fitnessFocus)
        {
            SetIdentityUserId(identityUserId);
            SetDisplayName(displayName);
            SetFitnessFocus(fitnessFocus);
        }

        public void UpdateDisplayName(string displayName)
        {
            SetDisplayName(displayName);
        }

        public void UpdateFitnessFocus(FitnessFocus fitnessFocus)
        {
            SetFitnessFocus(fitnessFocus);
        }

        private void SetIdentityUserId(string identityUserId)
        {
            if(string.IsNullOrWhiteSpace(identityUserId))
            {
                throw new ArgumentException("Identity user ID is required.", nameof(identityUserId));
            }
            IdentityUserId = identityUserId.Trim();
        }

        private void SetDisplayName(string displayName)
        {
            if(string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException("Display name is required.", nameof(displayName));
            }
            DisplayName = displayName.Trim();
        }

        private void SetFitnessFocus(FitnessFocus fitnessFocus)
        {
            if(!Enum.IsDefined(fitnessFocus))
            {
                throw new ArgumentOutOfRangeException(nameof(fitnessFocus), "A valid fitness focus must be specified.");
            }
            FitnessFocus = fitnessFocus;
        }
    }
}
