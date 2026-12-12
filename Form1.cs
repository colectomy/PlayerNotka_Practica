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
using static Player_Danilova.PlaylistForm;
using static System.Windows.Forms.Timer;

namespace Player_Danilova
{

    public partial class PlayerNotka : Form
    {
        private LibVLC libVLC;
        private MediaPlayer mediaPlayer;
        private ToolTip timelineToolTip = new ToolTip();
        private Media currentMedia;
        public List<string> _currentPlaylist = new List<string>();
        public List<string> _allTracks = new List<string>();
        private List<string> playlist = new List<string>();
        private int currentIndex = -1;
        private long _timeToRestore = 0;
        private bool _isChangingSpeed = false;

        private bool isMuted = false;
        private int previousVolume = 80;
        private bool isDraggingTrackbar = false;
        private bool isShuffled = false;
        public int SleepTimeSeconds = 0;
        public bool IsCompactMode = false;
        private int targetVolume = 80;
        private bool isFadingOut = false;

        public PlayerNotka()
        {
            InitializeComponent();

            Core.Initialize();
            libVLC = new LibVLC();
            mediaPlayer = new MediaPlayer(libVLC);
            videoView1.MediaPlayer = mediaPlayer;
            videoView2.MediaPlayer = null;
            videoView2.Visible = false;

            this.Opacity = AppSettings.GlobalOpacity;
            this.Text = "PlayerNotka";

            trackBarProgress.MouseMove += trackBarProgress_MouseMove;
            trackBarProgress.MouseLeave += trackBarProgress_MouseLeave;

            trackVolume.Minimum = 0;
            trackVolume.Maximum = 100;
            trackVolume.Value = 80;
            mediaPlayer.Volume = 80;

            cmbSpeed.Items.Clear();
            cmbSpeed.Items.AddRange(new object[] { "0.5", "0.75", "1.0", "1.25", "1.5", "2.0" });
            cmbSpeed.SelectedIndex = 2;
            fade_Timer.Interval = 50;
            fade_Timer.Tick += fade_Timer_Tick;
            mediaPlayer.EndReached += MediaPlayer_EndReached;
        }

        private async void PlayCurrent()
        {
            if (playlist == null || playlist.Count == 0) return;
            if (currentIndex < 0 || currentIndex >= playlist.Count) return;

            string filePath = playlist[currentIndex];
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл не найден: " + filePath);
                return;
            }

            try
            {
                mediaPlayer.Stop();

                currentMedia?.Dispose();
                currentMedia = new Media(libVLC, filePath, FromType.FromPath);
                await currentMedia.Parse();

                string title = Path.GetFileNameWithoutExtension(filePath);
                lblTrackName.Text = title;
                foreach (Form f in Application.OpenForms)
                {
                    if (f is MiniPlayerForm mini)
                    {
                        mini.UpdateTrackName(title);
                    }
                }

                Image coverImage = null;
                string artworkPath = currentMedia.Meta(MetadataType.ArtworkURL);
                string ext = Path.GetExtension(filePath).ToLower();
                bool isVideo = ext == ".mp4" || ext == ".avi" || ext == ".mkv" || ext == ".mov";

                if (!string.IsNullOrEmpty(artworkPath) && File.Exists(artworkPath))
                {
                    coverImage = Image.FromFile(artworkPath);
                }
                else
                {
                    string defaultCoverPath = Path.Combine(Application.StartupPath, "default.jpg");
                    if (File.Exists(defaultCoverPath))
                    {
                        coverImage = Image.FromFile(defaultCoverPath);
                    }
                }

                if (isVideo)
                {
                    videoView1.BackgroundImage = null;
                    foreach (Form f in Application.OpenForms)
                    {
                        if (f is MiniPlayerForm mini)
                        {
                            mini.ClearCover();
                        }
                    }
                }
                else
                {
                    if (coverImage != null)
                    {
                        videoView1.BackgroundImage = coverImage;
                        videoView1.BackgroundImageLayout = ImageLayout.Zoom;

                        foreach (Form f in Application.OpenForms)
                        {
                            if (f is MiniPlayerForm mini)
                            {
                                mini.UpdateCover(coverImage);
                            }
                        }
                    }
                }

                lblCurrentTime.Text = "00:00";
                lblDuration.Text = "00:00";
                targetVolume = trackVolume.Value;
                mediaPlayer.Volume = 0;
                isFadingOut = false;
                fade_Timer.Start();

                bool isMiniOpen = Application.OpenForms.OfType<MiniPlayerForm>().Any();
                if (!isMiniOpen)
                {
                    videoView1.MediaPlayer = null;
                    videoView1.MediaPlayer = mediaPlayer;
                    Application.DoEvents();
                }
                if (cmbSpeed.SelectedItem != null)
                {
                    float speed = float.Parse(cmbSpeed.SelectedItem.ToString(),
                        System.Globalization.CultureInfo.InvariantCulture);
                    mediaPlayer.SetRate(speed);
                }
                mediaPlayer.Play(currentMedia);

                updateTimer.Start();
                timer_Progress_.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка воспроизведения: " + ex.Message);
            }
        }

