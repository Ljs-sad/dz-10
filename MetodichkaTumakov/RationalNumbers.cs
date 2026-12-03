using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MetodichkaTumakov
{
    public class RationalNumbers
    {
        public int Numerator;
        public int Denominator;

        public RationalNumbers(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменатель не может быть равен нулю.");
            }
            Numerator = numerator;
            Denominator = denominator;
        }

        public static bool operator ==(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1.Equals(rational2);
        }

        public static bool operator !=(RationalNumbers rational1, RationalNumbers rational2)
        {
            return !rational1.Equals(rational2);
        }

        public static RationalNumbers operator +(RationalNumbers rational1, RationalNumbers rational2)
        {
            int numerator = rational1.Numerator * rational2.Denominator + rational2.Numerator * rational1.Denominator;
            int denominator = rational1.Denominator * rational2.Denominator;
            return new RationalNumbers(numerator, denominator);
        }

        public static RationalNumbers operator -(RationalNumbers rational1, RationalNumbers rational2)
        {
            int numerator = rational1.Numerator * rational2.Denominator - rational2.Numerator * rational1.Denominator;
            int denominator = rational1.Denominator * rational2.Denominator;
            return new RationalNumbers(numerator, denominator);
        }

        public static bool operator >(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1.Numerator * rational2.Denominator > rational2.Numerator * rational1.Denominator;
        }

        public static bool operator <(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1.Numerator * rational2.Denominator < rational2.Numerator * rational1.Denominator;
        }

        public static bool operator >=(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1.Numerator * rational2.Denominator >= rational2.Numerator * rational1.Denominator;
        }

        public static bool operator <=(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1.Numerator * rational2.Denominator <= rational2.Numerator * rational1.Denominator;
        }

        public static RationalNumbers operator ++(RationalNumbers num1)
        {
            return new RationalNumbers(num1.Numerator + num1.Denominator, num1.Denominator);
        }


        public static implicit operator float(RationalNumbers rational)
        {
            return (float)rational.Numerator / rational.Denominator;
        }

        public static implicit operator int(RationalNumbers rational)
        {
            return (int)rational.Numerator / rational.Denominator;
        }

        public static RationalNumbers operator *(RationalNumbers rational1, RationalNumbers rational2)
        {
            int numerator = rational1.Numerator * rational2.Numerator;
            int denominator = rational1.Denominator * rational2.Denominator;
            return new RationalNumbers(numerator, denominator);
        }

        public static RationalNumbers operator /(RationalNumbers rational1, RationalNumbers rational2)
        {
            if (rational2.Numerator == 0)
            {
                throw new DivideByZeroException("Деление на ноль невозможно.");
            }
            int numerator = rational1.Numerator * rational2.Denominator;
            int denominator = rational1.Denominator * rational2.Numerator;
            return new RationalNumbers(numerator, denominator);
        }

        public static RationalNumbers operator %(RationalNumbers num1, RationalNumbers num2)
        {
            return new RationalNumbers(num1.Numerator / num1.Denominator % num2.Numerator * num2.Denominator, num1.Denominator);
        }

        public override bool Equals(object obj)
        {
            if (obj is RationalNumbers other)
            {
                return Numerator * other.Denominator == Denominator * other.Numerator;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
    }
}
