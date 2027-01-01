using TwitterClone.Domain.Entities;

namespace TwitterClone.UnitTests.Domain
{
    public class TweetTests
    {
        [Fact]
        public void CanBeLiked_WhenContentHasText_ReturnsTrue()
        {
            // Arrange
            var tweet = new Tweet("Sample tweet");

            // Act
            var result = tweet.CanBeLiked();

            // Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void CanBeLiked_WhenContentIsBlank_ReturnsFalse(string content)
        {
            var tweet = new Tweet(content);

            var result = tweet.CanBeLiked();

            Assert.False(result);
        }


    }
}
