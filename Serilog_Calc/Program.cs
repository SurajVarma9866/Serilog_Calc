using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Serilog;

namespace Serilog_Calc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Serilog.Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File("logs\\calc_log.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            Add(5, 3);
            Subtract(10, 4);
            Multiply(7, 6);
            try
            {
                Divide(20, 0);
            }catch(DivideByZeroException ex)
            {
                Serilog.Log.Warning("Caught an exception: {Message}", ex.Message);
            }

            Divide(20, 5);


        }
        public static int Add(int a, int b)
        {
            Serilog.Log.Information("Adding {A} and {B}", a, b);
            return a + b;
        }
        public static int Subtract(int a, int b)
        {
            Serilog.Log.Information("Subtracting {B} from {A}", b, a);
            return a - b;
        }
        public static int Multiply(int a, int b)
        {
            Serilog.Log.Information("Multiplying {A} and {B}", a, b);
            return a * b;
        }
        public static double Divide(int a, int b)
        {
            if (b == 0)
            {
                Serilog.Log.Error("Attempted to divide by zero: {A} / {B}", a, b);  
                throw new DivideByZeroException("Denominator cannot be zero.");
            }
            Serilog.Log.Information("Dividing {A} by {B}", a, b);
            return a / b;
        }
    }
}
