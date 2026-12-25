namespace Test.Nuget.Please.Dont.Use
{
    public class Promo
    {
        public int Age { get; private set; }

        public Promo(int age)
            => Age = age;

        public bool Apply()
            => Age >= 18;

        public bool IsSenior()
            => Age >= 67;

        /// <summary>Indicates whether the person is under 18.</summary>
        /// <returns><c>true</c> when <see cref="Age"/> is lower than 18; otherwise <c>false</c>.</returns>
        public bool IsMinor()
            => Age < 18;
    }
}

