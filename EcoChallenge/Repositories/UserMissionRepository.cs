using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EcoChallenge.Data;
using EcoChallenge.Models;

namespace EcoChallenge.Repositories
{
    /// <summary>
    /// Implementación del repositorio de relaciones usuario-misión.
    /// Maneja todas las operaciones CRUD para la entidad UserMission.
    /// </summary>
    public class UserMissionRepository : IUserMissionRepository
    {
        private readonly DbConnection dbConnection;

        /// <summary>
        /// Constructor del repositorio.
        /// </summary>
        public UserMissionRepository()
        {
            dbConnection = DbConnection.Instance;
        }

        /// <summary>
        /// Obtiene una relación usuario-misión por su ID.
        /// </summary>
        /// <param name="userMissionId">ID de la relación.</param>
        /// <returns>Relación encontrada o null.</returns>
        public UserMission GetById(int userMissionId)
        {
            string query = "SELECT UserMissionId, UserId, MissionId, AssignedDate, CompletedDate, Status FROM UserMissions WHERE UserMissionId = @UserMissionId";
            SqlParameter[] parameters = { new SqlParameter("@UserMissionId", userMissionId) };

            using (SqlCommand command = new SqlCommand(query, dbConnection.Connection))
            {
                command.Parameters.AddRange(parameters);
                dbConnection.OpenConnection();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserMission(
                            (int)reader["UserMissionId"],
                            (int)reader["UserId"],
                            (int)reader["MissionId"],
                            (DateTime)reader["AssignedDate"],
                            reader["CompletedDate"] as DateTime?,
                            reader["Status"].ToString()
                        );
                    }
                }

                dbConnection.CloseConnection();
            }

            return null;
        }

        /// <summary>
        /// Obtiene todas las misiones asignadas a un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <returns>Lista de relaciones usuario-misión.</returns>
        public List<UserMission> GetByUserId(int userId)
        {
            List<UserMission> userMissions = new List<UserMission>();
            string query = "SELECT UserMissionId, UserId, MissionId, AssignedDate, CompletedDate, Status FROM UserMissions WHERE UserId = @UserId";
            SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };

            using (SqlCommand command = new SqlCommand(query, dbConnection.Connection))
            {
                command.Parameters.AddRange(parameters);
                dbConnection.OpenConnection();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        userMissions.Add(new UserMission(
                            (int)reader["UserMissionId"],
                            (int)reader["UserId"],
                            (int)reader["MissionId"],
                            (DateTime)reader["AssignedDate"],
                            reader["CompletedDate"] as DateTime?,
                            reader["Status"].ToString()
                        ));
                    }
                }

                dbConnection.CloseConnection();
            }

            return userMissions;
        }

        /// <summary>
        /// Obtiene todas las relaciones usuario-misión para una misión específica.
        /// </summary>
        /// <param name="missionId">ID de la misión.</param>
        /// <returns>Lista de relaciones usuario-misión.</returns>
        public List<UserMission> GetByMissionId(int missionId)
        {
            List<UserMission> userMissions = new List<UserMission>();
            string query = "SELECT UserMissionId, UserId, MissionId, AssignedDate, CompletedDate, Status FROM UserMissions WHERE MissionId = @MissionId";
            SqlParameter[] parameters = { new SqlParameter("@MissionId", missionId) };

            using (SqlCommand command = new SqlCommand(query, dbConnection.Connection))
            {
                command.Parameters.AddRange(parameters);
                dbConnection.OpenConnection();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        userMissions.Add(new UserMission(
                            (int)reader["UserMissionId"],
                            (int)reader["UserId"],
                            (int)reader["MissionId"],
                            (DateTime)reader["AssignedDate"],
                            reader["CompletedDate"] as DateTime?,
                            reader["Status"].ToString()
                        ));
                    }
                }

                dbConnection.CloseConnection();
            }

            return userMissions;
        }

        /// <summary>
        /// Asigna una misión a un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <param name="missionId">ID de la misión.</param>
        /// <returns>ID de la relación creada.</returns>
        public int AssignMission(int userId, int missionId)
        {
            string query = @"INSERT INTO UserMissions (UserId, MissionId, AssignedDate, Status) 
                           VALUES (@UserId, @MissionId, GETDATE(), 'Pending');
                           SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = {
                new SqlParameter("@UserId", userId),
                new SqlParameter("@MissionId", missionId)
            };

            object result = dbConnection.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        /// <summary>
        /// Completa una misión para un usuario.
        /// </summary>
        /// <param name="userMissionId">ID de la relación usuario-misión.</param>
        /// <returns>True si se completó correctamente, false en caso contrario.</returns>
        public bool CompleteMission(int userMissionId)
        {
            string query = @"UPDATE UserMissions SET Status = 'Completed', CompletedDate = GETDATE() 
                           WHERE UserMissionId = @UserMissionId AND Status = 'Pending'";

            SqlParameter[] parameters = { new SqlParameter("@UserMissionId", userMissionId) };

            int rowsAffected = dbConnection.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }

        /// <summary>
        /// Verifica si un usuario ya tiene asignada una misión específica.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <param name="missionId">ID de la misión.</param>
        /// <returns>True si ya está asignada, false en caso contrario.</returns>
        public bool IsMissionAssigned(int userId, int missionId)
        {
            string query = "SELECT COUNT(*) FROM UserMissions WHERE UserId = @UserId AND MissionId = @MissionId";
            SqlParameter[] parameters = {
                new SqlParameter("@UserId", userId),
                new SqlParameter("@MissionId", missionId)
            };

            object result = dbConnection.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result) > 0;
        }

        /// <summary>
        /// Obtiene el progreso de misiones de un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <returns>Objeto MissionProgress con estadísticas.</returns>
        public MissionProgress GetUserProgress(int userId)
        {
            string query = @"
                SELECT 
                    COUNT(*) as TotalMissions,
                    SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) as CompletedMissions,
                    SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) as PendingMissions,
                    SUM(CASE WHEN Status = 'Expired' THEN 1 ELSE 0 END) as ExpiredMissions,
                    (SELECT ISNULL(SUM(m.RewardPoints), 0) FROM UserMissions um INNER JOIN Missions m ON um.MissionId = m.MissionId WHERE um.UserId = @UserId AND um.Status = 'Completed') as TotalPoints
                FROM UserMissions 
                WHERE UserId = @UserId";

            SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };

            using (SqlCommand command = new SqlCommand(query, dbConnection.Connection))
            {
                command.Parameters.AddRange(parameters);
                dbConnection.OpenConnection();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int totalMissions = Convert.ToInt32(reader["TotalMissions"]);
                        int completedMissions = Convert.ToInt32(reader["CompletedMissions"]);
                        int pendingMissions = Convert.ToInt32(reader["PendingMissions"]);
                        int expiredMissions = Convert.ToInt32(reader["ExpiredMissions"]);
                        int totalPoints = Convert.ToInt32(reader["TotalPoints"]);

                        return new MissionProgress(userId, totalMissions, completedMissions, pendingMissions, expiredMissions, totalPoints);
                    }
                }

                dbConnection.CloseConnection();
            }

            return new MissionProgress(userId, 0, 0, 0, 0, 0);
        }
    }
}