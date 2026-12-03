using RepCount.Application.Users;   
using RepCount.Domain.Users;

namespace RepCount.Application.Tests
{
    public class CreateUserProfileTests
    {
        [Theory]
        [InlineData(FitnessFocus.ActiveAging)]
        [InlineData(FitnessFocus.HealthConsciousFitness)]
        [InlineData(FitnessFocus.DeskJobWellness)]
        public async Task ExecuteAsync_SavesNormalizedProfile(FitnessFocus focus)
        {
            var repository = new TestProfileRepository();
            var useCase = new CreateUserProfile(repository);
            using var cancellation = new CancellationTokenSource();

            var result = await useCase.ExecuteAsync(
                " demo-user ", " Alex ", focus, cancellation.Token);

            var saved = Assert.Single(repository.Profiles);
            Assert.Equal("demo-user", saved.IdentityUserId);
            Assert.Equal(new UserProfileDTO(saved.Id, "Alex", focus), result);
            Assert.Equal(cancellation.Token, repository.ReceivedToken);
        }

        [Fact]
        public async Task ExecuteAsync_RejectsDuplicateWithoutReplacingProfile()
        {
            var repository = new TestProfileRepository();
            var useCase = new CreateUserProfile(repository);

            var original = await useCase.ExecuteAsync(
                "demo-user", "Alex", FitnessFocus.ActiveAging);
            var duplicate = await useCase.ExecuteAsync(
                " demo-user ", "Sam", FitnessFocus.DeskJobWellness);

            Assert.Null(duplicate);
            var saved = Assert.Single(repository.Profiles);
            Assert.Equal(original!.Id, saved.Id);
            Assert.Equal("Alex", saved.DisplayName);
        }

        [Fact]
        public async Task ExecuteAsync_RejectsBlankNameBeforeSaving()
        {
            var repository = new TestProfileRepository();
            var useCase = new CreateUserProfile(repository);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                useCase.ExecuteAsync("demo-user", " ", FitnessFocus.ActiveAging));

            Assert.Equal(0, repository.InsertAttempts);
        }

        [Fact]
        public async Task ExecuteAsync_StopsBeforeSavingWhenAlreadyCancelled()
        {
            var repository = new TestProfileRepository();
            var useCase = new CreateUserProfile(repository);

            await Assert.ThrowsAsync<OperationCanceledException>(() =>
                useCase.ExecuteAsync(
                    "demo-user", "Alex", FitnessFocus.ActiveAging,
                    new CancellationToken(true)));

            Assert.Equal(0, repository.InsertAttempts);
        }

        private sealed class TestProfileRepository : IUserProfileRepository
        {
            private readonly Dictionary<string, UserProfile> profiles =
                new(StringComparer.Ordinal);

            public IEnumerable<UserProfile> Profiles => profiles.Values;
            public CancellationToken ReceivedToken { get; private set; }
            public int InsertAttempts { get; private set; }

            public Task<bool> TryAddAsync(
                UserProfile profile,
                CancellationToken cancellationToken)
            {
                InsertAttempts++;
                ReceivedToken = cancellationToken;
                return Task.FromResult(
                    profiles.TryAdd(profile.IdentityUserId, profile));
            }
        }
    }
}
