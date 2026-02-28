using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();



        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnGenerateAverage_Click(object sender, EventArgs e)
        {
            String firstName = firstNameTextbox.Text;
            String lastName = lastNameTextbox.Text;

            int subjectCount = 5;

            double englishGradeValue;
            double mathGradeValue;
            double scienceGradeValue;
            double filipinoGradeValue;
            double historyGradeValue;

            if (!string.IsNullOrEmpty(firstName) &&
                !string.IsNullOrEmpty(lastName) &&
                !string.IsNullOrEmpty(englishGrade.Text) &&
                !string.IsNullOrEmpty(mathGrade.Text) &&
                !string.IsNullOrEmpty(scienceGrade.Text) &&
                !string.IsNullOrEmpty(filipinoGrade.Text) &&
                !string.IsNullOrEmpty(historyGrade.Text))
            {
                englishGradeValue = double.Parse(englishGrade.Text);
                mathGradeValue = double.Parse(mathGrade.Text);
                scienceGradeValue = double.Parse(scienceGrade.Text);
                filipinoGradeValue = double.Parse(filipinoGrade.Text);
                historyGradeValue = double.Parse(historyGrade.Text);

                double average = (englishGradeValue + mathGradeValue + scienceGradeValue + filipinoGradeValue + historyGradeValue) / subjectCount;

                if (average >= 75.00)
                {
                    status.Text = "Passed";
                }
                else
                {
                    status.Text = "Failed";
                }

                result.Text = "The general average of " + firstName + " " + lastName + " is " + average;
            }

            else
            {
                MessageBox.Show("Please fill in all the fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            statusTxt.Visible = true;
            status.Visible = true;
            result.Visible = true;
            resultBox.Visible = true;;




        }
    }
}
