using StrikeBall.Core.Model;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace Strikeball
{
    /// <summary>
    /// Логика взаимодействия для ForgotPasswordUser.xaml
    /// </summary>
    public partial class ForgotPasswordUser : Window
    {
        public  int IdUser { get; set; }
        public ForgotPasswordUser(int IdUser)
        {
            InitializeComponent();
            this.IdUser = IdUser;
        }

        private void CodeBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (CodeBox.Text.Length == 6 && CodeBox.Text == CodeStorage.Load())
            {
                ResetPass.IsEnabled = true;
            }
            else
            {
                ResetPass.IsEnabled = false;
            }
        }

        private async void ResetPass_Click(object sender, RoutedEventArgs e)
        {

            if (CodeBox.Text != CodeStorage.Load())
            {
                CustomMessageBox.Show(              
                        "Ошибка",
                        $"код не верный",
                        new[] { "Ок" },
                        bg: "#212121",
                        btnColor: "#B0BEC5"
                        );
                return;
            }

            string password = PasswordBox.Text;
            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_])[A-Za-z\d\W_]{8,12}$";
            bool isValidPassword = Regex.IsMatch(password, pattern);

            
            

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

            var model = new Strikeball.Api.DTO.RedctUserPassRequest 
            {
                Id = IdUser,
                Password = PasswordBox.Text,
            };
            var responce = await StrikeballContext.HttpClient.PostAsJsonAsync("http://localhost:3000/api/User/resetUserPass",model);

            if (responce.IsSuccessStatusCode)
            {
                CustomMessageBox.Show(
                        "Успешно",
                        $"ваш пароль изменен",
                        new[] { "Ок" },
                        bg: "#212121",
                        btnColor: "#B0BEC5"
                        );
                return;
            }
            else
            {
                

                CustomMessageBox.Show(
                        "Ошибка",
                        $" произошла неизвестная ошибка",
                        new[] { "Ок" },
                        bg: "#212121",
                        btnColor: "#B0BEC5"
                        );
                return;
            }
        }
    }
}
