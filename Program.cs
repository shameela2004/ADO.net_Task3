using System;
using System.Data;
using System.Data.SqlClient;
using System.Transactions;
namespace ADO.Net_Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using (SqlConnection conn = new SqlConnection("server=.;Database=MyDb;Trusted_Connection=True"))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // 1. Insert a student
                    SqlCommand insertCmd = new SqlCommand("sp_InsertStudent", conn, trans);
                    insertCmd.CommandType = CommandType.StoredProcedure;
                    insertCmd.Parameters.AddWithValue("@name", "Ali");
                    insertCmd.Parameters.AddWithValue("@age", 21);
                    insertCmd.ExecuteNonQuery();

                    // 2. Update a student
                    SqlCommand updateCmd = new SqlCommand("sp_UpdateStudent", conn, trans);
                    updateCmd.CommandType = CommandType.StoredProcedure;
                    updateCmd.Parameters.AddWithValue("@id", 1);
                    updateCmd.Parameters.AddWithValue("@name", "Updated Ali");
                    updateCmd.Parameters.AddWithValue("@age", 22);
                    updateCmd.ExecuteNonQuery();

                    // 3. Delete a student
                    SqlCommand deleteCmd = new SqlCommand("sp_DeleteStudent", conn, trans);
                    deleteCmd.CommandType = CommandType.StoredProcedure;
                    deleteCmd.Parameters.AddWithValue("@id", 2);
                    deleteCmd.ExecuteNonQuery();

                    trans.Commit();
                    Console.WriteLine("Transaction committed successfully.");
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    Console.WriteLine("Transaction rolled back. Error: " + ex.Message);
                }
            }
            using (SqlConnection conn = new SqlConnection("server =.; Database = MyDb; Trusted_Connection = True;"))
            {
                conn.Open();

                // 4. Get student by ID
                using (SqlCommand getByIdCmd = new SqlCommand("sp_GetStudentById", conn))
                {
                    getByIdCmd.CommandType = CommandType.StoredProcedure;
                    getByIdCmd.Parameters.AddWithValue("@id", 4);

                    using (SqlDataReader reader = getByIdCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Console.WriteLine($"Student Name: {reader["Fullname"]}, Age: {reader["age"]}");
                        }
                        else
                        {
                            Console.WriteLine("No student found with that ID.");
                        }
                    }
                }

                // 5. Get all students
                using (SqlCommand getAllCmd = new SqlCommand("sp_GetAllStudents", conn))
                {
                    getAllCmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = getAllCmd.ExecuteReader())
                    {
                        Console.WriteLine("\nAll Students:");
                        while (reader.Read())
                        {
                            Console.WriteLine($"{reader["id"]} - {reader["name"]}, Age: {reader["age"]}");
                        }
                    }
                }
            }
        }
        }
    }
   
        

    

