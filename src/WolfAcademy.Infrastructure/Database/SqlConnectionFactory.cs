using System.Data;
using Microsoft.Data.SqlClient;

namespace WolfAcademy.Infrastructure.Database
{

    public class SqlConnectionFactory
    {
        private readonly string _connecttionString;
        public SqlConnectionFactory()
        {
            _connecttionString = "Server=localhost,1433;Database=BaltaDB;User ID=sa;Password=@Sempou2701;Encrypt=False;TrustServerCertificate=True;";

        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connecttionString);
        }
    }
}