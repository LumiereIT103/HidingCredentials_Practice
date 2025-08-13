using System;
using MySql.Data.MySqlClient;

class Program
{
    static void Main(string[] args)
    {
        string connString = Environment.GetEnvironmentVariable("DB_CONN");

        Console.WriteLine("Environment Variable");
        Console.WriteLine(connString);

        using (MySqlConnection conn = new MySqlConnection(connString))
        {
            try
            {
                conn.Open();
                Console.WriteLine("MySQl Connected");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        Console.ReadLine();
    }
}