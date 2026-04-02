using System.Windows;
using System.Windows.Controls;

namespace FreelancePlatform
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Login button click
        private void OnLogin(object sender, RoutedEventArgs e)
        {
            string username = LoginUsername.Text;
            string password = LoginPassword.Password;

            // Simple example login validation
            string role = ValidateUser(username, password);

            if (role != null)
            {
                // Open DashboardWindow with role and username
                DashboardWindow dashboard = new DashboardWindow(role, username);
                dashboard.Show();
                this.Close(); // close login window
            }
            else
            {
                LoginMessage.Text = "Invalid username or password.";
            }
        }

        // Register button click
        private void OnRegister(object sender, RoutedEventArgs e)
        {
            string username = RegUsername.Text;
            string password = RegPassword.Password;
            string confirmPassword = RegConfirmPassword.Password;
            string role = ((ComboBoxItem)RegRole.SelectedItem)?.Content.ToString();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
            {
                RegMessage.Text = "Please fill in all fields.";
                return;
            }

            if (password != confirmPassword)
            {
                RegMessage.Text = "Passwords do not match.";
                return;
            }

            // Here, save user data to your database or list (example)
            // For demo, just show a success message
            RegMessage.Text = $"User '{username}' registered as {role}!";
        }

        // Dummy login validation
        private string ValidateUser(string username, string password)
        {
            // Replace this with your actual database/authentication logic
            if (username == "kamlesh" && password == "1234") return "Client";
            if (username == "freelancer1" && password == "abcd") return "Freelancer";
            if (username == "admin" && password == "admin") return "Admin";

            return null; // invalid login
        }
    }
}
