namespace Test.Nuget.Please.Dont.Use
{
    /// <summary>Discount rules, used to exercise the mutation testing import.</summary>
    public static class Discount
    {
        /// <summary>Returns the discount percentage for a quantity.</summary>
        /// <param name="quantity">The number of items.</param>
        /// <returns>10 from ten items on, otherwise 0.</returns>
        public static int Percentage(int quantity) => quantity >= 10 ? 10 : 0;

        /// <summary>Tells whether an order ships for free.</summary>
        /// <param name="total">The order total.</param>
        /// <returns><see langword="true"/> when the total is above 50.</returns>
        public static bool HasFreeShipping(int total) => total > 50;
    }
}
