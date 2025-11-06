using Generic_delegate;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        var salesReportService = new SalesReportService();
        var salesGenerator = new ReportGenerator<List<int>>();
        salesGenerator.ReportEvent += salesReportService.GenerateSalesReport;

        var salesData = new List<int> { 120, 250, 300, 400, 150 };
        salesGenerator.GenerateReport(salesData);

        var employeeReportService = new EmployeeReportService();
        var employeeGenerator = new ReportGenerator<List<string>>();
        employeeGenerator.ReportEvent += employeeReportService.GenerateEmployeeReport;

        var employeeData = new List<string> { "Nuray", "Ilqar", "Asif", "Yaqut" };
        employeeGenerator.GenerateReport(employeeData);

        var errorReportService = new ErrorReportService();
        var errorGenerator = new ReportGenerator<List<string>>();
        errorGenerator.ReportEvent += errorReportService.GenerateErrorReport;

        var errorData = new List<string> {  "Yalnish girish" };
        errorGenerator.GenerateReport(errorData);

        Console.WriteLine(" Bütün hesabatlar tamamlandı");
    }
}
