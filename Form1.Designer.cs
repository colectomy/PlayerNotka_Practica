namespace Player_Danilova
{
    partial class PlayerNotka
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PlayerNotka));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnMute = new System.Windows.Forms.Button();
            this.Playlist = new System.Windows.Forms.Button();
            this.properties = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.Play = new System.Windows.Forms.Button();
            this.videoView1 = new LibVLCSharp.WinForms.VideoView();
            this.trackVolume = new System.Windows.Forms.TrackBar();
            this.chkShuffle = new System.Windows.Forms.CheckBox();
            this.cmbRepeat = new System.Windows.Forms.CheckBox();
            this.cmbSpeed = new System.Windows.Forms.ComboBox();
            this.lblCurrentTime = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.lblTrackName = new System.Windows.Forms.Label();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.Volume = new System.Windows.Forms.Label();
            this.updateTimer = new System.Windows.Forms.Timer(this.components);
            this.trackBarProgress = new System.Windows.Forms.TrackBar();
            this.trackProgress = new System.Windows.Forms.Button();
            this.timerVisualizer = new System.Windows.Forms.Timer(this.components);
            this.pictureBoxVisualizer = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.videoView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarProgress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxVisualizer)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(690, 408);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // btnMute
            // 
            this.btnMute.BackColor = System.Drawing.Color.White;
            this.btnMute.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMute.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnMute.Location = new System.Drawing.Point(635, 285);
            this.btnMute.Name = "btnMute";
            this.btnMute.Size = new System.Drawing.Size(38, 36);
            this.btnMute.TabIndex = 15;
            this.btnMute.Text = "🔇";
            this.btnMute.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnMute.UseVisualStyleBackColor = false;
            this.btnMute.Click += new System.EventHandler(this.btnMute_Click);
            // 
            // Playlist
            // 
            this.Playlist.BackColor = System.Drawing.Color.White;
            this.Playlist.Font = new System.Drawing.Font("Malgun Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Playlist.ForeColor = System.Drawing.Color.RosyBrown;
            this.Playlist.Location = new System.Drawing.Point(12, 65);
            this.Playlist.Name = "Playlist";
            this.Playlist.Size = new System.Drawing.Size(37, 35);
            this.Playlist.TabIndex = 14;
            this.Playlist.Text = "♫";
            this.Playlist.UseVisualStyleBackColor = false;
            this.Playlist.Click += new System.EventHandler(this.Playlist_Click);
            // 
            // properties
            // 
            this.properties.BackColor = System.Drawing.Color.White;
            this.properties.Font = new System.Drawing.Font("Malgun Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.properties.ForeColor = System.Drawing.Color.RosyBrown;
            this.properties.Location = new System.Drawing.Point(12, 12);
            this.properties.Name = "properties";
            this.properties.Size = new System.Drawing.Size(37, 35);
            this.properties.TabIndex = 13;
            this.properties.Text = "≡";
            this.properties.UseVisualStyleBackColor = false;
            // 
            // btnPrevious
            // 
            this.btnPrevious.BackColor = System.Drawing.Color.White;
            this.btnPrevious.Font = new System.Drawing.Font("Sitka Subheading", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrevious.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnPrevious.Location = new System.Drawing.Point(257, 329);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(49, 39);
            this.btnPrevious.TabIndex = 12;
            this.btnPrevious.Text = "⊴";
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.White;
            this.btnNext.Font = new System.Drawing.Font("Sitka Subheading", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnNext.Location = new System.Drawing.Point(406, 329);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(49, 39);
            this.btnNext.TabIndex = 11;
            this.btnNext.Text = "⊵";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // Play
            // 
            this.Play.BackColor = System.Drawing.Color.White;
            this.Play.Font = new System.Drawing.Font("Malgun Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Play.ForeColor = System.Drawing.Color.RosyBrown;
            this.Play.Location = new System.Drawing.Point(311, 304);
            this.Play.Name = "Play";
            this.Play.Size = new System.Drawing.Size(89, 44);
            this.Play.TabIndex = 10;
            this.Play.Text = "➤";
            this.Play.UseVisualStyleBackColor = false;
            this.Play.Click += new System.EventHandler(this.Play_Click);
            // 
            // videoView1
            // 
            this.videoView1.BackColor = System.Drawing.SystemColors.Control;
            this.videoView1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.videoView1.ForeColor = System.Drawing.Color.Transparent;
            this.videoView1.Location = new System.Drawing.Point(109, -2);
            this.videoView1.MediaPlayer = null;
            this.videoView1.Name = "videoView1";
            this.videoView1.Size = new System.Drawing.Size(499, 281);
            this.videoView1.TabIndex = 18;
            this.videoView1.Text = "Видео";
            this.videoView1.Click += new System.EventHandler(this.videoView1_Click);
            // 
            // trackVolume
            // 
            this.trackVolume.AutoSize = false;
            this.trackVolume.BackColor = System.Drawing.Color.Pink;
            this.trackVolume.Location = new System.Drawing.Point(635, 158);
            this.trackVolume.Name = "trackVolume";
            this.trackVolume.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.trackVolume.Size = new System.Drawing.Size(31, 121);
            this.trackVolume.TabIndex = 20;
            this.trackVolume.Scroll += new System.EventHandler(this.trackVolume_Scroll);
            // 
            // chkShuffle
            // 
            this.chkShuffle.AutoSize = true;
            this.chkShuffle.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Italic);
            this.chkShuffle.Location = new System.Drawing.Point(434, 375);
            this.chkShuffle.Name = "chkShuffle";
            this.chkShuffle.Size = new System.Drawing.Size(145, 20);
            this.chkShuffle.TabIndex = 21;
            this.chkShuffle.Text = "Случайный порядок";
            this.chkShuffle.UseVisualStyleBackColor = true;
            this.chkShuffle.CheckedChanged += new System.EventHandler(this.chkShuffle_CheckedChanged);
            // 
            // cmbRepeat
            // 
            this.cmbRepeat.AutoSize = true;
            this.cmbRepeat.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Italic);
            this.cmbRepeat.Location = new System.Drawing.Point(170, 375);
            this.cmbRepeat.Name = "cmbRepeat";
            this.cmbRepeat.Size = new System.Drawing.Size(117, 20);
            this.cmbRepeat.TabIndex = 22;
            this.cmbRepeat.Text = "Режим повтора";
            this.cmbRepeat.UseVisualStyleBackColor = true;
            this.cmbRepeat.CheckedChanged += new System.EventHandler(this.cmbRepeat_CheckedChanged);
            // 
            // cmbSpeed
            // 
            this.cmbSpeed.BackColor = System.Drawing.SystemColors.Control;
            this.cmbSpeed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpeed.FormattingEnabled = true;
            this.cmbSpeed.Location = new System.Drawing.Point(300, 374);
            this.cmbSpeed.Name = "cmbSpeed";
            this.cmbSpeed.Size = new System.Drawing.Size(100, 21);
            this.cmbSpeed.TabIndex = 23;
            this.cmbSpeed.SelectedIndexChanged += new System.EventHandler(this.cmbSpeed_SelectedIndexChanged_1);
            // 
            // lblCurrentTime
            // 
            this.lblCurrentTime.AutoSize = true;
            this.lblCurrentTime.BackColor = System.Drawing.Color.White;
            this.lblCurrentTime.Font = new System.Drawing.Font("Cascadia Mono", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCurrentTime.ForeColor = System.Drawing.Color.RosyBrown;
            this.lblCurrentTime.Location = new System.Drawing.Point(106, 304);
            this.lblCurrentTime.Name = "lblCurrentTime";
            this.lblCurrentTime.Size = new System.Drawing.Size(112, 17);
            this.lblCurrentTime.TabIndex = 24;
            this.lblCurrentTime.Text = "Текущее время";
            this.lblCurrentTime.Click += new System.EventHandler(this.lblCurrentTime_Click);
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.BackColor = System.Drawing.Color.White;
            this.lblDuration.Font = new System.Drawing.Font("Cascadia Mono", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDuration.ForeColor = System.Drawing.Color.RosyBrown;
            this.lblDuration.Location = new System.Drawing.Point(514, 304);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(104, 17);
            this.lblDuration.TabIndex = 25;
            this.lblDuration.Text = "Длительность";
            this.lblDuration.Click += new System.EventHandler(this.lblDuration_Click);
            // 
            // lblTrackName
            // 
            this.lblTrackName.BackColor = System.Drawing.Color.White;
            this.lblTrackName.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblTrackName.Font = new System.Drawing.Font("Cascadia Mono", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTrackName.ForeColor = System.Drawing.Color.PaleVioletRed;
            this.lblTrackName.Location = new System.Drawing.Point(7, 139);
            this.lblTrackName.Name = "lblTrackName";
            this.lblTrackName.Size = new System.Drawing.Size(94, 61);
            this.lblTrackName.TabIndex = 26;
            this.lblTrackName.Text = "Название файла";
            this.lblTrackName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTrackName.Click += new System.EventHandler(this.lblTrackName_Click);
            // 
            // btnOpen
            // 
            this.btnOpen.BackColor = System.Drawing.Color.White;
            this.btnOpen.Font = new System.Drawing.Font("Cascadia Mono", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOpen.ForeColor = System.Drawing.Color.PaleVioletRed;
            this.btnOpen.Location = new System.Drawing.Point(10, 212);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(76, 49);
            this.btnOpen.TabIndex = 27;
            this.btnOpen.Text = "Открыть файл";
            this.btnOpen.UseVisualStyleBackColor = false;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.Color.White;
            this.btnPause.Font = new System.Drawing.Font("Malgun Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnPause.Location = new System.Drawing.Point(489, 339);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(43, 31);
            this.btnPause.TabIndex = 28;
            this.btnPause.Text = "||";
            this.btnPause.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // Volume
            // 
            this.Volume.BackColor = System.Drawing.Color.White;
            this.Volume.Font = new System.Drawing.Font("Cascadia Mono", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Volume.ForeColor = System.Drawing.Color.RosyBrown;
            this.Volume.Location = new System.Drawing.Point(614, 139);
            this.Volume.Name = "Volume";
            this.Volume.Size = new System.Drawing.Size(64, 16);
            this.Volume.TabIndex = 29;
            this.Volume.Text = "Громкость";
            this.Volume.Click += new System.EventHandler(this.Volume_Click);
            // 
            // updateTimer
            // 
            this.updateTimer.Interval = 1000;
            this.updateTimer.Tick += new System.EventHandler(this.timerProgress);
            // 
            // trackBarProgress
            // 
            this.trackBarProgress.AutoSize = false;
            this.trackBarProgress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.trackBarProgress.Location = new System.Drawing.Point(109, 276);
            this.trackBarProgress.Maximum = 1000;
            this.trackBarProgress.Name = "trackBarProgress";
            this.trackBarProgress.Size = new System.Drawing.Size(499, 25);
            this.trackBarProgress.TabIndex = 31;
            this.trackBarProgress.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBarProgress.Scroll += new System.EventHandler(this.trackBarProgress_Scroll);
            // 
            // trackProgress
            // 
            this.trackProgress.BackColor = System.Drawing.Color.White;
            this.trackProgress.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.trackProgress.ForeColor = System.Drawing.Color.PaleVioletRed;
            this.trackProgress.Location = new System.Drawing.Point(12, 351);
            this.trackProgress.Name = "trackProgress";
            this.trackProgress.Size = new System.Drawing.Size(89, 44);
            this.trackProgress.TabIndex = 32;
            this.trackProgress.Text = "перейти в эквалайзер";
            this.trackProgress.UseVisualStyleBackColor = false;
            this.trackProgress.Click += new System.EventHandler(this.trackProgress_Click);
            // 
            // timerVisualizer
            // 
            this.timerVisualizer.Interval = 50;
            this.timerVisualizer.Tick += new System.EventHandler(this.timerVisualizer_Tick);
            // 
            // pictureBoxVisualizer
            // 
            this.pictureBoxVisualizer.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBoxVisualizer.Location = new System.Drawing.Point(-1, -2);
            this.pictureBoxVisualizer.Name = "pictureBoxVisualizer";
            this.pictureBoxVisualizer.Size = new System.Drawing.Size(692, 414);
            this.pictureBoxVisualizer.TabIndex = 33;
            this.pictureBoxVisualizer.TabStop = false;
            this.pictureBoxVisualizer.Click += new System.EventHandler(this.pictureBoxVisualizer_Click);
            // 
            // PlayerNotka
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(690, 408);
            this.Controls.Add(this.properties);
            this.Controls.Add(this.Playlist);
            this.Controls.Add(this.lblTrackName);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.trackProgress);
            this.Controls.Add(this.Play);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.cmbRepeat);
            this.Controls.Add(this.cmbSpeed);
            this.Controls.Add(this.chkShuffle);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.lblDuration);
            this.Controls.Add(this.lblCurrentTime);
            this.Controls.Add(this.trackBarProgress);
            this.Controls.Add(this.videoView1);
            this.Controls.Add(this.Volume);
            this.Controls.Add(this.trackVolume);
            this.Controls.Add(this.btnMute);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBoxVisualizer);
            this.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.ForeColor = System.Drawing.Color.White;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PlayerNotka";
            this.Text = "PlayerNotka";
            this.Load += new System.EventHandler(this.PlayerNotka_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.videoView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarProgress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxVisualizer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnMute;
        private System.Windows.Forms.Button Playlist;
        private System.Windows.Forms.Button properties;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button Play;
        private LibVLCSharp.WinForms.VideoView videoView1;
        private System.Windows.Forms.TrackBar trackVolume;
        private System.Windows.Forms.CheckBox chkShuffle;
        private System.Windows.Forms.CheckBox cmbRepeat;
        private System.Windows.Forms.ComboBox cmbSpeed;
        private System.Windows.Forms.Label lblCurrentTime;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Label lblTrackName;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Label Volume;
        private System.Windows.Forms.Timer updateTimer;
        private System.Windows.Forms.TrackBar trackBarProgress;
        private System.Windows.Forms.Button trackProgress;
        private System.Windows.Forms.Timer timerVisualizer;
        private System.Windows.Forms.PictureBox pictureBoxVisualizer;
    }
}

