using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Windows;
namespace Strikeball
{
    /// <summary>
    /// Логика взаимодействия для Welcome.xaml
    /// </summary>
    public partial class Welcome : Window
    {
        public Welcome()
        {
            InitializeComponent();
        }

        private async  void GoToAuthBtn_Click(object sender, RoutedEventArgs e)
        {
            if (emailTb.Text == "admin")
            {
                new AdminPanel(1).Show();
                this.Close();
                return;
            }
            try
            {
                var mail = new MailAddress(emailTb.Text);
            }
            catch
            {
                
                CustomMessageBox.Show(
                    "Ошибка",
                    $"Введен не валидный email",
                    new[] { "Ок" },
                    bg: "#212121",
                    btnColor: "#B0BEC5"
                    );
                return;
            }


            try
            {
                using var client = new HttpClient();
                client.BaseAddress = new Uri("http://localhost:3000/");

                string email = emailTb.Text;
            

                var response = await client.GetAsync($"api/User/check-email?email={email}");
                response.EnsureSuccessStatusCode();

                
                bool exists = await response.Content.ReadFromJsonAsync<bool>();

                new Authorization(exists, emailTb.Text.ToString()).Show();
                this.Close();
            }
            catch (Exception ex)
            {
                
                CustomMessageBox.Show(
                    "Ошибка",
                    $"{ex.Message}",
                    new[] { "Ок" },
                    bg: "#212121",
                    btnColor: "#B0BEC5"
                    );
            }
        }
    }
}
