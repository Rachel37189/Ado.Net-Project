using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ado.Net
{
    internal class DataAccess
    {
        public int InsertDataToCategories(string connectionString)
        {
            string CategoryName;
            Console.WriteLine("insert CategoryName");
            CategoryName = Console.ReadLine();
            string query = "INSERT INTO Categories(CategoryName) " +
            "VALUES (@CategoryName) ";
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cn.Open();
                // define parameters and their values
                cmd.Parameters.Add("@CategoryName", SqlDbType.VarChar, 30).Value = CategoryName;

                // open connection, execute INSERT, close connection

                int rowsAffected = cmd.ExecuteNonQuery();
                cn.Close();
                Console.WriteLine("rowsAffected: " + rowsAffected);
                return rowsAffected;
            }

        }
        public int InsertDataToProducts(string connectionString)
        {

            string ProductName, ProductDescription, UrlImage;
            int Category_ID;
            float Price;

            Console.WriteLine("insert Category_ID");
            Category_ID = int.Parse(Console.ReadLine());

            Console.WriteLine("insert ProductName");
            ProductName = Console.ReadLine();
            Console.WriteLine("insert ProductDescription");
            ProductDescription = Console.ReadLine();
            Console.WriteLine("insert Price");
            Price = float.Parse(Console.ReadLine());
            Console.WriteLine("insert UrlImage");
            UrlImage = Console.ReadLine();

            // define INSERT query with parameters
            string query = "INSERT INTO Products(Category_ID, ProductName, ProductDescription, Price, UrlImage) " +
            "VALUES (@Category_ID, @ProductName, @ProductDescription, @Price, @UrlImage) ";

            // create connection and command
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cn.Open();
                // define parameters and their values
                cmd.Parameters.Add("@Category_ID", SqlDbType.Int, 1).Value = Category_ID;
                cmd.Parameters.Add("@ProductName", SqlDbType.VarChar, 30).Value = ProductName;
                cmd.Parameters.Add("@ProductDescription", SqlDbType.VarChar, 30).Value = ProductDescription;
                cmd.Parameters.Add("@Price", SqlDbType.Float).Value = Price;
                cmd.Parameters.Add("@UrlImage", SqlDbType.VarChar, 40).Value = UrlImage;
                // open connection, execute INSERT, close connection

                int rowsAffected = cmd.ExecuteNonQuery();
                cn.Close();
                Console.WriteLine("rowsAffected: " + rowsAffected);
                return rowsAffected;
            }

        }
        public void InsertData(string connectionString)
        {
            Console.WriteLine("Do you want enter params into Categories table? y/n");
            string select = Console.ReadLine();
            while (select == "y")
            {
                InsertDataToCategories(connectionString);
                Console.WriteLine("Do you want enter more params into Categories table? y/n");
                select = Console.ReadLine();

            }

            Console.WriteLine("Do you want enter params into Products table? y/n");
            string select2 = Console.ReadLine();
            while (select2 == "y")
            {
                InsertDataToProducts(connectionString);
                Console.WriteLine("Do you want enter more params into Products table? y/n");
                select2 = Console.ReadLine();

            }
        }
        public void ReadDataProdcts(string connectionString)
        {
            string queryString = "select * from Products";
            using (SqlConnection cn = new SqlConnection(connectionString)) {
                SqlCommand cmd = new SqlCommand(queryString, cn);
                try
                {
                    cn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine("\t{0}\t{1}\t{2}\t{3}\t{4}\t{5}",
                            reader[0], reader[1], reader[2], reader[3], reader[4], reader[5]);
                    }
                    reader.Close();

                }
                catch (Exception ex) { 
                    Console.WriteLine(ex.Message);
                
                }
                Console.ReadLine();
            }
        }

        public void ReadDataCategories(string connectionString)
        {
            string queryString = "select * from Categories";
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, cn);
                try
                {
                    cn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine("\t{0}\t{1}",
                            reader[0], reader[1]);
                    }
                    reader.Close();

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);

                }
                Console.ReadLine();
            }
        }
        public void PrinttData(string connectionString)
        {
            Console.WriteLine("Do you want to print Categories table? y/n");
            string select = Console.ReadLine();
            if (select == "y")
            {

                ReadDataCategories(connectionString);
            }
            Console.WriteLine("Do you want to print Products table? y/n");
            string select2 = Console.ReadLine();
            if (select2 == "y")
            {
                ReadDataProdcts(connectionString);

            }
        }



    }
}
