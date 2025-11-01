using System;

namespace EcoChallenge.Models
{
    /// <summary>
    /// Clase que representa a un usuario del sistema.
    /// Aplica el principio de encapsulamiento.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Identificador único del usuario.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre de usuario único.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Correo electrónico del usuario.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Hash de la contraseña.
        /// </summary>
        public string PasswordHash { get; set; }

        /// <summary>
        /// Puntos totales acumulados.
        /// </summary>
        public int TotalPoints { get; set; }

        /// <summary>
        /// Fecha de creación de la cuenta.
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Constructor de User.
        /// </summary>
        /// <param name="id">Identificador único.</param>
        /// <param name="username">Nombre de usuario.</param>
        /// <param name="email">Correo electrónico.</param>
        /// <param name="passwordHash">Hash de contraseña.</param>
        /// <param name="totalPoints">Puntos totales.</param>
        /// <param name="createdDate">Fecha de creación.</param>
        public User(int id, string username, string email, string passwordHash, int totalPoints, DateTime createdDate)
        {
            Id = id;
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            TotalPoints = totalPoints;
            CreatedDate = createdDate;
        }

        /// <summary>
        /// Método para agregar puntos al usuario.
        /// </summary>
        /// <param name="points">Puntos a agregar.</param>
        public void AddPoints(int points)
        {
            if (points > 0)
            {
                TotalPoints += points;
            }
        }

        /// <summary>
        /// Método para verificar si el usuario puede canjear una recompensa.
        /// </summary>
        /// <param name="requiredPoints">Puntos requeridos.</param>
        /// <returns>True si puede canjear, false en caso contrario.</returns>
        public bool CanRedeemReward(int requiredPoints)
        {
            return TotalPoints >= requiredPoints;
        }
    }
}