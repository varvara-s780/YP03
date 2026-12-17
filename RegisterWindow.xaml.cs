using System.Configuration;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace kyrsi
{
    public partial class RegisterWindow : Window
    {
        string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;

        public RegisterWindow() { InitializeComponent(); }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            string surname = txtSurname.Text.Trim();
            string name = txtName.Text.Trim();
            string patronymic = txtPatronymic.Text.Trim();
            string email = txtEmail.Text.Trim();
            string p1 = txtPwd1.Password;
            string p2 = txtPwd2.Password;

            if (surname == "" || name == "" || email == "" || p1 == "")
            {
                lblMessage.Text = "Заполните обязательные поля";
                return;
            }
            if (p1 != p2)
            {
                lblMessage.Text = "Пароли не совпадают";
                return;
            }

            string roleName = (cmbRole.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Student";

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                var check = new SqlCommand("SELECT COUNT(*) FROM bUsers WHERE bEmail = @e", conn);
                check.Parameters.AddWithValue("@e", email);
                if ((int)check.ExecuteScalar() > 0)
                {
                    lblMessage.Text = "Email уже занят";
                    return;
                }

                var cmd = new SqlCommand(@"
                    INSERT INTO bUsers (bSurname, bName, bPatronymic, bEmail,
                                        bPasswordHash, bRoleId, bStatus)
                    VALUES (@s, @n, @p, @e, @h,
                            (SELECT bRoleId FROM bRoles WHERE bRoleName = @r), 1)", conn);
                cmd.Parameters.AddWithValue("@s", surname);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@p", patronymic);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@h", p1);
                cmd.Parameters.AddWithValue("@r", roleName);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Регистрация успешна!");
                this.Close();
            }
        }
    }
}