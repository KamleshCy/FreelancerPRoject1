using System.Windows;

namespace FreelancePlatform
{
    public partial class ProjectWindow : Window
    {
        private string _role;
        private string _username;

        public ProjectWindow(string role, string username)
        {
            InitializeComponent();
            _role = role;
            _username = username;
            SetupPage();
        }

        private void SetupPage()
        {
            if (_role == "Client")
            {
                PageTitle.Text = "📌 Post a New Project";
                ClientProjectPanel.Visibility = Visibility.Visible;
            }
            else if (_role == "Freelancer")
            {
                PageTitle.Text = "🔍 Browse Available Projects";
                FreelancerProjectPanel.Visibility = Visibility.Visible;
            }
        }

        private void OnPostProject(object sender, RoutedEventArgs e)
        {
            string title = ProjectTitle.Text;
            string desc = ProjectDescription.Text;
            string budget = ProjectBudget.Text;

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(desc) || string.IsNullOrWhiteSpace(budget))
            {
                ClientMessage.Text = "❌ Please fill all fields.";
                ClientMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            ClientMessage.Text = $"✅ Project '{title}' posted successfully!";
            ClientMessage.Foreground = System.Windows.Media.Brushes.Green;
        }

        private void OnSubmitProposal(object sender, RoutedEventArgs e)
        {
            if (ProjectsList.SelectedItem == null)
            {
                FreelancerMessage.Text = "❌ Please select a project.";
                FreelancerMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            string selected = (ProjectsList.SelectedItem as System.Windows.Controls.ListBoxItem).Content.ToString();
            FreelancerMessage.Text = $"✅ Proposal submitted for: {selected}";
            FreelancerMessage.Foreground = System.Windows.Media.Brushes.Green;
        }

        private void OnBack(object sender, RoutedEventArgs e)
        {
            DashboardWindow dash = new DashboardWindow(_role, _username);
            dash.Show();
            this.Close();
        }
    }
}
