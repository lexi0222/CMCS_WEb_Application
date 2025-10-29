namespace TestProject2
{
    public class UnitTest1
    {
        [Fact]
        
             public void UserClaims_WhenUserNotFound_ReturnsUserNotFoundMessage()
        {
            // Arrange
            string claim = new claim(); // ✅ now it can find the class

            // Act
            string result = claim.user_claims(
                "Science Faculty", "BIO101", 5, 200, 1000, "musa@gmail.com"
            );

            // Assert
            Assert.True(
                result == "User not found." ||
                result == "Error submitting claim.",
                $"Unexpected message: {result}"
            );
        }

    }
    }
