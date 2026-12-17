namespace LAB_6
{
    class MyFrac : IMyNumber<MyFrac>
    {
        long nom, denom;

        public long Nom => nom;
        public long Denom => denom;

        public MyFrac(long nom, long denom)
        {
            if (denom == 0)
                throw new ZeroDenominatorException();

            if (denom < 0)
            {
                nom *= -1;
                denom *= -1;
            }

            long NSD = EvklidAlgorithm(nom, denom);
            this.nom = nom / NSD;
            this.denom = denom / NSD;
        }

        public override string ToString() => $"{nom}/{denom}";

        public MyFrac Add(MyFrac b) => this + b;
        public MyFrac Subtract(MyFrac b) => this - b;
        public MyFrac Multiply(MyFrac b) => this * b;
        public MyFrac Divide(MyFrac b) => this / b;

        public static MyFrac Parse(string input)
        {
            string[] parts = input.Split('/');
            if (parts.Length == 1)
                return new MyFrac(long.Parse(parts[0]), 1);

            if (parts.Length == 2)
                return new MyFrac(long.Parse(parts[0]), long.Parse(parts[1]));

            throw new FormatException($"Невірний формат дробу: '{input}'.");
        }

        public static MyFrac operator +(MyFrac f1, MyFrac f2)
        {
            long newNom = (f1.nom * f2.denom) + (f2.nom * f1.denom);
            long newDenom = f1.denom * f2.denom;
            return new MyFrac(newNom, newDenom);
        }

        public static MyFrac operator -(MyFrac f1, MyFrac f2)
        {
            long newNom = (f1.nom * f2.denom) - (f2.nom * f1.denom);
            long newDenom = f1.denom * f2.denom;
            return new MyFrac(newNom, newDenom);
        }

        public static MyFrac operator *(MyFrac f1, MyFrac f2)
        {
            long newNom = f1.nom * f2.nom;
            long newDenom = f1.denom * f2.denom;
            return new MyFrac(newNom, newDenom);
        }

        public static MyFrac operator /(MyFrac f1, MyFrac f2)
        {
            if (f2.nom == 0)
                throw new ZeroDenominatorException();

            long newNom = f1.nom * f2.denom;
            long newDenom = f1.denom * f2.nom;
            return new MyFrac(newNom, newDenom);
        }

        public double GetDoubleValue() => (double)nom / denom;

        public string ToStringWithIntegerPart()
        {
            long absNom = Math.Abs(nom);
            long intPart = absNom / denom;
            long remainder = absNom % denom;
            string sign = (nom < 0) ? "-" : "";

            if (intPart == 0) return ToString();
            if (remainder == 0) return $"{sign}{intPart}";

            return $"{sign}({intPart}+{remainder}/{denom})";
        }

        public static long EvklidAlgorithm(long a, long b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            if (a == 0 && b == 0) return 1;

            while (b != 0)
            {
                long temp = a % b;
                (a, b) = (b, temp);
            }
            return a;
        }

        public static MyFrac CalcSum1(int n)
        {
            if (n < 1)
                throw new InvalidSeriesLimitException(n, 1);

            MyFrac sum = new MyFrac(0, 1);
            for (int i = 1; i <= n; i++)
            {
                MyFrac term = new MyFrac(1, (long)i * (i + 1));
                sum = sum + term;
            }
            return sum;
        }

        public static MyFrac CalcSum2(int n)
        {
            if (n < 2)
                throw new InvalidSeriesLimitException(n, 2);

            MyFrac prod = new MyFrac(1, 1);
            MyFrac one = new MyFrac(1, 1);
            for (int i = 2; i <= n; i++)
            {
                MyFrac term = one - new MyFrac(1, (long)i * i);
                prod = prod * term;
            }
            return prod;
        }
    }
}