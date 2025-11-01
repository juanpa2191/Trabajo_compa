using System;
using EcoChallenge.Models;

namespace EcoChallenge.Factories
{
    /// <summary>
    /// Clase concreta que implementa el patrón Factory para crear misiones.
    /// </summary>
    public class MissionFactory : IMissionFactory
    {
        /// <summary>
        /// Implementación del método CreateMission.
        /// Crea instancias de Mission basadas en el tipo especificado.
        /// </summary>
        /// <param name="type">Tipo de misión.</param>
        /// <param name="id">Identificador único.</param>
        /// <param name="title">Título.</param>
        /// <param name="description">Descripción.</param>
        /// <param name="rewardPoints">Puntos de recompensa.</param>
        /// <param name="additionalParam">Parámetro adicional.</param>
        /// <returns>Instancia de Mission.</returns>
        public Mission CreateMission(string type, int id, string title, string description, int rewardPoints, object additionalParam)
        {
            switch (type.ToLower())
            {
                case "daily":
                    if (additionalParam is DateTime date)
                    {
                        return new DailyMission(id, title, description, rewardPoints, date);
                    }
                    throw new ArgumentException("Para misiones diarias, additionalParam debe ser DateTime.");

                case "weekly":
                    if (additionalParam is int week)
                    {
                        return new WeeklyMission(id, title, description, rewardPoints, week);
                    }
                    throw new ArgumentException("Para misiones semanales, additionalParam debe ser int (semana).");

                default:
                    throw new ArgumentException("Tipo de misión no válido. Use 'daily' o 'weekly'.");
            }
        }
    }
}