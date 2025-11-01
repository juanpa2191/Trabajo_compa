using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EcoChallenge.Models;
using EcoChallenge.Repositories;

namespace EcoChallenge.Forms
{
    public partial class MainForm : Form
    {
        private User currentUser;
        private List<Mission> availableMissions = new List<Mission>();
        private readonly IMissionRepository missionRepository;
        private readonly IUserMissionRepository userMissionRepository;
        private readonly IUserRepository userRepository;

        public MainForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            missionRepository = new MissionRepository();
            userMissionRepository = new UserMissionRepository();
            userRepository = new UserRepository();
            LoadMissions();
            UpdateUserInfo();
        }

        private void LoadMissions()
        {
            try
            {
                // Obtener misiones activas de la base de datos
                availableMissions = missionRepository.GetActiveMissions();

                // Para cada misión, verificar si ya está asignada al usuario
                RefreshMissionsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar misiones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshMissionsList()
        {
            lstMissions.Items.Clear();
            foreach (var mission in availableMissions)
            {
                // Verificar si la misión ya está asignada al usuario
                bool isAssigned = userMissionRepository.IsMissionAssigned(currentUser.Id, mission.Id);
                string status = isAssigned ? "Asignada" : "Disponible";
                lstMissions.Items.Add($"{mission.Title} - {mission.RewardPoints} puntos - Estado: {status}");
            }
        }

        private void UpdateUserInfo()
        {
            lblWelcome.Text = $"¡Bienvenido {currentUser.Username}! Puntos: {currentUser.TotalPoints}";
        }

        private void btnCompleteMission_Click(object sender, EventArgs e)
        {
            if (lstMissions.SelectedIndex >= 0)
            {
                try
                {
                    var selectedMission = availableMissions[lstMissions.SelectedIndex];

                    // Verificar si la misión ya está asignada
                    if (!userMissionRepository.IsMissionAssigned(currentUser.Id, selectedMission.Id))
                    {
                        // Asignar la misión al usuario
                        userMissionRepository.AssignMission(currentUser.Id, selectedMission.Id);
                        MessageBox.Show($"Misión '{selectedMission.Title}' asignada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Completar la misión
                        var userMissions = userMissionRepository.GetByUserId(currentUser.Id);
                        var userMission = userMissions.Find(um => um.MissionId == selectedMission.Id && !um.IsCompleted());

                        if (userMission != null)
                        {
                            if (userMissionRepository.CompleteMission(userMission.Id))
                            {
                                // Actualizar puntos del usuario
                                currentUser.AddPoints(selectedMission.RewardPoints);
                                userRepository.Update(currentUser);

                                MessageBox.Show($"¡Misión '{selectedMission.Title}' completada! Ganaste {selectedMission.RewardPoints} puntos.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                UpdateUserInfo();
                            }
                            else
                            {
                                MessageBox.Show("Error al completar la misión.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Esta misión ya está completada.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    RefreshMissionsList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al procesar la misión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor selecciona una misión.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}