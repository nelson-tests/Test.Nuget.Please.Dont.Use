namespace Test.Nuget.Please.Dont.Use
{
    public class Promo
    {
        public int Age { get; private set; }

        /// <summary>Creates a promotion check for a person of the given age.</summary>
        /// <param name="age">The age in years. Cannot be negative.</param>
        /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="age"/> is negative.</exception>
        public Promo(int age)
        {
            if(age < 0)
            {
                throw new System.ArgumentOutOfRangeException(nameof(age), age, "Age cannot be negative.");
            }

            Age = age;
        }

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

