using RepCount.Domain.Users;

namespace RepCount.Domain.Tests
{
    public class UserProfileTests
    {
        [Fact]
        public void CreateUserProfile_WithValidDetails_ShouldCreateProfile()
        {
            var profile = new UserProfile(
                "identity-user-123",
                "James Smith",
                FitnessFocus.ActiveAging);

            Assert.NotEqual(Guid.Empty, profile.Id);
            Assert.Equal("identity-user-123", profile.IdentityUserId);
            Assert.Equal("James Smith", profile.DisplayName);
            Assert.Equal(FitnessFocus.ActiveAging, profile.FitnessFocus);
        }

        [Fact]
        public void CreateUserProfile_WithEmptyIdentityUserId_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() =>
                new UserProfile(
                    "",
                    "James Smith",
                    FitnessFocus.ActiveAging));
        }

        [Fact]
        public void CreateUserProfile_WithBlankDisplayName_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() =>
                new UserProfile(
                    "identity-user-123",
                    "   ",
                    FitnessFocus.ActiveAging));
        }

        [Fact]
        public void CreateUserProfile_WithInvalidFitnessFocus_ShouldThrowException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new UserProfile(
                    "identity-user-123",
                    "James Smith",
                    (FitnessFocus)999));
        }

        [Fact]
        public void UpdateDisplayName_WithValidName_ShouldUpdateDisplayName()
        {
            var profile = new UserProfile(
                "identity-user-123",
                "James Smith",
                FitnessFocus.ActiveAging);

            profile.UpdateDisplayName("Chris Jacobs");

            Assert.Equal("Chris Jacobs", profile.DisplayName);
        }

        [Fact]
        public void UpdateFitnessFocus_WithValidFocus_ShouldUpdateFitnessFocus()
        {
            var profile = new UserProfile(
                "identity-user-123",
                "James Smith",
                FitnessFocus.ActiveAging);

            profile.UpdateFitnessFocus(FitnessFocus.DeskJobWellness);

            Assert.Equal(FitnessFocus.DeskJobWellness, profile.FitnessFocus);
        }

        [Fact]
        public void UpdateDisplayName_WithBlankName_ShouldThrowException()
        {
            var profile = new UserProfile(
                "identity-user-123",
                "James Smith",
                FitnessFocus.ActiveAging);

            Assert.Throws<ArgumentException>(() =>
                profile.UpdateDisplayName(" "));
        }

        [Fact]
        public void CreateUserProfile_ShouldTrimIdentityAndDisplayName()
        {
            var profile = new UserProfile(
                " identity-user-123 ",
                " James Smith ",
                FitnessFocus.HealthConsciousFitness);

            Assert.Equal("identity-user-123", profile.IdentityUserId);
            Assert.Equal("James Smith", profile.DisplayName);
        }
    }
}