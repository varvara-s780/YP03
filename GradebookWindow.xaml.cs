using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace kyrsi
{
    public partial class GradebookWindow : Window
    {
        private string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;
        private ObservableCollection<MarkRow> _rows = new ObservableCollection<MarkRow>();

        public GradebookWindow()
        {
            InitializeComponent();
            dgMarks.ItemsSource = _rows;
            LoadCourses();
        }

        private void LoadCourses()
        {
            var list = new List<ComboItem3>();
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT bCourseId, bTitle FROM bCourses WHERE bTeacherId=@t ORDER BY bTitle", conn);
                cmd.Parameters.AddWithValue("@t", CurrentUser.Id);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new ComboItem3 { Id = (int)r["bCourseId"], Title = r["bTitle"].ToString() });
            }
            cmbCourse.ItemsSource = list;
            if (list.Count > 0) cmbCourse.SelectedIndex = 0;
        }

        private void Course_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!(cmbCourse.SelectedItem is ComboItem3 c)) return;
            _rows.Clear();
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT t.bTaskId, t.bTitle AS TaskTitle,
                           u.bUserId, u.bSurname + ' ' + u.bName AS Student,
                           ISNULL(m.bStatus, N'Не выполнено') AS Status,
                           m.bScore, ISNULL(m.bComment, N'') AS Comment,
                           m.bMarkId
                    FROM bTasks t
                    CROSS JOIN bUsers u
                    LEFT JOIN bMarks m ON m.bTaskId = t.bTaskId AND m.bStudentId = u.bUserId
                    WHERE t.bCourseId = @c
                      AND u.bRoleId = (SELECT bRoleId FROM bRoles WHERE bRoleName='Student')
                    ORDER BY u.bSurname, t.bTitle", conn);
                cmd.Parameters.AddWithValue("@c", c.Id);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        _rows.Add(new MarkRow
                        {
                            MarkId = r["bMarkId"] as int?,
                            TaskId = (int)r["bTaskId"],
                            StudentId = (int)r["bUserId"],
                            Student = r["Student"].ToString(),
                            Task = r["TaskTitle"].ToString(),
                            Status = r["Status"].ToString(),
                            Score = r["bScore"] as int?,
                            Comment = r["Comment"].ToString()
                        });
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                foreach (var row in _rows)
                {
                    if (row.MarkId.HasValue)
                    {
                        var cmd = new SqlCommand(
                            "UPDATE bMarks SET bStatus=@st,bScore=@sc,bComment=@c WHERE bMarkId=@id", conn);
                        cmd.Parameters.AddWithValue("@st", (object)row.Status ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@sc", (object)row.Score ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@c", (object)row.Comment ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@id", row.MarkId.Value);
                        cmd.ExecuteNonQuery();
                    }
                    else if (row.Score.HasValue || !string.IsNullOrEmpty(row.Comment))
                    {
                        var cmd = new SqlCommand(
                            "INSERT INTO bMarks (bStudentId,bTaskId,bStatus,bScore,bComment) " +
                            "VALUES (@s,@t,@st,@sc,@c)", conn);
                        cmd.Parameters.AddWithValue("@s", row.StudentId);
                        cmd.Parameters.AddWithValue("@t", row.TaskId);
                        cmd.Parameters.AddWithValue("@st", (object)row.Status ?? "Не выполнено");
                        cmd.Parameters.AddWithValue("@sc", (object)row.Score ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@c", (object)row.Comment ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            MessageBox.Show("Сохранено");
            if (cmbCourse.SelectedItem is ComboItem3 cc)
                Course_Changed(null, null);
        }
    }

    public class MarkRow
    {
        public int? MarkId { get; set; }
        public int TaskId { get; set; }
        public int StudentId { get; set; }
        public string Student { get; set; }
        public string Task { get; set; }
        public string Status { get; set; }
        public int? Score { get; set; }
        public string Comment { get; set; }
    }
}