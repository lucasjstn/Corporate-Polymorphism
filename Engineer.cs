using System;

namespace CorporatePolymorphism
{
    public class Engineer : Employee
    {
        public override void SubmitDailyReport()
        {
            Console.WriteLine("Engineer submits Daily Reports");
        }

        public override void Work()
        {
            Console.WriteLine("Engineer works on a project");
        }
    }
}
