using System;

namespace Test.Nuget.Please.Dont.Use
{
    public static class MyTestClass
    {
        public static string MyTestMethod(int year) => $"Hello World. Year: {year}!!!";
        /// <summary>Greets a person by name, ignoring surrounding white space.</summary>
        /// <param name="name">The name to greet.</param>
        /// <returns>The greeting.</returns>
        public static string YourTestMethod(string name) => $"Hello {name?.Trim()}.";
        public static string Welcome() => $"Welcome!!";
        /// <summary>Describes a group, ignoring surrounding white space.</summary>
        /// <param name="we">The description of the group.</param>
        /// <returns>The sentence.</returns>
        public static string WeTestMethod(string we) => $"We are {we?.Trim()}.";

        public static int Sum(int a, int b) => a + b;
        public static int Sum(int a, int b, int c) => a + b + c;
        public static int Sum(int a, int b, int c, int d) => a + b + c + d;
        public static int Sum(int a, int b, int c, int d, int e) => a + b + c + d + e;

        public static int Sub(int a, int b) => a - b;

        /// <summary>Multiplies two values without overflowing the <see cref="int"/> range.</summary>
        /// <param name="a">The first value.</param>
        /// <param name="b">The second value.</param>
        /// <returns>The product, as a <see cref="long"/>.</returns>
        public static long Mult(int a, int b) => (long)a * b;
        public static int Div(int a, int b) => a / b;

        public static double Pow(double a, double b) => Math.Pow(a, b);

        /// <summary>Returns the larger of two values.</summary>
        /// <param name="a">The first value.</param>
        /// <param name="b">The second value.</param>
        /// <returns>The larger value.</returns>
        public static int Max(int a, int b) => Math.Max(a, b);

        /// <summary>Returns the smaller of two values.</summary>
        /// <param name="a">The first value.</param>
        /// <param name="b">The second value.</param>
        /// <returns>The smaller value.</returns>
        public static int Min(int a, int b) => Math.Min(a, b);
    }
}
