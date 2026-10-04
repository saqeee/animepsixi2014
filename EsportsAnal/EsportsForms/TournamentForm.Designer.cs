namespace EsportsForms
{
    partial class TournamentForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblHeaderQf = new Label();
            lblHeaderSf = new Label();
            lblHeaderFinal = new Label();
            pnlQf1 = new Panel();
            qf1_teamA = new ComboBox();
            qf1_teamB = new ComboBox();
            qf1_chanceA = new Label();
            qf1_chanceB = new Label();
            pnlQf2 = new Panel();
            qf2_teamA = new ComboBox();
            qf2_teamB = new ComboBox();
            qf2_chanceA = new Label();
            qf2_chanceB = new Label();
            pnlQf3 = new Panel();
            qf3_teamA = new ComboBox();
            qf3_teamB = new ComboBox();
            qf3_chanceA = new Label();
            qf3_chanceB = new Label();
            pnlQf4 = new Panel();
            qf4_teamA = new ComboBox();
            qf4_teamB = new ComboBox();
            qf4_chanceA = new Label();
            qf4_chanceB = new Label();
            pnlSf1 = new Panel();
            sf1_teamA = new ComboBox();
            sf1_teamB = new ComboBox();
            sf1_chanceA = new Label();
            sf1_chanceB = new Label();
            pnlSf2 = new Panel();
            sf2_teamA = new ComboBox();
            sf2_teamB = new ComboBox();
            sf2_chanceA = new Label();
            sf2_chanceB = new Label();
            pnlFinal = new Panel();
            final_teamA = new ComboBox();
            final_teamB = new ComboBox();
            final_chanceA = new Label();
            final_chanceB = new Label();
            lblChampion = new Label();
            btnExtraCalculate = new Button();
            btnTeams = new Button();
            pnlQf1.SuspendLayout();
            pnlQf2.SuspendLayout();
            pnlQf3.SuspendLayout();
            pnlQf4.SuspendLayout();
            pnlSf1.SuspendLayout();
            pnlSf2.SuspendLayout();
            pnlFinal.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeaderQf
            // 
            lblHeaderQf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeaderQf.ForeColor = Color.White;
            lblHeaderQf.Location = new Point(35, 23);
            lblHeaderQf.Margin = new Padding(4, 0, 4, 0);
            lblHeaderQf.Name = "lblHeaderQf";
            lblHeaderQf.Size = new Size(280, 23);
            lblHeaderQf.TabIndex = 0;
            lblHeaderQf.Text = "ЧЕТВЕРТЬФИНАЛ";
            lblHeaderQf.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblHeaderSf
            // 
            lblHeaderSf.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeaderSf.ForeColor = Color.White;
            lblHeaderSf.Location = new Point(373, 23);
            lblHeaderSf.Margin = new Padding(4, 0, 4, 0);
            lblHeaderSf.Name = "lblHeaderSf";
            lblHeaderSf.Size = new Size(280, 20);
            lblHeaderSf.TabIndex = 1;
            lblHeaderSf.Text = "ПОЛУФИНАЛ";
            lblHeaderSf.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblHeaderFinal
            // 
            lblHeaderFinal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeaderFinal.ForeColor = Color.Gold;
            lblHeaderFinal.Location = new Point(712, 23);
            lblHeaderFinal.Margin = new Padding(4, 0, 4, 0);
            lblHeaderFinal.Name = "lblHeaderFinal";
            lblHeaderFinal.Size = new Size(280, 23);
            lblHeaderFinal.TabIndex = 2;
            lblHeaderFinal.Text = "ГРАНД-ФИНАЛ";
            lblHeaderFinal.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnlQf1
            // 
            pnlQf1.BackColor = Color.FromArgb(35, 37, 53);
            pnlQf1.BorderStyle = BorderStyle.FixedSingle;
            pnlQf1.Controls.Add(qf1_teamA);
            pnlQf1.Controls.Add(qf1_teamB);
            pnlQf1.Controls.Add(qf1_chanceA);
            pnlQf1.Controls.Add(qf1_chanceB);
            pnlQf1.Location = new Point(35, 58);
            pnlQf1.Margin = new Padding(4, 3, 4, 3);
            pnlQf1.Name = "pnlQf1";
            pnlQf1.Size = new Size(280, 98);
            pnlQf1.TabIndex = 3;
            // 
            // qf1_teamA
            // 
            qf1_teamA.BackColor = Color.FromArgb(49, 50, 68);
            qf1_teamA.DropDownStyle = ComboBoxStyle.DropDownList;
            qf1_teamA.FlatStyle = FlatStyle.Flat;
            qf1_teamA.ForeColor = Color.White;
            qf1_teamA.FormattingEnabled = true;
            qf1_teamA.Location = new Point(12, 12);
            qf1_teamA.Margin = new Padding(4, 3, 4, 3);
            qf1_teamA.Name = "qf1_teamA";
            qf1_teamA.Size = new Size(163, 23);
            qf1_teamA.TabIndex = 0;
            qf1_teamA.SelectedIndexChanged += TeamsChanged;
            // 
            // qf1_teamB
            // 
            qf1_teamB.BackColor = Color.FromArgb(49, 50, 68);
            qf1_teamB.DropDownStyle = ComboBoxStyle.DropDownList;
            qf1_teamB.FlatStyle = FlatStyle.Flat;
            qf1_teamB.ForeColor = Color.White;
            qf1_teamB.FormattingEnabled = true;
            qf1_teamB.Location = new Point(12, 52);
            qf1_teamB.Margin = new Padding(4, 3, 4, 3);
            qf1_teamB.Name = "qf1_teamB";
            qf1_teamB.Size = new Size(163, 23);
            qf1_teamB.TabIndex = 1;
            qf1_teamB.SelectedIndexChanged += TeamsChanged;
            // 
            // qf1_chanceA
            // 
            qf1_chanceA.BackColor = Color.FromArgb(60, 60, 80);
            qf1_chanceA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            qf1_chanceA.ForeColor = Color.White;
            qf1_chanceA.Location = new Point(187, 12);
            qf1_chanceA.Margin = new Padding(4, 0, 4, 0);
            qf1_chanceA.Name = "qf1_chanceA";
            qf1_chanceA.Size = new Size(76, 24);
            qf1_chanceA.TabIndex = 2;
            qf1_chanceA.Text = "0%";
            qf1_chanceA.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // qf1_chanceB
            // 
            qf1_chanceB.BackColor = Color.FromArgb(60, 60, 80);
            qf1_chanceB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            qf1_chanceB.ForeColor = Color.White;
            qf1_chanceB.Location = new Point(187, 52);
            qf1_chanceB.Margin = new Padding(4, 0, 4, 0);
            qf1_chanceB.Name = "qf1_chanceB";
            qf1_chanceB.Size = new Size(76, 24);
            qf1_chanceB.TabIndex = 3;
            qf1_chanceB.Text = "0%";
            qf1_chanceB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlQf2
            // 
            pnlQf2.BackColor = Color.FromArgb(35, 37, 53);
            pnlQf2.BorderStyle = BorderStyle.FixedSingle;
            pnlQf2.Controls.Add(qf2_teamA);
            pnlQf2.Controls.Add(qf2_teamB);
            pnlQf2.Controls.Add(qf2_chanceA);
            pnlQf2.Controls.Add(qf2_chanceB);
            pnlQf2.Location = new Point(35, 173);
            pnlQf2.Margin = new Padding(4, 3, 4, 3);
            pnlQf2.Name = "pnlQf2";
            pnlQf2.Size = new Size(280, 98);
            pnlQf2.TabIndex = 4;
            // 
            // qf2_teamA
            // 
            qf2_teamA.BackColor = Color.FromArgb(49, 50, 68);
            qf2_teamA.DropDownStyle = ComboBoxStyle.DropDownList;
            qf2_teamA.FlatStyle = FlatStyle.Flat;
            qf2_teamA.ForeColor = Color.White;
            qf2_teamA.FormattingEnabled = true;
            qf2_teamA.Location = new Point(12, 12);
            qf2_teamA.Margin = new Padding(4, 3, 4, 3);
            qf2_teamA.Name = "qf2_teamA";
            qf2_teamA.Size = new Size(163, 23);
            qf2_teamA.TabIndex = 0;
            qf2_teamA.SelectedIndexChanged += TeamsChanged;
            // 
            // qf2_teamB
            // 
            qf2_teamB.BackColor = Color.FromArgb(49, 50, 68);
            qf2_teamB.DropDownStyle = ComboBoxStyle.DropDownList;
            qf2_teamB.FlatStyle = FlatStyle.Flat;
            qf2_teamB.ForeColor = Color.White;
            qf2_teamB.FormattingEnabled = true;
            qf2_teamB.Location = new Point(12, 52);
            qf2_teamB.Margin = new Padding(4, 3, 4, 3);
            qf2_teamB.Name = "qf2_teamB";
            qf2_teamB.Size = new Size(163, 23);
            qf2_teamB.TabIndex = 1;
            qf2_teamB.SelectedIndexChanged += TeamsChanged;
            // 
            // qf2_chanceA
            // 
            qf2_chanceA.BackColor = Color.FromArgb(60, 60, 80);
            qf2_chanceA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            qf2_chanceA.ForeColor = Color.White;
            qf2_chanceA.Location = new Point(187, 12);
            qf2_chanceA.Margin = new Padding(4, 0, 4, 0);
            qf2_chanceA.Name = "qf2_chanceA";
            qf2_chanceA.Size = new Size(76, 24);
            qf2_chanceA.TabIndex = 2;
            qf2_chanceA.Text = "0%";
            qf2_chanceA.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // qf2_chanceB
            // 
            qf2_chanceB.BackColor = Color.FromArgb(60, 60, 80);
            qf2_chanceB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            qf2_chanceB.ForeColor = Color.White;
            qf2_chanceB.Location = new Point(187, 52);
            qf2_chanceB.Margin = new Padding(4, 0, 4, 0);
            qf2_chanceB.Name = "qf2_chanceB";
            qf2_chanceB.Size = new Size(76, 24);
            qf2_chanceB.TabIndex = 3;
            qf2_chanceB.Text = "0%";
            qf2_chanceB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlQf3
            // 
            pnlQf3.BackColor = Color.FromArgb(35, 37, 53);
            pnlQf3.BorderStyle = BorderStyle.FixedSingle;
            pnlQf3.Controls.Add(qf3_teamA);
            pnlQf3.Controls.Add(qf3_teamB);
            pnlQf3.Controls.Add(qf3_chanceA);
            pnlQf3.Controls.Add(qf3_chanceB);
            pnlQf3.Location = new Point(35, 288);
            pnlQf3.Margin = new Padding(4, 3, 4, 3);
            pnlQf3.Name = "pnlQf3";
            pnlQf3.Size = new Size(280, 98);
            pnlQf3.TabIndex = 5;
            // 
            // qf3_teamA
            // 
            qf3_teamA.BackColor = Color.FromArgb(49, 50, 68);
            qf3_teamA.DropDownStyle = ComboBoxStyle.DropDownList;
            qf3_teamA.FlatStyle = FlatStyle.Flat;
            qf3_teamA.ForeColor = Color.White;
            qf3_teamA.FormattingEnabled = true;
            qf3_teamA.Location = new Point(12, 12);
            qf3_teamA.Margin = new Padding(4, 3, 4, 3);
            qf3_teamA.Name = "qf3_teamA";
            qf3_teamA.Size = new Size(163, 23);
            qf3_teamA.TabIndex = 0;
            qf3_teamA.SelectedIndexChanged += TeamsChanged;
            // 
            // qf3_teamB
            // 
            qf3_teamB.BackColor = Color.FromArgb(49, 50, 68);
            qf3_teamB.DropDownStyle = ComboBoxStyle.DropDownList;
            qf3_teamB.FlatStyle = FlatStyle.Flat;
            qf3_teamB.ForeColor = Color.White;
            qf3_teamB.FormattingEnabled = true;
            qf3_teamB.Location = new Point(12, 52);
            qf3_teamB.Margin = new Padding(4, 3, 4, 3);
            qf3_teamB.Name = "qf3_teamB";
            qf3_teamB.Size = new Size(163, 23);
            qf3_teamB.TabIndex = 1;
            qf3_teamB.SelectedIndexChanged += TeamsChanged;
            // 
            // qf3_chanceA
            // 
            qf3_chanceA.BackColor = Color.FromArgb(60, 60, 80);
            qf3_chanceA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            qf3_chanceA.ForeColor = Color.White;
            qf3_chanceA.Location = new Point(187, 12);
            qf3_chanceA.Margin = new Padding(4, 0, 4, 0);
            qf3_chanceA.Name = "qf3_chanceA";
            qf3_chanceA.Size = new Size(76, 24);
            qf3_chanceA.TabIndex = 2;
            qf3_chanceA.Text = "0%";
            qf3_chanceA.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // qf3_chanceB
            // 
            qf3_chanceB.BackColor = Color.FromArgb(60, 60, 80);
            qf3_chanceB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            qf3_chanceB.ForeColor = Color.White;
            qf3_chanceB.Location = new Point(187, 52);
            qf3_chanceB.Margin = new Padding(4, 0, 4, 0);
            qf3_chanceB.Name = "qf3_chanceB";
            qf3_chanceB.Size = new Size(76, 24);
            qf3_chanceB.TabIndex = 3;
            qf3_chanceB.Text = "0%";
            qf3_chanceB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlQf4
            // 
            pnlQf4.BackColor = Color.FromArgb(35, 37, 53);
            pnlQf4.BorderStyle = BorderStyle.FixedSingle;
            pnlQf4.Controls.Add(qf4_teamA);
            pnlQf4.Controls.Add(qf4_teamB);
            pnlQf4.Controls.Add(qf4_chanceA);
            pnlQf4.Controls.Add(qf4_chanceB);
            pnlQf4.Location = new Point(35, 404);
            pnlQf4.Margin = new Padding(4, 3, 4, 3);
            pnlQf4.Name = "pnlQf4";
            pnlQf4.Size = new Size(280, 98);
            pnlQf4.TabIndex = 6;
            // 
            // qf4_teamA
            // 
            qf4_teamA.BackColor = Color.FromArgb(49, 50, 68);
            qf4_teamA.DropDownStyle = ComboBoxStyle.DropDownList;
            qf4_teamA.FlatStyle = FlatStyle.Flat;
            qf4_teamA.ForeColor = Color.White;
            qf4_teamA.FormattingEnabled = true;
            qf4_teamA.Location = new Point(12, 12);
            qf4_teamA.Margin = new Padding(4, 3, 4, 3);
            qf4_teamA.Name = "qf4_teamA";
            qf4_teamA.Size = new Size(163, 23);
            qf4_teamA.TabIndex = 0;
            qf4_teamA.SelectedIndexChanged += TeamsChanged;
            // 
            // qf4_teamB
            // 
            qf4_teamB.BackColor = Color.FromArgb(49, 50, 68);
            qf4_teamB.DropDownStyle = ComboBoxStyle.DropDownList;
            qf4_teamB.FlatStyle = FlatStyle.Flat;
            qf4_teamB.ForeColor = Color.White;
            qf4_teamB.FormattingEnabled = true;
            qf4_teamB.Location = new Point(12, 52);
            qf4_teamB.Margin = new Padding(4, 3, 4, 3);
            qf4_teamB.Name = "qf4_teamB";
            qf4_teamB.Size = new Size(163, 23);
            qf4_teamB.TabIndex = 1;
            qf4_teamB.SelectedIndexChanged += TeamsChanged;
            // 
            // qf4_chanceA
            // 
            qf4_chanceA.BackColor = Color.FromArgb(60, 60, 80);
            qf4_chanceA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            qf4_chanceA.ForeColor = Color.White;
            qf4_chanceA.Location = new Point(187, 12);
            qf4_chanceA.Margin = new Padding(4, 0, 4, 0);
            qf4_chanceA.Name = "qf4_chanceA";
            qf4_chanceA.Size = new Size(76, 24);
            qf4_chanceA.TabIndex = 2;
            qf4_chanceA.Text = "0%";
            qf4_chanceA.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // qf4_chanceB
            // 
            qf4_chanceB.BackColor = Color.FromArgb(60, 60, 80);
            qf4_chanceB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            qf4_chanceB.ForeColor = Color.White;
            qf4_chanceB.Location = new Point(187, 52);
            qf4_chanceB.Margin = new Padding(4, 0, 4, 0);
            qf4_chanceB.Name = "qf4_chanceB";
            qf4_chanceB.Size = new Size(76, 24);
            qf4_chanceB.TabIndex = 3;
            qf4_chanceB.Text = "0%";
            qf4_chanceB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlSf1
            // 
            pnlSf1.BackColor = Color.FromArgb(35, 37, 53);
            pnlSf1.BorderStyle = BorderStyle.FixedSingle;
            pnlSf1.Controls.Add(sf1_teamA);
            pnlSf1.Controls.Add(sf1_teamB);
            pnlSf1.Controls.Add(sf1_chanceA);
            pnlSf1.Controls.Add(sf1_chanceB);
            pnlSf1.Location = new Point(373, 115);
            pnlSf1.Margin = new Padding(4, 3, 4, 3);
            pnlSf1.Name = "pnlSf1";
            pnlSf1.Size = new Size(280, 98);
            pnlSf1.TabIndex = 7;
            // 
            // sf1_teamA
            // 
            sf1_teamA.BackColor = Color.FromArgb(49, 50, 68);
            sf1_teamA.DropDownStyle = ComboBoxStyle.DropDownList;
            sf1_teamA.FlatStyle = FlatStyle.Flat;
            sf1_teamA.ForeColor = Color.White;
            sf1_teamA.FormattingEnabled = true;
            sf1_teamA.Location = new Point(12, 12);
            sf1_teamA.Margin = new Padding(4, 3, 4, 3);
            sf1_teamA.Name = "sf1_teamA";
            sf1_teamA.Size = new Size(163, 23);
            sf1_teamA.TabIndex = 0;
            sf1_teamA.SelectedIndexChanged += TeamsChanged;
            // 
            // sf1_teamB
            // 
            sf1_teamB.BackColor = Color.FromArgb(49, 50, 68);
            sf1_teamB.DropDownStyle = ComboBoxStyle.DropDownList;
            sf1_teamB.FlatStyle = FlatStyle.Flat;
            sf1_teamB.ForeColor = Color.White;
            sf1_teamB.FormattingEnabled = true;
            sf1_teamB.Location = new Point(12, 52);
            sf1_teamB.Margin = new Padding(4, 3, 4, 3);
            sf1_teamB.Name = "sf1_teamB";
            sf1_teamB.Size = new Size(163, 23);
            sf1_teamB.TabIndex = 1;
            sf1_teamB.SelectedIndexChanged += TeamsChanged;
            // 
            // sf1_chanceA
            // 
            sf1_chanceA.BackColor = Color.FromArgb(60, 60, 80);
            sf1_chanceA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            sf1_chanceA.ForeColor = Color.White;
            sf1_chanceA.Location = new Point(187, 12);
            sf1_chanceA.Margin = new Padding(4, 0, 4, 0);
            sf1_chanceA.Name = "sf1_chanceA";
            sf1_chanceA.Size = new Size(76, 24);
            sf1_chanceA.TabIndex = 2;
            sf1_chanceA.Text = "0%";
            sf1_chanceA.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // sf1_chanceB
            // 
            sf1_chanceB.BackColor = Color.FromArgb(60, 60, 80);
            sf1_chanceB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            sf1_chanceB.ForeColor = Color.White;
            sf1_chanceB.Location = new Point(187, 52);
            sf1_chanceB.Margin = new Padding(4, 0, 4, 0);
            sf1_chanceB.Name = "sf1_chanceB";
            sf1_chanceB.Size = new Size(76, 24);
            sf1_chanceB.TabIndex = 3;
            sf1_chanceB.Text = "0%";
            sf1_chanceB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlSf2
            // 
            pnlSf2.BackColor = Color.FromArgb(35, 37, 53);
            pnlSf2.BorderStyle = BorderStyle.FixedSingle;
            pnlSf2.Controls.Add(sf2_teamA);
            pnlSf2.Controls.Add(sf2_teamB);
            pnlSf2.Controls.Add(sf2_chanceA);
            pnlSf2.Controls.Add(sf2_chanceB);
            pnlSf2.Location = new Point(373, 346);
            pnlSf2.Margin = new Padding(4, 3, 4, 3);
            pnlSf2.Name = "pnlSf2";
            pnlSf2.Size = new Size(280, 98);
            pnlSf2.TabIndex = 8;
            // 
            // sf2_teamA
            // 
            sf2_teamA.BackColor = Color.FromArgb(49, 50, 68);
            sf2_teamA.DropDownStyle = ComboBoxStyle.DropDownList;
            sf2_teamA.FlatStyle = FlatStyle.Flat;
            sf2_teamA.ForeColor = Color.White;
            sf2_teamA.FormattingEnabled = true;
            sf2_teamA.Location = new Point(12, 12);
            sf2_teamA.Margin = new Padding(4, 3, 4, 3);
            sf2_teamA.Name = "sf2_teamA";
            sf2_teamA.Size = new Size(163, 23);
            sf2_teamA.TabIndex = 0;
            sf2_teamA.SelectedIndexChanged += TeamsChanged;
            // 
            // sf2_teamB
            // 
            sf2_teamB.BackColor = Color.FromArgb(49, 50, 68);
            sf2_teamB.DropDownStyle = ComboBoxStyle.DropDownList;
            sf2_teamB.FlatStyle = FlatStyle.Flat;
            sf2_teamB.ForeColor = Color.White;
            sf2_teamB.FormattingEnabled = true;
            sf2_teamB.Location = new Point(12, 52);
            sf2_teamB.Margin = new Padding(4, 3, 4, 3);
            sf2_teamB.Name = "sf2_teamB";
            sf2_teamB.Size = new Size(163, 23);
            sf2_teamB.TabIndex = 1;
            sf2_teamB.SelectedIndexChanged += TeamsChanged;
            // 
            // sf2_chanceA
            // 
            sf2_chanceA.BackColor = Color.FromArgb(60, 60, 80);
            sf2_chanceA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            sf2_chanceA.ForeColor = Color.White;
            sf2_chanceA.Location = new Point(187, 12);
            sf2_chanceA.Margin = new Padding(4, 0, 4, 0);
            sf2_chanceA.Name = "sf2_chanceA";
            sf2_chanceA.Size = new Size(76, 24);
            sf2_chanceA.TabIndex = 2;
            sf2_chanceA.Text = "0%";
            sf2_chanceA.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // sf2_chanceB
            // 
            sf2_chanceB.BackColor = Color.FromArgb(60, 60, 80);
            sf2_chanceB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            sf2_chanceB.ForeColor = Color.White;
            sf2_chanceB.Location = new Point(187, 52);
            sf2_chanceB.Margin = new Padding(4, 0, 4, 0);
            sf2_chanceB.Name = "sf2_chanceB";
            sf2_chanceB.Size = new Size(76, 24);
            sf2_chanceB.TabIndex = 3;
            sf2_chanceB.Text = "0%";
            sf2_chanceB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlFinal
            // 
            pnlFinal.BackColor = Color.FromArgb(35, 37, 53);
            pnlFinal.BorderStyle = BorderStyle.FixedSingle;
            pnlFinal.Controls.Add(final_teamA);
            pnlFinal.Controls.Add(final_teamB);
            pnlFinal.Controls.Add(final_chanceA);
            pnlFinal.Controls.Add(final_chanceB);
            pnlFinal.Location = new Point(712, 231);
            pnlFinal.Margin = new Padding(4, 3, 4, 3);
            pnlFinal.Name = "pnlFinal";
            pnlFinal.Size = new Size(280, 98);
            pnlFinal.TabIndex = 9;
            // 
            // final_teamA
            // 
            final_teamA.BackColor = Color.FromArgb(49, 50, 68);
            final_teamA.DropDownStyle = ComboBoxStyle.DropDownList;
            final_teamA.FlatStyle = FlatStyle.Flat;
            final_teamA.ForeColor = Color.White;
            final_teamA.FormattingEnabled = true;
            final_teamA.Location = new Point(12, 12);
            final_teamA.Margin = new Padding(4, 3, 4, 3);
            final_teamA.Name = "final_teamA";
            final_teamA.Size = new Size(163, 23);
            final_teamA.TabIndex = 0;
            final_teamA.SelectedIndexChanged += TeamsChanged;
            // 
            // final_teamB
            // 
            final_teamB.BackColor = Color.FromArgb(49, 50, 68);
            final_teamB.DropDownStyle = ComboBoxStyle.DropDownList;
            final_teamB.FlatStyle = FlatStyle.Flat;
            final_teamB.ForeColor = Color.White;
            final_teamB.FormattingEnabled = true;
            final_teamB.Location = new Point(12, 52);
            final_teamB.Margin = new Padding(4, 3, 4, 3);
            final_teamB.Name = "final_teamB";
            final_teamB.Size = new Size(163, 23);
            final_teamB.TabIndex = 1;
            final_teamB.SelectedIndexChanged += TeamsChanged;
            // 
            // final_chanceA
            // 
            final_chanceA.BackColor = Color.FromArgb(60, 60, 80);
            final_chanceA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            final_chanceA.ForeColor = Color.White;
            final_chanceA.Location = new Point(187, 12);
            final_chanceA.Margin = new Padding(4, 0, 4, 0);
            final_chanceA.Name = "final_chanceA";
            final_chanceA.Size = new Size(76, 24);
            final_chanceA.TabIndex = 2;
            final_chanceA.Text = "0%";
            final_chanceA.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // final_chanceB
            // 
            final_chanceB.BackColor = Color.FromArgb(60, 60, 80);
            final_chanceB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            final_chanceB.ForeColor = Color.White;
            final_chanceB.Location = new Point(187, 52);
            final_chanceB.Margin = new Padding(4, 0, 4, 0);
            final_chanceB.Name = "final_chanceB";
            final_chanceB.Size = new Size(76, 24);
            final_chanceB.TabIndex = 3;
            final_chanceB.Text = "0%";
            final_chanceB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblChampion
            // 
            lblChampion.BackColor = Color.FromArgb(40, 42, 60);
            lblChampion.BorderStyle = BorderStyle.FixedSingle;
            lblChampion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblChampion.ForeColor = Color.Gold;
            lblChampion.Location = new Point(712, 363);
            lblChampion.Margin = new Padding(4, 0, 4, 0);
            lblChampion.Name = "lblChampion";
            lblChampion.Size = new Size(280, 52);
            lblChampion.TabIndex = 10;
            lblChampion.Text = "🏆 ЧЕМПИОН: —";
            lblChampion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnExtraCalculate
            // 
            btnExtraCalculate.BackColor = Color.FromArgb(203, 166, 247);
            btnExtraCalculate.Cursor = Cursors.Hand;
            btnExtraCalculate.FlatAppearance.BorderSize = 0;
            btnExtraCalculate.FlatStyle = FlatStyle.Flat;
            btnExtraCalculate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnExtraCalculate.ForeColor = Color.FromArgb(24, 24, 37);
            btnExtraCalculate.Location = new Point(712, 514);
            btnExtraCalculate.Margin = new Padding(4, 3, 4, 3);
            btnExtraCalculate.Name = "btnExtraCalculate";
            btnExtraCalculate.Size = new Size(280, 46);
            btnExtraCalculate.TabIndex = 11;
            btnExtraCalculate.Text = "ДОП. СТАТИСТИКА";
            btnExtraCalculate.UseVisualStyleBackColor = false;
            btnExtraCalculate.Click += btnExtraCalculate_Click;
            // 
            // btnTeams
            // 
            btnTeams.BackColor = Color.FromArgb(166, 227, 161);
            btnTeams.Cursor = Cursors.Hand;
            btnTeams.FlatAppearance.BorderSize = 0;
            btnTeams.FlatStyle = FlatStyle.Flat;
            btnTeams.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTeams.ForeColor = Color.FromArgb(24, 24, 37);
            btnTeams.Location = new Point(712, 450);
            btnTeams.Margin = new Padding(4, 3, 4, 3);
            btnTeams.Name = "btnTeams";
            btnTeams.Size = new Size(280, 46);
            btnTeams.TabIndex = 12;
            btnTeams.Text = "КОМАНДЫ (CRUD)";
            btnTeams.UseVisualStyleBackColor = false;
            btnTeams.Click += btnTeams_Click;
            // 
            // TournamentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 24, 37);
            ClientSize = new Size(1031, 590);
            Controls.Add(btnTeams);
            Controls.Add(btnExtraCalculate);
            Controls.Add(lblChampion);
            Controls.Add(pnlFinal);
            Controls.Add(pnlSf2);
            Controls.Add(pnlSf1);
            Controls.Add(pnlQf4);
            Controls.Add(pnlQf3);
            Controls.Add(pnlQf2);
            Controls.Add(pnlQf1);
            Controls.Add(lblHeaderFinal);
            Controls.Add(lblHeaderSf);
            Controls.Add(lblHeaderQf);
            Margin = new Padding(4, 3, 4, 3);
            Name = "TournamentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Турнирная Сетка";
            Load += TournamentForm_Load;
            pnlQf1.ResumeLayout(false);
            pnlQf2.ResumeLayout(false);
            pnlQf3.ResumeLayout(false);
            pnlQf4.ResumeLayout(false);
            pnlSf1.ResumeLayout(false);
            pnlSf2.ResumeLayout(false);
            pnlFinal.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblHeaderQf;
        private System.Windows.Forms.Label lblHeaderSf;
        private System.Windows.Forms.Label lblHeaderFinal;

        private System.Windows.Forms.Panel pnlQf1;
        private System.Windows.Forms.Panel pnlQf2;
        private System.Windows.Forms.Panel pnlQf3;
        private System.Windows.Forms.Panel pnlQf4;
        private System.Windows.Forms.Panel pnlSf1;
        private System.Windows.Forms.Panel pnlSf2;
        private System.Windows.Forms.Panel pnlFinal;

        private System.Windows.Forms.ComboBox qf1_teamA;
        private System.Windows.Forms.ComboBox qf1_teamB;
        private System.Windows.Forms.Label qf1_chanceA;
        private System.Windows.Forms.Label qf1_chanceB;

        private System.Windows.Forms.ComboBox qf2_teamA;
        private System.Windows.Forms.ComboBox qf2_teamB;
        private System.Windows.Forms.Label qf2_chanceA;
        private System.Windows.Forms.Label qf2_chanceB;

        private System.Windows.Forms.ComboBox qf3_teamA;
        private System.Windows.Forms.ComboBox qf3_teamB;
        private System.Windows.Forms.Label qf3_chanceA;
        private System.Windows.Forms.Label qf3_chanceB;

        private System.Windows.Forms.ComboBox qf4_teamA;
        private System.Windows.Forms.ComboBox qf4_teamB;
        private System.Windows.Forms.Label qf4_chanceA;
        private System.Windows.Forms.Label qf4_chanceB;

        private System.Windows.Forms.ComboBox sf1_teamA;
        private System.Windows.Forms.ComboBox sf1_teamB;
        private System.Windows.Forms.Label sf1_chanceA;
        private System.Windows.Forms.Label sf1_chanceB;

        private System.Windows.Forms.ComboBox sf2_teamA;
        private System.Windows.Forms.ComboBox sf2_teamB;
        private System.Windows.Forms.Label sf2_chanceA;
        private System.Windows.Forms.Label sf2_chanceB;

        private System.Windows.Forms.ComboBox final_teamA;
        private System.Windows.Forms.ComboBox final_teamB;
        private System.Windows.Forms.Label final_chanceA;
        private System.Windows.Forms.Label final_chanceB;

        private System.Windows.Forms.Label lblChampion;
        private System.Windows.Forms.Button btnExtraCalculate;
        private System.Windows.Forms.Button btnTeams;
    }
}