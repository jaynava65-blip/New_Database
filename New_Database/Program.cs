// Juvenal Nava         6/8/2026

/*************************************************************************************
 * You can use this example for both: Programming Assignment 5 and 6.
 * 
 * This example was created from scratch in the last Live Meeting on 6/8/2026.
 * 
 * I created a (1) New Project, (2) Check that SQL Server Express is running,
 * (3) Created a New Database, (4) Created a New Table in the Database, and
 * (5) Perform Data Entry using an INSERT INTO queries (See this query in the folder). 
 * 
 * Moved to the Program.cs applicarion and (A) added the Connection String, 
 * (B) Activated/Installed and Added in the Program.cs "Microsoft.Data.SqlClient",  
 * (C) wrote a simple query to list all the data from the only one table created, and
 * (D) fanally, tested the program.
 * 
 * As shown in class, it works!  
 *************************************************************************************/

using Microsoft.Data.SqlClient;
using System;
using System.Reflection.PortableExecutable;

namespace New_Database
{
    internal class Program
    {
        static string sqlConnString = "Server=localhost\\sqlexpress;Database=CompDB;Trusted_Connection=True;Encrypt=False;";
        static void Main(string[] args)
        {
            string sqlQuery = "SELECT * FROM Employee;";

            using (SqlConnection connection = new SqlConnection(sqlConnString))
            {
                using (SqlCommand command = new SqlCommand(sqlQuery, connection))
                {
                    try
                    {
                        connection.Open();
                        Console.WriteLine("Connection Successful!\n");

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            Console.WriteLine("Reader Successful!\n\n");

                            Console.WriteLine("{0,-10} {1,-10} {2,-15} {3,-15} ", "EmpNum", "EmpFirst", "EmpLast", "Phone");
                            while (reader.Read())
                            {
                                Console.WriteLine("{0,-10} {1,-10} {2,-15} {3,-15} ",
                                    reader[0].ToString(),
                                    reader[1].ToString(),
                                    reader[2].ToString(),
                                    reader[3].ToString());
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"An error occurred: {ex.Message} ");
                    }
                }
            }
        }
    }
}
