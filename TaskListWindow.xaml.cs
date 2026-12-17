using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows;

namespace kyrsi
{
    public partial class TaskListWindow : Window
    {
        private string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;

        public TaskListWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var list = new List<TaskListRow>();
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT c.bTitle AS Course, t.bTitle, t.bDueDate, t.bMaxScore,
                           (SELECT COUNT(*) FROM bMarks m WHERE m.bTaskId=t.bTaskId
                              AND m.bStatus IS NOT NULL AND m.bStatus<>N'Не выполнено') AS SubmittedCount
                    FROM bTasks t
                    JOIN bCourses c ON t.bCourseId=c.bCourseId
                    WHERE c.bTeacherId=@t
                    ORDER BY c.bTitle, t.bDueDate", conn);
                cmd.Parameters.AddWithValue("@t", CurrentUser.Id);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new TaskListRow
                        {
                            Course = r["Course"].ToString(),
                            Title = r["bTitle"].ToString(),
                            DueDate = r["bDueDate"] as DateTime?,
                            MaxScore = r["bMaxScore"] as int? ?? 0,
                            SubmittedCount = (int)r["SubmittedCount"]
                        });
            }
            dgTasks.ItemsSource = list;
        }
    }

    public class TaskListRow
    {
        public string Course { get; set; }
        public string Title { get; set; }
        public DateTime? DueDate { get; set; }
        public int MaxScore { get; set; }
        public int SubmittedCount { get; set; }
    }
}