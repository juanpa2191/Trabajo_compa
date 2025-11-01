using System;

namespace EcoChallenge.Models
{
    /// <summary>
    /// Clase que representa la relación entre usuario y misión.
    /// Aplica el principio de encapsulamiento.
    /// </summary>
    public class UserMission
    {
        /// <summary>
        /// Identificador único de la relación usuario-misión.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identificador del usuario.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Identificador de la misión.
        /// </summary>
        public int MissionId { get; set; }

        /// <summary>
        /// Fecha de asignación de la misión.
        /// </summary>
        public DateTime AssignedDate { get; set; }

        /// <summary>
        /// Fecha de completación (null si no completada).
        /// </summary>
        public DateTime? CompletedDate { get; set; }

        /// <summary>
        /// Estado de la misión para este usuario.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Constructor de UserMission.
        /// </summary>
        /// <param name="id">Identificador único.</param>
        /// <param name="userId">ID del usuario.</param>
        /// <param name="missionId">ID de la misión.</param>
        /// <param name="assignedDate">Fecha de asignación.</param>
        /// <param name="completedDate">Fecha de completación.</param>
        /// <param name="status">Estado.</param>
        public UserMission(int id, int userId, int missionId, DateTime assignedDate, DateTime? completedDate, string status)
        {
            Id = id;
            UserId = userId;
            MissionId = missionId;
            AssignedDate = assignedDate;
            CompletedDate = completedDate;
            Status = status;
        }

        /// <summary>
        /// Método para marcar la misión como completada.
        /// </summary>
        public void Complete()
        {
            if (Status != "Completed")
            {
                Status = "Completed";
                CompletedDate = DateTime.Now;
            }
        }

        /// <summary>
        /// Método para verificar si la misión está completada.
        /// </summary>
        /// <returns>True si está completada, false en caso contrario.</returns>
        public bool IsCompleted()
        {
            return Status == "Completed";
        }

        /// <summary>
        /// Método para verificar si la misión ha expirado.
        /// </summary>
        /// <returns>True si ha expirado, false en caso contrario.</returns>
        public bool IsExpired()
        {
            return Status == "Expired";
        }
    }
}