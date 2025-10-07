using System;

namespace CorporatePolymorphism
{
    public class Intern : Employee
    {
        public override void SubmitDailyReport()
        {
            throw new NotImplementedException();
        }

        public override void Work()
        {
            Console.WriteLine("Intern assists with the project");
        }
    }
}
