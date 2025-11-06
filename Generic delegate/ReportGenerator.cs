using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generic_delegate
{
    public class ReportGenerator<T>
    {
        public delegate void ReportHandler(T data);
        public ReportHandler ReportEvent;

        public void GenerateReport(T data)
        {
            if (ReportEvent != null)
            {
                ReportEvent.Invoke (data);
            }
            else
            {
                Console.WriteLine();
            }
        }
    }
}
