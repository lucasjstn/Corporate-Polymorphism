using System;

namespace CorporatePolymorphism
{
    public abstract class Employee
    {
        public abstract void SubmitDailyReport();

        public virtual void Work()
        {
            Console.WriteLine("Employee is working");
        }
    }
}
