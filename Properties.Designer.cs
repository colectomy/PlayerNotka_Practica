namespace Player_Danilova
{
    partial class PropertiesPlayer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PropertiesPlayer));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.TimerSleep = new System.Windows.Forms.Label();
            this.Prozrachnost = new System.Windows.Forms.Label();
            this.Style = new System.Windows.Forms.Label();
            this.chkDark = new System.Windows.Forms.CheckBox();
            this.chkLight = new System.Windows.Forms.CheckBox();
            this.Back = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.sleepTimer = new System.Windows.Forms.Timer(this.components);
            this.trackOpacity = new System.Windows.Forms.TrackBar();
            this.chkCompactMode = new System.Windows.Forms.CheckBox();
            this.cmbSleepTimer = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackOpacity)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-25, -32);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(736, 414);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // TimerSleep
            // 
            this.TimerSleep.AutoSize = true;
            this.TimerSleep.BackColor = System.Drawing.Color.White;
            this.TimerSleep.Font = new System.Drawing.Font("Cascadia Mono", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TimerSleep.ForeColor = System.Drawing.Color.RosyBrown;
            this.TimerSleep.Location = new System.Drawing.Point(22, 276);
            this.TimerSleep.Name = "TimerSleep";
            this.TimerSleep.Size = new System.Drawing.Size(133, 25);
            this.TimerSleep.TabIndex = 20;
            this.TimerSleep.Text = "Таймер сна:";
            // 
            // Prozrachnost
            // 
            this.Prozrachnost.AutoSize = true;
            this.Prozrachnost.BackColor = System.Drawing.Color.White;
            this.Prozrachnost.Font = new System.Drawing.Font("Cascadia Mono", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Prozrachnost.ForeColor = System.Drawing.Color.RosyBrown;
            this.Prozrachnost.Location = new System.Drawing.Point(22, 180);
            this.Prozrachnost.Name = "Prozrachnost";
            this.Prozrachnost.Size = new System.Drawing.Size(155, 25);
            this.Prozrachnost.TabIndex = 19;
            this.Prozrachnost.Text = "Прозрачность:";
            // 
            // Style
            // 
            this.Style.AutoSize = true;
            this.Style.BackColor = System.Drawing.Color.White;
            this.Style.Font = new System.Drawing.Font("Cascadia Mono", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Style.ForeColor = System.Drawing.Color.RosyBrown;
            this.Style.Location = new System.Drawing.Point(27, 62);
            this.Style.Name = "Style";
            this.Style.Size = new System.Drawing.Size(67, 25);
            this.Style.TabIndex = 18;
            this.Style.Text = "Тема:";
            // 
            // chkDark
            // 
            this.chkDark.AutoSize = true;
            this.chkDark.BackColor = System.Drawing.Color.White;
            this.chkDark.Font = new System.Drawing.Font("Cascadia Mono", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkDark.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.chkDark.Location = new System.Drawing.Point(86, 139);
            this.chkDark.Name = "chkDark";
            this.chkDark.Size = new System.Drawing.Size(91, 24);
            this.chkDark.TabIndex = 17;
            this.chkDark.Text = "Темная ";
            this.chkDark.UseVisualStyleBackColor = false;
            this.chkDark.CheckedChanged += new System.EventHandler(this.BlackStyle_CheckedChanged);
            // 
            // chkLight
            // 
            this.chkLight.AutoSize = true;
            this.chkLight.BackColor = System.Drawing.Color.White;
            this.chkLight.Font = new System.Drawing.Font("Cascadia Mono", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkLight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.chkLight.Location = new System.Drawing.Point(90, 100);
            this.chkLight.Name = "chkLight";
            this.chkLight.Size = new System.Drawing.Size(100, 24);
            this.chkLight.TabIndex = 16;
            this.chkLight.Text = "Светлая ";
            this.chkLight.UseVisualStyleBackColor = false;
            this.chkLight.CheckedChanged += new System.EventHandler(this.LightStyle_CheckedChanged);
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
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(-25, -3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(736, 414);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox2.TabIndex = 14;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // sleepTimer
            // 
            this.sleepTimer.Interval = 1000;
            this.sleepTimer.Tick += new System.EventHandler(this.sleepTimer_Tick);
            // 
            // trackOpacity
            // 
            this.trackOpacity.AutoSize = false;
            this.trackOpacity.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.trackOpacity.Location = new System.Drawing.Point(32, 222);
            this.trackOpacity.Maximum = 100;
            this.trackOpacity.Minimum = 30;
            this.trackOpacity.Name = "trackOpacity";
            this.trackOpacity.Size = new System.Drawing.Size(424, 31);
            this.trackOpacity.TabIndex = 32;
            this.trackOpacity.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackOpacity.Value = 100;
            this.trackOpacity.Scroll += new System.EventHandler(this.trackOpacity_Scroll);
            // 
            // chkCompactMode
            // 
            this.chkCompactMode.AutoSize = true;
            this.chkCompactMode.BackColor = System.Drawing.Color.White;
            this.chkCompactMode.Font = new System.Drawing.Font("Cascadia Mono", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkCompactMode.ForeColor = System.Drawing.Color.RosyBrown;
            this.chkCompactMode.Location = new System.Drawing.Point(27, 323);
            this.chkCompactMode.Name = "chkCompactMode";
            this.chkCompactMode.Size = new System.Drawing.Size(141, 29);
            this.chkCompactMode.TabIndex = 33;
            this.chkCompactMode.Text = "Мини-режим";
            this.chkCompactMode.UseVisualStyleBackColor = false;
            this.chkCompactMode.CheckedChanged += new System.EventHandler(this.chkCompactMode_CheckedChanged);
            // 
            // cmbSleepTimer
            // 
            this.cmbSleepTimer.DisplayMember = "Выключено";
            this.cmbSleepTimer.FormattingEnabled = true;
            this.cmbSleepTimer.Location = new System.Drawing.Point(171, 280);
            this.cmbSleepTimer.Name = "cmbSleepTimer";
            this.cmbSleepTimer.Size = new System.Drawing.Size(121, 21);
            this.cmbSleepTimer.TabIndex = 34;
            this.cmbSleepTimer.ValueMember = "15 минут";
            this.cmbSleepTimer.SelectedIndexChanged += new System.EventHandler(this.cmbSleepTimer_SelectedIndexChanged);
            // 
            // PropertiesPlayer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(458, 364);
            this.Controls.Add(this.cmbSleepTimer);
            this.Controls.Add(this.chkCompactMode);
            this.Controls.Add(this.trackOpacity);
            this.Controls.Add(this.TimerSleep);
            this.Controls.Add(this.Prozrachnost);
            this.Controls.Add(this.Style);
            this.Controls.Add(this.chkDark);
            this.Controls.Add(this.chkLight);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PropertiesPlayer";
            this.Text = "Properties";
            this.Load += new System.EventHandler(this.PropertiesPlayer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackOpacity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label TimerSleep;
        private System.Windows.Forms.Label Prozrachnost;
        private System.Windows.Forms.Label Style;
        private System.Windows.Forms.CheckBox chkDark;
        private System.Windows.Forms.CheckBox chkLight;
        private System.Windows.Forms.Button Back;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Timer sleepTimer;
        private System.Windows.Forms.TrackBar trackOpacity;
        private System.Windows.Forms.CheckBox chkCompactMode;
        private System.Windows.Forms.ComboBox cmbSleepTimer;
    }
}