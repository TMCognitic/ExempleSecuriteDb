using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using Tools.Database;

Console.WriteLine("Hello, World!");

const string connectionString = @"Data Source=HV-WIN11-VM\TFTIC;Initial Catalog=Exemple;User Id=AppUser; Password=Test!1234=;Encrypt=True;Trust Server Certificate=True";

using DbConnection connection = new SqlConnection(connectionString);
connection.Open();

//try
//{
//    Console.WriteLine(connection.ExecuteNonQuery("AppUserSchema.CSP_AjoutEvenement", true, new { Nom = "Job IT Day 2028" }));
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

try
{    
    var result = connection.ExecuteReader("[AppUserSchema].[CSP_GetEvenements]", r => new { Id = (int)r["Id"], Nom = (string)r["Nom"] }, true, new { All = false });
    foreach(var row in result)
    {
        Console.WriteLine(row.Nom);
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}



