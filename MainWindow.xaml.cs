using System.Configuration;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;

namespace kyrsi
{
    public partial class MainWindow : Window
    {
        string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string pwd = txtPassword.Password;

            if (email == "" || pwd == "")
            {
                lblMessage.Text = "Заполните логин и пароль";
                return;
            }

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT u.bUserId, u.bSurname, u.bName, u.bPatronymic,
                           u.bPasswordHash, r.bRoleName
                    FROM bUsers u
                    JOIN bRoles r ON u.bRoleId = r.bRoleId
                    WHERE u.bEmail = @e AND u.bStatus = 1", conn);
                cmd.Parameters.AddWithValue("@e", email);

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        lblMessage.Text = "Пользователь не найден";
                        return;
                    }

                    if (r["bPasswordHash"].ToString() != pwd)
                    {
                        lblMessage.Text = "Неверный пароль";
                        return;
                    }

                    CurrentUser.Id = (int)r["bUserId"];
                    CurrentUser.FIO = $"{r["bSurname"]} {r["bName"]} {r["bPatronymic"]}".Trim();
                    CurrentUser.Email = email;
                    CurrentUser.Role = r["bRoleName"].ToString();

                    if (CurrentUser.Role == "Administrator")
                        new AdminWindow().Show();
                    else if (CurrentUser.Role == "Teacher")
                        new TeacherWindow().Show();
                    else if (CurrentUser.Role == "Student")
                        new StudentWindow().Show();

                    this.Close();
                }
            }
        }

        private void Register_Click(object sender, MouseButtonEventArgs e)
        {
            new RegisterWindow().ShowDialog();
        }
    }
}