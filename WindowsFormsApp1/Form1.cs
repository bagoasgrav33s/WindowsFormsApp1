using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        int strength = 0;
        int agility = 0;
        int gold = 50;
        int energy = 100;

        // Цены предметов
        int[] prices = { 30, 25, 15 };

        Random random = new Random();
        public Form1()
        {
            InitializeComponent();

        }

        void UpdateDisplay()
        {
            lblStrength.Text = $"Сила: {strength}";
            lblAgility.Text = $"Ловкость: {agility}";
            lblGold.Text = $"Золото: {gold}";
            lblEnergy.Text = $"Энергия: {energy}";

            // Блокируем кнопки, если энергии нет
            btnTrain.Enabled = energy > 0;
            btnWork.Enabled = energy > 0;

            // Меняем цвет энергии
            if (energy <= 20)
                lblEnergy.ForeColor = System.Drawing.Color.Red;
            else if (energy <= 50)
                lblEnergy.ForeColor = System.Drawing.Color.Orange;
            else
                lblEnergy.ForeColor = System.Drawing.Color.Green;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbShop.Items.Add("Гантели (+5 силы)");
            cmbShop.Items.Add("Витамины (+3 ловкости)");
            cmbShop.Items.Add("Энергетик (+20 энергии)");
            cmbShop.SelectedIndex = 0;
            energyTimer.Interval = 1000; // 1 секунда
            energyTimer.Start();
            UpdateDisplay();
        }

        private void btnTrain_Click(object sender, EventArgs e)
        {
            if (energy <= 0)
            {
                MessageBox.Show("Нет энергии! Купи энергетик.", "Ошибка");
                return;
            }

            strength++;
            energy -= 5;
            UpdateDisplay();
            MessageBox.Show($"Тренировка! Сила +1 (теперь {strength})", "Успех");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (energy <= 0)
            {
                MessageBox.Show("Нет энергии! Купи энергетик.", "Ошибка");
                return;
            }

            gold += 10;
            energy -= 3;
            UpdateDisplay();
            MessageBox.Show($"Заработали 10 золота! Всего: {gold}", "Успех");
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            int index = cmbShop.SelectedIndex;
            int price = prices[index];

            // Проверяем, хватает ли золота
            if (gold < price)
            {
                MessageBox.Show($"Не хватает! Нужно {price}, у вас {gold}", "Ошибка");
                return;
            }

            gold -= price;

            // Добавляем эффект от предмета
            switch (index)
            {
                case 0: // Гантели
                    strength += 5;
                    MessageBox.Show($"Купили гантели! Сила +5 (теперь {strength})", "Покупка");
                    break;
                case 1: // Витамины
                    agility += 3;
                    MessageBox.Show($"Купили витамины! Ловкость +3 (теперь {agility})", "Покупка");
                    break;
                case 2: // Энергетик
                    energy = Math.Min(energy + 20, 100);
                    MessageBox.Show($"Выпили энергетик! Энергия +20 (теперь {energy})", "Покупка");
                    break;
            }

            UpdateDisplay();
        }

        private void cmbShop_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = cmbShop.SelectedIndex;
            if (index >= 0)
            {
                lblPrice.Text = $"Цена: {prices[index]}";
            }
        }
        private void energyTimer_Tick(object sender, EventArgs e)
        {
            if (energy > 0)
            {
                energy--;
                UpdateDisplay();

                if (energy == 0)
                {
                    MessageBox.Show("Энергия закончилась! Отдыхай или купи энергетик.", "Усталость");
                }
            }
        }

        private void btnBattle_Click(object sender, EventArgs e)
        {
            BattleForm battle = new BattleForm(strength, agility);
            battle.Show();
            this.Hide();
        }
    }
    }

