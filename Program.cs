using System;
using System.Collections.Generic;

namespace CorporatePolymorphism
{
    class Program
    {
        static void Main(string[] args)
        {
            Employee hrRep = new HR();

            hrRep.ClockIn();
            hrRep.Work();
            hrRep.SubmitDailyReport();
            Console.WriteLine();

            Employee employee1 = new Engineer();
            employee1.SubmitDailyReport();
        }
    }
}
