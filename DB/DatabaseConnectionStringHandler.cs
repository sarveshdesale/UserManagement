using Backend.Security;
using System.Data.SqlClient;

namespace Backend.Data
{
    public class DatabaseConnectionStringHandler
    {
        public DatabaseConnectionStringHandler()
        {
        }

        public static string DecryptConnectionStringUrl(string encryptedConnectionString)
        {
            //// Retrieve the encryption key from appsettings.json
            //var encryptionKey = "WRYHDOQHWRYHDOQH";

            //// Decrypt the connection string
            //string decryptedConnectionString = EncryptionHelper.Decrypt(encryptedConnectionString, encryptionKey);

            return encryptedConnectionString;
        }
    }
}
