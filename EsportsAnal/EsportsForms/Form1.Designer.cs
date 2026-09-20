namespace EsportsForms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            comboBoxTeamA = new ComboBox();
            comboBoxTeamB = new ComboBox();
            comboBoxMap = new ComboBox();
            pictureBoxA = new PictureBox();
            pictureBoxB = new PictureBox();
            btnCalculate = new Button();
            lblStatsA = new Label();
            lblStatsB = new Label();
            lblResult = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxB).BeginInit();
            SuspendLayout();
            // 
            // comboBoxTeamA
            // 
            comboBoxTeamA.FormattingEnabled = true;
            comboBoxTeamA.Location = new Point(13, 12);
            comboBoxTeamA.Name = "comboBoxTeamA";
            comboBoxTeamA.Size = new Size(119, 23);
            comboBoxTeamA.TabIndex = 0;
            // 
            // comboBoxTeamB
            // 
            comboBoxTeamB.FormattingEnabled = true;
            comboBoxTeamB.Location = new Point(565, 12);
            comboBoxTeamB.Name = "comboBoxTeamB";
            comboBoxTeamB.Size = new Size(120, 23);
            comboBoxTeamB.TabIndex = 1;
            // 
            // comboBoxMap
            // 
            comboBoxMap.FormattingEnabled = true;
            comboBoxMap.Location = new Point(308, 12);
            comboBoxMap.Name = "comboBoxMap";
            comboBoxMap.Size = new Size(120, 23);
            comboBoxMap.TabIndex = 2;
            // 
            // pictureBoxA
            // 
            pictureBoxA.Location = new Point(12, 41);
            pictureBoxA.Name = "pictureBoxA";
            pictureBoxA.Size = new Size(120, 120);
            pictureBoxA.TabIndex = 3;
            pictureBoxA.TabStop = false;
            // 
            // pictureBoxB
            // 
            pictureBoxB.Location = new Point(565, 41);
            pictureBoxB.Name = "pictureBoxB";
            pictureBoxB.Size = new Size(120, 120);
            pictureBoxB.TabIndex = 4;
            pictureBoxB.TabStop = false;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(260, 416);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(168, 22);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Рассчитать / Сравнить";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblStatsA
            // 
            lblStatsA.AutoSize = true;
            lblStatsA.ForeColor = SystemColors.Control;
            lblStatsA.Location = new Point(13, 167);
            lblStatsA.Name = "lblStatsA";
            lblStatsA.Size = new Size(15, 15);
            lblStatsA.TabIndex = 6;
            lblStatsA.Text = "A";
            // 
            // lblStatsB
            // 
            lblStatsB.AutoSize = true;
            lblStatsB.ForeColor = SystemColors.Control;
            lblStatsB.Location = new Point(565, 167);
            lblStatsB.Name = "lblStatsB";
            lblStatsB.Size = new Size(14, 15);
            lblStatsB.TabIndex = 7;
            lblStatsB.Text = "B";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(325, 167);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(39, 15);
            lblResult.TabIndex = 8;
            lblResult.Text = "Result";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(714, 450);
            Controls.Add(lblResult);
            Controls.Add(lblStatsB);
            Controls.Add(lblStatsA);
            Controls.Add(btnCalculate);
            Controls.Add(pictureBoxB);
            Controls.Add(pictureBoxA);
            Controls.Add(comboBoxMap);
            Controls.Add(comboBoxTeamB);
            Controls.Add(comboBoxTeamA);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxA).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxB).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxTeamA;
        private ComboBox comboBoxTeamB;
        private ComboBox comboBoxMap;
        private PictureBox pictureBoxA;
        private PictureBox pictureBoxB;
        private Button btnCalculate;
        private Label lblStatsA;
        private Label lblStatsB;
        private Label lblResult;
    }
}
