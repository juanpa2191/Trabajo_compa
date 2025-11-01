using System;

namespace EcoChallenge.Models
{
    /// <summary>
    /// Clase que representa una recompensa disponible.
    /// Aplica el principio de encapsulamiento.
    /// </summary>
    public class Reward
    {
        /// <summary>
        /// Identificador único de la recompensa.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identificador del usuario propietario.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Tipo de recompensa.
        /// </summary>
        public string RewardType { get; set; }

        /// <summary>
        /// Descripción de la recompensa.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Puntos requeridos para canjear.
        /// </summary>
        public int PointsRequired { get; set; }

        /// <summary>
        /// Indica si la recompensa ha sido canjeada.
        /// </summary>
        public bool IsRedeemed { get; set; }

        /// <summary>
        /// Fecha de canje (null si no ha sido canjeada).
        /// </summary>
        public DateTime? RedeemedDate { get; set; }

        /// <summary>
        /// Constructor de Reward.
        /// </summary>
        /// <param name="id">Identificador único.</param>
        /// <param name="userId">ID del usuario.</param>
        /// <param name="rewardType">Tipo de recompensa.</param>
        /// <param name="description">Descripción.</param>
        /// <param name="pointsRequired">Puntos requeridos.</param>
        /// <param name="isRedeemed">Si está canjeada.</param>
        /// <param name="redeemedDate">Fecha de canje.</param>
        public Reward(int id, int userId, string rewardType, string description, int pointsRequired, bool isRedeemed, DateTime? redeemedDate)
        {
            Id = id;
            UserId = userId;
            RewardType = rewardType;
            Description = description;
            PointsRequired = pointsRequired;
            IsRedeemed = isRedeemed;
            RedeemedDate = redeemedDate;
        }

        /// <summary>
        /// Método para canjear la recompensa.
        /// </summary>
        public void Redeem()
        {
            if (!IsRedeemed)
            {
                IsRedeemed = true;
                RedeemedDate = DateTime.Now;
            }
        }

        /// <summary>
        /// Método para verificar si la recompensa está disponible.
        /// </summary>
        /// <returns>True si no ha sido canjeada, false en caso contrario.</returns>
        public bool IsAvailable()
        {
            return !IsRedeemed;
        }
    }
}