        public void RestoreVideo()
        {
            videoView1.MediaPlayer = null;
            videoView1.MediaPlayer = mediaPlayer;
            videoView1.BackgroundImage = null;
            videoView1.Visible = true;
            videoView1.BringToFront();
        }

        private void MediaPlayer_EndReached(object sender, EventArgs e)
        {
            if (_isChangingSpeed) return;

            this.BeginInvoke(new Action(() =>
            {
                if (IsRepeatEnabled) PlayCurrent();
                else
                {
                    currentIndex++;
                    if (currentIndex >= playlist.Count) currentIndex = 0;
                    PlayCurrent();
                }
            }));
        }

        public bool IsRepeatEnabled
        {
            get
            {
                if (Application.OpenForms.OfType<MiniPlayerForm>().FirstOrDefault() is MiniPlayerForm mini)
                {
                    return mini.GetRepeatState();
                }
                return cmbRepeat.Checked;
            }
        }

        public void LoadPlaylist(List<string> tracks)
        {
            playlist.Clear();
            playlist.AddRange(tracks);
            currentIndex = 0;
            PlayCurrent();
        }

        public void btnOpen_Click(object sender, EventArgs e)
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

        public MediaPlayer GetMediaPlayer()
        {
            return mediaPlayer;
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
                return;
            }
            if (!mediaPlayer.IsPlaying)
            {
                targetVolume = trackVolume.Value;
                isFadingOut = false;
                mediaPlayer.Volume = 0;
                fade_Timer.Start();
                mediaPlayer.Play();
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (mediaPlayer.IsPlaying)
            {
                isFadingOut = true;
                fade_Timer.Start();
            }
        }

        public void btnNext_Click(object sender, EventArgs e)
        {
            if (playlist.Count == 0) return;
            if (IsRepeatEnabled)
            {
                PlayCurrent();
                return;
            }
            currentIndex++;
            if (currentIndex >= playlist.Count)
                currentIndex = 0;

            PlayCurrent();
        }

        public void btnPrevious_Click(object sender, EventArgs e)
        {
            if (playlist.Count == 0) return;
            if (IsRepeatEnabled)
            {
                PlayCurrent();
                return;
            }
            currentIndex--;
            if (currentIndex < 0)
                currentIndex = playlist.Count - 1;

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
            if (mediaPlayer != null)
            {
                fade_Timer.Stop();
                mediaPlayer.Volume = trackVolume.Value;
                targetVolume = trackVolume.Value;
                isMuted = false;
                mediaPlayer.Mute = false;
            }
        }

        private async void cmbSpeed_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (mediaPlayer == null || cmbSpeed.SelectedItem == null || currentMedia == null) return;

