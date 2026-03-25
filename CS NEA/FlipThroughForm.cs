using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FuzzySharp;
using FuzzyString;

namespace CS_NEA
{
    public partial class FlipThroughForm : Form
    {
        private string connString, query; //Holds the connection string and query to be used for database operations
        private int setID, userID; //Holds the setID and userID passed from the main form
        private DataTable dt = new DataTable(); //Holds the flashcards retrieved from the database
        private PriorityQueue queue; //Queue holds the cardIDs of the flashcards to be displayed
        private DataRow foundRow; //Holds the current flashcard being displayed
        public FlipThroughForm(int setID, int userID, string connString)
        {
            InitializeComponent();
            this.setID = setID;
            this.userID = userID;
            this.connString = connString;

        }

        private void FlipThroughForm_Load(object sender, EventArgs e)
        {
            questionTextBox.Left = Width / 2 - questionTextBox.Width / 2;
            answerTextBox.Left = Width / 2 - answerTextBox.Width / 2;
            dontKnowButton.Left = answerTextBox.Left;
            submitAnswerButton.Left = answerTextBox.Left + dontKnowButton.Width + 5;
            exitButton.Left = submitAnswerButton.Left + exitButton.Width + 5;

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();

                query = $"""
                    SELECT cardID, front, back, priority
                    FROM flashcardSets, flashcards 
                    WHERE flashcardSets.setID = flashcards.setID 
                    AND flashcardSets.setID = {setID}
                    """;

                OleDbCommand cmd = new OleDbCommand(query, connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);

                dt = new DataTable();
                adapter.Fill(dt);
                foundRow = dt.Rows[0];

                if (dt.Rows.Count > 0)
                {
                    questionTextBox.Text = foundRow["front"].ToString();
                }
                else
                {
                    MessageBox.Show("No results found.");
                }
                query = $"SELECT lightColour FROM users WHERE userID = {userID}";

                cmd = new OleDbCommand(query, connection);
                OleDbDataReader reader = cmd.ExecuteReader();

                reader.Read();

                this.BackColor = ColorTranslator.FromHtml('#' + reader["lightColour"].ToString());
            }

            queue = new PriorityQueue(setID, dt.Rows.Count);
            foreach (DataRow row in dt.Rows)
            {
                queue.Enqueue(Convert.ToInt32(row["cardID"]), 0); //Randomly queues cards without taking priority into account, the priority of the cards is still stored in the database and will be used when requeuing cards
            }
            queue.Dequeue(); //this is so the first card is only shown once
        }

