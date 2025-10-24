using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

class ReadCsv
{
    static List<string[]> ReadCsvFile(string filePath)
    {
        List<string[]> rows = new List<string[]>();

        try
        {
            // Read all lines from the CSV file
            string[] lines = File.ReadAllLines(filePath);

            // Process each line and split by the comma to get individual values
            foreach (string line in lines)
            {
                string[] values = line.Split(',');

                // Add the values to the list of rows
                rows.Add(values);
            }

            Console.WriteLine("CSV file read successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

        return rows;
    }
    static void WriteCsvFile(string filePath, List<string[]> data)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (string[] row in data)
                {
                    // Nối các phần tử bằng dấu phẩy rồi ghi ra file
                    writer.WriteLine(string.Join(",", row));
                }
            }

            Console.WriteLine("CSV file written successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while writing: {ex.Message}");
        }
    }
    static void Main()
    {
        // Specify the path to the CSV file
        string csvFilePath = "Reading Habbit Of Students.csv";

        // Call the method to read and process the CSV data
        List<string[]> csvData = ReadCsvFile(csvFilePath);

        // Display the read data
        foreach (string[] row in csvData)
        {
            Console.WriteLine(string.Join(", ", row));
        }
        csvData.Add(new string[] { "Nguyen Van A", "20", "Khoa CNTT", "Thích đọc sách khoa học" });

        // Ghi lại dữ liệu vào file mới
        string outputFilePath = "New_Reading_Habbit.csv";
        WriteCsvFile(outputFilePath, csvData);

        Console.WriteLine("\nFile moi da duoc ghi thanh cong" );
        Console.ReadLine();

    }
}