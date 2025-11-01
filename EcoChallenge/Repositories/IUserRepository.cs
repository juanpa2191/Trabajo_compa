using System.Collections.Generic;
using EcoChallenge.Models;

namespace EcoChallenge.Repositories
{
    /// <summary>
    /// Interfaz para el repositorio de usuarios.
    /// Define las operaciones CRUD para la entidad User.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Obtiene un usuario por su ID.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <returns>Usuario encontrado o null.</returns>
        User GetById(int userId);

        /// <summary>
        /// Obtiene un usuario por su nombre de usuario.
        /// </summary>
        /// <param name="username">Nombre de usuario.</param>
        /// <returns>Usuario encontrado o null.</returns>
        User GetByUsername(string username);

        /// <summary>
        /// Obtiene todos los usuarios.
        /// </summary>
        /// <returns>Lista de usuarios.</returns>
        List<User> GetAll();

        /// <summary>
        /// Agrega un nuevo usuario.
        /// </summary>
        /// <param name="user">Usuario a agregar.</param>
        /// <returns>ID del usuario agregado.</returns>
        int Add(User user);

        /// <summary>
        /// Actualiza un usuario existente.
        /// </summary>
        /// <param name="user">Usuario a actualizar.</param>
        /// <returns>True si se actualizó correctamente, false en caso contrario.</returns>
        bool Update(User user);

        /// <summary>
        /// Elimina un usuario por su ID.
        /// </summary>
        /// <param name="userId">ID del usuario a eliminar.</param>
        /// <returns>True si se eliminó correctamente, false en caso contrario.</returns>
        bool Delete(int userId);

        /// <summary>
        /// Verifica si existe un usuario con el nombre de usuario especificado.
        /// </summary>
        /// <param name="username">Nombre de usuario.</param>
        /// <returns>True si existe, false en caso contrario.</returns>
        bool Exists(string username);

        /// <summary>
        /// Valida las credenciales de un usuario.
        /// </summary>
        /// <param name="username">Nombre de usuario.</param>
        /// <param name="passwordHash">Hash de la contraseña.</param>
        /// <returns>True si las credenciales son válidas, false en caso contrario.</returns>
        bool ValidateCredentials(string username, string passwordHash);
    }
}