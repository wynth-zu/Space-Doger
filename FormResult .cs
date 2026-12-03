using System;
using System.IO;
using System.Windows.Forms;

namespace SpaceDodger
{
    public partial class FormResult : Form
    {
        public FormResult(string name, int score)
        {
            InitializeComponent();
            this.Text = "Результаты";
            if (name != null)
            {
                lblResult.Text = $"Пилот: {name}\nСчет: {score}";
                File.AppendAllText("records.txt", $"{name} - {score} очков\n");
            }
            LoadRecords();
        }

        private void LoadRecords()
        {
            if (File.Exists("records.txt"))
            {
                lstRecords.Items.Clear();
                lstRecords.Items.AddRange(File.ReadAllLines("records.txt"));
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormResult_Load(object sender, EventArgs e)
        {

        }

        private void btnMenu_Click_1(object sender, EventArgs e)
        {

        }
    }
}