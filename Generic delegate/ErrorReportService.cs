using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generic_delegate
{
    public  class ErrorReportService
    {
        public void GenerateErrorReport(List<string> errors)
        {
            if (errors == null || errors.Count == 0)
            {
                Console.WriteLine("Heç bir səhv tapılmadı.");
                return;
            }

            Console.WriteLine($"Sehvlerin sayı: {errors.Count}");
            Console.WriteLine("Sehv siyahısı:");
            foreach (var err in errors)
            {
                Console.WriteLine($" - {err}");
            }
        }
    }
}
