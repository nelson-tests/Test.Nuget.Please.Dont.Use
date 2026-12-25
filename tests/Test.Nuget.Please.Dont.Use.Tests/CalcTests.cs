using AwesomeAssertions;
using Xunit;

namespace Test.Nuget.Please.Dont.Use.Tests
{
    public class CalcTests
    {
        [Fact]
        public void FourAndFive_Sum_Nine()
        {
            // Arrange
            var calc = new Calc(4, 5);



            // Act
            var act = calc.Sum();


            // Assert
            act.Should().Be(9);
        }

        [Fact]
        public void MaxValueAndOne_Sum_DoesNotOverflow()
        {
            // Arrange && Act
            var act = new Calc(int.MaxValue, 1).Sum();


            // Assert
            act.Should().Be(2147483648L);
        }

        [Fact]
        public void NineAnd2_SubSeven()
        {
            // Arrange
            var calc = new Calc(9, 2);


            // Act
            var act = calc.Sub();


            // Assert
            act.Should().Be(7);
        }



        [Fact]
        public void Div_tests()
        {
            // Arrange
            var calc = new Calc(6, 2);


            // Act
            var act = calc.Div();


            // Assert
            act.Should().Be(3);
        }

        [Fact]
        public void SevenAndTwo_Div_KeepsFraction()
        {
            // Arrange
            var calc = new Calc(7, 2);


            // Act
            var act = calc.Div();


            // Assert
            act.Should().Be(3.5);
        }

        [Theory]
        [InlineData(1, double.PositiveInfinity)]
        [InlineData(-1, double.NegativeInfinity)]
        [InlineData(0, double.NaN)]
        public void ByZero_Div_DoesNotThrow(int value1, double expected)
        {
            // Arrange
            var calc = new Calc(value1, 0);


            // Act
            var act = calc.Div();


            // Assert
            act.Equals(expected).Should().BeTrue();
        }



        [Fact]
        public void Mult_tests()
        {
            // Arrange
            var calc = new Calc(6, 2);


            // Act
            var act = calc.Mult();


            // Assert
            act.Should().Be(12);
        }



        [Fact]
        public void MaxValueAndTwo_Mult_DoesNotOverflow()
        {
            // Arrange
            var calc = new Calc(int.MaxValue, 2);


            // Act
            var act = calc.Mult();


            // Assert
            act.Should().Be(4294967294d);
        }



        [Fact]
        public void SevenAndThree_Mod_One()
        {
            // Arrange
            var calc = new Calc(7, 3);


            // Act
            var act = calc.Mod();


            // Assert
            act.Should().Be(1);
        }

        [Fact]
        public void MinValueAndMinusOne_Mod_Zero()
        {
            // Arrange
            var calc = new Calc(int.MinValue, -1);


            // Act
            var act = calc.Mod();


            // Assert
            act.Should().Be(0);
        }

        [Theory]
        [InlineData(2, 5, 32)]
        [InlineData(7, 0, 1)]
        [InlineData(2, -1, 0.5)]
        public void Values_Pow_Result(int value1, int value2, double expected)
        {
            // Arrange
            var calc = new Calc(value1, value2);


            // Act
            var act = calc.Pow();


            // Assert
            act.Should().Be(expected);
        }
    }
}
