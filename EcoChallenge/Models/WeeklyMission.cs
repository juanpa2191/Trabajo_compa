using System;

namespace EcoChallenge.Models
{
    /// <summary>
    /// Clase derivada de Mission para misiones semanales.
    /// Aplica el principio de herencia.
    /// </summary>
    public class WeeklyMission : Mission
    {
        /// <summary>
        /// Semana de la misión semanal.
        /// </summary>
        public int Week { get; set; }

        /// <summary>
        /// Constructor de WeeklyMission.
        /// </summary>
        /// <param name="id">Identificador único.</param>
        /// <param name="title">Título.</param>
        /// <param name="description">Descripción.</param>
        /// <param name="rewardPoints">Puntos de recompensa.</param>
        /// <param name="week">Número de semana.</param>
        public WeeklyMission(int id, string title, string description, int rewardPoints, int week)
            : base(id, title, description, rewardPoints)
        {
            Week = week;
        }

        /// <summary>
        /// Implementación del método Complete para misiones semanales.
        /// </summary>
        public override void Complete()
        {
            Status = "Completada";
            // Lógica adicional para completar misión semanal
        }
    }
}