using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EcoChallenge.Data;
using EcoChallenge.Models;
using EcoChallenge.Factories;

namespace EcoChallenge.Repositories
{
    /// <summary>
    /// Implementación del repositorio de misiones.
    /// Maneja todas las operaciones CRUD para la entidad Mission.
    /// </summary>
    public class MissionRepository : IMissionRepository
    {
        private readonly DbConnection dbConnection;
        private readonly IMissionFactory missionFactory;

        /// <summary>
        /// Constructor del repositorio.
        /// </summary>
        public MissionRepository()
        {
            dbConnection = DbConnection.Instance;
            missionFactory = new MissionFactory();
        }

        /// <summary>
        /// Obtiene una misión por su ID.
        /// </summary>
        /// <param name="missionId">ID de la misión.</param>
        /// <returns>Misión encontrada o null.</returns>
        public Mission GetById(int missionId)
        {
            string query = "SELECT MissionId, Title, Description, RewardPoints, MissionType, IsActive FROM Missions WHERE MissionId = @MissionId";
            SqlParameter[] parameters = { new SqlParameter("@MissionId", missionId) };

            using (SqlCommand command = new SqlCommand(query, dbConnection.Connection))
            {
                command.Parameters.AddRange(parameters);
                dbConnection.OpenConnection();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string type = reader["MissionType"].ToString();
                        object additionalParam = type == "Daily" ? (object)DateTime.Today : (object)DateTime.Now.Year;

                        return missionFactory.CreateMission(
                            type.ToLower(),
                            (int)reader["MissionId"],
                            reader["Title"].ToString(),
                            reader["Description"].ToString(),
                            (int)reader["RewardPoints"],
                            additionalParam
                        );
                    }
                }

                dbConnection.CloseConnection();
            }

            return null;
        }

        /// <summary>
        /// Obtiene todas las misiones activas.
        /// </summary>
        /// <returns>Lista de misiones activas.</returns>
        public List<Mission> GetActiveMissions()
        {
            List<Mission> missions = new List<Mission>();
            string query = "SELECT MissionId, Title, Description, RewardPoints, MissionType, IsActive FROM Missions WHERE IsActive = 1";

            using (SqlCommand command = new SqlCommand(query, dbConnection.Connection))
            {
                dbConnection.OpenConnection();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string type = reader["MissionType"].ToString();
                        object additionalParam = type == "Daily" ? (object)DateTime.Today : (object)DateTime.Now.Year;

                        missions.Add(missionFactory.CreateMission(
                            type.ToLower(),
                            (int)reader["MissionId"],
                            reader["Title"].ToString(),
                            reader["Description"].ToString(),
                            (int)reader["RewardPoints"],
                            additionalParam
                        ));
                    }
                }

                dbConnection.CloseConnection();
            }

            return missions;
        }

        /// <summary>
        /// Obtiene misiones por tipo.
        /// </summary>
        /// <param name="missionType">Tipo de misión ("Daily" o "Weekly").</param>
        /// <returns>Lista de misiones del tipo especificado.</returns>
        public List<Mission> GetByType(string missionType)
        {
            List<Mission> missions = new List<Mission>();
            string query = "SELECT MissionId, Title, Description, RewardPoints, MissionType, IsActive FROM Missions WHERE MissionType = @MissionType AND IsActive = 1";
            SqlParameter[] parameters = { new SqlParameter("@MissionType", missionType) };

            using (SqlCommand command = new SqlCommand(query, dbConnection.Connection))
            {
                command.Parameters.AddRange(parameters);
                dbConnection.OpenConnection();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string type = reader["MissionType"].ToString();
                        object additionalParam = type == "Daily" ? (object)DateTime.Today : (object)DateTime.Now.Year;

                        missions.Add(missionFactory.CreateMission(
                            type.ToLower(),
                            (int)reader["MissionId"],
                            reader["Title"].ToString(),
                            reader["Description"].ToString(),
                            (int)reader["RewardPoints"],
                            additionalParam
                        ));
                    }
                }

                dbConnection.CloseConnection();
            }

            return missions;
        }

        /// <summary>
        /// Agrega una nueva misión.
        /// </summary>
        /// <param name="mission">Misión a agregar.</param>
        /// <returns>ID de la misión agregada.</returns>
        public int Add(Mission mission)
        {
            string missionType = mission is DailyMission ? "Daily" : "Weekly";
            string query = @"INSERT INTO Missions (Title, Description, RewardPoints, MissionType, IsActive) 
                           VALUES (@Title, @Description, @RewardPoints, @MissionType, 1);
                           SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = {
                new SqlParameter("@Title", mission.Title),
                new SqlParameter("@Description", mission.Description),
                new SqlParameter("@RewardPoints", mission.RewardPoints),
                new SqlParameter("@MissionType", missionType)
            };

            object result = dbConnection.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        /// <summary>
        /// Actualiza una misión existente.
        /// </summary>
        /// <param name="mission">Misión a actualizar.</param>
        /// <returns>True si se actualizó correctamente, false en caso contrario.</returns>
        public bool Update(Mission mission)
        {
            string missionType = mission is DailyMission ? "Daily" : "Weekly";
            string query = @"UPDATE Missions SET Title = @Title, Description = @Description, 
                           RewardPoints = @RewardPoints, MissionType = @MissionType 
                           WHERE MissionId = @MissionId";

            SqlParameter[] parameters = {
                new SqlParameter("@MissionId", mission.Id),
                new SqlParameter("@Title", mission.Title),
                new SqlParameter("@Description", mission.Description),
                new SqlParameter("@RewardPoints", mission.RewardPoints),
                new SqlParameter("@MissionType", missionType)
            };

            int rowsAffected = dbConnection.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }

        /// <summary>
        /// Desactiva una misión por su ID.
        /// </summary>
        /// <param name="missionId">ID de la misión a desactivar.</param>
        /// <returns>True si se desactivó correctamente, false en caso contrario.</returns>
        public bool Deactivate(int missionId)
        {
            string query = "UPDATE Missions SET IsActive = 0 WHERE MissionId = @MissionId";
            SqlParameter[] parameters = { new SqlParameter("@MissionId", missionId) };

            int rowsAffected = dbConnection.ExecuteNonQuery(query, parameters);
            return rowsAffected > 0;
        }
    }
}