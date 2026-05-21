namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblStrength = new System.Windows.Forms.Label();
            this.lblAgility = new System.Windows.Forms.Label();
            this.lblGold = new System.Windows.Forms.Label();
            this.lblEnergy = new System.Windows.Forms.Label();
            this.btnTrain = new System.Windows.Forms.Button();
            this.btnWork = new System.Windows.Forms.Button();
            this.cmbShop = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.btnBuy = new System.Windows.Forms.Button();
            this.btnBattle = new System.Windows.Forms.Button();
            this.energyTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblStrength
            // 
            this.lblStrength.AutoSize = true;
            this.lblStrength.Location = new System.Drawing.Point(134, 102);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(44, 13);
            this.lblStrength.TabIndex = 6;
            this.lblStrength.Text = "Сила: 0";
            // 
            // lblAgility
            // 
            this.lblAgility.AutoSize = true;
            this.lblAgility.Location = new System.Drawing.Point(133, 130);
            this.lblAgility.Name = "lblAgility";
            this.lblAgility.Size = new System.Drawing.Size(68, 13);
            this.lblAgility.TabIndex = 7;
            this.lblAgility.Text = "Ловкость: 0";
            // 
            // lblGold
            // 
            this.lblGold.AutoSize = true;
            this.lblGold.Location = new System.Drawing.Point(133, 163);
            this.lblGold.Name = "lblGold";
            this.lblGold.Size = new System.Drawing.Size(61, 13);
            this.lblGold.TabIndex = 8;
            this.lblGold.Text = "Золото: 50";
            // 
            // lblEnergy
            // 
            this.lblEnergy.AutoSize = true;
            this.lblEnergy.Location = new System.Drawing.Point(133, 195);
            this.lblEnergy.Name = "lblEnergy";
            this.lblEnergy.Size = new System.Drawing.Size(73, 13);
            this.lblEnergy.TabIndex = 9;
            this.lblEnergy.Text = "Энергия: 100";
            // 
            // btnTrain
            // 
            this.btnTrain.Location = new System.Drawing.Point(376, 139);
            this.btnTrain.Name = "btnTrain";
            this.btnTrain.Size = new System.Drawing.Size(202, 23);
            this.btnTrain.TabIndex = 10;
            this.btnTrain.Text = "Тренироваться (+1 сила, -5 энергия)";
            this.btnTrain.UseVisualStyleBackColor = true;
            this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
            // 
            // btnWork
            // 
            this.btnWork.Location = new System.Drawing.Point(376, 190);
            this.btnWork.Name = "btnWork";
            this.btnWork.Size = new System.Drawing.Size(202, 23);
            this.btnWork.TabIndex = 11;
            this.btnWork.Text = "Работать (+10 золота, -3 энергия)";
            this.btnWork.UseVisualStyleBackColor = true;
            this.btnWork.Click += new System.EventHandler(this.button7_Click);
            // 
            // cmbShop
            // 
            this.cmbShop.FormattingEnabled = true;
            this.cmbShop.Location = new System.Drawing.Point(457, 102);
            this.cmbShop.Name = "cmbShop";
            this.cmbShop.Size = new System.Drawing.Size(121, 21);
            this.cmbShop.TabIndex = 12;
            this.cmbShop.SelectedIndexChanged += new System.EventHandler(this.cmbShop_SelectedIndexChanged);
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(133, 378);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(45, 13);
            this.lblPrice.TabIndex = 13;
            this.lblPrice.Text = "Цена: 0";
            // 
            // btnBuy
            // 
            this.btnBuy.Location = new System.Drawing.Point(503, 242);
            this.btnBuy.Name = "btnBuy";
            this.btnBuy.Size = new System.Drawing.Size(75, 23);
            this.btnBuy.TabIndex = 14;
            this.btnBuy.Text = "Купить";
            this.btnBuy.UseVisualStyleBackColor = true;
            this.btnBuy.Click += new System.EventHandler(this.btnBuy_Click);
            // 
            // btnBattle
            // 
            this.btnBattle.Location = new System.Drawing.Point(456, 313);
            this.btnBattle.Name = "btnBattle";
            this.btnBattle.Size = new System.Drawing.Size(122, 78);
            this.btnBattle.TabIndex = 15;
            this.btnBattle.Text = "В бой!";
            this.btnBattle.UseVisualStyleBackColor = true;
            this.btnBattle.Click += new System.EventHandler(this.btnBattle_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBattle);
            this.Controls.Add(this.btnBuy);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.cmbShop);
            this.Controls.Add(this.btnWork);
            this.Controls.Add(this.btnTrain);
            this.Controls.Add(this.lblEnergy);
            this.Controls.Add(this.lblGold);
            this.Controls.Add(this.lblAgility);
            this.Controls.Add(this.lblStrength);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.Label lblAgility;
        private System.Windows.Forms.Label lblGold;
        private System.Windows.Forms.Label lblEnergy;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.Button btnWork;
        private System.Windows.Forms.ComboBox cmbShop;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Button btnBuy;
        private System.Windows.Forms.Button btnBattle;
        private System.Windows.Forms.Timer energyTimer;
    }
}

