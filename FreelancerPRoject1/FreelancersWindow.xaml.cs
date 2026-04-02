using System.Collections.Generic;
using System.Windows;

namespace FreelancePlatform
{
    public partial class FreelancersWindow : Window
    {
        public FreelancersWindow()
        {
            InitializeComponent();
            LoadFreelancers();
        }

        private void LoadFreelancers()
        {
            // Example data, in real app this could come from a database
            var freelancers = new List<Freelancer>
            {
                new Freelancer { Name = "Alice", Skills = "C#, WPF, .NET", Experience = "3 years" },
                new Freelancer { Name = "Bob", Skills = "JavaScript, React", Experience = "2 years" },
                new Freelancer { Name = "Charlie", Skills = "Python, Django", Experience = "4 years" }
            };

            FreelancersListView.ItemsSource = freelancers;
        }

        private void ViewProfile_Click(object sender, RoutedEventArgs e)
        {
            if (FreelancersListView.SelectedItem is Freelancer selected)
            {
                MessageBox.Show($"Viewing profile of {selected.Name}");
            }
            else
            {
                MessageBox.Show("Please select a freelancer first.");
            }
        }

        private void SendMessage_Click(object sender, RoutedEventArgs e)
        {
            if (FreelancersListView.SelectedItem is Freelancer selected)
            {
                MessageBox.Show($"Sending message to {selected.Name}");
            }
            else
            {
                MessageBox.Show("Please select a freelancer first.");
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    public class Freelancer
    {
        public string Name { get; set; }
        public string Skills { get; set; }
        public string Experience { get; set; }
    }
}
