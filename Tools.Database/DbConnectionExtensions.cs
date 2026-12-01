using System.Data;
using System.Data.Common;
using System.Reflection;

namespace Tools.Database
{
    public static class DbConnectionExtensions
    {
        private static DbCommand CreateCommand(DbConnection connection, string query, bool isStoredProcedure, object? parameter)
        {
            DbCommand dbCommand = connection.CreateCommand();

            dbCommand.CommandText = query;
            if (isStoredProcedure)
                dbCommand.CommandType = CommandType.StoredProcedure;

            if(parameter is not null)
            {
                Type type = parameter.GetType();

                foreach(PropertyInfo propertyInfo in type.GetProperties().Where(p => p.CanRead))
                {
                    DbParameter dbParameter = dbCommand.CreateParameter();
                    dbParameter.ParameterName = propertyInfo.Name;
                    dbParameter.Value = propertyInfo.GetValue(parameter, null) ?? DBNull.Value;
                    dbCommand.Parameters.Add(dbParameter);
                }
            }

            return dbCommand;
        }


        extension(DbConnection connection)
        {
            public int ExecuteNonQuery(string query, bool isStoredProcedure = false, object? parameter = null)
            {
                using DbCommand dbCommand = CreateCommand(connection, query, isStoredProcedure, parameter);
                return dbCommand.ExecuteNonQuery();
            }

            public object? ExecuteScalar(string query, bool isStoredProcedure = false, object? parameter = null)
            {
                using DbCommand dbCommand = CreateCommand(connection, query, isStoredProcedure, parameter);
                object? result = dbCommand.ExecuteScalar();
                return result is DBNull ? null : result;
            }

            public IEnumerable<TResult> ExecuteReader<TResult>(string query, Func<IDataRecord, TResult> mapper, bool isStoredProcedure = false, object? parameter = null)
            {
                using DbCommand dbCommand = CreateCommand(connection, query, isStoredProcedure, parameter);
                using DbDataReader dbDataReader = dbCommand.ExecuteReader();

                while (dbDataReader.Read())
                {
                    yield return mapper(dbDataReader);
                }
            }
        }
    }
}
