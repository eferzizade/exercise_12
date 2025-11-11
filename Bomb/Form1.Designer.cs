namespace Bomb
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            bomb1 = new PictureBox();
            bomb2 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            right = new PictureBox();
            left = new PictureBox();
            woman = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)bomb1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bomb2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)right).BeginInit();
            ((System.ComponentModel.ISupportInitialize)left).BeginInit();
            ((System.ComponentModel.ISupportInitialize)woman).BeginInit();
            SuspendLayout();
            // 
            // bomb1
            // 
            bomb1.Image = Properties.Resources.console_gamepad_bomb_sports_gaming_video_sport_game_controller_icon_262437;
            bomb1.Location = new Point(47, 44);
            bomb1.Name = "bomb1";
            bomb1.Size = new Size(125, 62);
            bomb1.SizeMode = PictureBoxSizeMode.Zoom;
            bomb1.TabIndex = 0;
            bomb1.TabStop = false;
            bomb1.Click += bomb1_Click;
            // 
            // bomb2
            // 
            bomb2.Image = Properties.Resources.console_gamepad_bomb_sports_gaming_video_sport_game_controller_icon_262437;
            bomb2.Location = new Point(944, 44);
            bomb2.Name = "bomb2";
            bomb2.Size = new Size(125, 62);
            bomb2.SizeMode = PictureBoxSizeMode.Zoom;
            bomb2.TabIndex = 1;
            bomb2.TabStop = false;
            bomb2.Click += bomb2_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // right
            // 
            right.Image = Properties.Resources.scram;
            right.Location = new Point(503, 307);
            right.Name = "right";
            right.Size = new Size(77, 131);
            right.SizeMode = PictureBoxSizeMode.Zoom;
            right.TabIndex = 3;
            right.TabStop = false;
            // 
            // left
            // 
            left.Image = Properties.Resources.scram2;
            left.Location = new Point(503, 307);
            left.Name = "left";
            left.Size = new Size(77, 131);
            left.SizeMode = PictureBoxSizeMode.Zoom;
            left.TabIndex = 4;
            left.TabStop = false;
            left.Click += left_Click;
            // 
            // woman
            // 
            woman.Image = Properties.Resources.woman_icon_icons_com_49954;
            woman.Location = new Point(503, 307);
            woman.Name = "woman";
            woman.Size = new Size(77, 131);
            woman.SizeMode = PictureBoxSizeMode.Zoom;
            woman.TabIndex = 5;
            woman.TabStop = false;
            woman.Click += woman_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(1120, 450);
            Controls.Add(woman);
            Controls.Add(left);
            Controls.Add(right);
            Controls.Add(bomb2);
            Controls.Add(bomb1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bomb";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            ((System.ComponentModel.ISupportInitialize)bomb1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bomb2).EndInit();
            ((System.ComponentModel.ISupportInitialize)right).EndInit();
            ((System.ComponentModel.ISupportInitialize)left).EndInit();
            ((System.ComponentModel.ISupportInitialize)woman).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox bomb1;
        private PictureBox bomb2;
        private System.Windows.Forms.Timer timer1;
        private PictureBox right;
        private PictureBox left;
        private PictureBox woman;
    }
}
