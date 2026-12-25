namespace Test.Nuget.Please.Dont.Use
{
    public class Calc
    {
        public int Value1 { get; private set; }
        public int Value2 { get; private set; }


        public Calc(int value1, int value2)
        {
            Value1 = value1;
            Value2 = value2;
        }

        /// <summary>Adds the two values without overflowing the <see cref="int"/> range.</summary>
        /// <returns>The sum, as a <see cref="long"/>.</returns>
        public long Sum() => (long)Value1 + Value2;

        public int Sub() => Value1 - Value2;
        /// <summary>Divides the first value by the second, keeping the fractional part.</summary>
        /// <returns>
        /// The quotient. When <see cref="Value2"/> is zero, returns an infinity, or <see cref="double.NaN"/>
        /// if <see cref="Value1"/> is also zero.
        /// </returns>
        public double Div() => (double)Value1 / Value2;
        /// <summary>Multiplies the two values without overflowing the <see cref="int"/> range.</summary>
        /// <returns>The product of <see cref="Value1"/> and <see cref="Value2"/>.</returns>
        public double Mult() => (double)Value1 * Value2;
        /// <summary>Returns the remainder of dividing the first value by the second.</summary>
        /// <returns>The remainder, which is zero when <see cref="Value2"/> is -1.</returns>
        /// <exception cref="System.DivideByZeroException"><see cref="Value2"/> is zero.</exception>
        public int Mod() => Value2 == -1 ? 0 : Value1 % Value2;

        /// <summary>Raises the first value to the power of the second.</summary>
        /// <returns><see cref="Value1"/> raised to <see cref="Value2"/>.</returns>
        public double Pow() => System.Math.Pow(Value1, Value2);
    }

    
}
