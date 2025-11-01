using System;

namespace EcoChallenge.Models
{
    /// <summary>
    /// Clase base abstracta para representar una misión ecológica.
    /// Aplica el principio de abstracción de la POO.
    /// </summary>
    public abstract class Mission
    {
        /// <summary>
        /// Identificador único de la misión.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Título de la misión.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Descripción de la misión.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Puntos de recompensa por completar la misión.
        /// </summary>
        public int RewardPoints { get; set; }

        /// <summary>
        /// Estado de la misión (pendiente, completada, etc.).
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Constructor de la clase Mission.
        /// </summary>
        /// <param name="id">Identificador único.</param>
        /// <param name="title">Título de la misión.</param>
        /// <param name="description">Descripción.</param>
        /// <param name="rewardPoints">Puntos de recompensa.</param>
        protected Mission(int id, string title, string description, int rewardPoints)
        {
            Id = id;
            Title = title;
            Description = description;
            RewardPoints = rewardPoints;
            Status = "Pendiente";
        }

        /// <summary>
        /// Método abstracto para completar la misión.
        /// Aplica el principio de polimorfismo.
        /// </summary>
        public abstract void Complete();
    }
}