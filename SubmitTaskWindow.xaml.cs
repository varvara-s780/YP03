using System.Configuration;
using System.Data.SqlClient;
using System.Windows;

namespace kyrsi
{
    public partial class SubmitTaskWindow : Window
    {
        private string connStr = ConfigurationManager.ConnectionStrings["UchebnyeKursy"].ConnectionString;
        private int _taskId;

        public SubmitTaskWindow(int taskId, string title, string desc)
        {
            InitializeComponent();
            _taskId = taskId;
            lblTask.Text = title;
            lblDesc.Text = desc;
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var check = new SqlCommand(
                    "SELECT COUNT(*) FROM bMarks WHERE bTaskId=@t AND bStudentId=@s", conn);
                check.Parameters.AddWithValue("@t", _taskId);
                check.Parameters.AddWithValue("@s", CurrentUser.Id);

                if ((int)check.ExecuteScalar() > 0)
                {
                    var cmd = new SqlCommand(
                        "UPDATE bMarks SET bStatus=N'В процессе', bSubmitDate=GETDATE(), " +
                        "bSubmissionUrl=@u WHERE bTaskId=@t AND bStudentId=@s", conn);
                    cmd.Parameters.AddWithValue("@u", txtUrl.Text.Trim());
                    cmd.Parameters.AddWithValue("@t", _taskId);
                    cmd.Parameters.AddWithValue("@s", CurrentUser.Id);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    var cmd = new SqlCommand(
                        "INSERT INTO bMarks (bStudentId,bTaskId,bStatus,bSubmitDate,bSubmissionUrl) " +
                        "VALUES (@s,@t,N'В процессе',GETDATE(),@u)", conn);
                    cmd.Parameters.AddWithValue("@s", CurrentUser.Id);
                    cmd.Parameters.AddWithValue("@t", _taskId);
                    cmd.Parameters.AddWithValue("@u", txtUrl.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Работа отправлена");
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}