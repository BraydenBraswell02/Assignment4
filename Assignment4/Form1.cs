using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment4
{

    public partial class Form1 : Form
    {

        public Dictionary<string, Student> students = new Dictionary<string, Student>();

        public Form1()
        {
            InitializeComponent();
        }

        private void ClearAll()
        {
            StudentNameTextBox.Clear();

            Test1PointsEarnedTextBox.Clear();
            Test1PointsPossibleTextBox.Clear();

            Test2PointsEarnedTextBox.Clear();
            Test2PointsPossibleTextBox.Clear();

            Test3PointsEarnedTextBox.Clear();
            Test3PointsPossibleTextBox.Clear();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            RecordNotFoundErrorLabel.Visible = false;
            RecordAlreadyExistsErrorLabel.Visible = false;

            if (students.ContainsKey(StudentNameTextBox.Text))
            {
                RecordAlreadyExistsErrorLabel.Visible = true;
                return;
            }

            students.Add(
                StudentNameTextBox.Text,
                new Student(
                    new Test(int.Parse(Test1PointsEarnedTextBox.Text), int.Parse(Test1PointsPossibleTextBox.Text)), 
                    new Test(int.Parse(Test2PointsEarnedTextBox.Text), int.Parse(Test2PointsPossibleTextBox.Text)), 
                    new Test(int.Parse(Test3PointsEarnedTextBox.Text), int.Parse(Test3PointsPossibleTextBox.Text))
                )
            );

            ClearAll();
        }

        private void FindButton_Click(object sender, EventArgs e)
        {
            RecordNotFoundErrorLabel.Visible = false;
            RecordAlreadyExistsErrorLabel.Visible = false;

            if (students.ContainsKey(StudentNameTextBox.Text))
            {
                Student student = students[StudentNameTextBox.Text];

                Test1PointsEarnedTextBox.Text = student.Test1.PointsEarned.ToString();
                Test1PointsPossibleTextBox.Text = student.Test1.PointsPossible.ToString();

                Test2PointsEarnedTextBox.Text = student.Test2.PointsEarned.ToString();
                Test2PointsPossibleTextBox.Text = student.Test2.PointsPossible.ToString();

                Test3PointsEarnedTextBox.Text = student.Test3.PointsEarned.ToString();
                Test3PointsPossibleTextBox.Text = student.Test3.PointsPossible.ToString();

                ClearAll();
            }
            else
            {
                RecordNotFoundErrorLabel.Visible = true;
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            RecordNotFoundErrorLabel.Visible = false;
            RecordAlreadyExistsErrorLabel.Visible = false;

            if (students.ContainsKey(StudentNameTextBox.Text))
            {
                Student student = students[StudentNameTextBox.Text];

                student.Test1.PointsEarned = int.Parse(Test1PointsEarnedTextBox.Text);
                student.Test1.PointsPossible = int.Parse(Test1PointsPossibleTextBox.Text);

                student.Test2.PointsEarned = int.Parse(Test2PointsEarnedTextBox.Text);
                student.Test2.PointsPossible = int.Parse(Test2PointsPossibleTextBox.Text);

                student.Test3.PointsEarned = int.Parse(Test3PointsEarnedTextBox.Text);
                student.Test3.PointsPossible = int.Parse(Test3PointsPossibleTextBox.Text);

                ClearAll();
            }
            else
            {
                RecordNotFoundErrorLabel.Visible = true;
            }
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            RecordNotFoundErrorLabel.Visible = false;
            RecordAlreadyExistsErrorLabel.Visible = false;

            if (students.ContainsKey(StudentNameTextBox.Text))
            {
                students.Remove(StudentNameTextBox.Text);

                ClearAll();
            }
            else
            {
                RecordNotFoundErrorLabel.Visible = true;
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
    }
}

public class Student
{
    public Test Test1 { get; set; }
    public Test Test2 { get; set; }
    public Test Test3 { get; set; }

    public Student(Test test1, Test test2, Test test3)
    {
        Test1 = test1;
        Test2 = test2;
        Test3 = test3;
    }
}

public class Test
{
    public int PointsEarned { get; set; }
    public int PointsPossible { get; set; }

    public Test(int pointsEarned, int pointsPossible)
    {
        PointsEarned = pointsEarned;
        PointsPossible = pointsPossible;
    }
}