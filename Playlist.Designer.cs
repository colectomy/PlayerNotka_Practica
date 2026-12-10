namespace Player_Danilova
{
    partial class PlaylistForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PlaylistForm));
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.mute = new System.Windows.Forms.Button();
            this.YourPlaylist = new System.Windows.Forms.Label();
            this.Back = new System.Windows.Forms.Button();
            this.Next = new System.Windows.Forms.Button();
            this.last = new System.Windows.Forms.Button();
            this.PlayOrStop = new System.Windows.Forms.Button();
            this.cmbRepeat = new System.Windows.Forms.CheckBox();
            this.cmbSpeed = new System.Windows.Forms.ComboBox();
            this.chkShuffle = new System.Windows.Forms.CheckBox();
            this.PlaylistView = new System.Windows.Forms.ListView();
            this.NameN = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NameT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.trackVolume = new System.Windows.Forms.TrackBar();
            this.btnPause = new System.Windows.Forms.Button();
            this.Volume = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.SavePlaylists = new System.Windows.Forms.Button();
            this.Updater = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(-26, -2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(736, 414);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox2.TabIndex = 10;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // mute
            // 
            this.mute.BackColor = System.Drawing.Color.White;
            this.mute.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mute.ForeColor = System.Drawing.Color.RosyBrown;
            this.mute.Location = new System.Drawing.Point(12, 251);
            this.mute.Name = "mute";
            this.mute.Size = new System.Drawing.Size(38, 36);
            this.mute.TabIndex = 17;
            this.mute.Text = "🔇";
            this.mute.UseVisualStyleBackColor = false;
            // 
            // YourPlaylist
            // 
            this.YourPlaylist.AutoSize = true;
            this.YourPlaylist.BackColor = System.Drawing.Color.White;
            this.YourPlaylist.Font = new System.Drawing.Font("Cascadia Mono", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.YourPlaylist.ForeColor = System.Drawing.Color.RosyBrown;
            this.YourPlaylist.Location = new System.Drawing.Point(253, 0);
            this.YourPlaylist.Name = "YourPlaylist";
            this.YourPlaylist.Size = new System.Drawing.Size(136, 21);
            this.YourPlaylist.TabIndex = 16;
            this.YourPlaylist.Text = "Ваши плейлисты";
            this.YourPlaylist.Click += new System.EventHandler(this.YourPlaylist_Click);
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.White;
            this.Back.Font = new System.Drawing.Font("Malgun Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Back.ForeColor = System.Drawing.Color.RosyBrown;
            this.Back.Location = new System.Drawing.Point(12, 12);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(37, 35);
            this.Back.TabIndex = 15;
            this.Back.Text = "↩";
            this.Back.UseVisualStyleBackColor = false;
            // 
            // Next
            // 
            this.Next.BackColor = System.Drawing.Color.White;
            this.Next.Font = new System.Drawing.Font("Malgun Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Next.ForeColor = System.Drawing.Color.RosyBrown;
            this.Next.Location = new System.Drawing.Point(406, 329);
            this.Next.Name = "Next";
            this.Next.Size = new System.Drawing.Size(49, 39);
            this.Next.TabIndex = 14;
            this.Next.Text = "⊵";
            this.Next.UseVisualStyleBackColor = false;
            this.Next.Click += new System.EventHandler(this.Next_Click);
            // 
            // last
            // 
            this.last.BackColor = System.Drawing.Color.White;
            this.last.Font = new System.Drawing.Font("Malgun Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.last.ForeColor = System.Drawing.Color.RosyBrown;
            this.last.Location = new System.Drawing.Point(257, 329);
            this.last.Name = "last";
            this.last.Size = new System.Drawing.Size(49, 39);
            this.last.TabIndex = 13;
            this.last.Text = "⊴";
            this.last.UseVisualStyleBackColor = false;
            this.last.Click += new System.EventHandler(this.last_Click);
            // 
            // PlayOrStop
            // 
            this.PlayOrStop.BackColor = System.Drawing.Color.White;
            this.PlayOrStop.Font = new System.Drawing.Font("Malgun Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayOrStop.ForeColor = System.Drawing.Color.RosyBrown;
            this.PlayOrStop.Location = new System.Drawing.Point(311, 307);
            this.PlayOrStop.Name = "PlayOrStop";
            this.PlayOrStop.Size = new System.Drawing.Size(89, 44);
            this.PlayOrStop.TabIndex = 12;
            this.PlayOrStop.Text = "➤";
            this.PlayOrStop.UseVisualStyleBackColor = false;
            this.PlayOrStop.Click += new System.EventHandler(this.PlayOrStop_Click);
            // 
            // cmbRepeat
            // 
            this.cmbRepeat.AutoSize = true;
            this.cmbRepeat.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Italic);
            this.cmbRepeat.ForeColor = System.Drawing.Color.White;
            this.cmbRepeat.Location = new System.Drawing.Point(169, 377);
            this.cmbRepeat.Name = "cmbRepeat";
            this.cmbRepeat.Size = new System.Drawing.Size(117, 20);
            this.cmbRepeat.TabIndex = 23;
            this.cmbRepeat.Text = "Режим повтора";
            this.cmbRepeat.UseVisualStyleBackColor = true;
            this.cmbRepeat.CheckedChanged += new System.EventHandler(this.cmbRepeat_CheckedChanged);
            // 
            // cmbSpeed
            // 
            this.cmbSpeed.BackColor = System.Drawing.Color.White;
            this.cmbSpeed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpeed.FormattingEnabled = true;
            this.cmbSpeed.Location = new System.Drawing.Point(311, 376);
            this.cmbSpeed.Name = "cmbSpeed";
            this.cmbSpeed.Size = new System.Drawing.Size(100, 21);
            this.cmbSpeed.TabIndex = 24;
            this.cmbSpeed.SelectedIndexChanged += new System.EventHandler(this.cmbSpeed_SelectedIndexChanged);
            // 
            // chkShuffle
            // 
            this.chkShuffle.AutoSize = true;
            this.chkShuffle.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Italic);
            this.chkShuffle.ForeColor = System.Drawing.Color.White;
            this.chkShuffle.Location = new System.Drawing.Point(443, 376);
            this.chkShuffle.Name = "chkShuffle";
            this.chkShuffle.Size = new System.Drawing.Size(145, 20);
            this.chkShuffle.TabIndex = 25;
            this.chkShuffle.Text = "Случайный порядок";
            this.chkShuffle.UseVisualStyleBackColor = true;
            // 
            // PlaylistView
            // 
            this.PlaylistView.BackColor = System.Drawing.SystemColors.Control;
            this.PlaylistView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.NameN,
            this.NameT});
            this.PlaylistView.ForeColor = System.Drawing.Color.White;
            this.PlaylistView.FullRowSelect = true;
            this.PlaylistView.GridLines = true;
            this.PlaylistView.HideSelection = false;
            this.PlaylistView.Location = new System.Drawing.Point(65, -2);
            this.PlaylistView.Name = "PlaylistView";
            this.PlaylistView.Size = new System.Drawing.Size(581, 303);
            this.PlaylistView.TabIndex = 26;
            this.PlaylistView.UseCompatibleStateImageBehavior = false;
            this.PlaylistView.View = System.Windows.Forms.View.Details;
            this.PlaylistView.SelectedIndexChanged += new System.EventHandler(this.PlaylistView_SelectedIndexChanged);
            this.PlaylistView.DoubleClick += new System.EventHandler(this.PlaylistView_DoubleClick);
            // 
            // NameN
            // 
            this.NameN.Text = "Название";
            this.NameN.Width = 103;
            // 
            // NameT
            // 
            this.NameT.Text = "Треков";
            this.NameT.Width = 80;
            // 
            // trackVolume
            // 
            this.trackVolume.BackColor = System.Drawing.Color.Pink;
            this.trackVolume.Location = new System.Drawing.Point(542, 323);
            this.trackVolume.Name = "trackVolume";
            this.trackVolume.Size = new System.Drawing.Size(103, 45);
            this.trackVolume.TabIndex = 27;
            this.trackVolume.Scroll += new System.EventHandler(this.trackVolume_Scroll);
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.Color.White;
            this.btnPause.Font = new System.Drawing.Font("Malgun Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnPause.Location = new System.Drawing.Point(489, 339);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(43, 29);
            this.btnPause.TabIndex = 29;
            this.btnPause.Text = "||";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // Volume
            // 
            this.Volume.AutoSize = true;
            this.Volume.BackColor = System.Drawing.Color.White;
            this.Volume.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Italic);
            this.Volume.ForeColor = System.Drawing.Color.RosyBrown;
            this.Volume.Location = new System.Drawing.Point(575, 352);
            this.Volume.Name = "Volume";
            this.Volume.Size = new System.Drawing.Size(70, 16);
            this.Volume.TabIndex = 30;
            this.Volume.Text = "Громкость";
            this.Volume.Click += new System.EventHandler(this.Volume_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.White;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAdd.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Italic);
            this.btnAdd.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnAdd.Location = new System.Drawing.Point(567, 0);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(79, 35);
            this.btnAdd.TabIndex = 31;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.Addbtn_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Italic);
            this.btnDelete.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnDelete.Location = new System.Drawing.Point(568, 273);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(78, 28);
            this.btnDelete.TabIndex = 33;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseMnemonic = false;
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.Delite_Click);
            // 
            // SavePlaylists
            // 
            this.SavePlaylists.BackColor = System.Drawing.Color.White;
            this.SavePlaylists.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.SavePlaylists.FlatAppearance.BorderSize = 0;
            this.SavePlaylists.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.SavePlaylists.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Italic);
            this.SavePlaylists.ForeColor = System.Drawing.Color.RosyBrown;
            this.SavePlaylists.Location = new System.Drawing.Point(108, 307);
            this.SavePlaylists.Name = "SavePlaylists";
            this.SavePlaylists.Size = new System.Drawing.Size(79, 35);
            this.SavePlaylists.TabIndex = 34;
            this.SavePlaylists.Text = "Сохранить";
            this.SavePlaylists.UseVisualStyleBackColor = false;
            this.SavePlaylists.Click += new System.EventHandler(this.SavePlaylists_Click);
            // 
            // Updater
            // 
            this.Updater.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.Updater.BackColor = System.Drawing.Color.White;
            this.Updater.Font = new System.Drawing.Font("Malgun Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Updater.ForeColor = System.Drawing.Color.RosyBrown;
            this.Updater.Location = new System.Drawing.Point(65, 307);
            this.Updater.Name = "Updater";
            this.Updater.Size = new System.Drawing.Size(37, 35);
            this.Updater.TabIndex = 35;
            this.Updater.Text = "⟲";
            this.Updater.UseVisualStyleBackColor = false;
            this.Updater.Click += new System.EventHandler(this.Update_Click);
            // 
            // PlaylistForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(655, 403);
            this.Controls.Add(this.Updater);
            this.Controls.Add(this.SavePlaylists);
            this.Controls.Add(this.YourPlaylist);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.Volume);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.trackVolume);
            this.Controls.Add(this.PlaylistView);
            this.Controls.Add(this.chkShuffle);
            this.Controls.Add(this.cmbSpeed);
            this.Controls.Add(this.cmbRepeat);
            this.Controls.Add(this.mute);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.Next);
            this.Controls.Add(this.last);
            this.Controls.Add(this.PlayOrStop);
            this.Controls.Add(this.pictureBox2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PlaylistForm";
            this.Text = "Playlist";
            this.Load += new System.EventHandler(this.Playlist_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button mute;
        private System.Windows.Forms.Label YourPlaylist;
        private System.Windows.Forms.Button Back;
        private System.Windows.Forms.Button Next;
        private System.Windows.Forms.Button last;
        private System.Windows.Forms.Button PlayOrStop;
        private System.Windows.Forms.CheckBox cmbRepeat;
        private System.Windows.Forms.ComboBox cmbSpeed;
        private System.Windows.Forms.CheckBox chkShuffle;
        private System.Windows.Forms.ListView PlaylistView;
        private System.Windows.Forms.TrackBar trackVolume;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Label Volume;
        private System.Windows.Forms.ColumnHeader NameN;
        private System.Windows.Forms.ColumnHeader NameT;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button SavePlaylists;
        private System.Windows.Forms.Button Updater;
    }
}