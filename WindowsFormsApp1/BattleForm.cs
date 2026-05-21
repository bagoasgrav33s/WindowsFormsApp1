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
    public partial class BattleForm : Form
    {
        int heroStrength;
        int heroAgility;
        int bossHealth = 100;
        Random random = new Random();
        public BattleForm(int strength, int agility)
        {
            InitializeComponent();
            heroStrength = strength;
            heroAgility = agility;
            lblBossHealth.Text = "Здоровье босса: 100";
        }

        private void btnAttack_Click(object sender, EventArgs e)
        {
            int damage = heroStrength * 2;

            // Критический удар (шанс от ловкости)
            int chance = random.Next(1, 101);
            bool isCritical = chance <= (5 + heroAgility);

            if (isCritical)
            {
                damage *= 2;
                MessageBox.Show($"КРИТИЧЕСКИЙ УДАР! {damage} урона!", "Крит!");
            }
            else
            {
                MessageBox.Show($"Нанесено {damage} урона!", "Удар");
            }

            bossHealth -= damage;
            lblBossHealth.Text = $"Здоровье босса: {bossHealth}";

            // Победа
            if (bossHealth <= 0)
            {
                MessageBox.Show("ПОБЕДА! Вы одолели босса!", "Поздравляем!");
                btnAttack.Enabled = false;
                btnBack.Enabled = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form is Form1)
                {
                    form.Show();
                    break;
                }
            }
            this.Close();
        }
    }
}
