using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CS_NEA
{
    public partial class MultipleChoiceForm : Form
    {
        string query;
        string connString;
        int userID, setNum;
        DataTable dt = new DataTable();
        DataRow currentQuestion;
        int questionCount;
        Button[] buttons = new Button[4];
        public MultipleChoiceForm(int userID, int setNum, string connString)
        {
            InitializeComponent();
            this.setNum = setNum;
            this.connString=connString;
            this.userID=userID;
        }

        private void MultipleChoiceForm_Load(object sender, EventArgs e)
        {
            buttons[0] = button1;
            buttons[1] = button2;
            buttons[2] = button3;
            buttons[3] = button4; // to be able to iterate through the buttons
            questionCount = -1;
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                query = $"SELECT lightColour, darkColour FROM users WHERE userID = {userID}";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                OleDbDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    this.BackColor = ColorTranslator.FromHtml('#' + reader["lightColour"].ToString());


                    foreach (Control ctrl in this.Controls)
                    {


                        if (ctrl is Panel)
                        {
                            ctrl.BackColor = ColorTranslator.FromHtml('#' + reader["darkColour"].ToString());
                        }
                    }
                }

                query = $"SELECT front, back FROM flashcards WHERE setID = {setNum} ORDER BY cardID";
                cmd = new OleDbCommand(query, conn);
                OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                adapter.Fill(dt); // Fill the DataTable with the results of the query

                NextQuestion();

            }
        }

        private void NextQuestion()
        {
            questionCount++;
            if (questionCount < dt.Rows.Count)
            {
                
                currentQuestion = dt.Rows[questionCount];
                ResetControls();
            }
            else
            {
                using (OleDbConnection connection = new OleDbConnection(connString))
                {
                    query = "UPDATE userData SET gamesPlayed = gamesPlayed + 1 WHERE userID = " + userID;
                    OleDbCommand cmd = new OleDbCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();

                }
                this.Close();
            }
        }

        private void ResetControls()
        {
            questionTextBox.Text = currentQuestion["front"].ToString();
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button)
                {
                    ctrl.BackColor = Color.White;
                    ctrl.Text = "DEFAULT TEXT";
                }
            }
            Random rand = new Random();
            int count = 0;
            bool finishLoop = false;
            int tempButton; //using a randomly generated value multiple times so using a temp variable
            int tempRow;
            DataRowCollection rows = dt.Rows;
            
            while (count < 3)
            {
                finishLoop = false;
                while (!finishLoop)
                {
                    tempButton = rand.Next(0, 4);
                    if (buttons[tempButton].Text == "DEFAULT TEXT")
                    {
                        tempRow = rand.Next(0, rows.Count);
                        string candidateText = rows[tempRow]["back"].ToString();

                        // Check no other button already has this text
                        bool isDuplicate = buttons.Any(b => b.Text == candidateText);

                        if (!isDuplicate && candidateText != currentQuestion["back"].ToString())
                        {
                            buttons[tempButton].Text = candidateText;
                            finishLoop = true;
                        }
                    }
                }
                count++;
            }
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button)
                {
                    if (ctrl.Text == "DEFAULT TEXT")
                    {
                        ctrl.Text = currentQuestion["back"].ToString();
                    }
                }
            }

            
            
        }

        private void button1_Click(object sender, EventArgs e) 
        {
            ButtonClick((Button)sender); // the (Button)sender just sends the object that caused the event, in this specific case it does the same as putting button1 in as an argument
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ButtonClick((Button)sender);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ButtonClick((Button)sender);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ButtonClick((Button)sender);
        }

        private async Task ButtonClick(Button b)
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                if (b.Text == currentQuestion["back"].ToString())
                {
                    b.BackColor = Color.Green;
                    await Task.Delay(1000); // Wait for 1 second before moving to the next question, allows the user to see if they got the question right or wrong before moving on
                    query = $"UPDATE userData SET cardsCorrect = cardsCorrect + 1, cardsAttempted = cardsAttempted + 1 WHERE userID = {userID}";
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    
                }
                else
                {
                    b.BackColor = Color.Red;

                    foreach (Control ctrl in this.Controls)
                    {
                        if (ctrl is Button && ctrl.Text == currentQuestion["back"].ToString())
                        {
                            ctrl.BackColor = Color.Green;
                        }
                    }
                    await Task.Delay(1000); // Wait for 1 second before moving to the next question, allows the user to see if they got the question right or wrong before moving on
                    query = $"UPDATE userData SET cardsAttempted = cardsAttempted + 1 WHERE userID = {userID}";
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    
                }
            }
            NextQuestion();

        }
    }
}
