using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "DATA Source=DIVYANSHOO\\SQLEXPRESS;Initial Catalog=Company;Integrated Security=True;";
        ////Data source can be in upper case as well it will still work
        // Data Source also valid all lower case also valit


        using (SqlConnection con = new SqlConnection(connectionString))


        {
            con.Open();

            Console.WriteLine("Choose an operation: 1-Create, 2-Read, 3-Update, 4-Delete");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1: // CREATE
                    Console.Write("Enter Dept No: ");
                    int DeptID = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Dept Name: ");
                    string DeptName = Console.ReadLine();

                    string insertQuery = "INSERT INTO Department_Details (Department_ID, Department_Name) VALUES (@DeptID, @DeptName)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@DeptID", DeptID);
                        cmd.Parameters.AddWithValue("@DeptName", DeptName);
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Record Inserted.");
                    }
                    break;

                case 2: // READ
                    string selectQuery = "SELECT Department_ID, Department_Name FROM Department_Details";
                    using (SqlCommand cmd = new SqlCommand(selectQuery, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"DeptID: {reader["Department_ID"]}, Name: {reader["Department_Name"]}");
                        }
                    }
                    break;

                case 3: // UPDATE
                    Console.Write("Enter Dept ID to update: ");
                    int updateID = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter New Dept Name: ");
                    string newDeptName = Console.ReadLine();

                    string updateQuery = "UPDATE Department_Details SET Department_Name = @DeptName WHERE Department_ID = @DeptID";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@DeptName", newDeptName);
                        cmd.Parameters.AddWithValue("@DeptID", updateID);
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Record Updated.");
                    }
                    break;

                case 4: // DELETE
                    Console.Write("Enter Dept ID to delete: ");
                    int deleteID = Convert.ToInt32(Console.ReadLine());

                    string deleteQuery = "DELETE FROM Department_Details WHERE Department_ID = @DeptID";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@DeptID", deleteID);
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Record Deleted.");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }
}
