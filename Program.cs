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

            Engineer engineer1 = employee1 as Engineer;
            if (engineer1 != null)
            {
                engineer1.SubmitDailyReport();
            }
            else
            {
                Console.WriteLine("Downcast failed");
            }

            List<Employee> employees = new List<Employee>();
            employees.Add(hrRep);
            employees.Add(employee1);
            employees.Add(employee2);
            employees.Add(employee3);
            employees.Add(engineer1);
        }
    }
}
