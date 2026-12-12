using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using System.IO;

namespace Player_Danilova
{
    public partial class MiniPlayerForm : Form
    {
        private MediaPlayer mediaPlayer;
        private PlayerNotka mainForm;

        public MiniPlayerForm(PlayerNotka main)
        {
            InitializeComponent();
            mainForm = main;
            this.TopMost = true;
            trackBarMini.MouseMove += trackBarMini_MouseMove;
            trackBarMini.MouseLeave += trackBarMini_MouseLeave;
            mediaPlayer = main.GetMediaPlayer();
            main.videoView1.MediaPlayer = null;
            videoViewMini.MediaPlayer = mediaPlayer;
            if (AppSettings.IsDarkTheme)
            {
                AppSettings.ApplyThemeToControls(this, true);
                this.BackColor = Color.FromArgb(40, 40, 40);
                this.ForeColor = Color.White;
                if (pictureBox != null)
                    pictureBox.Image = Properties.Resources.DarkBackground;
            }
            else
            {
                AppSettings.ApplyThemeToControls(this, false);
                this.BackColor = Color.WhiteSmoke;
                this.ForeColor = Color.Black;
                if (pictureBox != null)
                    pictureBox.Image = Properties.Resources.LightBackground;
            }

            this.Opacity = AppSettings.GlobalOpacity;
            this.ShowInTaskbar = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            trackVolumeMini.Minimum = 0;
            trackVolumeMini.Maximum = 100;
            if (mediaPlayer != null)
            {
                trackVolumeMini.Value = mediaPlayer.Volume;
            }
            trackVolumeMini.Scroll += (sender, e) =>
            {
                if (mediaPlayer != null)
                {
                    mediaPlayer.Volume = trackVolumeMini.Value;
                }
            };
            trackBarMini.Maximum = 1000;
            if (miniUpdateTimer != null)
            {
                miniUpdateTimer.Interval = 1000;
                miniUpdateTimer.Tick += miniUpdateTimer_Tick;
                miniUpdateTimer.Start();
            }
        }

        public void UpdateTrackName(string name)
        {
            lblTrackNameMini.Text = name;
        }
        public void UpdateCover(Image cover)
        {
            if (videoViewMini != null && cover != null)
            {
                videoViewMini.BackgroundImage = cover;
                videoViewMini.BackgroundImageLayout = ImageLayout.Zoom;
            }
        }
        public void ClearCover()
        {
            if (videoViewMini != null)
            {
                videoViewMini.BackgroundImage = null;
            }
        }

        private void btnInfoMini_Click(object sender, EventArgs e)
        {
            if (mainForm != null)
            {
                mainForm.btnInfo_Click(null, null);
            }
        }
        private void propertiesMini_Click(object sender, EventArgs e)
        {
            if (mainForm != null)
            {
                videoViewMini.MediaPlayer = null;
                mainForm.videoView1.MediaPlayer = null;
                mainForm.videoView1.MediaPlayer = mediaPlayer;
                mainForm.videoView1.BackgroundImage = null;

                mainForm.Show();
                mainForm.WindowState = FormWindowState.Normal;
                mainForm.Activate();
            }
            this.Close();
        }

        private void PlayMini_Click(object sender, EventArgs e)
        {
            if (mediaPlayer.IsPlaying)
                mediaPlayer.Pause();
            else
                mediaPlayer.Play();
        }

        public void btnNextMini_Click(object sender, EventArgs e)
        {
            mainForm.btnNext_Click(null, null);
        }
        public void btnPreviousMini_Click(object sender, EventArgs e)
        {
            mainForm.btnPrevious_Click(null, null);
        }

        public void btnOpenMini_Click(object sender, EventArgs e)
        {
            mainForm.btnOpen_Click(null, null);
        }

        private void btnMuteMini_Click(object sender, EventArgs e)
        {
            mediaPlayer.Mute = !mediaPlayer.Mute;
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (mainForm != null)
            {
                videoViewMini.MediaPlayer = null;
                mainForm.videoView1.MediaPlayer = null;
                mainForm.videoView1.MediaPlayer = mediaPlayer;
                mainForm.videoView1.BackgroundImage = null;
                mainForm.Show();
            }
            base.OnFormClosing(e);
        }

        private void pictureBox_Click(object sender, EventArgs e) { }
        private void videoViewMini_Click(object sender, EventArgs e) { }
        private void MiniPlayerForm_Load(object sender, EventArgs e) { }

        private void trackBarMini_Scroll(object sender, EventArgs e)
        {
            if (mediaPlayer != null && mediaPlayer.Length > 0)
            {
                long newTime = (long)((double)trackBarMini.Value / trackBarMini.Maximum * mediaPlayer.Length);
                mediaPlayer.Time = newTime;
            }
        }

        private void miniUpdateTimer_Tick(object sender, EventArgs e)
        {
            if (mediaPlayer != null && mediaPlayer.IsPlaying && mediaPlayer.Length > 0)
            {
                int progress = (int)((double)mediaPlayer.Time / mediaPlayer.Length * trackBarMini.Maximum);

                if (progress >= trackBarMini.Minimum && progress <= trackBarMini.Maximum)
                {
                    trackBarMini.Value = progress;
                }
            }
        }
        public bool GetRepeatState()
        {
            return cmbRepeatMini.Checked;
        }
        private void cmbRepeatMini_CheckedChanged(object sender, EventArgs e)
        {
            if (mainForm != null)
            {
                mainForm.cmbRepeat.Checked = cmbRepeatMini.Checked;
            }
        }

        private void miniTimelineToolTip_Popup(object sender, PopupEventArgs e)
        {

        }

        private void trackBarMini_MouseMove(object sender, MouseEventArgs e)
         {
                if (mediaPlayer == null || mediaPlayer.Length <= 0) return;
                int value = (int)((double)e.X / trackBarMini.Width * trackBarMini.Maximum);
                if (value < trackBarMini.Minimum) value = trackBarMini.Minimum;
                if (value > trackBarMini.Maximum) value = trackBarMini.Maximum;
                long timeMs = (long)((double)value / trackBarMini.Maximum * mediaPlayer.Length);
                string timeText = mainForm.FormatTime(timeMs);
            miniTimelineToolTip.Show(timeText, trackBarMini, e.X, e.Y - 25, 1500);
        }

        private void trackBarMini_MouseLeave(object sender, EventArgs e)
        {
            miniTimelineToolTip.Hide(trackBarMini);
        }

        private void chkAlwaysOnTop_CheckedChanged(object sender, EventArgs e)
        {
            this.TopMost = chkAlwaysOnTop.Checked;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Space)
            {
                PlayMini_Click(null, null);
                return true;
            }
            if (keyData == Keys.Right)
            {
                btnNextMini_Click(null, null);
                return true;
            }
            if (keyData == Keys.Left)
            {
                btnPreviousMini_Click(null, null);
                return true;
            }
            if (keyData == Keys.Up)
            {
                trackVolumeMini.Value = Math.Min(trackVolumeMini.Maximum, trackVolumeMini.Value + 5);
                if (mediaPlayer != null) mediaPlayer.Volume = trackVolumeMini.Value;
                return true;
            }
            if (keyData == Keys.Down)
            {
                trackVolumeMini.Value = Math.Max(trackVolumeMini.Minimum, trackVolumeMini.Value - 5);
                if (mediaPlayer != null) mediaPlayer.Volume = trackVolumeMini.Value;
                return true;
            }

            if (keyData == Keys.Escape)
            {
                propertiesMini_Click(null, null); 
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}