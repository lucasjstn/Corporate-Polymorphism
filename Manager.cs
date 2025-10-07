using System;

namespace CorporatePolymorphism
{
    public class Manager : Employee
    {
        public override void SubmitDailyReport()
        {
            throw new NotImplementedException();
        }

        public override void Work()
        {
            Console.WriteLine("Manager oversees the project");
        }
    }
}
