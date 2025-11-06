using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generic_delegate
{
    public  class EmployeeReportService
    {
        public void GenerateEmployeeReport(List<string> employees)
        {
            if (employees == null || employees.Count == 0)
            {
                Console.WriteLine("İşçi melumatı mövcud deyil.");
                return;
            }

            Console.WriteLine($"İşçilerin sayı: {employees.Count}");
            Console.WriteLine("İşçilerin adları:");
            foreach (var emp in employees)
            {
                Console.WriteLine($" - {emp}");
            }
        }
    }
}
