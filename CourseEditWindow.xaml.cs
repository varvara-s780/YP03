using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows;

namespace kyrsi
{
    public partial class CourseEditWindow : Window
    {
        private string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;
        private int? _id;

        public CourseEditWindow(int? id)
        {
            InitializeComponent();
            _id = id;
            if (id.HasValue) LoadCourse();
        }

        private void LoadCourse()
        {
            lblHeader.Text = "РЕДАКТИРОВАНИЕ КУРСА";
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT bTitle, bDescription, bActive FROM bCourses WHERE bCourseId=@id", conn);
                cmd.Parameters.AddWithValue("@id", _id.Value);
                using (var r = cmd.ExecuteReader())
                    if (r.Read())
                    {
                        txtTitle.Text = r["bTitle"].ToString();
                        txtDesc.Text = r["bDescription"]?.ToString() ?? "";
                        chkActive.IsChecked = r["bActive"] != DBNull.Value && (bool)r["bActive"];
                    }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                if (_id.HasValue)
                {
                    var cmd = new SqlCommand(
                        "UPDATE bCourses SET bTitle=@t, bDescription=@d, bActive=@a WHERE bCourseId=@id", conn);
                    cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", txtDesc.Text.Trim());
                    cmd.Parameters.AddWithValue("@a", chkActive.IsChecked == true);
                    cmd.Parameters.AddWithValue("@id", _id.Value);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    var cmd = new SqlCommand(
                        "INSERT INTO bCourses (bTitle,bDescription,bTeacherId,bCreateDate,bActive) " +
                        "VALUES (@t,@d,@teach,GETDATE(),@a)", conn);
                    cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", txtDesc.Text.Trim());
                    cmd.Parameters.AddWithValue("@teach", CurrentUser.Id);
                    cmd.Parameters.AddWithValue("@a", chkActive.IsChecked == true);
                    cmd.ExecuteNonQuery();
                }
            }
            DialogResult = true; Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}