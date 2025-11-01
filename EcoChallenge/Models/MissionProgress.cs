using System;

namespace EcoChallenge.Models
{
    /// <summary>
    /// Clase que representa el progreso de un usuario en las misiones.
    /// Aplica el principio de encapsulamiento.
    /// </summary>
    public class MissionProgress
    {
        /// <summary>
        /// Identificador del usuario.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Total de misiones asignadas.
        /// </summary>
        public int TotalMissions { get; set; }

        /// <summary>
        /// Misiones completadas.
        /// </summary>
        public int CompletedMissions { get; set; }

        /// <summary>
        /// Misiones pendientes.
        /// </summary>
        public int PendingMissions { get; set; }

        /// <summary>
        /// Misiones expiradas.
        /// </summary>
        public int ExpiredMissions { get; set; }

        /// <summary>
        /// Puntos totales acumulados.
        /// </summary>
        public int TotalPoints { get; set; }

        /// <summary>
        /// Constructor de MissionProgress.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <param name="totalMissions">Total de misiones.</param>
        /// <param name="completedMissions">Misiones completadas.</param>
        /// <param name="pendingMissions">Misiones pendientes.</param>
        /// <param name="expiredMissions">Misiones expiradas.</param>
        /// <param name="totalPoints">Puntos totales.</param>
        public MissionProgress(int userId, int totalMissions, int completedMissions, int pendingMissions, int expiredMissions, int totalPoints)
        {
            UserId = userId;
            TotalMissions = totalMissions;
            CompletedMissions = completedMissions;
            PendingMissions = pendingMissions;
            ExpiredMissions = expiredMissions;
            TotalPoints = totalPoints;
        }

        /// <summary>
        /// Método para calcular el porcentaje de completación.
        /// </summary>
        /// <returns>Porcentaje de completación.</returns>
        public double GetCompletionPercentage()
        {
            return TotalMissions > 0 ? (double)CompletedMissions / TotalMissions * 100 : 0;
        }

        /// <summary>
        /// Método para obtener el nivel del usuario basado en puntos.
        /// </summary>
        /// <returns>Nivel del usuario.</returns>
        public string GetUserLevel()
        {
            if (TotalPoints >= 500) return "Experto";
            if (TotalPoints >= 200) return "Avanzado";
            if (TotalPoints >= 50) return "Intermedio";
            return "Principiante";
        }
    }
}