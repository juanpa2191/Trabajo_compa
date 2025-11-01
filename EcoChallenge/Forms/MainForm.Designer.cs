namespace EcoChallenge.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lstMissions = new System.Windows.Forms.ListBox();
            this.btnCompleteMission = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(120, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(130, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "EcoChallenge";
            //
            // lstMissions
            //
            this.lstMissions.FormattingEnabled = true;
            this.lstMissions.ItemHeight = 15;
            this.lstMissions.Location = new System.Drawing.Point(50, 80);
            this.lstMissions.Name = "lstMissions";
            this.lstMissions.Size = new System.Drawing.Size(300, 134);
            this.lstMissions.TabIndex = 1;
            //
            // btnCompleteMission
            //
            this.btnCompleteMission.Location = new System.Drawing.Point(100, 230);
            this.btnCompleteMission.Name = "btnCompleteMission";
            this.btnCompleteMission.Size = new System.Drawing.Size(120, 30);
            this.btnCompleteMission.TabIndex = 2;
            this.btnCompleteMission.Text = "Completar Misión";
            this.btnCompleteMission.UseVisualStyleBackColor = true;
            this.btnCompleteMission.Click += new System.EventHandler(this.btnCompleteMission_Click);
            //
            // btnLogout
            //
            this.btnLogout.Location = new System.Drawing.Point(240, 230);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(75, 30);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Cerrar Sesión";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            //
            // lblWelcome
            //
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(50, 50);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(200, 15);
            this.lblWelcome.TabIndex = 4;
            this.lblWelcome.Text = "¡Bienvenido! Selecciona una misión:";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 280);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnCompleteMission);
            this.Controls.Add(this.lstMissions);
            this.Controls.Add(this.lblTitle);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EcoChallenge - Misiones";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ListBox lstMissions;
        private System.Windows.Forms.Button btnCompleteMission;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblWelcome;
    }
}