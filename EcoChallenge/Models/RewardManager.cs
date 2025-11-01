using System.Collections.Generic;

namespace EcoChallenge.Models
{
    /// <summary>
    /// Clase que gestiona las recompensas disponibles.
    /// Aplica el principio de encapsulamiento.
    /// </summary>
    public class RewardManager
    {
        /// <summary>
        /// Lista de recompensas disponibles.
        /// </summary>
        private List<Reward> availableRewards;

        /// <summary>
        /// Constructor de RewardManager.
        /// Inicializa las recompensas disponibles.
        /// </summary>
        public RewardManager()
        {
            availableRewards = new List<Reward>
            {
                new Reward(1, 0, "Descuento tienda", "Descuento del 10% en tienda ecológica", 100, false, null),
                new Reward(2, 0, "Certificado", "Certificado de compromiso ambiental", 150, false, null),
                new Reward(3, 0, "Producto gratis", "Producto ecológico gratis", 200, false, null),
                new Reward(4, 0, "Donación", "Donación a causa ambiental", 50, false, null),
                new Reward(5, 0, "Insignia", "Insignia digital de ecologista", 75, false, null)
            };
        }

        /// <summary>
        /// Método para obtener todas las recompensas disponibles.
        /// </summary>
        /// <returns>Lista de recompensas disponibles.</returns>
        public List<Reward> GetAvailableRewards()
        {
            return availableRewards.FindAll(r => r.IsAvailable());
        }

        /// <summary>
        /// Método para obtener una recompensa por ID.
        /// </summary>
        /// <param name="rewardId">ID de la recompensa.</param>
        /// <returns>Recompensa encontrada o null.</returns>
        public Reward GetRewardById(int rewardId)
        {
            return availableRewards.Find(r => r.Id == rewardId);
        }

        /// <summary>
        /// Método para verificar si un usuario puede canjear una recompensa.
        /// </summary>
        /// <param name="user">Usuario.</param>
        /// <param name="rewardId">ID de la recompensa.</param>
        /// <returns>True si puede canjear, false en caso contrario.</returns>
        public bool CanUserRedeemReward(User user, int rewardId)
        {
            var reward = GetRewardById(rewardId);
            return reward != null && reward.IsAvailable() && user.CanRedeemReward(reward.PointsRequired);
        }

        /// <summary>
        /// Método para canjear una recompensa para un usuario.
        /// </summary>
        /// <param name="user">Usuario.</param>
        /// <param name="rewardId">ID de la recompensa.</param>
        /// <returns>True si el canje fue exitoso, false en caso contrario.</returns>
        public bool RedeemReward(User user, int rewardId)
        {
            if (CanUserRedeemReward(user, rewardId))
            {
                var reward = GetRewardById(rewardId);
                reward.Redeem();
                user.AddPoints(-reward.PointsRequired); // Restar puntos
                return true;
            }
            return false;
        }
    }
}