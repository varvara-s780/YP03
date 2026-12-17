using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows;

namespace kyrsi
{
    public partial class StudentsListWindow : Window
    {
        private string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;

        public StudentsListWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var list = new List<StudentRow>();
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT u.bUserId,
                           u.bSurname + ' ' + u.bName + ' ' + ISNULL(u.bPatronymic,'') AS FIO,
                           u.bEmail,
                           STUFF((SELECT DISTINCT ', ' + c2.bTitle
                                  FROM bMarks m2
                                  JOIN bTasks t2 ON m2.bTaskId = t2.bTaskId
                                  JOIN bCourses c2 ON t2.bCourseId = c2.bCourseId
                                  WHERE m2.bStudentId = u.bUserId
                                    AND c2.bTeacherId = @t
                                  FOR XML PATH('')), 1, 2, '') AS Courses
                    FROM bUsers u
                    WHERE u.bRoleId = (SELECT bRoleId FROM bRoles WHERE bRoleName='Student')
                      AND EXISTS (
                        SELECT 1 FROM bMarks m
                        JOIN bTasks t ON m.bTaskId = t.bTaskId
                        JOIN bCourses c ON t.bCourseId = c.bCourseId
                        WHERE m.bStudentId = u.bUserId AND c.bTeacherId = @t)
                    ORDER BY u.bSurname", conn);
                cmd.Parameters.AddWithValue("@t", CurrentUser.Id);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new StudentRow
                        {
                            FIO = r["FIO"].ToString().Trim(),
                            Email = r["bEmail"].ToString(),
                            Courses = r["Courses"]?.ToString() ?? ""
                        });
            }
            dgStudents.ItemsSource = list;
        }
    }

    public class StudentRow
    {
        public string FIO { get; set; }
        public string Email { get; set; }
        public string Courses { get; set; }
    }
}