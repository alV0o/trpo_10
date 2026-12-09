using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace trpo10.Classes
{
    public interface IExport
    {
        public void Export(List<Expense> list, string filePath);
    }

    public class CsvExport : IExport
    {
        public void Export(List<Expense> list, string filePath)
        {
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("Sum;Category;Date;Description");

                foreach (Expense expense in list)
                {
                    sw.WriteLine($"{expense.Sum};{expense.Category};{expense.Date};{expense.Description}");
                }
            }
        }
    }

    public class JsonExport : IExport
    {
        public void Export(List<Expense> list, string filePath)
        {
            string json = JsonSerializer.Serialize(list);
            File.WriteAllText(filePath, json);
        }
    }

    public abstract class Exporter
    {
        public IExport ExportClass { get; set;  }
        public void Export(List<Expense> list, string filePath)
        {
            ExportClass.Export(list, filePath);
        }
    }

    public class JsonExporter : Exporter
    {

    }
}