        private void ScrollToNextCard()
        {

            if (queue.IsEmpty())
            {
                MessageBox.Show("No cards!", "Error");
                this.Close();
                using (OleDbConnection connection = new OleDbConnection(connString))
                {
                    query = "UPDATE userData SET gamesPlayed = gamesPlayed + 1 WHERE userID = " + userID;
                    OleDbCommand cmd = new OleDbCommand(query, connection);
                    connection.Open();
                    cmd.ExecuteNonQuery();

                }
            }
            else
            {
                int nextCardID = queue.Dequeue();//Gets the next cardID from the queue
                queue.Enqueue(Convert.ToInt32(foundRow["cardID"]), Convert.ToInt32(foundRow["priority"])); //Requeues the current card with its priority

                foundRow = dt.Select($"cardID = {nextCardID}")[0]; // Changes the current row to the next card
                if (foundRow["back"].ToString() != null) //Checks if the card has a back, if it does it displays the front and clears the answer box
                {
                    questionTextBox.Text = foundRow["front"].ToString();
                    answerTextBox.Text = "";
                }
                else
                {
                    MessageBox.Show("Error: Card not found."); //If the card doesn't have a back it shows an error message
                }

            }
        }
        private void submitAnswerButton_Click(object sender, EventArgs e)
        {
            if (answerTextBox.Text == "")
            {
                MessageBox.Show("Enter an answer please!", "Error"); //If the answer box is empty it shows an error message
            }
            else if (foundRow["back"].GetType() == typeof(int) || foundRow["back"].GetType() == typeof(double)) //If the back of the card is a number it checks if the answer is correct without fuzzy matching
            {
                if (answerTextBox.Text == foundRow["back"].ToString())
                {
                    MessageBox.Show($"Correct, The answer was {foundRow["back"].ToString()} ");
                    using (OleDbConnection connection = new OleDbConnection(connString))
                    {
                        connection.Open();
                        query = $"UPDATE userData SET cardsCorrect = cardsCorrect + 1, cardsAttempted = cardsAttempted + 1 WHERE userID = {userID}";
                        OleDbCommand cmd = new OleDbCommand(query, connection);
                        cmd.ExecuteNonQuery();
                        query = $"UPDATE flashcards SET priority = 0 WHERE cardID = {foundRow["cardID"].ToString()}";
                        cmd = new OleDbCommand(query, connection);
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    MessageBox.Show($"That answer was wrong! The answer was {foundRow["back"].ToString()}");
                    using (OleDbConnection connection = new OleDbConnection(connString))
                    {
                        connection.Open();

                        query = $"UPDATE userData SET cardsAttempted = cardsAttempted + 1 WHERE userID = {userID}";
                        OleDbCommand cmd = new OleDbCommand(query, connection);
                        cmd.ExecuteNonQuery();
                        query = $"UPDATE flashcards SET priority = 1 WHERE cardID = {foundRow["cardID"].ToString()}";
                        cmd = new OleDbCommand(query, connection);
                        cmd.ExecuteNonQuery();

                    }
                }

            }
            else
            {
                //If the back of the card is not a number it uses fuzzy matching to check if the answer is correct, if the distance between the two strings is greater than 1/8 of the length of the longer string it is considered wrong
                if (CompareStrings(answerTextBox.Text, foundRow["back"].ToString().ToLower()) > Math.Max(answerTextBox.Text.Length, foundRow["back"].ToString().ToLower().Length)/8)
                {
                    MessageBox.Show($"That answer was too wrong! {CompareStrings(answerTextBox.Text, foundRow["back"].ToString().ToLower())}", "Incorrect");

                    using (OleDbConnection connection = new OleDbConnection(connString))
                    {
                        connection.Open();

                        query = $"UPDATE userData SET cardsAttempted = cardsAttempted + 1 WHERE userID = {userID}";
                        OleDbCommand cmd = new OleDbCommand(query, connection);
                        cmd.ExecuteNonQuery();

                        query = $"UPDATE flashcards SET priority = 1 WHERE cardID = {foundRow["cardID"].ToString()}";
                        cmd = new OleDbCommand(query, connection);
                        cmd.ExecuteNonQuery();


                    }

                }
                else
                {
                    MessageBox.Show($"Correct, The answer was {foundRow["back"].ToString()} ", "Correct!");
                    using (OleDbConnection connection = new OleDbConnection(connString))
                    {
                        connection.Open();

                        query = $"UPDATE userData SET cardsCorrect = cardsCorrect + 1, cardsAttempted = cardsAttempted + 1 WHERE userID = {userID}";

                        OleDbCommand cmd = new OleDbCommand(query, connection);

                        cmd.ExecuteNonQuery();

                        query = $"UPDATE flashcards SET priority = 0 WHERE cardID = {foundRow["cardID"].ToString()}";
                        cmd = new OleDbCommand(query, connection);
                        cmd.ExecuteNonQuery();
                    }
                }

            }
            ScrollToNextCard();
        }


        public int CompareStrings(string s1, string s2)
        {
            int s1Length = s1.Length;
            int s2Length = s2.Length;
            int subCost, delCost, insCost, transCost, minDistance;


            int[,] distances = new int[s1Length + 1, s2Length + 1]; //+1 to account for the empty string at the start of each string

            for (int row = 0; row <= s1Length; row++) //Initialises the first row and column of the distance array
            {
                distances[row, 0] = row;
            }

            for (int col = 0; col <= s2Length; col++)
            {
                distances[0, col] = col;
            }

            for (int row = 1; row <= s1Length; row++) //Fills in the rest of the distance array
            {
                for (int col = 1; col <= s2Length; col++)
                {
                    subCost = (s1[row - 1] == s2[col - 1]) ? 0 : 1; //Cost of substitution is 0 if the characters are the same, 1 if they are different

                    delCost = distances[row - 1, col] + 1; //Cost of deletion
                    insCost = distances[row, col - 1] + 1; //Cost of insertion
                    subCost = distances[row - 1, col - 1] + subCost; //Cost of substitution


                    minDistance = Math.Min(Math.Min(delCost, insCost), subCost); //Finds the minimum cost of the three operations

                    if (row > 1 && col > 1 && s1[row - 1] == s2[col - 2] && s1[row - 2] == s2[col - 1]) //Checks for transposition
                    {
                        transCost = distances[row - 2, col - 2] + 1;

                        minDistance = Math.Min(minDistance, transCost);

                    }

                    distances[row, col] = minDistance;
                }
            }

            return distances[s1Length, s2Length];
        }

        private void questionTextBox_TextChanged(object sender, EventArgs e)
        {
            int temp = questionTextBox.SelectionStart;
            Dictionary<char, char> superscripts = new Dictionary<char, char> //Dictionary to map normal numbers to superscript numbers
            {
                ['0'] = '⁰',
                ['1'] = '¹',
                ['2'] = '²',
                ['3'] = '³',
                ['4'] = '⁴',
                ['5'] = '⁵',
                ['6'] = '⁶',
                ['7'] = '⁷',
                ['8'] = '⁸',
                ['9'] = '⁹'
            };

            var sb = new StringBuilder();
            int i = 0;

            while (i < questionTextBox.Text.Length)
            {
                if (questionTextBox.Text[i] == '^' && i + 1 < questionTextBox.Text.Length && char.IsDigit(questionTextBox.Text[i + 1]))
                {
                    i++;
                    while (i < questionTextBox.Text.Length && char.IsDigit(questionTextBox.Text[i]))
                    {
                        sb.Append(superscripts[questionTextBox.Text[i]]);
                        i++;
                    }
                }
                else
                {
                    sb.Append(questionTextBox.Text[i]);
                    i++;
                }
            }

            questionTextBox.Text = sb.ToString();//Sets the text of the questionTextBox to the new string with superscripts
            questionTextBox.SelectionStart = temp; //Resets the cursor position to where it was before the text change
            questionTextBox.SelectionLength = 0; //Resets the selection length to 0
        }

        private void answerTextBox_TextChanged(object sender, EventArgs e)
        {
            int temp = answerTextBox.SelectionStart;
            Dictionary<char, char> superscripts = new Dictionary<char, char>
            {
                ['0'] = '⁰',
                ['1'] = '¹',
                ['2'] = '²',
                ['3'] = '³',
                ['4'] = '⁴',
                ['5'] = '⁵',
                ['6'] = '⁶',
                ['7'] = '⁷',
                ['8'] = '⁸',
                ['9'] = '⁹'
            };

            var sb = new StringBuilder();
            int i = 0;

            while (i < answerTextBox.Text.Length)
            {
                if (answerTextBox.Text[i] == '^' && i + 1 < answerTextBox.Text.Length && char.IsDigit(answerTextBox.Text[i + 1]))
                {
                    i++;
                    while (i < answerTextBox.Text.Length && char.IsDigit(answerTextBox.Text[i]))
                    {
                        sb.Append(superscripts[answerTextBox.Text[i]]);
                        i++;
                    }
                }
                else
                {
                    sb.Append(answerTextBox.Text[i]);
                    i++;
                }
            }

            answerTextBox.Text = sb.ToString();
            answerTextBox.SelectionStart = temp;
            answerTextBox.SelectionLength = 0;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FlipThroughForm_FormClosed(object sender, FormClosedEventArgs e)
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
