using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace kyrsi
{
    public partial class CourseDetailWindow : Window
    {
        private string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;
        private int _courseId;

        public CourseDetailWindow(int courseId, string title)
        {
            InitializeComponent();
            _courseId = courseId;
            lblTitle.Text = title;
            LoadTasks();
        }

        private void LoadTasks()
        {
            var list = new List<TaskRow2>();
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT bTaskId, bTitle, bDueDate, bMaxScore FROM bTasks WHERE bCourseId=@c ORDER BY bDueDate", conn);
                cmd.Parameters.AddWithValue("@c", _courseId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new TaskRow2
                        {
                            Id = (int)r["bTaskId"],
                            Title = r["bTitle"].ToString(),
                            DueDate = r["bDueDate"] as DateTime?,
                            MaxScore = r["bMaxScore"] as int? ?? 0
                        });
            }
            dgTasks.ItemsSource = list;
        }

        private void btnAddTask_Click(object sender, RoutedEventArgs e)
        {
            if (new TaskEditWindow(_courseId, null).ShowDialog() == true) LoadTasks();
        }

        private void EditTask_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            if (new TaskEditWindow(_courseId, id).ShowDialog() == true) LoadTasks();
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить задание?", "?", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            int id = (int)((Button)sender).Tag;
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                new SqlCommand("DELETE FROM bMarks WHERE bTaskId=@id", conn)
                { Parameters = { new SqlParameter("@id", id) } }.ExecuteNonQuery();
                new SqlCommand("DELETE FROM bTasks WHERE bTaskId=@id", conn)
                { Parameters = { new SqlParameter("@id", id) } }.ExecuteNonQuery();
            }
            LoadTasks();
        }
    }

    public class TaskRow2
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime? DueDate { get; set; }
        public int MaxScore { get; set; }
    }
}