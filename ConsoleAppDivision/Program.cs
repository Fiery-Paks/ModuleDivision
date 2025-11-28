string s = DivideWithDecimal(-4, 3);
Console.WriteLine(s);

string DivideWithDecimal(int dividend, int divisor)
{
    if (divisor == 0)
        throw new DivideByZeroException("Деление на ноль невозможно");

    int maxDecimalPlaces = 10;

    bool isNegative = false;
    if (dividend < 0 && divisor > 0)
        isNegative = true;
    if (dividend > 0 && divisor < 0)
        isNegative = true;

    int absDividend = dividend;
    if (absDividend < 0)
        absDividend = -absDividend;

    int absDivisor = divisor;
    if (absDivisor < 0)
        absDivisor = -absDivisor;

    string result = string.Empty;

    int quotient = 0;
    while (absDividend >= absDivisor)
    {
        absDividend = absDividend - absDivisor;
        quotient++;
    }
      
    result = quotient.ToString();

    if (absDividend > 0)
    {
        result = result + ".";
        int remainder = absDividend;
        int decimalPlaces = 0;

        while (remainder > 0 && decimalPlaces < maxDecimalPlaces)
        {
            int x = 0;
            int oneRemainder = remainder;
            while (x < 9)
            {
                remainder = remainder + oneRemainder;
                x++;
            }

            int decimalDigit = 0;
            while (remainder >= absDivisor)
            {
                remainder = remainder - absDivisor;
                decimalDigit++;
            }

            result = result + decimalDigit;
            decimalPlaces++;
        }
    }

    if (isNegative)
        return "-" + result;
    else
        return result;
}