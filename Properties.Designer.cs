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
            this.label4 = new System.Windows.Forms.Label();
            this.TimerSleep = new System.Windows.Forms.Label();
            this.Prozrachnost = new System.Windows.Forms.Label();
            this.Style = new System.Windows.Forms.Label();
            this.BlackStyle = new System.Windows.Forms.CheckBox();
            this.LightStyle = new System.Windows.Forms.CheckBox();
            this.Back = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this._sleepSeconds = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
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
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(133, 243);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 21;
            this.label4.Text = "label4";
            // 
            // TimerSleep
            // 
            this.TimerSleep.AutoSize = true;
            this.TimerSleep.BackColor = System.Drawing.Color.White;
            this.TimerSleep.Font = new System.Drawing.Font("Sitka Subheading", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.TimerSleep.ForeColor = System.Drawing.Color.RosyBrown;
            this.TimerSleep.Location = new System.Drawing.Point(44, 280);
            this.TimerSleep.Name = "TimerSleep";
            this.TimerSleep.Size = new System.Drawing.Size(132, 30);
            this.TimerSleep.TabIndex = 20;
            this.TimerSleep.Text = "Таймер сна:";
            // 
            // Prozrachnost
            // 
            this.Prozrachnost.AutoSize = true;
            this.Prozrachnost.BackColor = System.Drawing.Color.White;
            this.Prozrachnost.Font = new System.Drawing.Font("Sitka Subheading", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.Prozrachnost.ForeColor = System.Drawing.Color.RosyBrown;
            this.Prozrachnost.Location = new System.Drawing.Point(44, 186);
            this.Prozrachnost.Name = "Prozrachnost";
            this.Prozrachnost.Size = new System.Drawing.Size(166, 30);
            this.Prozrachnost.TabIndex = 19;
            this.Prozrachnost.Text = "Прозрачность:";
            // 
            // Style
            // 
            this.Style.AutoSize = true;
            this.Style.BackColor = System.Drawing.Color.White;
            this.Style.Font = new System.Drawing.Font("Sitka Subheading", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.Style.ForeColor = System.Drawing.Color.RosyBrown;
            this.Style.Location = new System.Drawing.Point(44, 71);
            this.Style.Name = "Style";
            this.Style.Size = new System.Drawing.Size(69, 30);
            this.Style.TabIndex = 18;
            this.Style.Text = "Тема:";
            // 
            // BlackStyle
            // 
            this.BlackStyle.AutoSize = true;
            this.BlackStyle.BackColor = System.Drawing.Color.White;
            this.BlackStyle.Font = new System.Drawing.Font("Sitka Subheading", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.BlackStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.BlackStyle.Location = new System.Drawing.Point(104, 146);
            this.BlackStyle.Name = "BlackStyle";
            this.BlackStyle.Size = new System.Drawing.Size(86, 25);
            this.BlackStyle.TabIndex = 17;
            this.BlackStyle.Text = "Темная ";
            this.BlackStyle.UseVisualStyleBackColor = false;
            // 
            // LightStyle
            // 
            this.LightStyle.AutoSize = true;
            this.LightStyle.BackColor = System.Drawing.Color.White;
            this.LightStyle.Font = new System.Drawing.Font("Sitka Subheading", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LightStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.LightStyle.Location = new System.Drawing.Point(104, 104);
            this.LightStyle.Name = "LightStyle";
            this.LightStyle.Size = new System.Drawing.Size(94, 25);
            this.LightStyle.TabIndex = 16;
            this.LightStyle.Text = "Светлая ";
            this.LightStyle.UseVisualStyleBackColor = false;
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
            // 
            // PropertiesPlayer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(658, 403);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TimerSleep);
            this.Controls.Add(this.Prozrachnost);
            this.Controls.Add(this.Style);
            this.Controls.Add(this.BlackStyle);
            this.Controls.Add(this.LightStyle);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PropertiesPlayer";
            this.Text = "Properties";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label TimerSleep;
        private System.Windows.Forms.Label Prozrachnost;
        private System.Windows.Forms.Label Style;
        private System.Windows.Forms.CheckBox BlackStyle;
        private System.Windows.Forms.CheckBox LightStyle;
        private System.Windows.Forms.Button Back;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Timer _sleepSeconds;
    }
}