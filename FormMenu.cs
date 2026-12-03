using Space_Dodger;
using System;
using System.Windows.Forms;

namespace SpaceDodger
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
            this.Text = "Space Dodger - Меню";

            // Добавляем пункты в ComboBox
            cmbDifficulty.Items.Add("Легко");
            cmbDifficulty.Items.Add("Средне");
            cmbDifficulty.Items.Add("Сложно");
            cmbDifficulty.SelectedIndex = 0;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите имя пилота!", "Ошибка");
                return;
            }

            int diff = cmbDifficulty.SelectedIndex;
            FormGame game = new FormGame(txtName.Text, diff);

            this.Hide();
            game.ShowDialog();
            this.Show();
        }

        private void btnRules_Click(object sender, EventArgs e)
        {
            FormRules rules = new FormRules();
            rules.ShowDialog();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            FormResult records = new FormResult(null, 0);
            records.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}