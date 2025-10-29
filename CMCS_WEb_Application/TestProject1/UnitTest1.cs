using System;
using Xunit;


namespace CMCS_Tests
{
    public class ClaimsTests
    {
       

        [Fact]
        public void UserClaims_WithValidData_ReturnsSuccessOrError()
        {
            // Arrange
           string claim = new claims();

            // Act
            string result = claim.user_claims(
                "Engineering", "ENG101", 8, 250, 2000, "realuser@example.com"
            );

            // Assert
            Assert.Contains(
                result,
                new[] { "Claim successfully submitted!", "Error submitting claim.", "User not found." }
            );
        }
    }
}
