using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace kyrsi
{
    public partial class TeacherWindow : Window
    {
        string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;

        public TeacherWindow()
        {
            InitializeComponent();
            this.Title = "Учитель: " + CurrentUser.FIO;
            LoadCourses();
        }

        private void LoadCourses()
        {
            var list = new List<CourseCard>();
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT c.bCourseId, c.bTitle,
                           (SELECT COUNT(*) FROM bTasks t
                             WHERE t.bCourseId = c.bCourseId) AS TasksCount,
                           (SELECT COUNT(DISTINCT m.bStudentId)
                            FROM bMarks m
                            JOIN bTasks t2 ON m.bTaskId = t2.bTaskId
                            WHERE t2.bCourseId = c.bCourseId) AS StudentsCount
                    FROM bCourses c
                    WHERE c.bTeacherId = @t AND c.bActive = 1
                    ORDER BY c.bCourseId", conn);
                cmd.Parameters.AddWithValue("@t", CurrentUser.Id);

                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new CourseCard
                        {
                            Id = (int)r["bCourseId"],
                            Title = r["bTitle"].ToString(),
                            TasksCount = (int)r["TasksCount"],
                            StudentsCount = (int)r["StudentsCount"]
                        });
            }
            icCourses.ItemsSource = list;
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            string tag = (sender as Button)?.Tag?.ToString();
            switch (tag)
            {
                case "courses": LoadCourses(); break;
                case "tasks": new TaskListWindow().ShowDialog(); LoadCourses(); break;
                case "gradebook": new GradebookWindow().ShowDialog(); break;
                case "students": new StudentsListWindow().ShowDialog(); break;
                case "schedule": new ScheduleWindow().ShowDialog(); break;
            }
        }

        private void btnCreateCourse_Click(object sender, RoutedEventArgs e)
        {
            var wnd = new CourseEditWindow(null);
            if (wnd.ShowDialog() == true) LoadCourses();
        }

        private void OpenCourse_Click(object sender, RoutedEventArgs e)
        {
            var card = ((FrameworkElement)sender).DataContext as CourseCard;
            if (card == null) return;
            new CourseDetailWindow(card.Id, card.Title).ShowDialog();
            LoadCourses();
        }

        private void EditCourse_Click(object sender, RoutedEventArgs e)
        {
            var card = ((FrameworkElement)sender).DataContext as CourseCard;
            if (card == null) return;
            var wnd = new CourseEditWindow(card.Id);
            if (wnd.ShowDialog() == true) LoadCourses();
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

    public class CourseCard
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int TasksCount { get; set; }
        public int StudentsCount { get; set; }
    }
}