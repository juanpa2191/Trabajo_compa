using System.Collections.Generic;
using EcoChallenge.Models;

namespace EcoChallenge.Repositories
{
    /// <summary>
    /// Interfaz para el repositorio de misiones.
    /// Define las operaciones CRUD para la entidad Mission.
    /// </summary>
    public interface IMissionRepository
    {
        /// <summary>
        /// Obtiene una misión por su ID.
        /// </summary>
        /// <param name="missionId">ID de la misión.</param>
        /// <returns>Misión encontrada o null.</returns>
        Mission GetById(int missionId);

        /// <summary>
        /// Obtiene todas las misiones activas.
        /// </summary>
        /// <returns>Lista de misiones activas.</returns>
        List<Mission> GetActiveMissions();

        /// <summary>
        /// Obtiene misiones por tipo.
        /// </summary>
        /// <param name="missionType">Tipo de misión ("Daily" o "Weekly").</param>
        /// <returns>Lista de misiones del tipo especificado.</returns>
        List<Mission> GetByType(string missionType);

        /// <summary>
        /// Agrega una nueva misión.
        /// </summary>
        /// <param name="mission">Misión a agregar.</param>
        /// <returns>ID de la misión agregada.</returns>
        int Add(Mission mission);

        /// <summary>
        /// Actualiza una misión existente.
        /// </summary>
        /// <param name="mission">Misión a actualizar.</param>
        /// <returns>True si se actualizó correctamente, false en caso contrario.</returns>
        bool Update(Mission mission);

        /// <summary>
        /// Desactiva una misión por su ID.
        /// </summary>
        /// <param name="missionId">ID de la misión a desactivar.</param>
        /// <returns>True si se desactivó correctamente, false en caso contrario.</returns>
        bool Deactivate(int missionId);
    }
}