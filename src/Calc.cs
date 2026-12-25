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

        public int Sum() => Value1 + Value2;

        public int Sub() => Value1 - Value2;
        public double Div() => Value1 / Value2;
        /// <summary>Multiplies the two values without overflowing the <see cref="int"/> range.</summary>
        /// <returns>The product of <see cref="Value1"/> and <see cref="Value2"/>.</returns>
        public double Mult() => (double)Value1 * Value2;
        public int Mod() => Value1 % Value2;
    }

    
}
