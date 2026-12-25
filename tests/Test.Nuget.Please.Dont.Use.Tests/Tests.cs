using System;
using AwesomeAssertions;
using Xunit;

namespace Test.Nuget.Please.Dont.Use.Tests
{
    public class Tests
    {
        [Fact]
        public void Test1()
        {
            // Arrange && Act
            var act = MyTestClass.MyTestMethod(DateTime.UtcNow.Year);


            // Assert
            act.Should().StartWith("Hello World. Year: ");
        }

        [Theory]
        [InlineData("  Ana  ", "Hello Ana.")]
        [InlineData("Ana", "Hello Ana.")]
        [InlineData(null, "Hello .")]
        public void Name_YourTestMethod_Trimmed(string name, string expected)
        {
            // Arrange && Act
            var act = MyTestClass.YourTestMethod(name);


            // Assert
            act.Should().Be(expected);
        }

        [Fact]
        public void PaddedText_WeTestMethod_Trimmed()
        {
            // Arrange && Act
            var act = MyTestClass.WeTestMethod("  happy  ");


            // Assert
            act.Should().Be("We are happy.");
        }

        [Fact]
        public void Test2()
        {
            // Arrange && Act
            var act = MyTestClass.Sum(2, 5);


            // Assert
            act.Should().Be(7);
        }

        [Fact]
        public void Test2_3()
        {
            // Arrange && Act
            var act = MyTestClass.Sum(2, 5, 4);


            // Assert
            act.Should().Be(11);
        }

        [Fact]
        public void Test2_4()
        {
            // Arrange && Act
            var act = MyTestClass.Sum(2, 5, 4, 10);


            // Assert
            act.Should().Be(21);
        }

        [Fact]
        public void Test2_5()
        {
            // Arrange && Act
            var act = MyTestClass.Sum(2, 5, 4, 10, 100);


            // Assert
            act.Should().Be(121);
        }

        [Fact]
        public void TwoAndFive_Min_Two()
        {
            // Arrange && Act
            var act = MyTestClass.Min(2, 5);


            // Assert
            act.Should().Be(2);
        }

        [Fact]
        public void FiveAndTwo_Min_Two()
        {
            // Arrange && Act
            var act = MyTestClass.Min(5, 2);


            // Assert
            act.Should().Be(2);
        }

        [Fact]
        public void Test3()
        {
            // Arrange && Act
            var act = MyTestClass.Sub(2, 5);


            // Assert
            act.Should().Be(-3);
        }

        [Fact]
        public void Test4()
        {
            // Arrange && Act
            var act = MyTestClass.Mult(2, 5);


            // Assert
            act.Should().Be(10);
        }

        [Fact]
        public void MaxValueAndTwo_Mult_DoesNotOverflow()
        {
            // Arrange && Act
            var act = MyTestClass.Mult(int.MaxValue, 2);


            // Assert
            act.Should().Be(4294967294L);
        }

        [Fact]
        public void Test5()
        {
            // Arrange && Act
            var act = MyTestClass.Div(10, 5);


            // Assert
            act.Should().Be(2);
        }

        [Fact]
        public void Test6()
        {
            // Arrange && Act
            var act = MyTestClass.Pow(2, 5);


            // Assert
            act.Should().Be(32);
        }

        [Theory]
        [InlineData(2, 5, 5)]
        [InlineData(5, 2, 5)]
        [InlineData(-3, -3, -3)]
        public void TwoValues_Max_Larger(int a, int b, int expected)
        {
            // Arrange && Act
            var act = MyTestClass.Max(a, b);


            // Assert
            act.Should().Be(expected);
        }

        [Theory]
        [InlineData(2, 5, 32)]
        [InlineData(3, 3, 27)]
        [InlineData(4, 2, 16)]
        [InlineData(5, 2, 25)]
        public void Test7(int a, int b, int expected)
        {
            // Arrange && Act
            var act = MyTestClass.Pow(a, b);


            // Assert
            act.Should().Be(expected);
        }
    }
}
