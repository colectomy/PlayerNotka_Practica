using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.Timer;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
namespace Player_Danilova
{
    public partial class PlayerNotka : Form
    {
        private LibVLC libVLC;
        private MediaPlayer mediaPlayer;
        private List<string> playlist = new List<string>();   
        private int currentIndex = -1;
        private bool isMuted = false;
        private int previousVolume = 80;
        private bool isDraggingTrackbar = false;
        private Random rnd = new Random();
        public PlayerNotka()
        {
            InitializeComponent();

            Core.Initialize();
            libVLC = new LibVLC();
            mediaPlayer = new MediaPlayer(libVLC);

            videoView1.MediaPlayer = mediaPlayer;

            trackVolume.Minimum = 0;
            trackVolume.Maximum = 100;
            trackVolume.Value = 80;
            mediaPlayer.Volume = 80;

            var eq = new Equalizer(0);
            mediaPlayer.SetEqualizer(eq);
            

            cmbSpeed.Items.Clear();
            cmbSpeed.Items.AddRange(new object[] { "0.5", "0.75", "1.0", "1.25", "1.5", "2.0" });
            cmbSpeed.SelectedIndex = 2;
            cmbSpeed.SelectedIndexChanged += cmbSpeed_SelectedIndexChanged;
            mediaPlayer.EndReached += MediaPlayer_EndReached;
        }

        private async void PlayCurrent()
        {
            if (playlist == null || playlist.Count == 0) return;
            if (currentIndex < 0 || currentIndex >= playlist.Count) return;
            string filePath = playlist[currentIndex];
            var media = new Media(libVLC, filePath, FromType.FromPath);
            await media.Parse();
            string artworkPath = media.Meta(MetadataType.ArtworkURL);
            if (!string.IsNullOrEmpty(artworkPath) && File.Exists(artworkPath))
            {
                videoView1.BackgroundImage = Image.FromFile(artworkPath);
            }
            else
            {
                string defaultBgPath = Path.Combine(Application.StartupPath, "default.jpg");
                if (File.Exists(defaultBgPath))
                {
                    videoView1.BackgroundImage = Image.FromFile(defaultBgPath);
                }
                else
                {
                    videoView1.BackgroundImage = null;
                }
            }
            mediaPlayer.Play(media);
            lblTrackName.Text = Path.GetFileNameWithoutExtension(filePath);
            {
                lblCurrentTime.Text = "00:00";
                lblDuration.Text = "00:00";
                mediaPlayer.Play(media);
                updateTimer.Start();
            }
        }


        private void MediaPlayer_EndReached(object sender, EventArgs e)
        {

            this.BeginInvoke(new Action(() =>
        {
            if (cmbRepeat.Checked)
            {
                PlayCurrent();
            }
            else
            {
                currentIndex++;
                if (currentIndex < playlist.Count)
                    PlayCurrent();
            }
        }));
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Медиафайлы|*.mp3;*.wav;*.flac;*.ogg;*.mp4;*.avi;*.mkv|Все файлы|*.*";
                dialog.Multiselect = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in dialog.FileNames)
                        playlist.Add(file);

