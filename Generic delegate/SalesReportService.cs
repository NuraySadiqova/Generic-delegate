using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generic_delegate
{
    public  class SalesReportService
    {
        public void GenerateSalesReport(List<int> sales)
        {
            if (sales == null || sales.Count == 0)
            {
                Console.WriteLine("Satış melumatı mövcud deyil.");
                return;
            }

            double average = sales.Average();
            Console.WriteLine($"Satışların sayı: {sales.Count}");
            Console.WriteLine($"Satışların ortalaması: {average:F2}");
        }
    }
}
