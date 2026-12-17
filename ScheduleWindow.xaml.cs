using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows;

namespace kyrsi
{
    public partial class ScheduleWindow : Window
    {
        private string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;

        public ScheduleWindow()
        {
            InitializeComponent();
            LoadSchedule();
        }

        private void LoadSchedule()
        {
            var list = new List<ScheduleRow>();
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT s.bDayOfWeek, s.bStartTime, s.bEndTime,
                           c.bTitle AS Course, s.bRoom
                    FROM bSchedule s
                    JOIN bCourses c ON s.bCourseId = c.bCourseId
                    ORDER BY s.bDayOfWeek, s.bStartTime", conn);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new ScheduleRow
                        {
                            DayOfWeek = r["bDayOfWeek"].ToString(),
                            StartTime = (TimeSpan)r["bStartTime"],
                            EndTime = (TimeSpan)r["bEndTime"],
                            Course = r["Course"].ToString(),
                            Room = r["bRoom"].ToString()
                        });
            }
            dgSchedule.ItemsSource = list;
        }
    }

    public class ScheduleRow
    {
        public string DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Course { get; set; }
        public string Room { get; set; }
    }
}