                    if (currentIndex == -1 && playlist.Count > 0)
                    {
                        currentIndex = 0;
                        PlayCurrent();
                    }
                }
            }
        }

        private void Play_Click(object sender, EventArgs e)
        {
            if (mediaPlayer.Media == null)
            {
                if (playlist.Count > 0)
                {
                    if (currentIndex == -1) currentIndex = 0;
                    PlayCurrent();
                }
            }
            else
            {
                mediaPlayer.Play();
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            mediaPlayer.Pause();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (playlist.Count == 0) return;

            currentIndex++;
            if (currentIndex >= playlist.Count)
                currentIndex = 0;

            PlayCurrent();
        }

        private void btnMute_Click(object sender, EventArgs e)
        {
            isMuted = !isMuted;

            if (isMuted)
            {
                previousVolume = trackVolume.Value;
                mediaPlayer.Mute = true;
            }
            else
            {
                mediaPlayer.Mute = false;
                mediaPlayer.Volume = previousVolume;
                trackVolume.Value = previousVolume;
            }
        }

        private void trackVolume_Scroll(object sender, EventArgs e)
        {
            mediaPlayer.Volume = trackVolume.Value;
            isMuted = false;
            mediaPlayer.Mute = false;
        }

        private void cmbSpeed_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSpeed.SelectedItem == null) return;

            float speed = float.Parse(cmbSpeed.SelectedItem.ToString(),
                System.Globalization.CultureInfo.InvariantCulture);

            mediaPlayer.SetRate(speed);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            mediaPlayer?.Stop();
            mediaPlayer?.Dispose();
            libVLC?.Dispose();
            base.OnFormClosing(e);
        }

        private void videoView1_Click(object sender, EventArgs e)
        {

        }
        private void lblTrackName_Click(object sender, EventArgs e)
        {

        }
        private string FormatTime(long ms)
        {
            if (ms < 0) return "00:00";
            TimeSpan t = TimeSpan.FromMilliseconds(ms);
            if (t.TotalHours >= 1)
                return string.Format("{0:D2}:{1:D2}:{2:D2}", t.Hours, t.Minutes, t.Seconds);
            else
                return string.Format("{0:D2}:{1:D2}", t.Minutes, t.Seconds);
        }

        private void timerProgress(object sender, EventArgs e)

        {

            if (mediaPlayer != null && mediaPlayer.IsPlaying && mediaPlayer.Length > 0)
            {
                long currentTime = mediaPlayer.Time;
                long duration = mediaPlayer.Length;
                lblCurrentTime.Text = FormatTime(currentTime);
                lblDuration.Text = FormatTime(duration);
                if (!isDraggingTrackbar)
                {
                    int progress = (int)((double)currentTime / duration * 1000);
                    if (progress > trackBarProgress.Maximum)
                        progress = trackBarProgress.Maximum;
                    if (progress < 0)
                        progress = 0;
                    trackBarProgress.Value = progress;
                }
            }
        }
    private void lblCurrentTime_Click(object sender, EventArgs e)
        {

        }

        private void trackBarProgress_Scroll(object sender, EventArgs e)
        {
            if (mediaPlayer != null && mediaPlayer.Length > 0)
            {
                long newTime = (long)((double)trackBarProgress.Value / 1000 * mediaPlayer.Length);
                mediaPlayer.Time = newTime;
                lblCurrentTime.Text = FormatTime(newTime);
            }
            isDraggingTrackbar = false;

        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {

        }

        private void cmbSpeed_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void chkShuffle_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Playlist_Click(object sender, EventArgs e)
        {
            this.Hide();
            PlaylistForm pf = new PlaylistForm(this);
            pf.ShowDialog();
            this.Show();
            this.Activate();
            this.WindowState = FormWindowState.Normal;
        }

        private void trackProgress_Scroll(object sender, EventArgs e)
        {
        }

        private void cmbRepeat_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Volume_Click(object sender, EventArgs e)
        {

        }
        public void LoadPlaylist(List<string> tracks)
        {
            playlist.Clear();
            playlist.AddRange(tracks);
            currentIndex = 0;
            PlayCurrent();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void PlayerNotka_Load(object sender, EventArgs e)
        {

        }

        private void trackProgress_Click(object sender, EventArgs e)
        {
            if (mediaPlayer != null)
            {
                EqualizerForm eqForm = new EqualizerForm(mediaPlayer);
                eqForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Плеер еще не запущен!");
            }
        }
        private void timerVisualizer_Tick(object sender, EventArgs e)
        {
            if (mediaPlayer != null && mediaPlayer.IsPlaying && pictureBox1.Image != null)
            {
                Bitmap bmp = new Bitmap(pictureBoxVisualizer.Width, pictureBoxVisualizer.Height);

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    Point panelLocation = pictureBoxVisualizer.Location;
                    Point bgLocation = pictureBox1.Location;
                    int offsetX = panelLocation.X - bgLocation.X;
                    int offsetY = panelLocation.Y - bgLocation.Y;
                    g.DrawImage(pictureBox1.Image,
                new Rectangle(0, 0, bmp.Width, bmp.Height),
                new Rectangle(offsetX, offsetY, bmp.Width, bmp.Height),
                GraphicsUnit.Pixel);
                    int barWidth = 15;
                    int barCount = bmp.Width / barWidth;

                    for (int i = 0; i < barCount; i++)
                    {
                        int height = rnd.Next(10, bmp.Height);
                        using (SolidBrush brush = new SolidBrush(Color.FromArgb(180, Color.DeepPink)))
                        {
                            g.FillRectangle(brush, i * barWidth, bmp.Height - height, barWidth - 2, height);
                        }
                    }
                    if (pictureBoxVisualizer.Image != null)
                        pictureBoxVisualizer.Image.Dispose();

                    pictureBoxVisualizer.Image = bmp;
                }
            }
        }

        private void pictureBoxVisualizer_Click(object sender, EventArgs e)
        {

        }

        private void lblDuration_Click(object sender, EventArgs e)
        {

        }
    }
    }

       
    
        
    