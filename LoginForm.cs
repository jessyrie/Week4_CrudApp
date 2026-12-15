using System;
using System.IO;
using System.Windows.Forms;

namespace Week4_CrudApp
{
    public partial class LoginForm : Form  
    {
        string dataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "Week4_Data");
        string usersFile;

        public LoginForm()
        {
            InitializeComponent();
            usersFile = Path.Combine(dataFolder, "users.txt");
            Directory.CreateDirectory(dataFolder);

            if (!File.Exists(usersFile) || new FileInfo(usersFile).Length == 0)
                CreateDefaultAdmin();
        }

        private void CreateDefaultAdmin()
        {
            string salt;
            string hash = SecurityHelper.HashPassword("admin123", out salt);
            File.WriteAllText(usersFile, $"admin|{hash}|{salt}");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (var line in File.ReadAllLines(usersFile))
                {
                    string[] parts = line.Split('|');
                    string username = parts[0];
                    string storedHash = parts[1];
                    string salt = parts[2];

                    if (username == txtUsername.Text.Trim())
                    {
                        if (SecurityHelper.VerifyPassword(txtPassword.Text, storedHash, salt))
                        {
                            this.Hide();
                            Week4_CrudApp.Form1 mainForm = new Week4_CrudApp.Form1();
                            mainForm.ShowDialog();
                            this.Close();
                            return;

                            this.Close();
                            return;
                        }
                        else
                        {
                            lblMessage.Text = " Invalid password";
                            return;
                        }
                    }
                }
                lblMessage.Text = " User not found";
            }
            catch (Exception ex)
            {
                lblMessage.Text = " Error: " + ex.Message;
            }
        }
    }
}
