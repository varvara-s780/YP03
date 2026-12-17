using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace kyrsi
{
    public partial class AdminWindow : Window
    {
        string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;

        public AdminWindow()
        {
            InitializeComponent();
            this.Title = "Администратор: " + CurrentUser.FIO;
            LoadRoles();
            LoadUsers();
        }

        private void LoadRoles()
        {
            var list = new List<string> { "(все)" };
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT bRoleName FROM bRoles ORDER BY bRoleId", conn);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(r["bRoleName"].ToString());
            }
            cmbRoleFilter.ItemsSource = list;
            cmbRoleFilter.SelectedIndex = 0;
        }

        private void LoadUsers()
        {
            var list = new List<UserRow>();
            string search = txtSearch?.Text?.Trim() ?? "";
            string role = cmbRoleFilter?.SelectedItem?.ToString() ?? "(все)";

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT u.bUserId, u.bSurname, u.bName, u.bPatronymic,
                           u.bEmail, u.bRegDate, u.bStatus, r.bRoleName
                    FROM bUsers u
                    JOIN bRoles r ON u.bRoleId = r.bRoleId
                    WHERE (@s = '' OR u.bSurname LIKE '%'+@s+'%'
                                   OR u.bEmail   LIKE '%'+@s+'%')
                      AND (@r = N'(все)' OR r.bRoleName = @r)
                    ORDER BY u.bUserId", conn);
                cmd.Parameters.AddWithValue("@s", search);
                cmd.Parameters.AddWithValue("@r", role);

                using (var rd = cmd.ExecuteReader())
                    while (rd.Read())
                        list.Add(new UserRow
                        {
                            Id = (int)rd["bUserId"],
                            FIO = $"{rd["bSurname"]} {rd["bName"]} {rd["bPatronymic"]}".Trim(),
                            Email = rd["bEmail"].ToString(),
                            RoleName = rd["bRoleName"].ToString(),
                            RegDate = rd["bRegDate"] as DateTime?,
                            StatusText = (bool)rd["bStatus"] ? "Активен" : "Заблокирован"
                        });
            }
            dgUsers.ItemsSource = list;
        }

        private void Filter_Changed(object sender, RoutedEventArgs e) => LoadUsers();
        private void Filter_Changed(object sender, SelectionChangedEventArgs e) => LoadUsers();

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            new RegisterWindow().ShowDialog();
            LoadUsers();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.Id = 0;
            CurrentUser.FIO = null;
            CurrentUser.Role = null;

            var login = new MainWindow();
            login.Show();
            this.Close();
        }
    }

    public class UserRow
    {
        public int Id { get; set; }
        public string FIO { get; set; }
        public string Email { get; set; }
        public string RoleName { get; set; }
        public DateTime? RegDate { get; set; }
        public string StatusText { get; set; }
    }
}