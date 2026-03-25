using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CS_NEA
{
    public partial class FillInBlanksForm : Form
    {
        string connString;
        int setNum, userID;
        string query;
        string question, answer;
        int currentIndex = -1;
        DataTable dt = new DataTable();
        HashSet<string> skipWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase) // common words that would provide no value if removed
        {
            "a", "an", "the",
            "is", "are", "am", "was", "were", "be", "been", "being",
            "i", "you", "he", "she", "it", "we", "they",
            "me", "him", "her", "us", "them",
            "my", "your", "his", "her", "its", "our", "their",
            "of", "in", "on", "at", "to", "for", "with", "from", "by", "as",
            "or", "and", "but", "so",
            "not", "very", "just", "can", "will", "that", "this",
            "have", "has", "had", "do", "does", "did"
        };
        public FillInBlanksForm(int userID, int setNum, string connString)
        {
            InitializeComponent();
            this.setNum = setNum;
            this.connString = connString;
            this.userID = userID;
        }
        private void NextQuestion()
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                currentIndex++;
                questionTextBox.Clear(); // Clear the text box for the new question
                answerTextBox.Clear();
                StringBuilder sb = new StringBuilder();
                Random rand = new Random();

                string[] arr = dt.Rows[currentIndex]["front"].ToString().Split(' '); // Split the question into words
                int q;
                int attempts = 0;
                do
                {
                    q = rand.Next(arr.Length);
                    attempts++;
                    if (attempts > 100) { q = 0; MessageBox.Show("all words are unimportant and dont give enough value to be removed"); break; } // fallback to first word

                } while (skipWords.Contains(arr[q]) || arr[q].Length < 3);

                answer = arr[q]; // Store the selected word as the answer


                for (int i = 0; i < arr[q].Length; i++)
                {
                    sb.Append('_'); // Replace the selected word with underscores

                }


                arr[q] = sb.ToString(); // Replace the selected word in the array with the underscores
                arr[q] += " (" + answer.Length + ")"; // Add a hint about the length of the word

                foreach (string word in arr)
                {
                    questionTextBox.AppendText(word + " "); // Display the modified question in the text box
                }






            }

        }

        private void FillInBlanksForm_Load(object sender, EventArgs e)
        {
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

                query = $"SELECT front FROM flashcards WHERE setID = {setNum} ORDER BY cardID";
                cmd = new OleDbCommand(query, conn);
                OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                adapter.Fill(dt); // Fill the DataTable with the results of the query
                NextQuestion(); // Load the first question


            }


        }

        private void questionTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void exitButton_Click(object sender, EventArgs e)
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

        private void submitAnswerButton_Click(object sender, EventArgs e)
        {
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();
                if (answerTextBox.Text == answer)
                {
                    MessageBox.Show("Correct!", "Result");
                    query = "UPDATE userData SET cardsCorrect = cardsCorrect + 1, cardsAttempted = cardsAttempted + 1 WHERE userID = " + userID;

                }
                else
                {
                    MessageBox.Show($"Incorrect! The correct answer was: {answer}", "Result");
                    query = "UPDATE userData SET cardsAttempted = cardsAttempted + 1 WHERE userID = " + userID;
                }
                OleDbCommand cmd = new OleDbCommand(query, connection);
                cmd.ExecuteNonQuery();
            }



            if (currentIndex + 1 < dt.Rows.Count)
                NextQuestion();
            else
            {
                MessageBox.Show("Game Over!", "Result");
                exitButton_Click(sender, e);
            }
        }

        private void dontKnowButton_Click(object sender, EventArgs e)
        {
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();
                MessageBox.Show($"The correct answer was: {answer}", "Result");
                query = "UPDATE userData SET cardsAttempted = cardsAttempted + 1 WHERE userID = " + userID;
                OleDbCommand cmd = new OleDbCommand(query, connection);
                cmd.ExecuteNonQuery();

                NextQuestion();
            }
        }
    }
}
