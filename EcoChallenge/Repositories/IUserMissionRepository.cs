using System.Collections.Generic;
using EcoChallenge.Models;

namespace EcoChallenge.Repositories
{
    /// <summary>
    /// Interfaz para el repositorio de relaciones usuario-misión.
    /// Define las operaciones CRUD para la entidad UserMission.
    /// </summary>
    public interface IUserMissionRepository
    {
        /// <summary>
        /// Obtiene una relación usuario-misión por su ID.
        /// </summary>
        /// <param name="userMissionId">ID de la relación.</param>
        /// <returns>Relación encontrada o null.</returns>
        UserMission GetById(int userMissionId);

        /// <summary>
        /// Obtiene todas las misiones asignadas a un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <returns>Lista de relaciones usuario-misión.</returns>
        List<UserMission> GetByUserId(int userId);

        /// <summary>
        /// Obtiene todas las relaciones usuario-misión para una misión específica.
        /// </summary>
        /// <param name="missionId">ID de la misión.</param>
        /// <returns>Lista de relaciones usuario-misión.</returns>
        List<UserMission> GetByMissionId(int missionId);

        /// <summary>
        /// Asigna una misión a un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <param name="missionId">ID de la misión.</param>
        /// <returns>ID de la relación creada.</returns>
        int AssignMission(int userId, int missionId);

        /// <summary>
        /// Completa una misión para un usuario.
        /// </summary>
        /// <param name="userMissionId">ID de la relación usuario-misión.</param>
        /// <returns>True si se completó correctamente, false en caso contrario.</returns>
        bool CompleteMission(int userMissionId);

        /// <summary>
        /// Verifica si un usuario ya tiene asignada una misión específica.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <param name="missionId">ID de la misión.</param>
        /// <returns>True si ya está asignada, false en caso contrario.</returns>
        bool IsMissionAssigned(int userId, int missionId);

        /// <summary>
        /// Obtiene el progreso de misiones de un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <returns>Objeto MissionProgress con estadísticas.</returns>
        MissionProgress GetUserProgress(int userId);
    }
}