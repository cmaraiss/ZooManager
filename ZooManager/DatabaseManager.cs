using System;
using System.Data.SqlClient;

namespace Zoo_Manager
{
    public class DatabaseManager
    {
        private string connectionString;

        public DatabaseManager(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void EnsureTableExistsForAnimalType(string animalType)
        {
            string tableName = GetTableNameForAnimalType(animalType);
            if (!TableExists(tableName))
            {
                CreateAnimalTable(tableName);
            }
        }

        public string GetTableNameForAnimalType(string animalType) // Made public
        {
            return animalType.Replace(" ", "_").ToLower() + "s";
        }

        private bool TableExists(string tableName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand($"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '{tableName}'", connection))
                {
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        private void CreateAnimalTable(string tableName)
        {
            string createTableSql = $@"
                CREATE TABLE {tableName} (
                    ID INT PRIMARY KEY IDENTITY,
                    Name NVARCHAR(100),
                    Age INT,
                    -- Add other columns specific to the animal type
                )
            ";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(createTableSql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}


