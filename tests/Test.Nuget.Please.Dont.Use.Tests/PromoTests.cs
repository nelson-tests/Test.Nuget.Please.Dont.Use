using AwesomeAssertions;
using Xunit;

namespace Test.Nuget.Please.Dont.Use.Tests
{
    public class PromoTests
    {
        [Fact]
        public void Age19_Apply_True()
        {
            // Arrange
            var promo = new Promo(19);


            // Act
            var act = promo.Apply();


            // Assert
            act.Should().BeTrue();
        }

        [Fact]
        public void Age68_IsSenior_True()
        {
            // Arrange
            var promo = new Promo(68);


            // Act
            var act = promo.IsSenior();


            // Assert
            act.Should().BeTrue();
        }

        [Fact]
        public void Age67_IsSenior_True()
        {
            // Arrange
            var promo = new Promo(67);


            // Act
            var act = promo.IsSenior();


            // Assert
            act.Should().BeTrue();
        }

        [Fact]
        public void Age66_IsSenior_False()
        {
            // Arrange
            var promo = new Promo(66);


            // Act
            var act = promo.IsSenior();


            // Assert
            act.Should().BeFalse();
        }

        [Fact]
        public void Age17_IsMinor_True()
        {
            // Arrange
            var promo = new Promo(17);


            // Act
            var act = promo.IsMinor();


            // Assert
            act.Should().BeTrue();
        }

        [Fact]
        public void Age18_IsMinor_False()
        {
            // Arrange
            var promo = new Promo(18);


            // Act
            var act = promo.IsMinor();


            // Assert
            act.Should().BeFalse();
        }
    }
}