            float newSpeed = float.Parse(cmbSpeed.SelectedItem.ToString(),
                System.Globalization.CultureInfo.InvariantCulture);
            if (!mediaPlayer.IsPlaying)
            {
                mediaPlayer.SetRate(newSpeed);
                return;
            }
            mediaPlayer.Pause();
            mediaPlayer.SetRate(newSpeed);
            await Task.Delay(30);
            mediaPlayer.Play();
        }

        public string FormatTime(long ms)
        {
            if (ms < 0) return "00:00";
            TimeSpan t = TimeSpan.FromMilliseconds(ms);
            return t.TotalHours >= 1
                ? $"{t.Hours:D2}:{t.Minutes:D2}:{t.Seconds:D2}"
                : $"{t.Minutes:D2}:{t.Seconds:D2}";
        }

        private void timer_Progress_Tick(object sender, EventArgs e)
        {
            if (mediaPlayer == null || !mediaPlayer.IsPlaying) return;

            long currentTime = mediaPlayer.Time;
            long totalDuration = mediaPlayer.Length;

            lblCurrentTime.Text = FormatTime(currentTime);

            if (totalDuration > 0)
            {
                lblDuration.Text = FormatTime(totalDuration);

                if (!isDraggingTrackbar)
                {
                    int progressValue = (int)((double)currentTime / totalDuration * 1000);
                    progressValue = Math.Max(0, Math.Min(progressValue, trackBarProgress.Maximum));
                    trackBarProgress.Value = progressValue;
                }
            }
        }

        private void trackBarProgress_MouseDown(object sender, MouseEventArgs e) => isDraggingTrackbar = true;
        private void trackBarProgress_MouseUp(object sender, MouseEventArgs e) => isDraggingTrackbar = false;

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

        public void SetCompactMode(bool isCompact)
        {
            if (isCompact)
            {
                MiniPlayerForm mini = new MiniPlayerForm(this);
                this.Hide();
                mini.Show();
            }
        }

        private void Playlist_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (PlaylistForm pf = new PlaylistForm(this))
            {
                pf.ShowDialog();
            }
            this.Show();
            this.Activate();
        }

        public void properties_Click(object sender, EventArgs e)
        {
            using (PropertiesPlayer settingsForm = new PropertiesPlayer(this))
            {
                settingsForm.ShowDialog();
            }
        }

        private void trackProgress_Click(object sender, EventArgs e)
        {
            if (mediaPlayer != null)
            {
                using (EqualizerForm eqForm = new EqualizerForm(mediaPlayer))
                {
                    eqForm.ShowDialog();
                }
            }
        }

        public async void btnInfo_Click(object sender, EventArgs e)
        {
            if (currentIndex < 0 || currentIndex >= playlist.Count) return;
            string filePath = playlist[currentIndex];

            using (var media = new Media(libVLC, filePath, FromType.FromPath))
            {
                await media.Parse(MediaParseOptions.ParseLocal);

                string title = media.Meta(MetadataType.Title) ?? "Неизвестно";
                string artist = media.Meta(MetadataType.Artist) ?? "Неизвестно";
                string album = media.Meta(MetadataType.Album) ?? "Неизвестно";
                string genre = media.Meta(MetadataType.Genre) ?? "Неизвестно";

                MessageBox.Show(
                    $"Название: {title}\nИсполнитель: {artist}\nАльбом: {album}\nЖанр: {genre}",
                    "Информация о треке");
            }
        }

        private void chkShuffle_CheckedChanged(object sender, EventArgs e)
        {
            isShuffled = chkShuffle.Checked;
        }

        private void sleepTimer_Tick_1(object sender, EventArgs e)
        {
            if (SleepTimeSeconds > 0)
            {
                SleepTimeSeconds--;
                lblSleepTime.Text = $"До сна: {SleepTimeSeconds / 60} мин {SleepTimeSeconds % 60} сек";

                if (SleepTimeSeconds == 0)
                {
                    sleepTimer.Stop();
                    if (mediaPlayer.IsPlaying) mediaPlayer.Pause();
                    lblSleepTime.Text = "Таймер сна выключен";
                    MessageBox.Show("Время вышло!");
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            mediaPlayer?.Stop();
            mediaPlayer?.Dispose();
            libVLC?.Dispose();
            currentMedia?.Dispose();
            base.OnFormClosing(e);
        }

        private void PlayerNotka_Load(object sender, EventArgs e) { }
        public void cmbRepeat_CheckedChanged(object sender, EventArgs e)
        {
            if (cmbRepeat.Checked) PlayCurrent();
        }
        private void lblCurrentTime_Click(object sender, EventArgs e) { }
        private void lblDuration_Click(object sender, EventArgs e) { }
        private void lblSleepTime_Click(object sender, EventArgs e) { }
        private void lblTrackName_Click(object sender, EventArgs e) { }
        private void OpenFile(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void PlayNext(object sender, EventArgs e) { }
        private void PlayPrevious(object sender, EventArgs e) { }
        private void timerVisualizer_Tick(object sender, EventArgs e) { }
        private void updateTimer_Tick(object sender, EventArgs e) { }
        public void videoView1_Click(object sender, EventArgs e) { }
        private void videoView2_Click(object sender, EventArgs e) { }
        private void Volume_Click(object sender, EventArgs e) { }

        private void btnStepBackward_Click(object sender, EventArgs e)
        {
            if (mediaPlayer != null && mediaPlayer.IsPlaying)
            {
                long newTime = mediaPlayer.Time - 5000;
                if (newTime < 0) newTime = 0;
                mediaPlayer.Time = newTime;
            }
        }

        private void btnStepForward_Click(object sender, EventArgs e)
        {
            if (mediaPlayer != null && mediaPlayer.IsPlaying)
            {
                long newTime = mediaPlayer.Time + 5000;
                if (newTime > mediaPlayer.Length) newTime = mediaPlayer.Length;
                mediaPlayer.Time = newTime;
            }
        }

        private void trackBarProgress_MouseMove(object sender, MouseEventArgs e)
        {
            if (mediaPlayer == null || mediaPlayer.Length <= 0) return;
            int value = (int)((double)e.X / trackBarProgress.Width * trackBarProgress.Maximum);
            if (value < trackBarProgress.Minimum) value = trackBarProgress.Minimum;
            if (value > trackBarProgress.Maximum) value = trackBarProgress.Maximum;
            long timeMs = (long)((double)value / trackBarProgress.Maximum * mediaPlayer.Length);
            timelineToolTip.Show(FormatTime(timeMs), trackBarProgress, e.X, e.Y - 25, 1500);
        }
        private void trackBarProgress_MouseLeave(object sender, EventArgs e)
        {
            timelineToolTip.Hide(trackBarProgress);
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Space)
            {
                if (mediaPlayer.IsPlaying)
                    btnPause_Click(null, null);
                else
                    Play_Click(null, null);
                return true; 
            }

            if (keyData == Keys.Right)
            {
                btnNext_Click(null, null);
                return true;
            }

            if (keyData == Keys.Left)
            {
                btnPrevious_Click(null, null);
                return true;
            }

            if (keyData == Keys.Up)
            {
                trackVolume.Value = Math.Min(trackVolume.Maximum, trackVolume.Value + 5);
                trackVolume_Scroll(null, null);
                return true;
            }
            if (keyData == Keys.Down)
            {
                trackVolume.Value = Math.Max(trackVolume.Minimum, trackVolume.Value - 5);
                trackVolume_Scroll(null, null);
                return true;
            }

            if (keyData == Keys.M)
            {
                btnMute_Click(null, null);
                return true;
            }

            if (keyData == Keys.F)
            {
                if (this.WindowState == FormWindowState.Maximized)
                    this.WindowState = FormWindowState.Normal;
                else
                    this.WindowState = FormWindowState.Maximized;
                return true;
            }
            if (keyData == (Keys.Control | Keys.O))
            {
                btnOpen_Click(null, null);
                return true;
            }
            if (keyData == (Keys.Control | Keys.S))
            {
                properties_Click(null, null);
                return true;
            }
            if (keyData == (Keys.Control | Keys.P))
            {
                Playlist_Click(null, null);
                return true;
            }
            if (keyData == (Keys.Control | Keys.E))
            {
                trackProgress_Click(null, null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void fade_Timer_Tick(object sender, EventArgs e)
        {
            if (mediaPlayer == null) return;

            if (isFadingOut)
            {
                if (mediaPlayer.Volume > 0)
                {
                    mediaPlayer.Volume -= 10;
                }
                else
                {
                    fade_Timer.Stop();
                    mediaPlayer.Pause();
                }
            }
            else
            {
                if (mediaPlayer.Volume < targetVolume)
                {
                    mediaPlayer.Volume += 10;
                }
                else
                {
                    mediaPlayer.Volume = targetVolume;
                    fade_Timer.Stop();
                }
            }
        }
    }
}









