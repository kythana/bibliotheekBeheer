namespace BibliotheekBeheer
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
            lbBoek = new ListBox();
            tbBoek = new TextBox();
            lbAuteur = new Label();
            lblBoek = new Label();
            btnZoeken = new Button();
            btnBeschikbaar = new Button();
            btnTellen = new Button();
            lbAantal = new Label();
            SuspendLayout();
            // 
            // lbBoek
            // 
            lbBoek.FormattingEnabled = true;
            lbBoek.Location = new Point(12, 12);
            lbBoek.Name = "lbBoek";
            lbBoek.Size = new Size(426, 229);
            lbBoek.TabIndex = 0;
            // 
            // tbBoek
            // 
            tbBoek.Location = new Point(469, 32);
            tbBoek.Name = "tbBoek";
            tbBoek.Size = new Size(65, 31);
            tbBoek.TabIndex = 1;
            // 
            // lbAuteur
            // 
            lbAuteur.AutoSize = true;
            lbAuteur.Location = new Point(469, 79);
            lbAuteur.Name = "lbAuteur";
            lbAuteur.Size = new Size(65, 25);
            lbAuteur.TabIndex = 2;
            lbAuteur.Text = "Auteur";
            // 
            // lblBoek
            // 
            lblBoek.AutoSize = true;
            lblBoek.Location = new Point(469, 117);
            lblBoek.Name = "lblBoek";
            lblBoek.Size = new Size(44, 25);
            lblBoek.TabIndex = 3;
            lblBoek.Text = "Titel";
            // 
            // btnZoeken
            // 
            btnZoeken.Location = new Point(469, 157);
            btnZoeken.Name = "btnZoeken";
            btnZoeken.Size = new Size(112, 34);
            btnZoeken.TabIndex = 4;
            btnZoeken.Text = "Zoek boek";
            btnZoeken.UseVisualStyleBackColor = true;
            btnZoeken.Click += btnZoeken_Click;
            // 
            // btnBeschikbaar
            // 
            btnBeschikbaar.Location = new Point(469, 207);
            btnBeschikbaar.Name = "btnBeschikbaar";
            btnBeschikbaar.Size = new Size(181, 34);
            btnBeschikbaar.TabIndex = 5;
            btnBeschikbaar.Text = "Beschikbare boeken";
            btnBeschikbaar.UseVisualStyleBackColor = true;
            btnBeschikbaar.Click += btnBeschikbaar_Click;
            // 
            // btnTellen
            // 
            btnTellen.Location = new Point(266, 272);
            btnTellen.Name = "btnTellen";
            btnTellen.Size = new Size(172, 34);
            btnTellen.TabIndex = 6;
            btnTellen.Text = "Tel aantal boeken";
            btnTellen.UseVisualStyleBackColor = true;
            btnTellen.Click += btnTellen_Click;
            // 
            // lbAantal
            // 
            lbAantal.AutoSize = true;
            lbAantal.Location = new Point(134, 277);
            lbAantal.Name = "lbAantal";
            lbAantal.Size = new Size(126, 25);
            lbAantal.TabIndex = 7;
            lbAantal.Text = "Aantal boeken";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbAantal);
            Controls.Add(btnTellen);
            Controls.Add(btnBeschikbaar);
            Controls.Add(btnZoeken);
            Controls.Add(lblBoek);
            Controls.Add(lbAuteur);
            Controls.Add(tbBoek);
            Controls.Add(lbBoek);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lbBoek;
        private TextBox tbBoek;
        private Label lbAuteur;
        private Label lblBoek;
        private Button btnZoeken;
        private Button btnBeschikbaar;
        private Button btnTellen;
        private Label lbAantal;
    }
}
