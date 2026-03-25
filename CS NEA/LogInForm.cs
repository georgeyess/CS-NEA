
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CS_NEA
{

    public partial class LogInForm : Form
    {
        public MainForm f2;
        public LogInForm()
        {
            InitializeComponent();
            databasePath = @"CSNEA.accdb";
            
            connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={databasePath}";
        }
        public string databasePath;
        public string connString;
        public string user;
        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Left = Width/2 - pictureBox1.Width/2;
            textBox1.Left = Width/2 - textBox1.Width/2;
            button1.Left = Width/2 - textBox1.Width/2;
            button2.Left = Width/2 - textBox1.Width/2 + button1.Width;




            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();

                string query = """
                    CREATE TABLE classes(
                    classCode TEXT CONSTRAINT PK_classes PRIMARY KEY,
                    className TEXT
                    )
                    """;
                OleDbCommand command = new OleDbCommand(query, connection);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    if (ex.Message != "Table 'classes' already exists.") // Ignore error if table already exists since if its ran multiple times it would throw this error, however if its a different error it will show it
                        System.Windows.Forms.MessageBox.Show("Error: " + ex.Message, "Error");
                }

                query = """
                    CREATE TABLE users (
                    userID AUTOINCREMENT CONSTRAINT PK_users PRIMARY KEY,
                    username TEXT,
                    classCode TEXT,
                    lightColour TEXT,
                    darkColour TEXT,
                    CONSTRAINT FK_classes FOREIGN KEY (classCode) REFERENCES classes (classCode)
                    )
                    """;
                command = new OleDbCommand(query, connection);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    if (ex.Message != "Table 'users' already exists.")
                        System.Windows.Forms.MessageBox.Show("Error: " + ex.Message, "Error");

                }




                query = """
                    CREATE TABLE flashcardSets(
                    setID AUTOINCREMENT CONSTRAINT PK_flashcardSets PRIMARY KEY,
                    amtOfCards INTEGER,
                    userID int,
                    setName TEXT(100),
                    subjectName TEXT(100),
                    levelName TEXT(20),
                    CONSTRAINT FK_users FOREIGN KEY (userID)
                    REFERENCES users (userID)
                    )
                    """;
                command = new OleDbCommand(query, connection);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    if (ex.Message != "Table 'flashcardSets' already exists.")
                        System.Windows.Forms.MessageBox.Show("Error: " + ex.Message, "Error");
                }



                query = """
                    CREATE TABLE flashcards (
                    cardID AUTOINCREMENT CONSTRAINT PK_flashcards PRIMARY KEY,
                    setID INT,
                    front TEXT,
                    back TEXT,
                    priority INT,
                    CONSTRAINT FK_flashcardSets FOREIGN KEY (setID)
                    REFERENCES flashcardSets (setID)
                    )
                    """;
                command = new OleDbCommand(query, connection);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    if (ex.Message != "Table 'flashcards' already exists.")
                        System.Windows.Forms.MessageBox.Show("Error: " + ex.Message, "Error");
                }

                query = """
                    CREATE TABLE userData (
                    userID INT,
                    gamesPlayed INT,
                    cardsCorrect INT,
                    cardsAttempted INT,
                    numOfSets INT,
                    logIns INT,
                    cardsSeen INT,

                    CONSTRAINT FK_users2 FOREIGN KEY (userID)
                    REFERENCES users (userID)
                    )
                    """;
                command = new OleDbCommand(query, connection);

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    if (ex.Message != "Table 'userData' already exists.")
                        System.Windows.Forms.MessageBox.Show("Error: " + ex.Message, "Error");
                }




                connection.Close();
            }

        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private bool CheckUsername()
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Please enter a username", "Error");
                return false;
            }
            else if (textBox1.Text.Length > 20)
            {
                MessageBox.Show("Username must be less than 20 characters", "Error");
                return false;
            }
            else if (textBox1.Text.Contains("*") || textBox1.Text.Contains("\'"))
            {
                MessageBox.Show("Username cannot contain * or ' characters", "Error");
                return false;
            }

            return true;
        }


        private void button1_Click(object sender, EventArgs e) // Sign in button, makes new user if they dont exist
        {
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();
                user = textBox1.Text;

                string query = $"SELECT username, userID FROM users WHERE username = '{user}'"; // Check if user already exists


                OleDbCommand cmd = new OleDbCommand(query, connection);


                OleDbDataReader reader = cmd.ExecuteReader();

                
                if (!reader.HasRows)
                {
                    reader.Close();
                    query = $"INSERT INTO users (username) VALUES ('{user}')"; // If user doesnt exist add them to the database
                    OleDbCommand cmd2 = new OleDbCommand(query, connection);
                    cmd2.ExecuteNonQuery();
                    
                    query = $"SELECT * FROM users WHERE username = '{user}'"; // Get the Data of the current user
                    cmd = new OleDbCommand(query, connection);

                    reader = cmd.ExecuteReader();

                    reader.Read();

                    int userID = Convert.ToInt32(reader["userID"]); // Set the userID variable to the userID of the current user

                    if (CheckUsername())
                    {
                        this.Hide();
                        f2 = new MainForm(connString, databasePath, user);
                        f2.Show();
                    }
                    

                }
                else
                {
                    MessageBox.Show("An account with this username already exists", "Error");
                }



                
                    
                


            }


            

        }


        public int userID;
        private void button2_Click(object sender, EventArgs e) // Log in button, only works if user exists
        {
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                connection.Open();
                user = textBox1.Text;

                string query = $"SELECT username, userID FROM users WHERE username = '{user}'"; // Check if user already exists


                OleDbCommand cmd = new OleDbCommand(query, connection);


                OleDbDataReader reader = cmd.ExecuteReader();

                bool foundUser = false;
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        if (reader["username"].ToString() == user)
                        {
                            foundUser = true;
                        }
                    }
                }



                if (!reader.HasRows)
                {
                    MessageBox.Show("No account with this username exists", "Error");
                    return;
                }

                if (CheckUsername())
                {
                    this.Hide();
                    f2 = new MainForm(connString, databasePath, user);
                    f2.Show();
                }
            }


            

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Prevent certain characters being inputted into the username because they can cause issues with the database queries
            string[] chrs = new string[] { "*", "\'" };
            foreach (string c in chrs)
            {
                textBox1.Text = textBox1.Text.Replace(c.ToString(), string.Empty);
            }

            textBox1.SelectionStart = textBox1.Text.Length;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
