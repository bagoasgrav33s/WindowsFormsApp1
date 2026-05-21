namespace WindowsFormsApp1
{
    partial class BattleForm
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
            this.lblBossHealth = new System.Windows.Forms.Label();
            this.pbHero = new System.Windows.Forms.PictureBox();
            this.btnAttack = new System.Windows.Forms.Button();
            this.pbBoss = new System.Windows.Forms.PictureBox();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbHero)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBoss)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBossHealth
            // 
            this.lblBossHealth.AutoSize = true;
            this.lblBossHealth.Location = new System.Drawing.Point(494, 84);
            this.lblBossHealth.Name = "lblBossHealth";
            this.lblBossHealth.Size = new System.Drawing.Size(89, 13);
            this.lblBossHealth.TabIndex = 5;
            this.lblBossHealth.Text = "Здоровье босса";
            // 
            // pbHero
            // 
            this.pbHero.Location = new System.Drawing.Point(170, 149);
            this.pbHero.Name = "pbHero";
            this.pbHero.Size = new System.Drawing.Size(100, 50);
            this.pbHero.TabIndex = 6;
            this.pbHero.TabStop = false;
            // 
            // btnAttack
            // 
            this.btnAttack.Location = new System.Drawing.Point(170, 278);
            this.btnAttack.Name = "btnAttack";
            this.btnAttack.Size = new System.Drawing.Size(75, 23);
            this.btnAttack.TabIndex = 7;
            this.btnAttack.Text = "button1";
            this.btnAttack.UseVisualStyleBackColor = true;
            this.btnAttack.Click += new System.EventHandler(this.btnAttack_Click);
            // 
            // pbBoss
            // 
            this.pbBoss.Location = new System.Drawing.Point(531, 149);
            this.pbBoss.Name = "pbBoss";
            this.pbBoss.Size = new System.Drawing.Size(100, 50);
            this.pbBoss.TabIndex = 8;
            this.pbBoss.TabStop = false;
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(556, 278);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "button2";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // BattleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.pbBoss);
            this.Controls.Add(this.btnAttack);
            this.Controls.Add(this.pbHero);
            this.Controls.Add(this.lblBossHealth);
            this.Name = "BattleForm";
            this.Text = "BattleForm";
            ((System.ComponentModel.ISupportInitialize)(this.pbHero)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBoss)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBossHealth;
        private System.Windows.Forms.PictureBox pbHero;
        private System.Windows.Forms.Button btnAttack;
        private System.Windows.Forms.PictureBox pbBoss;
        private System.Windows.Forms.Button btnBack;
    }
}