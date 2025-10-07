using System;
using System.Collections.Generic;

namespace CorporatePolymorphism
{
    class Program
    {
        static void Main(string[] args)
        {
            Employee hrRep = new HR();

            Console.WriteLine();

            Employee employee1 = new Engineer();

            Console.WriteLine();

            Employee employee2 = new Manager();
            Console.WriteLine();
            Employee employee3 = new Intern();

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

            foreach (Employee employee in employees)
            {
                employee.ClockIn();
                employee.Work();
                employee.SubmitDailyReport();

                if (employee is Engineer)
                {
                    Console.WriteLine("This is an Engineer");
                }
                else if (employee is Intern)
                {
                    Console.WriteLine("This is an Intern");
                }
                else
                {
                    Console.WriteLine("This is a Manager");
                }

                Console.WriteLine();
            }
        }
    }
}
