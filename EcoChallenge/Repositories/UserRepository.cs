using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EcoChallenge.Data;
using EcoChallenge.Models;

namespace EcoChallenge.Repositories
{
    /// <summary>
    /// Implementación del repositorio de usuarios.
    /// Maneja todas las operaciones CRUD para la entidad User.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly DbConnection dbConnection;

        /// <summary>
        /// Constructor del repositorio.
        /// </summary>
        public UserRepository()
        {
            dbConnection = DbConnection.Instance;
        }

        /// <summary>
        /// Obtiene un usuario por su ID.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <returns>Usuario encontrado o null.</returns>
        public User GetById(int userId)
        {
            string query = "SELECT UserId, Username, Email, PasswordHash, TotalPoints, CreatedDate FROM Users WHERE UserId = @UserId";
            SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };

            using (SqlCommand command = new SqlCommand(query, dbConnection.Connection))
            {
                command.Parameters.AddRange(parameters);
                dbConnection.OpenConnection();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User(
                            (int)reader["UserId"],
                            reader["Username"].ToString(),
                            reader["Email"].ToString(),
                            reader["PasswordHash"].ToString(),
                            (int)reader["TotalPoints"],
                            (DateTime)reader["CreatedDate"]
                        );
                    }
                }

                dbConnection.CloseConnection();
            }

            return null;
        }

        /// <summary>
        /// Obtiene un usuario por su nombre de usuario.
        /// </summary>
        /// <param name="username">Nombre de usuario.</param>
        /// <returns>Usuario encontrado o null.</returns>
        public User GetByUsername(string username)
        {
            string query = "SELECT UserId, Username, Email, PasswordHash, TotalPoints, CreatedDate FROM Users WHERE Username = @Username";
            SqlParameter[] parameters = { new SqlParameter("@Username", username) };

            using (SqlCommand command = new SqlCommand(query, dbConnection.Connection))
            {
                command.Parameters.AddRange(parameters);
                dbConnection.OpenConnection();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User(
                            (int)reader["UserId"],
                            reader["Username"].ToString(),
                            reader["Email"].ToString(),
                            reader["PasswordHash"].ToString(),
                            (int)reader["TotalPoints"],
                            (DateTime)reader["CreatedDate"]
                        );
                    }
                }

                dbConnection.CloseConnection();
            }

            return null;
        }

        /// <summary>
        /// Obtiene todos los usuarios.
        /// </summary>
        /// <returns>Lista de usuarios.</returns>
        public List<User> GetAll()
        {
            List<User> users = new List<User>();
            string query = "SELECT UserId, Username, Email, PasswordHash, TotalPoints, CreatedDate FROM Users";

            using (SqlCommand command = new SqlCommand(query, dbConnection.Connection))
            {
                dbConnection.OpenConnection();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User(
                            (int)reader["UserId"],
                            reader["Username"].ToString(),
                            reader["Email"].ToString(),
                            reader["PasswordHash"].ToString(),
                            (int)reader["TotalPoints"],
                            (DateTime)reader["CreatedDate"]
                        ));
                    }
                }

                dbConnection.CloseConnection();
            }

            return users;
        }

        /// <summary>
        /// Agrega un nuevo usuario.
        /// </summary>
        /// <param name="user">Usuario a agregar.</param>
        /// <returns>ID del usuario agregado.</returns>
        public int Add(User user)
        {
            string query = @"INSERT INTO Users (Username, Email, PasswordHash, TotalPoints, CreatedDate) 
                           VALUES (@Username, @Email, @PasswordHash, @TotalPoints, @CreatedDate);
                           SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = {
                new SqlParameter("@Username", user.Username),
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@PasswordHash", user.PasswordHash),
                new SqlParameter("@TotalPoints", user.TotalPoints),
                new SqlParameter("@CreatedDate", user.CreatedDate)
            };

            object result = dbConnection.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        /// <summary>
        /// Actualiza un usuario existente.
        /// </summary>
        /// <param name="user">Usuario a actualizar.</param>
        /// <returns>True si se actualizó correctamente, false en caso contrario.</returns>
        public bool Update(User user)
        {
            string query = @"UPDATE Users SET Username = @Username, Email = @Email, 
                           PasswordHash = @PasswordHash, TotalPoints = @TotalPoints 
                           WHERE UserId = @UserId";

            SqlParameter[] parameters = {
                new SqlParameter("@UserId", user.Id),
                new SqlParameter("@Username", user.Username),
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@PasswordHash", user.PasswordHash),
                new SqlParameter("@TotalPoints", user.TotalPoints)
            };

            int rowsAffected = dbConnection.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }

        /// <summary>
        /// Elimina un usuario por su ID.
        /// </summary>
        /// <param name="userId">ID del usuario a eliminar.</param>
        /// <returns>True si se eliminó correctamente, false en caso contrario.</returns>
        public bool Delete(int userId)
        {
            string query = "DELETE FROM Users WHERE UserId = @UserId";
            SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };

            int rowsAffected = dbConnection.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }

        /// <summary>
        /// Verifica si existe un usuario con el nombre de usuario especificado.
        /// </summary>
        /// <param name="username">Nombre de usuario.</param>
        /// <returns>True si existe, false en caso contrario.</returns>
        public bool Exists(string username)
        {
            string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
            SqlParameter[] parameters = { new SqlParameter("@Username", username) };

            object result = dbConnection.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result) > 0;
        }

        /// <summary>
        /// Valida las credenciales de un usuario.
        /// </summary>
        /// <param name="username">Nombre de usuario.</param>
        /// <param name="passwordHash">Hash de la contraseña.</param>
        /// <returns>True si las credenciales son válidas, false en caso contrario.</returns>
        public bool ValidateCredentials(string username, string passwordHash)
        {
            string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND PasswordHash = @PasswordHash";
            SqlParameter[] parameters = {
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", passwordHash)
            };

            object result = dbConnection.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result) > 0;
        }
    }
}