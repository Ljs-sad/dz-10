namespace MetodichkaTumakov
{
    public class ComplexNumber
    {
        public float Real;
        public float Imaginary;
        public ComplexNumber(string number)
        {
            string[] parts = number.Split("+");
            if (parts.Length == 2)
            {
                float.TryParse(parts[0].Trim(), out Real);
                float.TryParse(parts[1].Replace("i", string.Empty).Trim(), out Imaginary);
            }
            else
            {
                parts = number.Split("-");
                if (number.Trim().StartsWith("-"))
                {
                    float.TryParse(parts[1].Trim(), out Real);
                    float.TryParse(parts[2].Replace("i", string.Empty).Trim(), out Imaginary);
                    Real = -Real;
                    Imaginary = -Imaginary;
                }
                else
                {
                    float.TryParse(parts[0].Trim(), out Real);
                    float.TryParse(parts[1].Replace("i", string.Empty).Trim(), out Imaginary);
                    Imaginary = -Imaginary;
                }
            }
        }

        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            float real = a.Real + b.Real;
            float imag = b.Imaginary + a.Imaginary;
            if (imag < 0)
            {
                return new ComplexNumber($"{real}{imag}i");
            }
            return new ComplexNumber($"{real}+{imag}i");
        }

        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            float real = a.Real - b.Real;
            float imag = b.Imaginary - a.Imaginary;
            if (imag < 0)
            {
                return new ComplexNumber($"{real}{imag}i");
            }
            return new ComplexNumber($"{real}+{imag}i");
        }

        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            float real = a.Real * b.Real - a.Imaginary * b.Imaginary;
            float imag = b.Imaginary * a.Real + a.Imaginary * b.Real;
            if (imag < 0)
            {
                return new ComplexNumber($"{real}{imag}i");
            }
            return new ComplexNumber($"{real}+{imag}i");
        }

        public static bool operator ==(ComplexNumber a, ComplexNumber b)
        {
            return a.Real == b.Real && a.Imaginary == b.Imaginary;
        }

        public static bool operator !=(ComplexNumber a, ComplexNumber b)
        {
            return a.Real != b.Real || a.Imaginary != b.Imaginary;
        }

        public override string ToString()
        {
            if (Imaginary < 0)
            {
                return string.Format($"{Real}-{Math.Abs(Imaginary)}i");
            }
            return string.Format($"{Real}+{Imaginary}i");
        }
    }
}
