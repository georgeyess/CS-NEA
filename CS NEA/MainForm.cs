using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CS_NEA
{
    public partial class MainForm : Form
    {
        public MainForm(string connString, string databasePath, string username)
        {
            InitializeComponent();
            this.connString = connString;
            this.databasePath = databasePath;
            this.username = username;
            this.controls = [nameSet, topicName, frontOfCard, backOfCard];
            this.controlsSets = [nameSet, topicName];
            this.setNum = 1;
            this.rowNum = 0;
        }
        public Control[] controls, controlsSets;
        public string connString, databasePath, username;
        public int userID, setNum, rowNum;
        public DataTable dataTable = new DataTable();
        public string query;
        int cardCount = 0;
        int cardsSeen = 0;
        private string lighter, darker;
        public void FillTableCards(int x)
        {
            query = $"SELECT * FROM flashcards WHERE setID = {x}"; // Get all cards from the selected set
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();
                OleDbCommand cmd = new OleDbCommand(query, connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                adapter.Fill(dataTable); // Fill the datatable with the cards from the selected set


            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.MediumPurple;
            ShowCardsPanel.BackColor = Color.BlueViolet;
            ShowGamesPanel.BackColor = Color.BlueViolet;



            this.lighter = this.BackColor.ToArgb().ToString("X6");// Get the colour codes of the current colours
            this.darker = ShowCardsPanel.BackColor.ToArgb().ToString("X6");// Get the colour codes of the current colours




            qualiBox.SelectedIndex = 2;

            FlipCardButton.Left = ShowCardsPanel.Width/2 - FlipCardButton.Width/2;
            FlipCardButton.Top = previousCard.Top;




            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();






                query = $"SELECT * FROM users WHERE username = '{username}'";
                OleDbCommand cmd = new OleDbCommand(query, connection);
                OleDbDataReader reader = cmd.ExecuteReader();

                reader.Read();
                try
                {
                    userID = Convert.ToInt32(reader["userID"]);
                }
                catch (Exception)
                {
                    MessageBox.Show("Error loading user data", "Error");
                }

                query = $"SELECT * FROM userData WHERE userID = {userID}"; // Check if there is an entry for the current user in the userData table to track their data
                cmd = new OleDbCommand(query, connection);
                reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    query = $"UPDATE userData SET logINS = logIns + 1 WHERE userID = {userID}"; // Update the logins of the user if they have logged in before
                }
                else
                {
                    query = $"INSERT INTO userData (logIns, userID, gamesPlayed, cardsCorrect, cardsAttempted, numOfSets, cardsSeen) VALUES (1, {userID}, 0, 0, 0, 0, 0)"; // If they have not logged in before, create a new entry for them in the userData table
                }
                cmd = new OleDbCommand(query, connection);
                cmd.ExecuteNonQuery();



                query = $"SELECT * FROM users WHERE username = '{username}'";
                cmd = new OleDbCommand(query, connection);
                reader = cmd.ExecuteReader();
                reader.Read();
                this.username = reader["username"].ToString();


                if (reader["lightColour"].ToString() == "" || reader["darkColour"].ToString() == "")
                {
                    query = $"UPDATE users SET darkColour = '{darker}', lightColour = '{lighter}' WHERE userID = {userID}"; // If the user has not set their colours before, set them to the default colours
                    cmd = new OleDbCommand(query, connection);
                    cmd.ExecuteNonQuery();
                    this.BackColor = ColorTranslator.FromHtml("#" +(this.lighter));
                    ShowCardsPanel.BackColor = ColorTranslator.FromHtml("#" +(this.darker));
                    ShowGamesPanel.BackColor = ColorTranslator.FromHtml("#" +(this.darker));
                    userDataPanel.BackColor = Color.FromArgb(Convert.ToInt32(darker, 16));
                    CreateSetPanel.BackColor = Color.FromArgb(Convert.ToInt32(darker, 16));
                    leaderboardPanel.BackColor = Color.FromArgb(Convert.ToInt32(darker, 16));
                }
                else
                {
                    lighter = reader["lightColour"].ToString();
                    darker = reader["darkColour"].ToString();
                    this.BackColor = ColorTranslator.FromHtml("#" +(this.lighter));
                    ShowCardsPanel.BackColor = ColorTranslator.FromHtml("#" +(this.darker));
                    ShowGamesPanel.BackColor = ColorTranslator.FromHtml("#" +(this.darker)); // Set the colours to the user's chosen colours
                    userDataPanel.BackColor = Color.FromArgb(Convert.ToInt32(darker, 16));
                    CreateSetPanel.BackColor = Color.FromArgb(Convert.ToInt32(darker, 16));
                    leaderboardPanel.BackColor = Color.FromArgb(Convert.ToInt32(darker, 16));
                }




            }

            ShowGamesPanel.AutoScroll = false;
            ShowGamesPanel.VerticalScroll.Enabled = true;


            ResetChooseSets(); //resets the dropdown that includes the sets
        }



        private void ResetChooseSets()
        {
            chooseSets.Items.Clear(); // Clear the combobox of sets to avoid duplicates
            query = $"SELECT * FROM flashcardSets WHERE userID = {userID}"; // Get all sets created by the current user
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();
                OleDbCommand cmd = new OleDbCommand(query, connection);

                OleDbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        chooseSets.Items.Add(reader["setName"].ToString()); // Add each set to the combobox
                    }
                }

                query = $"SELECT * FROM users WHERE userID = {userID} AND users.classCode <> ''"; // Get the currently selected set to show its cards
                cmd = new OleDbCommand(query, connection);
                reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    string classCode = reader["classCode"].ToString();
                    query = $"SELECT * FROM flashcardSets, users, classes WHERE users.classCode = '{classCode}' AND users.userID <> {userID} AND users.UserID = flashcardSets.userID AND users.classCode = classes.classCode"; // Get the class that the user is in to get the set that is assigned to the class
                    cmd = new OleDbCommand(query, connection);
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            chooseSets.Items.Add(reader["setName"].ToString()); // Add each set to the combobox
                        }
                    }
                }
            }
        }



        private void FlipCardButton_Click(object sender, EventArgs e)
        {

            // Flip the card to show the front or back depending on what is currently showing
            if (dataTable.Rows[rowNum]["front"].ToString() == cardText.Text)
            {
                cardText.Text = (dataTable.Rows[rowNum])["back"].ToString();
            }
            else
            {
                cardText.Text = dataTable.Rows[rowNum]["front"].ToString();
            }

        }

        private void createSetButton_Click(object sender, EventArgs e)
        {
            // Show the create set panel and hide the other panels
            if (ShowGamesPanel.Visible)
            {
                ShowGamesPanel.Visible = false;
            }

            if (userDataPanel.Visible)
            {
                userDataPanel.Visible = false;
            }
            if (leaderboardPanel.Visible)
            {
                leaderboardPanel.Visible = false;
            }


            if (CreateSetPanel.Visible)
                CreateSetPanel.Visible = false;
            else
                CreateSetPanel.Visible = true;
        }

        private void chooseSets_SelectedIndexChanged(object sender, EventArgs e)
        {
            OleDbDataAdapter adapter;
            query = $"SELECT * FROM flashcardSets WHERE setName = '{chooseSets.SelectedItem.ToString()}'"; // Get the set that the user has selected from the combobox
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();
                OleDbCommand cmd = new OleDbCommand(query, connection);
                OleDbDataReader reader = cmd.ExecuteReader();
                reader.Read();
                setNum = Convert.ToInt32(reader["setID"]);
                label1.Text = reader["subjectName"].ToString();
                label1.Left = 0;
                levelLabel.Text = reader["levelName"].ToString();
                levelLabel.Left = ShowCardsPanel.Width - levelLabel.Width;
                query = $"SELECT * FROM flashcards WHERE setID = {setNum}";// Get all cards from the selected set

                cmd = new OleDbCommand(query, connection);

                adapter = new OleDbDataAdapter(cmd);

                dataTable.Clear();
                FillTableCards(setNum); // Fill the datatable with the cards from the selected set
                rowNum = 0;
                cardText.Text = dataTable.Rows[rowNum]["front"].ToString(); // Show the front of the first card in the set

                cardsSeen++;
                query = $"UPDATE userData SET cardsSeen = cardsSeen + 1 WHERE userID = {userID}"; // Update the number of cards seen by the user
                cmd = new OleDbCommand(query, connection);
                cmd.ExecuteNonQuery();

            }
        }

        private bool CheckValidInputs()
        {
            // Check that all inputs are valid, mostly presence checks since users can input anything into textboxes and it is up to them to ensure they input the correct information, since this is a study app and their input is just text on flashcards
            bool check = true;
            foreach (Control c in controls)
            {
                if (c.Text == null || c.Text == "")
                {
                    check = false;
                }

            }
            string[] chrs = new string[] { "*", "\'" };
            foreach (string c in chrs)
            {
                foreach (Control ctrl in controlsSets)
                {
                    if (ctrl.Text.Contains(c))
                    {
                        check = false;
                        MessageBox.Show($"Character {c} is not allowed in inputs", "Error");
                    }
                }
            }
            if (!check)
            {
                MessageBox.Show("Each input must be present and valid!", "Error");
            }

            if (nameSet.Text == "tempSet")
            {
                check = false;
                MessageBox.Show("Name of set is not allowed", "Error");
            }
            return check;
        }
        private bool CheckValidInputsSets()
        {
            bool check = true;
            // Prevent certain characters being inputted into the username because they can cause issues with the database queries
            string[] chrs = new string[] { "*", "\'" };
            foreach (string c in chrs)
            {
                foreach (Control ctrl in controlsSets)
                {
                    if (ctrl.Text.Contains(c))
                    {
                        check = false;
                        MessageBox.Show($"Character {c} is not allowed in inputs", "Error");
                    }
                }
            }


            foreach (Control c in controlsSets)
            {
                if (c.Text == null || c.Text == "")
                {
                    check = false;
                }

            }

            if (!check)
            {
                MessageBox.Show("Each input must not be null!", "Error");
            }

            if (nameSet.Text == "tempSet")
            {
                check = false;
                MessageBox.Show("Name of set is not allowed", "Error");
            }
            return check;
        }

        private void finishSet_Click(object sender, EventArgs e)
        {
            if (cardCount == 0)
            {
                MessageBox.Show("You must add at least one card to the set!", "Error");
                return;
            }


            if (CheckValidInputsSets())
            {


                using (OleDbConnection connection = new OleDbConnection(connString))
                {

                    connection.Open();
                    query = "SELECT * FROM flashcardSets WHERE setName = 'tempSet'"; // Check if there is a temporary set in the database, which would mean that the user has added cards to the set and there isnt a record of a set with the name they have chosen yet
                    OleDbCommand cmd = new OleDbCommand(query, connection);
                    OleDbDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        reader.Read();
                        // if there is a set with the name tempSet, update it to have the correct information
                        query = $"UPDATE flashcardSets SET amtOfCards = {cardCount}, userID = {userID}, setName = '{nameSet.Text}', subjectName = '{topicName.Text}', levelName = '{qualiBox.SelectedItem.ToString()}' WHERE setName = 'tempSet'";

                    }
                    else
                    {
                        // if there isnt a set with the name tempSet, create a new set with the correct information
                        query = $"INSERT INTO flashcardSets(amtOfCards, userID, setName, subjectName, levelName)" +
                        $"VALUES ({cardCount}, {userID}, '{nameSet.Text}', '{topicName.Text}', '{qualiBox.SelectedItem.ToString()}')";
                    }


                    cmd = new OleDbCommand(query, connection);
                    cmd.ExecuteNonQuery();



                }


                ResetChooseSets();
                cardCount = 0;
                ResetAllControls();

                query = $"UPDATE userData SET numOfSets = numOfSets + 1 WHERE userID = {userID}"; // Update the number of sets created by the user
                using (OleDbConnection connection = new OleDbConnection(connString))
                {
                    connection.Open();
                    OleDbCommand cmd = new OleDbCommand(query, connection);
                    cmd.ExecuteNonQuery();
                }

            }
            


        }

        private void finishCard_Click(object sender, EventArgs e)
        {
            if (CheckValidInputs())
            {


                query = "INSERT INTO flashcardSets (setName) VALUES ('tempSet')"; // Create a temporary set in the database to hold the cards until the user finishes creating the set
                using (OleDbConnection connection = new OleDbConnection(connString))
                {
                    connection.Open();
                    OleDbCommand cmd = new OleDbCommand(query, connection);
                    if (cardCount == 0)
                    {
                        cmd.ExecuteNonQuery();
                    }

                    query = "SELECT * FROM flashcardSets WHERE setName = 'tempSet'"; // Get the temporary set to get its setID to add the cards to
                    cmd = new OleDbCommand(query, connection);
                    OleDbDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();

                        query = $"INSERT INTO flashcards(setID, front, back, priority) VALUES ({Convert.ToInt32(reader["setID"])}, '{frontOfCard.Text}', '{backOfCard.Text}', 0)";
                        cmd = new OleDbCommand(query, connection);
                        cmd.ExecuteNonQuery();
                        cardCount++;
                    }





                }
                ResetTextBoxes();
            }
        }
        private void ResetTextBoxes() // Reset the textboxes for adding a new card
        {
            frontOfCard.Text = null;
            backOfCard.Text = null;
        }
        private void ResetAllControls() // Reset all controls in the create set panel   
        {
            foreach (Control control in CreateSetPanel.Controls)
            {
                control.Text = null;
                qualiBox.SelectedIndex = 2;
            }
        }

        private void previousCard_Click(object sender, EventArgs e)
        {
            rowNum--;
            if (rowNum <= 0)
            {
                rowNum = 0;
                MessageBox.Show("This is the first card in the set", "Error");

            }

            cardText.Text = dataTable.Rows[rowNum]["front"].ToString(); // Show the front of the previous card in the set
        }

        private void nextCard_Click(object sender, EventArgs e)
        {
            rowNum++;
            try
            {
                cardText.Text = dataTable.Rows[rowNum]["front"].ToString(); // Show the front of the next card in the set
            }
            catch (Exception)
            {
                MessageBox.Show("No more cards in this set", "Error");
                return;
            }

            query = $"SELECT amtOfCards FROM flashcardSets WHERE setID = {setNum}"; // Get the total number of cards in the set to compare to the number of cards seen by the user

            using (OleDbConnection connection = new OleDbConnection(connString))

            {
                OleDbCommand cmd = new OleDbCommand(query, connection);
                connection.Open();
                OleDbDataReader reader = cmd.ExecuteReader();
                reader.Read();
                if (cardsSeen < Convert.ToInt32(reader["amtOfCards"])) // Only update the number of cards seen if the user has not seen all the cards in the set yet
                {
                    cardsSeen++;
                    query = $"UPDATE userData SET cardsSeen = cardsSeen + 1 WHERE userID = {userID}"; // Update the number of cards seen by the user
                    cmd = new OleDbCommand(query, connection);
                    cmd.ExecuteNonQuery();

                }


            }
        }

        private void ShowGamesButton_Click(object sender, EventArgs e)
        {
            // Show the show games panel and hide the other panels
            if (CreateSetPanel.Visible)
            {
                CreateSetPanel.Visible = false;
            }

            if (userDataPanel.Visible)
            {
                userDataPanel.Visible = false;
            }


            if (ShowGamesPanel.Visible)
            {
                ShowGamesPanel.Visible = false;
            }
            else
            {
                ShowGamesPanel.Visible = true;
            }
            if (leaderboardPanel.Visible)
            {
                leaderboardPanel.Visible = false;
            }

        }



        private void frontOfCard_TextChanged(object sender, EventArgs e)
        {
            int temp = frontOfCard.SelectionStart;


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

            while (i < frontOfCard.Text.Length)
            {
                if (frontOfCard.Text[i] == '^' && i + 1 < frontOfCard.Text.Length && char.IsDigit(frontOfCard.Text[i + 1]))
                {
                    i++;

                    while (i < frontOfCard.Text.Length && char.IsDigit(frontOfCard.Text[i]))
                    {
                        sb.Append(superscripts[frontOfCard.Text[i]]);
                        i++;
                    }
                }
                else
                {
                    sb.Append(frontOfCard.Text[i]);
                    i++;
                }
            }

            frontOfCard.Text = sb.ToString();
            frontOfCard.SelectionStart = temp;
            frontOfCard.SelectionLength = 0;
        }

        private void backOfCard_TextChanged(object sender, EventArgs e)
        {
            int temp = backOfCard.SelectionStart;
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

            while (i < backOfCard.Text.Length)
            {
                if (backOfCard.Text[i] == '^' && i + 1 < backOfCard.Text.Length && char.IsDigit(backOfCard.Text[i + 1]))
                {
                    i++;
                    while (i < backOfCard.Text.Length && char.IsDigit(backOfCard.Text[i]))
                    {
                        sb.Append(superscripts[backOfCard.Text[i]]);
                        i++;
                    }
                }
                else
                {
                    sb.Append(backOfCard.Text[i]);
                    i++;
                }
            }

            backOfCard.Text = sb.ToString();
            backOfCard.SelectionStart = temp;
            backOfCard.SelectionLength = 0;
        }

        private void FlipThroughButton_Click(object sender, EventArgs e)
        {
            FlipThroughForm flip = new FlipThroughForm(setNum, userID, connString); // Open the flip through form to allow the user to test themselves on the selected set
            flip.Show();
        }

        private void coloursButton_Click(object sender, EventArgs e)
        {
            colorDialog1 = new ColorDialog();
            string lighter = this.BackColor.ToArgb().ToString("X6"), darker = ShowCardsPanel.BackColor.ToArgb().ToString("X6"); // Get the colour codes of the current colours

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                String code = (colorDialog1.Color.ToArgb()).ToString("X6");// Get the colour code of the selected colour

                int codeNum;
                StringBuilder sb = new StringBuilder();
                foreach (char c in code)
                {
                    codeNum = Convert.ToInt32(c.ToString(), 16);// Convert each character in the colour code from hex to decimal

                    codeNum -= 6;// Make the colour darker by decreasing the value of each character by 6
                    if (codeNum < 0)
                        codeNum = 0;// Ensure that the value does not go below 0
                    sb.Append(codeNum.ToString("x"));// Convert the value back to hex and add it to the new colour code

                }
                lighter = code;
                darker = sb.ToString();
                this.BackColor = Color.FromArgb(Convert.ToInt32(lighter, 16));
                ShowCardsPanel.BackColor = Color.FromArgb(Convert.ToInt32(darker, 16));
                ShowGamesPanel.BackColor = Color.FromArgb(Convert.ToInt32(darker, 16));
                userDataPanel.BackColor = Color.FromArgb(Convert.ToInt32(darker, 16));
                CreateSetPanel.BackColor = Color.FromArgb(Convert.ToInt32(darker, 16));

            }
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();

                query = $"UPDATE users SET lightColour = '{lighter}', darkColour = '{darker}' WHERE userID = {userID}";
                OleDbCommand cmd = new OleDbCommand(query, connection);
                cmd.ExecuteNonQuery();

            }



        }



        private void showDataButton_Click(object sender, EventArgs e)
        {
            // Show the user data panel and hide the other panels
            if (ShowGamesPanel.Visible == true)
            {
                ShowGamesPanel.Visible = false;
            }
            if (CreateSetPanel.Visible == true)
            {
                CreateSetPanel.Visible = false;
            }
            if (leaderboardPanel.Visible)
            {
                leaderboardPanel.Visible = false;
            }

            if (userDataPanel.Visible)
                userDataPanel.Visible = false;
            else
                userDataPanel.Visible = true;



            query = $"SELECT users.username, users.userID, gamesPlayed, cardsCorrect, cardsAttempted, numOfSets, logIns, cardsSeen, IIF(cardsAttempted = 0, 0, cardsCorrect/cardsAttempted) AS Accuracy FROM userData, users WHERE users.userID = {userID} AND users.userID = userData.userID";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                // Show the user's data in the user data panel
                connection.Open();
                OleDbCommand cmd = new OleDbCommand(query, connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);



                userDataGrid.DataSource = dt;


                userDataGrid.Refresh();



            }
        }



        private void matchCardsButton_Click(object sender, EventArgs e)
        {
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();
                query = $"""
                    SELECT amtOfCards
                    FROM flashcardSets
                    WHERE setID = {setNum}
                    """;
                OleDbCommand cmd = new OleDbCommand(query, connection);

                OleDbDataReader reader = cmd.ExecuteReader();

                reader.Read();

                if (Convert.ToInt32(reader["amtOfCards"]) >= 5) // game includes a grid of 9 so needs to be at least 5 cards to fill the grid
                {
                    MatchCardsForm matchCardsForm = new MatchCardsForm(userID, setNum, connString);
                    matchCardsForm.Show();
                }
                else
                {
                    MessageBox.Show("There must be at least 5 cards in the set", "Error");
                }


            }





        }

        private void cardText_TextChanged(object sender, EventArgs e)
        {

        }

        private void CreateSetPanel_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void ClassesButton_Click(object sender, EventArgs e)
        {
            ClassesForm classesForm = new ClassesForm(userID, connString);
            if (classesForm.ShowDialog() == DialogResult.OK)
            {
                ResetChooseSets(); // Reset the sets dropdown in case the user has joined a new class with a set assigned to it
            }


        }

        private void fillInBlanksButton_Click(object sender, EventArgs e)
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                query = $"""
                    SELECT front
                    FROM flashcards
                    WHERE setID = {setNum}
                    """;

                OleDbCommand cmd = new OleDbCommand(query, conn);
                OleDbDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader["front"].ToString().Split(" ").Length < 5)
                    {
                        MessageBox.Show("Each card must have at least 5 words to be used in the fill in the blanks game", "Error");
                        return;

                    }

                }
                FillInBlanksForm fillInBlanksForm = new FillInBlanksForm(userID, setNum, connString);
                fillInBlanksForm.Show();
            }
        }

        private void multipleChoiceButton_Click(object sender, EventArgs e)
        {
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();
                query = $"SELECT setID, amtOfCards FROM flashcardSets WHERE setID = {setNum}";
                OleDbCommand cmd = new OleDbCommand(query, connection);
                OleDbDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    if (Convert.ToInt32(reader["amtOfCards"]) <= 4)
                    {
                        MessageBox.Show("The set must have at least 5 cards in it!", "Error");
                    }
                    else
                    {
                        MultipleChoiceForm mcf = new MultipleChoiceForm(userID, setNum, connString);
                        mcf.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Choose a Set!", "Error");
                }

            }
        }

        private void MainForm_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;

            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            foreach (var file in files)
            {
                if (string.Equals(Path.GetExtension(file), ".json", StringComparison.OrdinalIgnoreCase))
                {
                    HandleDroppedJsonFile(file);
                }
                else
                {
                    MessageBox.Show($"Ignored non-JSON file: {Path.GetFileName(file)}", "Info");
                }
            }
        }

        private void HandleDroppedJsonFile(string file)
        {
            string json = File.ReadAllText(file);
            FlashcardSet set = JsonSerializer.Deserialize<FlashcardSet>(json);
            string level = "GCSE";
            if (set.level.ToString() == "ALevel")
            {
                level = "A-Level";
            }
            else if (set.level.ToString() == "NonSpecific")
            {
                level = "Non-Specific";
            }


            using (OleDbConnection connection = new OleDbConnection(connString))
            {

                connection.Open();
                query = $"SELECT * FROM flashcardSets WHERE setName = '{set.setName.ToString()}' AND userID = {userID}";
                OleDbCommand cmd = new OleDbCommand(query, connection);
                OleDbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    MessageBox.Show($"{username} already has this set!");
                    return;
                }
                query = "SELECT * FROM flashcardSets WHERE setName = 'tempSet'"; // Check if there is a temporary set in the database, which would mean that the user has added cards to the set and there isnt a record of a set with the name they have chosen yet
                cmd = new OleDbCommand(query, connection);
                reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    // if there is a set with the name tempSet, update it to have the correct information
                    query = $"UPDATE flashcardSets SET amtOfCards = {set.cards.Count}, userID = {userID}, setName = '{set.setName.ToString()}', subjectName = '{set.topic.ToString()}', levelName = '{level}' WHERE setName = 'tempSet'";

                }
                else
                {
                    // if there isnt a set with the name tempSet, create a new set with the correct information
                    query = $"INSERT INTO flashcardSets(amtOfCards, userID, setName, subjectName, levelName)" +
                    $"VALUES ({set.cards.Count}, {userID}, '{set.setName.ToString()}', '{set.topic.ToString()}', '{level}')";
                }


                cmd = new OleDbCommand(query, connection);
                cmd.ExecuteNonQuery();
                query = $"SELECT setID FROM flashcardSets WHERE setName = '{set.setName.ToString()}'";
                cmd = new OleDbCommand(query, connection);
                reader = cmd.ExecuteReader();
                reader.Read();


                foreach (var c in set.cards)
                {
                    query = $"INSERT INTO flashcards(setID, front, back, priority) VALUES ({reader["setID"]}, '{c.front.ToString()}', '{c.back.ToString()}', 0)";
                    cmd = new OleDbCommand(query, connection);
                    cmd.ExecuteNonQuery();
                }






            }

            ResetChooseSets();
            cardCount = 0;
            ResetAllControls();

            query = $"UPDATE userData SET numOfSets = numOfSets + 1 WHERE userID = {userID}"; // Update the number of sets created by the user
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();
                OleDbCommand cmd = new OleDbCommand(query, connection);
                cmd.ExecuteNonQuery();
            }
            chooseSets.SelectedItem = set.setName;
        }





        private void MainForm_DragEnter(object sender, DragEventArgs e)
        {


            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;

        }

        private void leaderboardButton_Click(object sender, EventArgs e)
        {
            if (ShowGamesPanel.Visible)
            {
                ShowGamesPanel.Visible = false;
            }

            if (userDataPanel.Visible)
            {
                userDataPanel.Visible = false;
            }
            if (CreateSetPanel.Visible)
            {
                CreateSetPanel.Visible = false;
            }


            if (leaderboardPanel.Visible)
            {
                leaderboardPanel.Visible = false;
            }
            else
            {
                leaderboardPanel.Visible = true;
            }


            query = "SELECT users.username, userData.*, IIF(cardsAttempted = 0, 0, cardsCorrect/cardsAttempted) AS Accuracy FROM userData, users WHERE users.userID = userData.userID ORDER BY cardsCorrect DESC";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();
                OleDbCommand cmd = new OleDbCommand(query, connection);
                OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);

                leaderboard.DataSource = table;

            }


        }

        private void logOutButton_Click(object sender, EventArgs e)
        {
            LogInForm f1 = new LogInForm();
            f1.Show();
            this.Dispose();
        }
    }

}
