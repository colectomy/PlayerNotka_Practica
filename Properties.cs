using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Player_Danilova.PlaylistForm;

namespace Player_Danilova
{
    public partial class PropertiesPlayer : Form
    {
        private PlayerNotka _mainPlayer;
        private bool isFormLoading = true;
        public PropertiesPlayer(PlayerNotka mainPlayer)
        {
            InitializeComponent();
            _mainPlayer = mainPlayer;
            cmbSleepTimer.Items.Add("Выключено");   
            cmbSleepTimer.Items.Add("15 минут"); 
            cmbSleepTimer.Items.Add("30 минут"); 
            cmbSleepTimer.Items.Add("1 час"); 
            cmbSleepTimer.Items.Add("2 часа");
            cmbSleepTimer.SelectedIndex = 0;
            this.Opacity = AppSettings.GlobalOpacity;
            if (AppSettings.IsDarkTheme)
            {
                chkDark.Checked = true;
                chkLight.Checked = false;
            }
            else
            {
                chkLight.Checked = true; 
                chkDark.Checked = false;
            }

         isFormLoading = false;
        }

        private void Back_Click(object sender, EventArgs e)
        {
            if (_mainPlayer != null)
            {
                _mainPlayer.Show();
            }
            this.Close();
        }
        private void chkCompactMode_CheckedChanged(object sender, EventArgs e)
        {
            if (_mainPlayer != null)
            {
                _mainPlayer.SetCompactMode(chkCompactMode.Checked);
            this.Hide();
        }
        }


        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void LightStyle_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLight.Checked)
            {
                chkDark.Checked = false;
                SetTheme(false); 
            }
        }

        private void BlackStyle_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDark.Checked)
            {
                chkLight.Checked = false;
                SetTheme(true); 

            }
        }
        private void SetTheme(bool isDark)
        {
            AppSettings.IsDarkTheme = isDark;
            if (isDark)
            {
                this.BackColor = Color.FromArgb(40, 40, 40);
                this.ForeColor = Color.White;
                if (pictureBox2 != null) pictureBox2.Image = Properties.Resources.DarkBackground;

                if (_mainPlayer != null)
                {
                    AppSettings.ApplyThemeToControls(_mainPlayer, true);
                    _mainPlayer.BackColor = Color.FromArgb(40, 40, 40);
                    _mainPlayer.ForeColor = Color.White;
                    if (_mainPlayer.pictureBox1 != null)
                        _mainPlayer.pictureBox1.Image = Properties.Resources.DarkBackground;
                }
            }
            else
            {
                AppSettings.ApplyThemeToControls(_mainPlayer, false);
                this.BackColor = Color.WhiteSmoke;
                this.ForeColor = Color.Black;
                if (pictureBox2 != null) pictureBox2.Image = Properties.Resources.LightBackground;

                if (_mainPlayer != null)
                {
                    _mainPlayer.BackColor = Color.WhiteSmoke;
                    _mainPlayer.ForeColor = Color.Black;
                    if (_mainPlayer.pictureBox1 != null)
                        _mainPlayer.pictureBox1.Image = Properties.Resources.LightBackground;
                }
            }
            AppSettings.ApplyThemeToControls(this, isDark);

            if (_mainPlayer != null)
            {
                AppSettings.ApplyThemeToControls(_mainPlayer, isDark);
            }

            foreach (Form f in Application.OpenForms)
            {
                AppSettings.ApplyThemeToControls(f, isDark);
            }

            this.Refresh();
        }



        private void trackOpacity_Scroll(object sender, EventArgs e)
        {
            double newOpacity = trackOpacity.Value / 100.0;
            AppSettings.GlobalOpacity = newOpacity;
            if (_mainPlayer != null)
            {
                _mainPlayer.Opacity = newOpacity;
            }
            this.Opacity = newOpacity;
        }

        private void cmbSleepTimer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isFormLoading) return;
           if (_mainPlayer == null) return;

            _mainPlayer.SleepTimeSeconds = 0;

            switch (cmbSleepTimer.SelectedIndex)
            {
                case 1: _mainPlayer.SleepTimeSeconds = 15 * 60; break;
                case 2: _mainPlayer.SleepTimeSeconds = 30 * 60; break;
                case 3: _mainPlayer.SleepTimeSeconds = 60 * 60; break;
                case 4: _mainPlayer.SleepTimeSeconds = 120 * 60; break;
            }

            if (_mainPlayer.SleepTimeSeconds > 0)
            {
                _mainPlayer.sleepTimer.Start();
                MessageBox.Show($"Таймер сна установлен на {cmbSleepTimer.Text}");
            }
            else
            {
                _mainPlayer.sleepTimer.Stop();
            }
        }

        private void PropertiesPlayer_Load(object sender, EventArgs e)
        {

        }

        private void sleepTimer_Tick(object sender, EventArgs e)
        {

        }
    }
    }

