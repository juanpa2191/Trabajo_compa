using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EcoChallenge.Models;
using EcoChallenge.Factories;

namespace EcoChallenge.Forms
{
    public partial class MainForm : Form
    {
        private List<Mission> missions = new List<Mission>();
        private IMissionFactory missionFactory = new MissionFactory();

        public MainForm()
        {
            InitializeComponent();
            LoadMissions();
        }

        private void LoadMissions()
        {
            // Crear misiones usando el patrón Factory
            missions.Add(missionFactory.CreateMission("daily", 1, "Recicla una botella", "Recicla al menos una botella de plástico hoy.", 10, DateTime.Today));
            missions.Add(missionFactory.CreateMission("daily", 2, "Usa transporte público", "Utiliza transporte público en lugar de coche particular.", 15, DateTime.Today));
            missions.Add(missionFactory.CreateMission("weekly", 3, "Planta un árbol", "Planta un árbol en tu comunidad o jardín.", 50, 45));

            RefreshMissionsList();
        }

        private void RefreshMissionsList()
        {
            lstMissions.Items.Clear();
            foreach (var mission in missions)
            {
                lstMissions.Items.Add($"{mission.Title} - {mission.RewardPoints} puntos - Estado: {mission.Status}");
            }
        }

        private void btnCompleteMission_Click(object sender, EventArgs e)
        {
            if (lstMissions.SelectedIndex >= 0)
            {
                var selectedMission = missions[lstMissions.SelectedIndex];
                if (selectedMission.Status != "Completada")
                {
                    selectedMission.Complete();
                    MessageBox.Show($"¡Misión '{selectedMission.Title}' completada! Ganaste {selectedMission.RewardPoints} puntos.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshMissionsList();
                }
                else
                {
                    MessageBox.Show("Esta misión ya está completada.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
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