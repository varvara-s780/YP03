using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace kyrsi
{
    public partial class StudentWindow : Window
    {
        string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;
        private bool _loaded = false;

        public StudentWindow()
        {
            InitializeComponent();
            this.Title = "Ученик: " + CurrentUser.FIO;

            Loaded += (s, e) =>
            {
                _loaded = true;
                LoadCourses();
                LoadTasks();
            };
        }

        private void LoadCourses()
        {
            var list = new List<ComboItem3>();
            list.Add(new ComboItem3 { Id = 0, Title = "(все курсы)" });

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT DISTINCT c.bCourseId, c.bTitle
                    FROM bCourses c
                    JOIN bTasks t ON t.bCourseId = c.bCourseId
                    LEFT JOIN bCourseStudents cs
                           ON cs.bCourseId = c.bCourseId AND cs.bStudentId = @s
                    WHERE cs.bStudentId IS NOT NULL
                       OR (SELECT COUNT(*) FROM bCourseStudents) = 0
                    ORDER BY c.bTitle", conn);
                cmd.Parameters.AddWithValue("@s", CurrentUser.Id);

                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new ComboItem3
                        {
                            Id = (int)r["bCourseId"],
                            Title = r["bTitle"].ToString()
                        });
            }

            cmbCourse.ItemsSource = list;
            cmbCourse.SelectedIndex = 0;
        }

        private void LoadTasks()
        {
            var list = new List<TaskRow>();

            int courseId = 0;
            if (cmbCourse != null && cmbCourse.SelectedItem is ComboItem3 ci)
                courseId = ci.Id;

            string status = "(все)";
            if (cmbStatus != null && cmbStatus.SelectedItem is ComboBoxItem cbi)
                status = cbi.Content.ToString();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT t.bTaskId,
                           t.bTitle       AS TaskTitle,
                           t.bContent     AS TaskContent,
                           t.bDueDate,
                           t.bMaxScore,
                           c.bTitle       AS CourseTitle,
                           m.bStatus,
                           m.bScore,
                           m.bComment,
                           m.bSubmitDate
                    FROM bTasks t
                    JOIN bCourses c ON t.bCourseId = c.bCourseId
                    LEFT JOIN bMarks m
                           ON m.bTaskId = t.bTaskId AND m.bStudentId = @s
                    WHERE (@c = 0 OR t.bCourseId = @c)
                      AND (@st = N'(все)' OR
                           (@st = N'Не выполнено' AND m.bStatus IS NULL) OR
                           (@st = N'Выполнено'    AND m.bStatus = N'Выполнено') OR
                           (@st = N'В процессе'  AND m.bStatus = N'В процессе'))
                    ORDER BY t.bDueDate, t.bTaskId", conn);

                cmd.Parameters.AddWithValue("@s", CurrentUser.Id);
                cmd.Parameters.AddWithValue("@c", courseId);
                cmd.Parameters.AddWithValue("@st", status);

                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        string st = r["bStatus"] == DBNull.Value
                            ? "Не выполнено"
                            : r["bStatus"].ToString();

                        list.Add(new TaskRow
                        {
                            TaskId = (int)r["bTaskId"],
                            TaskTitle = r["TaskTitle"].ToString(),
                            TaskDescription = r["TaskContent"]?.ToString() ?? "",
                            CourseTitle = r["CourseTitle"].ToString(),
                            DueDate = r["bDueDate"] as DateTime?,
                            MaxScore = r["bMaxScore"] as int? ?? 0,
                            Status = st,
                            Score = r["bScore"] as int?,
                            Comment = r["bComment"]?.ToString() ?? "",
                            SubmitDate = r["bSubmitDate"] as DateTime?
                        });
                    }
            }

            if (dgTasks != null)
                dgTasks.ItemsSource = list;
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            string tag = (sender as Button)?.Tag?.ToString();
            switch (tag)
            {
                case "courses":
                    lblHeader.Text = "МОИ КУРСЫ";
                    LoadTasks();
                    break;
                case "tasks":
                    lblHeader.Text = "МОИ ЗАДАНИЯ";
                    LoadTasks();
                    break;
                case "marks":
                    lblHeader.Text = "МОИ ОЦЕНКИ";
                    LoadTasks();
                    break;
                case "schedule":
                    lblHeader.Text = "РАСПИСАНИЕ";
                    new ScheduleWindow().ShowDialog();
                    break;
            }
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (_loaded) LoadTasks();
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_loaded) LoadTasks();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadCourses();
            LoadTasks();
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            var row = ((FrameworkElement)sender).DataContext as TaskRow;
            if (row == null) return;

            if (row.Status == "Выполнено")
            {
                MessageBox.Show("Это задание уже проверено и зачтено.",
                    "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var wnd = new SubmitTaskWindow(row.TaskId, row.TaskTitle, row.TaskDescription);
            if (wnd.ShowDialog() == true)
                LoadTasks();
        }

        private void dgTasks_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var row = dgTasks.SelectedItem as TaskRow;
            if (row == null) return;

            string details = $"Задание: {row.TaskTitle}\n" +
                             $"Курс: {row.CourseTitle}\n" +
                             $"Срок сдачи: {(row.DueDate.HasValue ? row.DueDate.Value.ToString("dd.MM.yyyy") : "—")}\n" +
                             $"Максимальный балл: {row.MaxScore}\n" +
                             $"Статус: {row.Status}\n" +
                             $"Оценка: {(row.Score.HasValue ? row.Score.Value.ToString() : "—")}\n" +
                             $"Комментарий учителя: {(string.IsNullOrEmpty(row.Comment) ? "—" : row.Comment)}\n\n" +
                             $"Описание:\n{row.TaskDescription}";

            MessageBox.Show(details, "Детали задания",
                MessageBoxButton.OK, MessageBoxImage.Information);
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

    public class ComboItem3
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }

    public class TaskRow
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; }
        public string TaskDescription { get; set; }
        public string CourseTitle { get; set; }
        public DateTime? DueDate { get; set; }
        public int MaxScore { get; set; }
        public string Status { get; set; }
        public int? Score { get; set; }
        public string Comment { get; set; }
        public DateTime? SubmitDate { get; set; }
    }
}