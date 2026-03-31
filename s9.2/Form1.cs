using s9._2.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace s9._2
{
    public partial class Form1 : Form
    {
        Random worpDobbelsteen;
        int rollenbollen = 0;
        int score = 0;
        
        int score1 = 0;
        int score2 = 0;
        int score3 = 0;
        int score4 = 0;
        int score5 = 0;
        int score6 = 0;
        int score7 = 0;
        int score8 = 0;
        int score9 = 0;
        public Form1()
        {

            worpDobbelsteen = new Random();
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)

            // hulp gekregen van meneer Grootenhuis :)
        {
            Dictionary<int, Bitmap> dict = new Dictionary<int, Bitmap>();
            dict.Add(1, Resources.gyhbu);
            dict.Add(2, Resources.munt);
            dict.Add(3, Resources.skull);
            dict.Add(4, Resources.aap);
            dict.Add(5, Resources.papagaai);
            dict.Add(6, Resources.zwaard);


            Dictionary<int, int> totals = new Dictionary<int, int>();
            totals.Add(1, 0); //dobbel
            totals.Add(2, 0);
            totals.Add(3, 0);
            totals.Add(4, 0);
            totals.Add(5, 0);
            totals.Add(6, 0);


            Random random = new Random();

            for (int i = 1; i < 9; i++)
            {
                int worp = random.Next(1, 7);

                string pictureBoxNaam = "pictureBox" + (i);
                PictureBox pictureBox = (PictureBox)this.Controls[pictureBoxNaam];

                pictureBox.Image = (dict[worp]);
                totals[worp] += 1;
            }


            rollenbollen = rollenbollen + 1;
            int scoretot = 0;

            // de punten regels
            if (totals[4] >= 8  || totals[5] >= 8 || totals[6] >= 8)
            {
                score1 = 0;
                score1 += 4000;
            }

            else if (totals[4] >=7 || totals[5] >= 7 || totals[6] >= 7)
            {
                score2 = 0;
                score2 += 2000;
            }

            else if (totals[4] >= 6 || totals[5] >= 6 || totals[6] >= 6)
            {
                score3 = 0;
                score3 += 1000;
            }

            else if (totals[4] >= 5 || totals[5] >= 5 || totals[6] >= 5)
            {
                score4 = 0;
                score4 += 500;
            }

            else if (totals[4] >= 4 || totals[5] >= 4 || totals[6] >= 4)
            {
                score5 = 0;
                score5 += 200;
            }
            else if (totals[4] >= 3 || totals[5] >= 3 || totals[6] >= 3)
            {
                score6 = 0;
                score6 += 100;
            }

            if (totals[3] == 0)
            {
                score7 = 0;
                score7 = score7 + 500;
            }
            score8 = 0;
            score8 = 100 * (totals[1]);
            score9 = 0;
            score9 = 100 * (totals[2]);


            scoretot = score1 + score2 + score3 + score4 + score5 + score6 + score7 + score8 + score9;
            if (totals[3] >= 3)
            {
                scoretot = scoretot - score1 - score2 - score3 - score4 - score5- score6 - score7 - score8 - score9;
            }
            score = score + scoretot;
            textBox1.Text = (score).ToString();
            textBox2.Text = rollenbollen.ToString();

            string klaariskees = "Geweldig je hebt gewonnen in " + rollenbollen + " worpen!";

            if (score >= 6000)
            {
                string klaariskeesje = "Geweldig je hebt gewonnen in " + rollenbollen + " worpen!";
                string title = "Wil je nog een keer spelen?";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(klaariskeesje, title, buttons);
                if (result == DialogResult.Yes)
                {
                    Application.Restart();
                }
                else
                {
                    
                    this.Close();
                }
            }
        }
    }
}
