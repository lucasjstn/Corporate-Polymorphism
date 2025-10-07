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

            Console.WriteLine();

            Employee employee2 = new Manager();
            employee2.ClockIn();
            employee2.Work();
            employee2.SubmitDailyReport();
            Console.WriteLine();
            Employee employee3 = new Intern();
            employee3.ClockIn();
            employee3.Work();
            employee3.SubmitDailyReport();
        }
    }
}
