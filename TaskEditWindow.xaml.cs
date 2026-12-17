using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows;

namespace kyrsi
{
    public partial class TaskEditWindow : Window
    {
        private string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;
        private int _courseId;
        private int? _taskId;

        public TaskEditWindow(int courseId, int? taskId)
        {
            InitializeComponent();
            _courseId = courseId; _taskId = taskId;
            if (taskId.HasValue) LoadTask();
        }

        private void LoadTask()
        {
            lblHeader.Text = "РЕДАКТИРОВАНИЕ ЗАДАНИЯ";
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT bTitle,bContent,bDueDate,bMaxScore FROM bTasks WHERE bTaskId=@id", conn);
                cmd.Parameters.AddWithValue("@id", _taskId.Value);
                using (var r = cmd.ExecuteReader())
                    if (r.Read())
                    {
                        txtTitle.Text = r["bTitle"].ToString();
                        txtContent.Text = r["bContent"]?.ToString() ?? "";
                        dpDue.SelectedDate = r["bDueDate"] as DateTime?;
                        txtMax.Text = r["bMaxScore"].ToString();
                    }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            int.TryParse(txtMax.Text, out int max);
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                if (_taskId.HasValue)
                {
                    var cmd = new SqlCommand(
                        "UPDATE bTasks SET bTitle=@t,bContent=@c,bDueDate=@d,bMaxScore=@m WHERE bTaskId=@id", conn);
                    cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@c", txtContent.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", (object)dpDue.SelectedDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@m", max);
                    cmd.Parameters.AddWithValue("@id", _taskId.Value);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    var cmd = new SqlCommand(
                        "INSERT INTO bTasks (bCourseId,bTitle,bContent,bDueDate,bMaxScore) " +
                        "VALUES (@c,@t,@ct,@d,@m)", conn);
                    cmd.Parameters.AddWithValue("@c", _courseId);
                    cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@ct", txtContent.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", (object)dpDue.SelectedDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@m", max);
                    cmd.ExecuteNonQuery();
                }
            }
            DialogResult = true; Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}