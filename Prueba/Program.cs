// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
DAL.Core.OracleConnectionManager cnx = new DAL.Core.OracleConnectionManager();
var resultado = cnx.ProbarConexion();
Console.WriteLine(resultado.ToString());