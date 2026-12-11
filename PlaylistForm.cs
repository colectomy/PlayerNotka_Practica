using LibVLCSharp.Shared;
using Microsoft.VisualBasic;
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



namespace Player_Danilova
{
    public partial class PlaylistForm : Form
    {
        private PlayerNotka _mainForm;
        private List<Playlist> _playlists = new List<Playlist>();
        private const string SaveFile = "playlists.json";
      
      

        public PlaylistForm(PlayerNotka main)
        {
            InitializeComponent();
            _mainForm = main;
            this.Opacity = AppSettings.GlobalOpacity;
            LoadPlaylists();
            RefreshPlaylistList();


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

            LoadPlaylists();
            RefreshPlaylistList();

        }
      
        private void LoadPlaylists()
        {
            try
            {
                if (File.Exists(SaveFile))
                {
                    string json = File.ReadAllText(SaveFile);
                    _playlists = JsonSerializer.Deserialize<List<Playlist>>(json) ?? new List<Playlist>();
                }
            }
            catch
            {
                _playlists = new List<Playlist>();
            }
        }

        private void SavePlaylists()
        {
            string json = JsonSerializer.Serialize(_playlists, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SaveFile, json);
        }

        private void RefreshPlaylistList()
        {
            listPlaylists.Items.Clear();
            foreach (var pl in _playlists)
            {
                listPlaylists.Items.Add(pl);
            }
        }

        private void RefreshTracksList()
        {
            listTracks.Items.Clear();
            Playlist selected = listPlaylists.SelectedItem as Playlist;
            if (selected == null) return;

            foreach (var track in selected.Tracks)
            {
                listTracks.Items.Add(Path.GetFileName(track));
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Название плейлиста:", "Новый плейлист", "Новый плейлист");

            if (string.IsNullOrWhiteSpace(name)) return;

            _playlists.Add(new Playlist { PlaylistName = name });
            SavePlaylists();
            RefreshPlaylistList();
        }

        private void btnDeletePlaylist_Click(object sender, EventArgs e)
        {
            if (listPlaylists.SelectedIndex < 0) return;

            var result = MessageBox.Show("Удалить плейлист?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                _playlists.RemoveAt(listPlaylists.SelectedIndex);
                SavePlaylists();
                RefreshPlaylistList();
                listTracks.Items.Clear();
            }
        }
        private void btnAddTracks_Click(object sender, EventArgs e)
        {
            if (listPlaylists.SelectedIndex < 0)
            {
                MessageBox.Show("Сначала выберите плейлист");
                return;
            }

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Медиафайлы|*.mp3;*.wav;*.flac;*.ogg;*.mp4;*.avi;*.mkv|Все файлы|*.*";
                dialog.Multiselect = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var selected = _playlists[listPlaylists.SelectedIndex];
                    selected.Tracks.AddRange(dialog.FileNames);
                    SavePlaylists();
                    RefreshTracksList();
                }
            }
        }

        private void btnDeleteTrack_Click(object sender, EventArgs e)
        {
            if (listPlaylists.SelectedIndex < 0 || listTracks.SelectedIndex < 0) return;

            var selected = _playlists[listPlaylists.SelectedIndex];
            selected.Tracks.RemoveAt(listTracks.SelectedIndex);
            SavePlaylists();
            RefreshTracksList();
        }

        private void listPlaylists_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshTracksList();
        }

        private void btnCreate_Click_1(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox( "Введите название нового альбома (плейлиста):","Новый альбом","Мой альбом");
            if (string.IsNullOrWhiteSpace(name))
                return;
            _playlists.Add(new Playlist { PlaylistName = name });
            SavePlaylists();
            RefreshPlaylistList();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void listTracks_DoubleClick(object sender, EventArgs e)
        {
            Playlist selectedPlaylist = listPlaylists.SelectedItem as Playlist;
            if (selectedPlaylist == null || listTracks.SelectedIndex < 0) return;
            string trackPath = selectedPlaylist.Tracks[listTracks.SelectedIndex];
            _mainForm.LoadPlaylist(new List<string> { trackPath });
            this.Close();
        }

        private void btnAddTracks_Click_1(object sender, EventArgs e)
        {
            Playlist selected = listPlaylists.SelectedItem as Playlist;
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите плейлист");
                return;
            }

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Медиафайлы|*.mp3;*.wav;*.flac;*.ogg;*.mp4;*.avi;*.mkv|Все файлы|*.*";
                dialog.Multiselect = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    selected.Tracks.AddRange(dialog.FileNames);
                    SavePlaylists();
                    RefreshTracksList();

                }
            }
        }

        private void btnDeletePlaylist_Click_1(object sender, EventArgs e)
        {
            Playlist selected = listPlaylists.SelectedItem as Playlist;
            if (selected == null) return;

            var result = MessageBox.Show("Удалить плейлист?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                _playlists.Remove(selected);
                SavePlaylists();
                RefreshPlaylistList();
                listTracks.Items.Clear();
            }
        }

        private void btnPlayPlaylist_Click_1(object sender, EventArgs e)
            {
                Playlist selected = listPlaylists.SelectedItem as Playlist;
                if (selected == null) return;

                if (selected.Tracks.Count == 0)
                {
                    MessageBox.Show("В плейлисте нет треков");
                    return;
                }
            _mainForm.LoadPlaylist(selected.Tracks);
            if (_mainForm != null)
            {
                _mainForm.Show();
                _mainForm.WindowState = FormWindowState.Normal;
                _mainForm.Activate();
            }
            this.Close();
        }

        private void btnDeleteTrack_Click_1(object sender, EventArgs e)
        {
            Playlist selected = listPlaylists.SelectedItem as Playlist;
            if (selected == null || listTracks.SelectedIndex < 0) return;

            var result = MessageBox.Show("Удалить трек?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                selected.Tracks.RemoveAt(listTracks.SelectedIndex);
                SavePlaylists();
                RefreshPlaylistList();
                listTracks.Items.Clear();
            }
        }

        private void Back_Click(object sender, EventArgs e)
        {
            if (_mainForm != null)
            {
                _mainForm.Show();
            }
            this.Close();
        }

        private void trackBarProgress_Scroll(object sender, EventArgs e)
        {

        }
        public void UpdatePlaylist(bool shuffle)
        {
            if (_mainForm._allTracks == null || _mainForm._allTracks.Count == 0)
                return;
            List<string> newPlaylist = new List<string>(_mainForm._allTracks);
            if (shuffle)
            {
                Random rnd = new Random();
                for (int i = newPlaylist.Count - 1; i > 0; i--)
                {
                    int j = rnd.Next(i + 1);
                    string temp = newPlaylist[i];
                    newPlaylist[i] = newPlaylist[j];
                    newPlaylist[j] = temp;
                }
            }

            listTracks.DataSource = null;
            listTracks.DataSource = newPlaylist.Select(Path.GetFileName).ToList();
            _mainForm._currentPlaylist = newPlaylist;
        }

        private void PlaylistForm_Load(object sender, EventArgs e)
        {

        }
    }
    }
    


