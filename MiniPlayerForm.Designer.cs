namespace Player_Danilova
{
    partial class MiniPlayerForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MiniPlayerForm));
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.videoViewMini = new LibVLCSharp.WinForms.VideoView();
            this.trackVolumeMini = new System.Windows.Forms.TrackBar();
            this.btnMuteMini = new System.Windows.Forms.Button();
            this.btnInfoMini = new System.Windows.Forms.Button();
            this.trackBarMini = new System.Windows.Forms.TrackBar();
            this.lblTrackNameMini = new System.Windows.Forms.Label();
            this.btnOpenMini = new System.Windows.Forms.Button();
            this.propertiesMini = new System.Windows.Forms.Button();
            this.PlayMini = new System.Windows.Forms.Button();
            this.btnPreviousMini = new System.Windows.Forms.Button();
            this.cmbRepeatMini = new System.Windows.Forms.CheckBox();
            this.chkShuffleMini = new System.Windows.Forms.CheckBox();
            this.btnNextMini = new System.Windows.Forms.Button();
            this.miniUpdateTimer = new System.Windows.Forms.Timer(this.components);
            this.miniTimelineToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.chkAlwaysOnTop = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.videoViewMini)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolumeMini)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMini)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox
            // 
            this.pictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox.BackColor = System.Drawing.Color.White;
            this.pictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox.Image")));
            this.pictureBox.Location = new System.Drawing.Point(-3, -1);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(366, 212);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox.TabIndex = 2;
            this.pictureBox.TabStop = false;
            this.pictureBox.Click += new System.EventHandler(this.pictureBox_Click);
            // 
            // videoViewMini
            // 
            this.videoViewMini.BackColor = System.Drawing.SystemColors.Control;
            this.videoViewMini.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.videoViewMini.ForeColor = System.Drawing.Color.Transparent;
            this.videoViewMini.Location = new System.Drawing.Point(71, 1);
            this.videoViewMini.MediaPlayer = null;
            this.videoViewMini.Name = "videoViewMini";
            this.videoViewMini.Size = new System.Drawing.Size(238, 143);
            this.videoViewMini.TabIndex = 38;
            this.videoViewMini.Text = "Видео";
            this.videoViewMini.Click += new System.EventHandler(this.videoViewMini_Click);
            // 
            // trackVolumeMini
            // 
            this.trackVolumeMini.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.trackVolumeMini.AutoSize = false;
            this.trackVolumeMini.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.trackVolumeMini.Location = new System.Drawing.Point(323, 45);
            this.trackVolumeMini.Name = "trackVolumeMini";
            this.trackVolumeMini.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.trackVolumeMini.Size = new System.Drawing.Size(27, 88);
            this.trackVolumeMini.TabIndex = 39;
            // 
            // btnMuteMini
            // 
            this.btnMuteMini.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMuteMini.BackColor = System.Drawing.Color.White;
            this.btnMuteMini.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMuteMini.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnMuteMini.Location = new System.Drawing.Point(318, 139);
            this.btnMuteMini.Name = "btnMuteMini";
            this.btnMuteMini.Size = new System.Drawing.Size(36, 30);
            this.btnMuteMini.TabIndex = 40;
            this.btnMuteMini.Text = "🔇";
            this.btnMuteMini.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnMuteMini.UseVisualStyleBackColor = false;
            this.btnMuteMini.Click += new System.EventHandler(this.btnMuteMini_Click);
            // 
            // btnInfoMini
            // 
            this.btnInfoMini.BackColor = System.Drawing.Color.White;
            this.btnInfoMini.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInfoMini.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnInfoMini.Location = new System.Drawing.Point(323, 1);
            this.btnInfoMini.Name = "btnInfoMini";
            this.btnInfoMini.Size = new System.Drawing.Size(27, 38);
            this.btnInfoMini.TabIndex = 41;
            this.btnInfoMini.Text = "⋮";
            this.btnInfoMini.UseVisualStyleBackColor = false;
            this.btnInfoMini.Click += new System.EventHandler(this.btnInfoMini_Click);
            // 
            // trackBarMini
            // 
            this.trackBarMini.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.trackBarMini.AutoSize = false;
            this.trackBarMini.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.trackBarMini.Location = new System.Drawing.Point(71, 145);
            this.trackBarMini.Maximum = 1000;
            this.trackBarMini.Name = "trackBarMini";
            this.trackBarMini.Size = new System.Drawing.Size(238, 24);
            this.trackBarMini.TabIndex = 42;
            this.trackBarMini.TickFrequency = 100;
            this.trackBarMini.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBarMini.Scroll += new System.EventHandler(this.trackBarMini_Scroll);
            this.trackBarMini.MouseLeave += new System.EventHandler(this.trackBarMini_MouseLeave);
            this.trackBarMini.MouseMove += new System.Windows.Forms.MouseEventHandler(this.trackBarMini_MouseMove);
            // 
            // lblTrackNameMini
            // 
            this.lblTrackNameMini.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrackNameMini.BackColor = System.Drawing.Color.White;
            this.lblTrackNameMini.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblTrackNameMini.Font = new System.Drawing.Font("Cascadia Mono", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTrackNameMini.ForeColor = System.Drawing.Color.PaleVioletRed;
            this.lblTrackNameMini.Location = new System.Drawing.Point(9, 69);
            this.lblTrackNameMini.Name = "lblTrackNameMini";
            this.lblTrackNameMini.Size = new System.Drawing.Size(56, 37);
            this.lblTrackNameMini.TabIndex = 43;
            this.lblTrackNameMini.Text = "Название файла";
            this.lblTrackNameMini.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnOpenMini
            // 
            this.btnOpenMini.BackColor = System.Drawing.Color.White;
            this.btnOpenMini.Font = new System.Drawing.Font("Cascadia Mono", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOpenMini.ForeColor = System.Drawing.Color.PaleVioletRed;
            this.btnOpenMini.Location = new System.Drawing.Point(5, 109);
            this.btnOpenMini.Name = "btnOpenMini";
            this.btnOpenMini.Size = new System.Drawing.Size(60, 43);
            this.btnOpenMini.TabIndex = 44;
            this.btnOpenMini.Text = "Открыть файл";
            this.btnOpenMini.UseVisualStyleBackColor = false;
            this.btnOpenMini.Click += new System.EventHandler(this.btnOpenMini_Click);
            // 
            // propertiesMini
            // 
            this.propertiesMini.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.propertiesMini.BackColor = System.Drawing.Color.White;
            this.propertiesMini.Font = new System.Drawing.Font("Malgun Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.propertiesMini.ForeColor = System.Drawing.Color.RosyBrown;
            this.propertiesMini.Location = new System.Drawing.Point(12, 5);
            this.propertiesMini.Name = "propertiesMini";
            this.propertiesMini.Size = new System.Drawing.Size(27, 34);
            this.propertiesMini.TabIndex = 45;
            this.propertiesMini.Text = "≡";
            this.propertiesMini.UseVisualStyleBackColor = false;
            this.propertiesMini.Click += new System.EventHandler(this.propertiesMini_Click);
            // 
            // PlayMini
            // 
            this.PlayMini.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PlayMini.BackColor = System.Drawing.Color.White;
            this.PlayMini.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayMini.ForeColor = System.Drawing.Color.RosyBrown;
            this.PlayMini.Location = new System.Drawing.Point(180, 171);
            this.PlayMini.Name = "PlayMini";
            this.PlayMini.Size = new System.Drawing.Size(39, 30);
            this.PlayMini.TabIndex = 46;
            this.PlayMini.Text = "➤";
            this.PlayMini.UseVisualStyleBackColor = false;
            this.PlayMini.Click += new System.EventHandler(this.PlayMini_Click);
            // 
            // btnPreviousMini
            // 
            this.btnPreviousMini.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnPreviousMini.BackColor = System.Drawing.Color.White;
            this.btnPreviousMini.Font = new System.Drawing.Font("Sitka Subheading", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnPreviousMini.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnPreviousMini.Location = new System.Drawing.Point(130, 177);
            this.btnPreviousMini.Name = "btnPreviousMini";
            this.btnPreviousMini.Size = new System.Drawing.Size(44, 24);
            this.btnPreviousMini.TabIndex = 48;
            this.btnPreviousMini.Text = "⊴";
            this.btnPreviousMini.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPreviousMini.UseVisualStyleBackColor = false;
            this.btnPreviousMini.Click += new System.EventHandler(this.btnPreviousMini_Click);
            // 
            // cmbRepeatMini
            // 
            this.cmbRepeatMini.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbRepeatMini.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.cmbRepeatMini.Font = new System.Drawing.Font("Cascadia Mono", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbRepeatMini.ForeColor = System.Drawing.Color.White;
            this.cmbRepeatMini.Location = new System.Drawing.Point(82, 177);
            this.cmbRepeatMini.Name = "cmbRepeatMini";
            this.cmbRepeatMini.Size = new System.Drawing.Size(42, 26);
            this.cmbRepeatMini.TabIndex = 50;
            this.cmbRepeatMini.Text = "🔁";
            this.cmbRepeatMini.UseVisualStyleBackColor = false;
            this.cmbRepeatMini.CheckedChanged += new System.EventHandler(this.cmbRepeatMini_CheckedChanged);
            // 
            // chkShuffleMini
            // 
            this.chkShuffleMini.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShuffleMini.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.chkShuffleMini.Font = new System.Drawing.Font("Cascadia Mono", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkShuffleMini.ForeColor = System.Drawing.Color.White;
            this.chkShuffleMini.Location = new System.Drawing.Point(285, 175);
            this.chkShuffleMini.Name = "chkShuffleMini";
            this.chkShuffleMini.Size = new System.Drawing.Size(41, 27);
            this.chkShuffleMini.TabIndex = 49;
            this.chkShuffleMini.Text = "🔀";
            this.chkShuffleMini.UseVisualStyleBackColor = false;
            // 
            // btnNextMini
            // 
            this.btnNextMini.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnNextMini.BackColor = System.Drawing.Color.White;
            this.btnNextMini.Font = new System.Drawing.Font("Sitka Subheading", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnNextMini.ForeColor = System.Drawing.Color.RosyBrown;
            this.btnNextMini.Location = new System.Drawing.Point(225, 179);
            this.btnNextMini.Name = "btnNextMini";
            this.btnNextMini.Size = new System.Drawing.Size(43, 24);
            this.btnNextMini.TabIndex = 47;
            this.btnNextMini.Text = "⊵";
            this.btnNextMini.UseVisualStyleBackColor = false;
            this.btnNextMini.Click += new System.EventHandler(this.btnNextMini_Click);
            // 
            // miniUpdateTimer
            // 
            this.miniUpdateTimer.Interval = 1000;
            this.miniUpdateTimer.Tick += new System.EventHandler(this.miniUpdateTimer_Tick);
            // 
            // miniTimelineToolTip
            // 
            this.miniTimelineToolTip.Popup += new System.Windows.Forms.PopupEventHandler(this.miniTimelineToolTip_Popup);
            // 
            // chkAlwaysOnTop
            // 
            this.chkAlwaysOnTop.BackColor = System.Drawing.Color.White;
            this.chkAlwaysOnTop.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chkAlwaysOnTop.Font = new System.Drawing.Font("Cascadia Mono", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkAlwaysOnTop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.chkAlwaysOnTop.Location = new System.Drawing.Point(5, 171);
            this.chkAlwaysOnTop.Name = "chkAlwaysOnTop";
            this.chkAlwaysOnTop.Size = new System.Drawing.Size(42, 30);
            this.chkAlwaysOnTop.TabIndex = 51;
            this.chkAlwaysOnTop.Text = "🗗";
            this.chkAlwaysOnTop.UseVisualStyleBackColor = false;
            this.chkAlwaysOnTop.CheckedChanged += new System.EventHandler(this.chkAlwaysOnTop_CheckedChanged);
            // 
            // MiniPlayerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(362, 207);
            this.Controls.Add(this.chkAlwaysOnTop);
            this.Controls.Add(this.videoViewMini);
            this.Controls.Add(this.lblTrackNameMini);
            this.Controls.Add(this.btnOpenMini);
            this.Controls.Add(this.propertiesMini);
            this.Controls.Add(this.PlayMini);
            this.Controls.Add(this.btnPreviousMini);
            this.Controls.Add(this.cmbRepeatMini);
            this.Controls.Add(this.chkShuffleMini);
            this.Controls.Add(this.btnNextMini);
            this.Controls.Add(this.btnInfoMini);
            this.Controls.Add(this.btnMuteMini);
            this.Controls.Add(this.trackVolumeMini);
            this.Controls.Add(this.trackBarMini);
            this.Controls.Add(this.pictureBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MiniPlayerForm";
            this.Text = "MiniPlayer";
            this.Load += new System.EventHandler(this.MiniPlayerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.videoViewMini)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolumeMini)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMini)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.PictureBox pictureBox;
        private LibVLCSharp.WinForms.VideoView videoViewMini;
        public System.Windows.Forms.TrackBar trackVolumeMini;
        private System.Windows.Forms.Button btnMuteMini;
        public System.Windows.Forms.Button btnInfoMini;
        private System.Windows.Forms.TrackBar trackBarMini;
        private System.Windows.Forms.Label lblTrackNameMini;
        private System.Windows.Forms.Button btnOpenMini;
        private System.Windows.Forms.Button propertiesMini;
        private System.Windows.Forms.Button PlayMini;
        private System.Windows.Forms.Button btnPreviousMini;
        private System.Windows.Forms.CheckBox cmbRepeatMini;
        private System.Windows.Forms.CheckBox chkShuffleMini;
        private System.Windows.Forms.Button btnNextMini;
        private System.Windows.Forms.Timer miniUpdateTimer;
        private System.Windows.Forms.ToolTip miniTimelineToolTip;
        private System.Windows.Forms.CheckBox chkAlwaysOnTop;
    }
}