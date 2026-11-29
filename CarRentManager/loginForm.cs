//allows to conncet to mysql
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CarRentManager
{
    public partial class loginForm : Form
    {
        //store connection details for the carrent DB
        private string connectionString = "server=localhost;port=3306;userid=root;password=;database=carrent;";
        //count failed attempts login
        private int loginAttempts = 0;
        public loginForm()
        {
            InitializeComponent();
        }

        //Check wheather the username contains 1 to 20 letters or digits
        private bool IsValidUsername(string username)
        {
            if (username.Length < 1 || username.Length > 20)
            {
                return false;
            }
            //check if every character is letter or digit
            for (int i = 0; i < username.Length; i++)
            {
                if (!char.IsLetterOrDigit(username[i]))
                {
                    return false;
                }
            }
            //return true if username is valid
            return true;
        }

        //check if password has 12 characters exactly
        private bool IsValidPassword(string password)
        {
            if (password.Length != 12)
            {
                return false;
            }
            bool hasUppercase = false;
            bool hasLowercase = false;
            //check each cahracter for upercase and lowercase
            for (int i = 0; i < password.Length; i++)
            {
                if (char.IsUpper(password[i]))
                {
                    hasUppercase = true;
                }
                if (char.IsLower(password[i]))
                {
                    hasLowercase = true;
                }
            }
            //password is valid only if both types are present
            return hasUppercase && hasLowercase;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            //get the username and the password entered by the staff
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            //check wheather the wheather the username is valide
            if (!IsValidUsername(username))
            {
                lblMessage.Text = "Username must contain 1 to 20 letters or numbers.";
                return;
            }
            //check wheather the password is valid 
            if (!IsValidPassword(password))
            {
                lblMessage.Text = "Password must be exactly 12 characters and contain uppercase and lowercase.";
                return;
            }

            try
            {
                //connect to the carent DB
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    //check wheather the username already exist
                    string checkQuery = "SELECT COUNT(*) FROM staff WHERE username = @username";
                    using (MySqlCommand checkCommand = new MySqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@username", username);
                        int count = Convert.ToInt32(checkCommand.ExecuteScalar());
                        //stop registration if the username is already taken
                        if (count > 0)
                        {
                            lblMessage.Text = "Username already exists.";
                            return;
                        }
                    }
                    //insert the new staff account into the database
                    string insertQuery = "INSERT INTO staff (username, password) VALUES (@username, @password)";
                    using (MySqlCommand insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@username", username);
                        insertCommand.Parameters.AddWithValue("@password", password);
                        insertCommand.ExecuteNonQuery();
                    }
                    //confirm the the staff acc was created
                    lblMessage.Text = "Staff account created";
                }
            }
            catch (MySqlException ex)
            {
                //display a friendly message if the DB conncetion fails
                //lblMessage.Text = "DB Error: " + ex.Message;
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //Get the username and password  entered by the staff member
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            //check that bothe fields have been filled in
            if (username == "" || password == "")
            {
                lblMessage.Text = "Please enter both username and passoword.";
                return;
            }

            try
            {
                //connect to the carent DB
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    //check wheather the username already exist
                    string query = "SELECT password FROM staff WHERE username = @username";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        object result = command.ExecuteScalar();
                        //check wheather userame and password are correct
                        if (result != null && result.ToString() == password)
                        {
                            //allow access after successful login
                            DialogResult = DialogResult.OK;
                            Close();
                            return;
                        }
                        else
                        {
                            //count an incorrect login attempts
                            loginAttempts++;
                            //lock the login form after 3 failed attempts
                            if (loginAttempts >= 3)
                            {
                                btnLogin.Enabled = false;
                                btnRegister.Enabled = false;
                                lblMessage.Text = "Account locked. Too many failed login attempts.";
                            }
                            else
                            {
                                //show mant attempts remain
                                lblMessage.Text = $"Wrong username or password. {3 - loginAttempts} attempts left.";
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                //DB errors should not count s failed login attempts
                //lblMessage.Text = "DB Error: " + ex.Message;
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
