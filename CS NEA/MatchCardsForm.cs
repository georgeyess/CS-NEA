using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer; // this is so the timer doesnt use the threading namespace and rather the windows.forms one

namespace CS_NEA
{
    public partial class MatchCardsForm : Form
    {
        public MatchCardsForm(int userID, int setID, string connString)
        {
            InitializeComponent();
            this.userID = userID;
            this.setID = setID;
            this.connString = connString;
            this.buttons = new Button[10];
            dt = new DataTable();
            timer = new Timer();
        }

        private int userID, setID;
        private string connString, query;
        private DataTable dt;
        Button[] buttons;
        private Timer timer;
        private int milliSecondsLapsed = 0;


        private void MatchCardsForm_Load(object sender, EventArgs e)
        {
            buttonPanel.Left = this.Width/2 - buttonPanel.Width/2;
            buttonPanel.Top = this.Height/2 - buttonPanel.Height/2;
            timerLabel.BackColor = Color.White;
            using (OleDbConnection conn = new OleDbConnection(this.connString))
            {
                conn.Open();

                query = $"SELECT lightColour, darkColour FROM users WHERE userID = {userID}"; // set background colour

                OleDbCommand cmd = new OleDbCommand(query, conn);

                OleDbDataReader reader = cmd.ExecuteReader();

                reader.Read();

                this.BackColor = Color.FromArgb(Convert.ToInt32(reader["lightColour"].ToString(), 16));
                buttonPanel.BackColor = Color.FromArgb(Convert.ToInt32(reader["darkColour"].ToString(), 16));
                int count = 0;
                foreach (Button c in buttonPanel.Controls)
                {
                    if (c is Button button)
                    {
                        c.Text = null;
                        buttons[count] = c;
                        c.Click += SharedButtonClick; // all buttons use the same click event
                        c.BackColor = Color.White;
                        count++;
                    }
                }

                query = $"""
                    SELECT front, back 
                    FROM flashcards, flashcardSets 
                    WHERE flashcards.setID = flashcardSets.setID
                    AND flashcards.setID = {setID}
                    """; // get the cards needed into a data table



                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);

                adapter.Fill(dt); // dt = data table defined at top with other attributes and such
                Random rand = new Random();
                List<int> usedButtonIndices = new List<int>();
                int flashcardsToUse = Math.Min(5, dt.Rows.Count);

                for (int i = 0; i < flashcardsToUse; i++)
                {
                    int recordSelected;
                    bool recordCheck = false;
                    do
                    {
                        recordSelected = rand.Next(dt.Rows.Count);
                        foreach (Button button in buttons)
                        {
                            if (button.Text == dt.Rows[recordSelected]["front"].ToString() || button.Text == dt.Rows[recordSelected]["back"].ToString())
                            {
                                recordCheck = true;
                                break;
                            }
                            else
                            {
                                recordCheck = false;
                            }
                        }

                    } while (recordCheck); // ensure the same record isnt selected twice
                    for (int j = 0; j < 2; j++) // front and back
                    {
                        int buttonIndex;

                        // find an unused button 
                        do
                        {
                            buttonIndex = rand.Next(buttons.Length);
                        } while (usedButtonIndices.Contains(buttonIndex));

                        usedButtonIndices.Add(buttonIndex);


                        buttons[buttonIndex].Text = dt.Rows[recordSelected][j].ToString();
                    }
                }
            }
            timer.Interval=1;
            timer.Tick+=Timer_Tick;
            timer.Start();
        }



        private void Timer_Tick(object? sender, EventArgs e)
        {
            milliSecondsLapsed += 1;
            TimeSpan timeSpan = TimeSpan.FromSeconds(milliSecondsLapsed);
            timerLabel.Text = timeSpan.ToString(@"hh\:mm\:ss"); // hh - minutes mm - seconds ss - milliseconds for some reason
        }



        public Button CheckButtonColours()
        {
            Button check = null;
            foreach (Button button in buttons)
            {
                if (button.BackColor == Color.Orange) //colour to identify a button already clicked
                {
                    check = button;
                }
            }
            return check;
        }



        private void SharedButtonClick(object sender, EventArgs e) //the button colours are used to detect what state they are in
        {
            Button clickedButton = sender as Button;
            if (clickedButton.BackColor == Color.LightGreen || clickedButton.BackColor == Color.Red)
            {
                return; //button already matched or currently being shown as incorrect
            }
            else if (clickedButton.BackColor == Color.Orange)
            {
                clickedButton.BackColor = Color.White;
                return; //button already clicked, unclick it
            }

            using (OleDbConnection conn = new OleDbConnection(this.connString))
            {
                conn.Open();
                if (CheckButtonColours() == null)//no other button is currently clicked
                {
                    clickedButton.BackColor = Color.Orange; // mark button as clicked
                }
                else
                {
                    DataRow row1 = dt.Select($"front = '{clickedButton.Text}' OR back = '{clickedButton.Text}'")[0]; //gets the card for the clicked button
                    DataRow row2 = dt.Select($"front = '{CheckButtonColours().Text}' OR back = '{CheckButtonColours().Text}'")[0]; //gets the card for the other clicked button

                    if (row1 == row2) //cards match
                    {
                        CheckButtonColours().BackColor = Color.LightGreen; //mark both buttons as matched
                        clickedButton.BackColor = Color.LightGreen;

                        query = $"UPDATE userData SET cardsCorrect = cardsCorrect + 1, cardsAttempted = cardsAttempted + 1 WHERE userID = {userID}";
                        OleDbCommand cmd = new OleDbCommand(query, conn);
                        cmd.ExecuteNonQuery();

                    }
                    else
                    {
                        query = $"UPDATE userData SET cardsAttempted = cardsAttempted + 1 WHERE userID = {userID}";
                        OleDbCommand cmd = new OleDbCommand(query, conn);
                        cmd.ExecuteNonQuery();
                        Timer t = new Timer();
                        t.Interval = 500; //half a second delay
                        CheckButtonColours().BackColor = Color.Red; //mark both buttons as incorrect
                        clickedButton.BackColor = Color.Red;
                        t.Start();
                        t.Tick += (s, args) => // This is a way to make a method/hander without actually making a whole separate one since its only used here. Called a lambda expression
                        {
                            foreach (Button button in buttons)
                            {
                                if (button.BackColor == Color.Red) //reset incorrect buttons (cant just index the 2 buttons since this is in a different block of code)
                                {
                                    button.BackColor = Color.White;
                                }
                            }
                            t.Stop();
                        };
                    }
                }

                if (CheckWin())
                {
                    timer.Stop();
                    MessageBox.Show($"Finished, it took {timerLabel.Text.Substring(0, 2)} mins, {timerLabel.Text.Substring(3, 2)} secs, {timerLabel.Text.Substring(6, 2)} mils");
                    //Shows it as "Finished, it took mm mins, ss secs, ff mils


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
        }
        private bool CheckWin()
        {
            foreach (Button button in buttons)
            {
                if (button.BackColor != Color.LightGreen)
                {
                    return false;
                }
            }

            return true; // if it got past the foreach loop then all buttons are green so game is finished

        }

        private void MatchCardsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                string query = $"UPDATE userData SET gamesPlayed = gamesPlayed + 1 WHERE userID = {userID}";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
