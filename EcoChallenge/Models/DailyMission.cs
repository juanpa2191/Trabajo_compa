using System;

namespace EcoChallenge.Models
{
    /// <summary>
    /// Clase derivada de Mission para misiones diarias.
    /// Aplica el principio de herencia.
    /// </summary>
    public class DailyMission : Mission
    {
        /// <summary>
        /// Fecha de la misión diaria.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Constructor de DailyMission.
        /// </summary>
        /// <param name="id">Identificador único.</param>
        /// <param name="title">Título.</param>
        /// <param name="description">Descripción.</param>
        /// <param name="rewardPoints">Puntos de recompensa.</param>
        /// <param name="date">Fecha de la misión.</param>
        public DailyMission(int id, string title, string description, int rewardPoints, DateTime date)
            : base(id, title, description, rewardPoints)
        {
            Date = date;
        }

        /// <summary>
        /// Implementación del método Complete para misiones diarias.
        /// </summary>
        public override void Complete()
        {
            Status = "Completada";
            // Lógica adicional para completar misión diaria
        }
    }
}