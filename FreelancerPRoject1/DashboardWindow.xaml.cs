using System.Windows;

namespace FreelancePlatform
{
    public partial class DashboardWindow : Window
    {
        private string _role;
        private string _username;

        public DashboardWindow(string role, string username)
        {
            InitializeComponent();
            _role = role;
            _username = username;
            SetupDashboard();
        }

        private void SetupDashboard()
        {
            WelcomeText.Text = $"👋 Welcome {_username}! ({_role})";

            if (_role == "Client")
            {
                ClientPanel.Visibility = Visibility.Visible;
            }
            else if (_role == "Freelancer")
            {
                FreelancerPanel.Visibility = Visibility.Visible;
            }
            else if (_role == "Admin")
            {
                AdminPanel.Visibility = Visibility.Visible;
            }
        }

        private void OnLogout(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
        private void OpenProjects(object sender, RoutedEventArgs e)
        {
            ProjectWindow projectWindow = new ProjectWindow(_role, _username);
            projectWindow.Show();
            this.Close(); // optional: closes dashboard
        }
      
        private void ViewFreelancers(object sender, RoutedEventArgs e)
        {
            FreelancersWindow freelancersWindow = new FreelancersWindow();
            freelancersWindow.Show();
        }


    }
}
