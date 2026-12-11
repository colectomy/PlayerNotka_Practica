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
        public PlaylistForm()
        { InitializeComponent(); }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PlaylistForm));
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.listPlaylists = new System.Windows.Forms.ListBox();
            this.listTracks = new System.Windows.Forms.ListBox();
            this.Back = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnDeletePlaylist = new System.Windows.Forms.Button();
            this.btnAddTracks = new System.Windows.Forms.Button();
            this.btnDeleteTrack = new System.Windows.Forms.Button();
            this.btnPlayPlaylist = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox
            // 
            this.pictureBox.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox.Image")));
            this.pictureBox.Location = new System.Drawing.Point(-3, -1);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(389, 356);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox.TabIndex = 0;
            this.pictureBox.TabStop = false;
            this.pictureBox.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // listPlaylists
            // 
            this.listPlaylists.Font = new System.Drawing.Font("Malgun Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listPlaylists.ForeColor = System.Drawing.Color.IndianRed;
            this.listPlaylists.FormattingEnabled = true;
            this.listPlaylists.ItemHeight = 25;
            this.listPlaylists.Location = new System.Drawing.Point(55, 12);
            this.listPlaylists.Name = "listPlaylists";
            this.listPlaylists.Size = new System.Drawing.Size(284, 154);
            this.listPlaylists.TabIndex = 1;
            this.listPlaylists.SelectedIndexChanged += new System.EventHandler(this.listPlaylists_SelectedIndexChanged);
            // 
            // listTracks
            // 
            this.listTracks.Font = new System.Drawing.Font("Malgun Gothic", 14.25F, System.Drawing.FontStyle.Bold);
            this.listTracks.ForeColor = System.Drawing.Color.IndianRed;
            this.listTracks.FormattingEnabled = true;
            this.listTracks.ItemHeight = 25;
            this.listTracks.Location = new System.Drawing.Point(55, 182);
            this.listTracks.Name = "listTracks";
            this.listTracks.Size = new System.Drawing.Size(284, 154);
            this.listTracks.TabIndex = 2;
            this.listTracks.DoubleClick += new System.EventHandler(this.listTracks_DoubleClick);
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.White;
            this.Back.Font = new System.Drawing.Font("Malgun Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Back.ForeColor = System.Drawing.Color.RosyBrown;
            this.Back.Location = new System.Drawing.Point(5, 7);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(37, 35);
            this.Back.TabIndex = 15;
            this.Back.Text = "↩";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.White;
            this.btnCreate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCreate.FlatAppearance.BorderSize = 0;
            this.btnCreate.Font = new System.Drawing.Font("Cascadia Mono", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCreate.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnCreate.Location = new System.Drawing.Point(345, 12);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(29, 27);
            this.btnCreate.TabIndex = 27;
            this.btnCreate.Text = "+";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click_1);
            // 
            // btnDeletePlaylist
            // 
            this.btnDeletePlaylist.BackColor = System.Drawing.Color.White;
            this.btnDeletePlaylist.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDeletePlaylist.FlatAppearance.BorderSize = 0;
            this.btnDeletePlaylist.Font = new System.Drawing.Font("Cascadia Mono", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDeletePlaylist.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnDeletePlaylist.Location = new System.Drawing.Point(345, 318);
            this.btnDeletePlaylist.Name = "btnDeletePlaylist";
            this.btnDeletePlaylist.Size = new System.Drawing.Size(29, 27);
            this.btnDeletePlaylist.TabIndex = 42;
            this.btnDeletePlaylist.Text = "✖︎";
            this.btnDeletePlaylist.UseVisualStyleBackColor = false;
            this.btnDeletePlaylist.Click += new System.EventHandler(this.btnDeleteTrack_Click_1);
            // 
            // btnAddTracks
            // 
            this.btnAddTracks.BackColor = System.Drawing.Color.White;
            this.btnAddTracks.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAddTracks.FlatAppearance.BorderSize = 0;
            this.btnAddTracks.Font = new System.Drawing.Font("Cascadia Mono", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddTracks.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnAddTracks.Location = new System.Drawing.Point(345, 182);
            this.btnAddTracks.Name = "btnAddTracks";
            this.btnAddTracks.Size = new System.Drawing.Size(29, 27);
            this.btnAddTracks.TabIndex = 43;
            this.btnAddTracks.Text = "+";
            this.btnAddTracks.UseVisualStyleBackColor = false;
            this.btnAddTracks.Click += new System.EventHandler(this.btnAddTracks_Click_1);
            // 
            // btnDeleteTrack
            // 
            this.btnDeleteTrack.BackColor = System.Drawing.Color.White;
            this.btnDeleteTrack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDeleteTrack.FlatAppearance.BorderSize = 0;
            this.btnDeleteTrack.Font = new System.Drawing.Font("Cascadia Mono", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDeleteTrack.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnDeleteTrack.Location = new System.Drawing.Point(345, 149);
            this.btnDeleteTrack.Name = "btnDeleteTrack";
            this.btnDeleteTrack.Size = new System.Drawing.Size(29, 27);
            this.btnDeleteTrack.TabIndex = 44;
            this.btnDeleteTrack.Text = "✖︎";
            this.btnDeleteTrack.UseVisualStyleBackColor = false;
            this.btnDeleteTrack.Click += new System.EventHandler(this.btnDeletePlaylist_Click_1);
            // 
            // btnPlayPlaylist
            // 
            this.btnPlayPlaylist.BackColor = System.Drawing.Color.White;
            this.btnPlayPlaylist.Font = new System.Drawing.Font("Malgun Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlayPlaylist.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnPlayPlaylist.Location = new System.Drawing.Point(5, 307);
            this.btnPlayPlaylist.Name = "btnPlayPlaylist";
            this.btnPlayPlaylist.Size = new System.Drawing.Size(37, 39);
            this.btnPlayPlaylist.TabIndex = 45;
            this.btnPlayPlaylist.Text = "➤";
            this.btnPlayPlaylist.UseVisualStyleBackColor = false;
            this.btnPlayPlaylist.Click += new System.EventHandler(this.btnPlayPlaylist_Click_1);
            // 
            // PlaylistForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(384, 347);
            this.Controls.Add(this.btnDeletePlaylist);
            this.Controls.Add(this.btnPlayPlaylist);
            this.Controls.Add(this.btnDeleteTrack);
            this.Controls.Add(this.btnAddTracks);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.listTracks);
            this.Controls.Add(this.listPlaylists);
            this.Controls.Add(this.pictureBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PlaylistForm";
            this.Text = "PlaylistForm";
            this.Load += new System.EventHandler(this.PlaylistForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ListBox listPlaylists;
        private System.Windows.Forms.ListBox listTracks;
        private System.Windows.Forms.Button Back;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnDeletePlaylist;
        private System.Windows.Forms.Button btnAddTracks;
        private System.Windows.Forms.Button btnDeleteTrack;
        private System.Windows.Forms.Button btnPlayPlaylist;
        public System.Windows.Forms.PictureBox pictureBox;
    }
}