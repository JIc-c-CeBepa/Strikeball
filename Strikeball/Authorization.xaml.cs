using Microsoft.AspNetCore.Http;
using MimeKit;
using StrikeBall.Core.Model;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
namespace Strikeball
{
    /// <summary>
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Window
    {
        private bool existsEmail;
        private string emailUser;
        public Authorization(bool emailExists, string email)
        {
            InitializeComponent();
            emailTb.Text = email;
            emailUser = email;
            existsEmail = emailExists;
            if (!existsEmail)
            {
                mainLabel.Content = "Зарегистироваться";
                authBtn.Content = "Зарегестрироваться";
                Title = "Регистрация";
                forgotPass.Visibility = Visibility.Hidden;
            }
            
        }
        
        private async void authBtn_Click(object sender, RoutedEventArgs e)
        {
            if (existsEmail)
            {
                try
                {
                    using var client = new HttpClient();
                    client.BaseAddress = new Uri("http://localhost:3000/");
                
                    var body = new
                    {
                        Email = emailTb.Text,
                        Password = passTb.Text,
                    };

                    var response = await client.PostAsJsonAsync("api/User/login", body);
                    response.EnsureSuccessStatusCode();

                    
                    string json = await response.Content.ReadAsStringAsync();

                    
                    CustomMessageBox.Show(
                        "Успешно",
                        $"Вы успешно авторизовались",
                        new[] { "Ок" },
                        bg: "#212121",
                        btnColor: "#B0BEC5"
                        );
                    
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;
                    int idUser = root.GetProperty("idUser").GetInt32();
                    new Catalog(idUser).Show();
                    this.Close();
                }
                catch (Exception ex)
                {
                    CustomMessageBox.Show(
                        "Ошибка",
                        $"{ex.Message} (пароль неверный)",
                        new[] { "Ок" },
                        bg: "#212121",
                        btnColor: "#B0BEC5"
                        );
                }
            }
            else
            {
                try
                {

                    string password = passTb.Text;
                    string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_])[A-Za-z\d\W_]{8,12}$";
                    bool isValidPassword = Regex.IsMatch(password, pattern);

                    using var client = new HttpClient();
                    client.BaseAddress = new Uri("http://localhost:3000/");

                    if (!isValidPassword)
                    {
                        CustomMessageBox.Show(
                        "Ошибка",
                        $"Пароль должен содержать:\n" +
                    "- от 8 до 12 символов\n" +
                    "- хотя бы одну строчную букву\n" +
                    "- хотя бы одну заглавную букву\n" +
                    "- хотя бы одну цифру\n" +
                    "- хотя бы один спецсимвол",
                        new[] { "Ок" },
                        bg: "#212121",
                        btnColor: "#B0BEC5"
                        );
                        return;
                    }

                    var body = new
                    {
                        Email = emailTb.Text,
                        Password = passTb.Text,
                        Photo = new ByteToImageConverter().LoadImageUserBase()
                        
                    };

                    
                    var response = await client.PostAsJsonAsync("api/User/register", body);

                    if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                    {
                        string conflictMsg = await response.Content.ReadAsStringAsync();
                        CustomMessageBox.Show("Ошибка", $"email уже заргестрирован", new[] { "Ок" }, bg: "#212121", btnColor: "#B0BEC5");
                        return;
                    }

                    response.EnsureSuccessStatusCode();

                    
                    string json = await response.Content.ReadAsStringAsync();

                    
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    string message = root.GetProperty("message").GetString();
                    int idUser = root.GetProperty("idUser").GetInt32();
                    string email = root.GetProperty("email").GetString();

                    CustomMessageBox.Show(
                        "Успешно",
                        $"Вы успешно зарегестрировались",
                        new[] { "Ок" },
                        bg: "#212121",
                        btnColor: "#B0BEC5"
                        );
                    new Catalog(idUser).Show();
                    this.Close();
                }
                catch (Exception ex)
                {
                    CustomMessageBox.Show(
                        "Ошибка",
                        $"{ex.Message} (пароль неверный)",
                        new[] { "Ок" },
                        bg: "#212121",
                        btnColor: "#B0BEC5"
                        );
                }
            }
        }

        private async void forgotPass_MouseDown(object sender, MouseButtonEventArgs e)
        {

            if (!existsEmail)
            {
                CustomMessageBox.Show(
                        "Ошибка",
                        $"email не зарегестрирован",
                        new[] { "Ок" },
                        bg: "#212121",
                        btnColor: "#B0BEC5"
                        );
                return;
            }


            var code = new Random().Next(100000, 999999).ToString();


            CodeStorage.Save(code);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Strikeball", "03novart@gmail.com")); 
            message.To.Add(new MailboxAddress("", emailUser)); 
            message.Subject = "Код восстановления";
            message.Body = new TextPart("plain")
            {
                Text = $"Ваш код восстановления: {code}"
            };
                
            try
            {
                using (var client = new MailKit.Net.Smtp.SmtpClient())
                {
                    client.Timeout = 200000; 
                    
                    client.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);

                    
                    client.Authenticate("03novart@gmail.com", "maicahwpcvctkxrf");

                    client.Send(message);
                    client.Disconnect(true);
                }

                CustomMessageBox.Show(
                    "Успешно",
                    $"Код отправлен на почту {emailUser}",
                    new[] { "Ок" },
                    bg: "#212121",
                    btnColor: "#B0BEC5"
                );
                var responce = await StrikeballContext.HttpClient.GetAsync($"http://localhost:3000/api/User/userByEmail?email={emailUser}");
                User user = await responce.Content.ReadFromJsonAsync<User>();

                new ForgotPasswordUser(user.IdUser).ShowDialog();
                return;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show(
                    "Ошибка",
                    $"Не удалось отправить письмо: {ex.Message}",
                    new[] { "Ок" },
                    bg: "#212121",
                    btnColor: "#B0BEC5"
                );

            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            new Welcome().Show();
            this.Close();
        }
    }
}
