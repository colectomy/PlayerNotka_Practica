using LibVLCSharp.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Player_Danilova.PlaylistForm;
namespace Player_Danilova
{
    public partial class EqualizerForm : Form
    {
        private MediaPlayer mediaPlayer;
        private Equalizer currentEq;
        private TrackBar[] bandSliders;


        public EqualizerForm(MediaPlayer player)
        {
            InitializeComponent();
            currentEq = new Equalizer();
            mediaPlayer = player;         
            this.Opacity = AppSettings.GlobalOpacity;
            if (AppSettings.IsDarkTheme)
            {
                AppSettings.ApplyThemeToControls(this, true);
                this.BackColor = Color.FromArgb(40, 40, 40);
                this.ForeColor = Color.White;
                if (pictureBox3 != null) pictureBox3.Image = Properties.Resources.DarkBackground;
            }
            else
            {
                AppSettings.ApplyThemeToControls(this, false);
                this.BackColor = Color.WhiteSmoke;
                this.ForeColor = Color.Black;
                if (pictureBox3 != null) pictureBox3.Image = Properties.Resources.LightBackground;
            }
            
            InitializeEqualizerUI();
            LoadPresets();
        }
        private void EqualizerForm_Load(object sender, EventArgs e)
        {
            InitializeEqualizerUI();
            LoadEqualizerSettings();
        }
        private void InitializeEqualizerUI()
        {
            bandSliders = new TrackBar[currentEq.BandCount];
            panel1.Controls.Clear();
            int startX = 10;
            for (int i = 0; i < currentEq.BandCount; i++)
            {
                TrackBar tb = new TrackBar();
                tb.Minimum = -20;
                tb.Maximum = 20;
                tb.Value = 0;
                tb.TickFrequency = 5;
                tb.Orientation = Orientation.Vertical;
                tb.Height = panel1.Height - 40;
                tb.Width = 35;
                tb.Location = new System.Drawing.Point(startX + (i * 40), 5);
                tb.Scroll += BandSlider_Scroll;
                Label lbl = new Label();
                lbl.Text = currentEq.BandFrequency((uint)i) + " Hz";
                lbl.AutoSize = true;
                lbl.Location = new System.Drawing.Point(startX + (i * 40) - 5, panel1.Height - 25);
                panel1.Controls.Add(tb);
                panel1.Controls.Add(lbl);
                bandSliders[i] = tb;
            }
        }
        private void LoadPresets()
        {
            cmbPresets.Items.Add("Классика");
            cmbPresets.Items.Add("Клуб");
            cmbPresets.Items.Add("Максимум басов");
            cmbPresets.Items.Add("Максимум высоких");
            cmbPresets.Items.Add("Наушники");
            cmbPresets.Items.Add("Поп");
            cmbPresets.Items.Add("Техно");
            cmbPresets.Items.Add("Джаз");
            cmbPresets.Items.Add("Рок");
            cmbPresets.SelectedIndex = 0;
            cmbPresets.SelectedIndexChanged += CmbPresets_SelectedIndexChanged;
        }

        private void CmbPresets_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPresets.SelectedIndex == 0)
            {
                currentEq = new Equalizer(1);
                mediaPlayer.SetEqualizer(currentEq);
            }
            else if (cmbPresets.SelectedIndex == 1)
            {
                currentEq = new Equalizer(2);
                mediaPlayer.SetEqualizer(currentEq);
            }
            else if (cmbPresets.SelectedIndex == 2)
            {
                currentEq = new Equalizer(4);
                mediaPlayer.SetEqualizer(currentEq);
            }
            else if (cmbPresets.SelectedIndex == 3)
            {
                currentEq = new Equalizer(5);
                mediaPlayer.SetEqualizer(currentEq);
            }
            else if (cmbPresets.SelectedIndex == 4)
            {
                currentEq = new Equalizer(6);
                mediaPlayer.SetEqualizer(currentEq);
            }
            else if (cmbPresets.SelectedIndex == 5)
            {
                currentEq = new Equalizer(10);
                mediaPlayer.SetEqualizer(currentEq);
            }
            else if (cmbPresets.SelectedIndex == 6)
            {
                currentEq = new Equalizer(15);
                mediaPlayer.SetEqualizer(currentEq);
            }
            else if (cmbPresets.SelectedIndex == 7)
            {
                currentEq = new Equalizer();
                currentEq.SetAmp(3, 0); currentEq.SetAmp(2, 1); currentEq.SetAmp(2, 2);
                currentEq.SetAmp(1, 3); currentEq.SetAmp(0, 4); currentEq.SetAmp(0, 5);
                currentEq.SetAmp(1, 6); currentEq.SetAmp(2, 7); currentEq.SetAmp(3, 8); currentEq.SetAmp(4, 9);
                mediaPlayer.SetEqualizer(currentEq);
            }
            else if (cmbPresets.SelectedIndex == 8)
            {
                currentEq = new Equalizer();
                currentEq.SetAmp(5, 0); currentEq.SetAmp(4, 1); currentEq.SetAmp(3, 2);
                currentEq.SetAmp(1, 3); currentEq.SetAmp(-1, 4); currentEq.SetAmp(-2, 5);
                currentEq.SetAmp(0, 6); currentEq.SetAmp(2, 7); currentEq.SetAmp(3, 8); currentEq.SetAmp(4, 9);
                mediaPlayer.SetEqualizer(currentEq);
            }
            UpdateSlidersFromEq();
        }
        private void UpdateSlidersFromEq()
        {
            for (uint i = 0; i < currentEq.BandCount; i++)
            {
                bandSliders[i].Value = (int)currentEq.Amp(i);
            }
        }
        private void BandSlider_Scroll(object sender, EventArgs e)
        {
            for (uint i = 0; i < currentEq.BandCount; i++)
            {
                currentEq.SetAmp(bandSliders[i].Value, i);
            }
            mediaPlayer.SetEqualizer(currentEq);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadEqualizerSettings()
        {
            string filePath = "eq_settings.json";

            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    int[] eqValues = JsonSerializer.Deserialize<int[]>(json);
                    if (eqValues != null && eqValues.Length == bandSliders.Length)
                    {
                        for (int i = 0; i < bandSliders.Length; i++)
                        {
                            bandSliders[i].Value = eqValues[i];
                            currentEq.SetAmp(eqValues[i], (uint)i);
                        }
                        mediaPlayer.SetEqualizer(currentEq);
                    }
                }
                catch
                {

                }
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int[] eqValues = new int[bandSliders.Length];

                for (int i = 0; i < bandSliders.Length; i++)
                {
                    eqValues[i] = bandSliders[i].Value;
                }
                string json = JsonSerializer.Serialize(eqValues);
                File.WriteAllText("eq_settings.json", json);
                MessageBox.Show("Настройки эквалайзера успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
    }

    

