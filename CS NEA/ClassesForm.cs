using System;

using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CS_NEA
{
    public partial class ClassesForm : Form
    {
        public int userID;
        public string connString;
        public string query;
        public ClassesForm(int userID, string connectionString)
        {
            InitializeComponent();
            this.userID = userID;
            this.connString = connectionString;
        }

        private void ClassesForm_Load(object sender, EventArgs e)
        {
            topLabel.Left = panel1.Width / 2 - topLabel.Width / 2;
            classCodeTextBox.Left = topLabel.Left;
            joinButton.Left = (topLabel.Left + classCodeTextBox.Width) + (topLabel.Width-classCodeTextBox.Width) - joinButton.Width;



            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                query = $"SELECT lightColour, darkColour FROM users WHERE userID = {userID}";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                OleDbDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    this.BackColor = ColorTranslator.FromHtml('#' + reader["lightColour"].ToString());
                    panel1.BackColor = ColorTranslator.FromHtml('#' + reader["darkColour"].ToString());

                    foreach (Control ctrl in this.Controls)
                    {


                        if (ctrl is Panel)
                        {
                            ctrl.BackColor = ColorTranslator.FromHtml('#' + reader["darkColour"].ToString());
                        }
                    }
                }

                ResetChooseClass(chooseClass);


            }
        }

        private void ClassesForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            DialogResult result = DialogResult.OK;

        }

        private void swapButton_Click(object sender, EventArgs e)
        {
            if (swapButton.Text == "Join Class")
            {
                panel1.Show();
                panel1.BringToFront();
                swapButton.Text = "Create Class";
                panel2.Hide();
            }
            else
            {
                panel2.Show();
                panel2.BringToFront();
                swapButton.Text = "Join Class";
                panel1.Hide();
            }
        }

        private void createButton_Click(object sender, EventArgs e)
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                query = $"SELECT className FROM classes WHERE className = '{createClassTextBox.Text}'";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                OleDbDataReader reader = cmd.ExecuteReader();

                reader.Read();
                if (reader.HasRows)
                {
                    MessageBox.Show("Class already exists");
                }
                else
                {
                    string code = GenerateClassCode();
                    reader.Close();
                    query = $"INSERT INTO classes (className, classCode) VALUES ('{createClassTextBox.Text}', '{code}')";
                    cmd = new OleDbCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"Class created successfully, CODE IS {code}");
                    query = $"UPDATE users SET classCode = '{code}' WHERE userID = {userID}";
                    cmd = new OleDbCommand(query, conn);
                    cmd.ExecuteNonQuery();
                }
            }
            ResetChooseClass(chooseClass);
        }

        public string GenerateClassCode()
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                query = "SELECT classCode FROM classes";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                DataTable classCodesTable = new DataTable();
                adapter.Fill(classCodesTable);

                Random rand = new Random();
                string code;
                const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                StringBuilder codeBuilder;

                do
                {
                    codeBuilder = new StringBuilder(6);
                    for (int i = 0; i < 6; i++)
                    {
                        codeBuilder.Append(chars[rand.Next(chars.Length)]);
                    }
                    code = codeBuilder.ToString();

                } while (LinearSearch(classCodesTable, code));
                return code;
            }
        }

        public bool LinearSearch(DataTable table, string code)
        {
            foreach (DataRow row in table.Rows)
            {
                if (row["classCode"].ToString() == code)
                    return true;
            }
            return false;
        }

        private void joinButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show(classCodeTextBox.Text.ToUpper());
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                query = $"SELECT classCode FROM classes WHERE classCode = '{classCodeTextBox.Text.ToUpper()}'";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                OleDbDataReader reader = cmd.ExecuteReader();
                reader.Read();
                if (reader.HasRows)
                {
                    try
                    {
                        query = $"UPDATE users SET classCode = '{classCodeTextBox.Text}' WHERE userID = {userID}";
                        OleDbCommand Cmd = new OleDbCommand(query, conn);
                        Cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                    query = $"SELECT username FROM users, classes WHERE userID = {userID} AND users.classCode = classes.classCode AND classes.classCode = '{classCodeTextBox.Text}'";
                    cmd = new OleDbCommand(query, conn);
                    reader = cmd.ExecuteReader();
                    reader.Read();
                    if (reader.HasRows)
                    {
                        MessageBox.Show($"User is in class {classCodeTextBox.Text}");
                    }
                    else
                    {
                        MessageBox.Show("not already in class");
                    }


                }
                else
                {
                    MessageBox.Show("Class does not exist");
                }
            }
        }

        private void chooseClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                classInfoTextBox.Text = "";
                query = $"SELECT classes.classCode, users.username FROM classes, users WHERE className = '{chooseClass.SelectedItem.ToString()}' AND users.classCode = classes.classCode";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                OleDbDataReader reader = cmd.ExecuteReader();
                reader.Read();
                if (reader.HasRows)
                {
                    classInfoTextBox.Text += $"Class Code: {reader["classCode"].ToString()}\r\n";
                    classInfoTextBox.Text += $"Student: {reader["username"].ToString()}\r\n";
                    while (reader.Read())
                    {
                        classInfoTextBox.Text += $"Student: {reader["username"].ToString()}\r\n";
                    }
                }
            }
        }
        public void ResetChooseClass(ComboBox chooseClass)
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                chooseClass.Items.Clear();
                string query = $"SELECT className FROM classes";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                OleDbDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    chooseClass.Items.Add(reader["className"].ToString());

                }
            }
        }

        private void joinButton_Click_1(object sender, EventArgs e)
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                query = $"SELECT classCode FROM classes WHERE classCode = '{classCodeTextBox.Text.ToUpper()}'";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                OleDbDataReader reader = cmd.ExecuteReader();
                reader.Read();
                if (reader.HasRows)
                {
                    query = $"UPDATE users SET classCode = {classCodeTextBox.Text}";
                    MessageBox.Show("Joined class successfully");
                }
                else
                {
                    MessageBox.Show("Class does not exist");
                }
            }
        }

        private void leaveClassButton_Click(object sender, EventArgs e)
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                query = $"UPDATE users SET classCode = NULL WHERE userID = {userID}";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Left class successfully"); 
                
            }
        }
    }
}
