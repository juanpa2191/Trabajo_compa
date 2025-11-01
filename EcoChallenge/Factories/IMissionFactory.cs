using EcoChallenge.Models;

namespace EcoChallenge.Factories
{
    /// <summary>
    /// Interfaz para el patrón Factory de misiones.
    /// Define el contrato para crear misiones.
    /// </summary>
    public interface IMissionFactory
    {
        /// <summary>
        /// Crea una misión basada en el tipo especificado.
        /// </summary>
        /// <param name="type">Tipo de misión ("daily" o "weekly").</param>
        /// <param name="id">Identificador único.</param>
        /// <param name="title">Título de la misión.</param>
        /// <param name="description">Descripción.</param>
        /// <param name="rewardPoints">Puntos de recompensa.</param>
        /// <param name="additionalParam">Parámetro adicional (fecha para daily, semana para weekly).</param>
        /// <returns>Instancia de Mission creada.</returns>
        Mission CreateMission(string type, int id, string title, string description, int rewardPoints, object additionalParam);
    }
}