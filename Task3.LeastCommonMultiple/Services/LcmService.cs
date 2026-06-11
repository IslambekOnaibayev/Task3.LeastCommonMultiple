using System.Numerics;

namespace Task3.LeastCommonMultiple.Services
{
    public sealed class LcmService : ILcmService
    {
        private const string NotANumber = "NaN";

        public string Calculate(string? x, string? y)
        {
            if (!TryParseNaturalNumber(x, out var firstNumber))
                return NotANumber;

            if (!TryParseNaturalNumber(y, out var secondNumber))
                return NotANumber;

            var lcm = GetLcm(firstNumber, secondNumber);

            return lcm.ToString();
        }

        private static bool TryParseNaturalNumber(string? value, out BigInteger number)
        {
            number = BigInteger.Zero;

            if (string.IsNullOrWhiteSpace(value))
                return false;

            if (!value.All(char.IsDigit))
                return false;

            if (!BigInteger.TryParse(value, out number))
                return false;

            return number > 0;
        }

        private static BigInteger GetLcm(BigInteger firstNumber, BigInteger secondNumber)
        {
            return firstNumber / GetGcd(firstNumber, secondNumber) * secondNumber;
        }

        private static BigInteger GetGcd(BigInteger firstNumber, BigInteger secondNumber)
        {
            while (secondNumber != 0)
            {
                var temp = secondNumber;
                secondNumber = firstNumber % secondNumber;
                firstNumber = temp;
            }

            return BigInteger.Abs(firstNumber);
        }
    }
}
