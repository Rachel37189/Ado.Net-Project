using System.Data;

using Microsoft.Data.SqlClient;
using Ado.Net;

class Program
{
    static void Main(String[] args)
    {
        string connectionString = "Data Source=srv2\\pupils;Initial Catalog=Store215602996;Integrated Security=True;Trust Server Certificate=True";
        DataAccess da = new DataAccess();
        da.InsertData(connectionString);
        da.PrinttData(connectionString);




        // da.readData(connectionString);

        //da.InsertData(connectionString);//, "miriamnuss@gmail.com", "avilush12", "Miriam", "Nussbacher", "Hello");

        /// Provide the query string with a parameter placeholder.
        //da.fillDataSet(connectionString);
    }

}
