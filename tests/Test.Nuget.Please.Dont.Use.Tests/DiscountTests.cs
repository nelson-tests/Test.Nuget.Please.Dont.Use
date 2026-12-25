using AwesomeAssertions;
using Xunit;

namespace Test.Nuget.Please.Dont.Use.Tests
{
    public class DiscountTests
    {
        // Deliberately weak: the boundary is not tested and HasFreeShipping has no test,
        // so that mutants survive or stay uncovered.
        [Fact]
        public void TwentyItems_Percentage_Ten()
        {
            // Arrange && Act
            var act = Discount.Percentage(20);


            // Assert
            act.Should().Be(10);
        }
    }
}
