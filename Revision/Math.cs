using System;

namespace clsMath
{
    public static class clsMath
    {
        private static long Factorial(long n)
        {
            long Res = 1;

            if (n > 0)
            {
                for (int i = 1; i <= n; i++)
                {
                    Res *= i;
                }     
            }
            return Res;

        }
        static public decimal E
        {
            get
            {
                return 2.71828182845905M;
            }
        }
        static public decimal PI
        {
            get
            {
                return 3.14159265358979M;
            }
        }
        private enum eSign 
        {
            Negative = -1, 
            Zero = 0, 
            Positive = 1 
        };
        private static bool IsPositiveOrZero(double Number)
        {
            return Number >= 0;
        }
        public static float MyAbs(float Number)
        {
            return (IsPositiveOrZero(Number)) ? Number : Number * -1;
        }
        public static double GetFractionPart(double Number)
        {
            return Number - Convert.ToInt32(Number);
        }
        public static double MyRound(double Number)
        {
            return (GetFractionPart(Number) >= 0.5) ? Convert.ToInt32(++Number) : Convert.ToInt32(Number);
        }
        public static int MyFloor(double Number)
        {
            
            return (IsPositiveOrZero(Number)) ? Convert.ToInt32(Number) : Convert.ToInt32(--Number);
        }
        public static int MyCeil(double Number)
        {
            double FractionPart = GetFractionPart(Number);

            if (FractionPart == 0)
            {
                return Convert.ToInt32(Number);
            }

            return (IsPositiveOrZero(Number)) ? Convert.ToInt32(++Number) : Convert.ToInt32(Number);

        }
        public static double MyPower(double Base, double Power)
        {
            if (Power == 0)
            {
                return 1;
            }

            if (Power == 1)
            {
                return Base;
            }

            double Res = 1;

            for (int i = 1; i <= Power; i++)
            {
                Res *= Base;
            }

            return Res;
        }   
        public static double MySqrt(double Number)
        {
            return MyPower(Number, 0.5);
        }       
        public static decimal MyMin(decimal Num1, decimal Num2)
        {
            return Num1 >= Num2 ? Num2 : Num1;
        }
        public static decimal MyMin(int Num1, int Num2)
        {
            return MyMin((decimal)Num1,(decimal)Num2);
        }
        public static decimal MyMin(double Num1, double Num2)
        {
            return MyMin((decimal)Num1, (decimal)Num2);
        }
        public static decimal MyMin(float Num1, float Num2)
        {
            return MyMin((decimal)Num1, (decimal)Num2);
        }
        public static decimal MyMin(short Num1, short Num2)
        {
            return MyMin((decimal)Num1, (decimal)Num2);

        }
        public static decimal MyMin(byte Num1, byte Num2)
        {
            return MyMin((decimal)Num1, (decimal)Num2);

        }
        public static decimal MyMin(sbyte Num1, sbyte Num2)
        {
            return MyMin((decimal)Num1, (decimal)Num2);

        }
        public static decimal MySign(decimal Value)
        {
            if (Value < 0)
            {
                return Convert.ToDecimal(eSign.Negative);
            }

            if (Value > 0)
            {
                return Convert.ToDecimal(eSign.Positive);
            }

            return Convert.ToDecimal(eSign.Zero);
        }
        public static decimal MySign(double Value)
        {
            return MySign((decimal)Value);
        }
        public static decimal MySign(float Value)
        {
            return MySign((decimal)Value);
        }
        public static decimal MySign(long Value)
        {
            return MySign((decimal)Value);
        }
        public static decimal MySign(int Value)
        {
            return MySign((decimal)Value);
        }
        public static decimal MySign(short Value)
        {
            return MySign((decimal)Value);
        }
        public static decimal MySign(byte Value)
        {
            return MySign((decimal)Value);
        }
        public static decimal MyMax(decimal Value1, decimal Value2)
        {
            return Value1 >= Value2 ? Value1 : Value2;
        }
        public static decimal MyMax(double Value1, double Value2)
        {
            return MyMax((decimal)Value1, (decimal)Value2);
        }
        public static decimal MyMax(float Value1, float Value2)
        {
            return MyMax((decimal)Value1, (decimal)Value2);
        }
        public static decimal MyMax(long Value1, long Value2)
        {
            return MyMax((decimal)Value1, (decimal)Value2);
        }
        public static decimal MyMax(int Value1, int Value2)
        {
            return MyMax((decimal)Value1, (decimal)Value2);
        }
        public static decimal MyMax(short Value1, short Value2)
        {
            return MyMax((decimal)Value1, (decimal)Value2);
        }
        public static decimal MyMax(byte Value1, byte Value2)
        {
            return MyMax((decimal)Value1, (decimal)Value2);
        }
        public static decimal MyMax(ulong Value1, ulong Value2)
        {
            return MyMax((decimal)Value1, (decimal)Value2);
        }
        public static decimal MyMax(uint Value1, uint Value2)
        {
            return MyMax((decimal)Value1, (decimal)Value2);
        }
        public static decimal MyMax(ushort Value1, ushort Value2)
        {
            return MyMax((decimal)Value1, (decimal)Value2);
        }
        public static decimal MyMax(sbyte Value1, sbyte Value2)
        {
            return MyMax((decimal)Value1, (decimal)Value2);
        }  
        public static double MySin(double a)
        {
            a = a % 360;

            double Radian = a * ((double)PI / 180.0);

            double sinA = 0;
            int Sign = 1;

            for (int i = 1; i <= 19; i += 2)
            {
                sinA += Sign * (Math.Pow(Radian, i) / Factorial(i));

                Sign *= -1; 
            }


            return MyAbs((float)sinA) < 0.000001 ? 0 : sinA; 
        }
        public static double MyCos(double a)
        {
            return MySin(90 - a);
        }
        public static double MyTan(double a)
        {
            double CosVal = MyCos(a);

            return CosVal == 0 ? double.NaN : MySin(a) / CosVal;
        }       
        public static double MyExp(double d)
        {
            return MyPower((double) E, d);
        }
    
    }
}

