using System;
using System.Data.SqlClient;

namespace EcoChallenge.Data
{
    /// <summary>
    /// Clase Singleton para manejar la conexión a la base de datos SQL Server.
    /// Implementa el patrón Singleton para asegurar una única instancia de conexión.
    /// </summary>
    public sealed class DbConnection
    {
        /// <summary>
        /// Instancia única de la clase (patrón Singleton).
        /// </summary>
        private static DbConnection instance = null;

        /// <summary>
        /// Objeto de bloqueo para thread safety.
        /// </summary>
        private static readonly object padlock = new object();

        /// <summary>
        /// Cadena de conexión a la base de datos.
        /// </summary>
        private string connectionString = @"Server=localhost;Database=EcoChallengeDB;Trusted_Connection=True;";

        /// <summary>
        /// Conexión SQL.
        /// </summary>
        private SqlConnection connection;

        /// <summary>
        /// Constructor privado para evitar instanciación externa.
        /// </summary>
        private DbConnection()
        {
            connection = new SqlConnection(connectionString);
        }

        /// <summary>
        /// Propiedad para obtener la instancia única (Singleton).
        /// </summary>
        public static DbConnection Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new DbConnection();
                    }
                    return instance;
                }
            }
        }

        /// <summary>
        /// Método para abrir la conexión.
        /// </summary>
        public void OpenConnection()
        {
            if (connection.State == System.Data.ConnectionState.Closed)
            {
                connection.Open();
            }
        }

        /// <summary>
        /// Método para cerrar la conexión.
        /// </summary>
        public void CloseConnection()
        {
            if (connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
            }
        }

        /// <summary>
        /// Propiedad para obtener la conexión SQL.
        /// </summary>
        public SqlConnection Connection
        {
            get { return connection; }
        }

        /// <summary>
        /// Método para ejecutar consultas que no retornan datos (INSERT, UPDATE, DELETE).
        /// </summary>
        /// <param name="query">Consulta SQL.</param>
        /// <param name="parameters">Parámetros de la consulta.</param>
        /// <returns>Número de filas afectadas.</returns>
        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }
                OpenConnection();
                int result = command.ExecuteNonQuery();
                CloseConnection();
                return result;
            }
        }

        /// <summary>
        /// Método para ejecutar consultas que retornan un valor único.
        /// </summary>
        /// <param name="query">Consulta SQL.</param>
        /// <param name="parameters">Parámetros de la consulta.</param>
        /// <returns>Valor único resultante.</returns>
        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }
                OpenConnection();
                object result = command.ExecuteScalar();
                CloseConnection();
                return result;
            }
        }
    }
}