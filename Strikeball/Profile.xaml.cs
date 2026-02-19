using Microsoft.Win32;
using Strikeball.Api.DTO;
using StrikeBall.Core.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Strikeball
{
    /// <summary>
    /// Логика взаимодействия для Profile.xaml
    /// </summary>
    public partial class Profile : Window
    {
        int CurrentUserId { get; set; }
        User CurrentUser { get; set; }
        public Profile(int CurrentUser)
        {
            InitializeComponent();
            CurrentUserId = CurrentUser;
            
            LoadPersonalPhoto();    
        }

        


        public BitmapImage ConvertToImage(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0)
                return null;

            try
            {
                using var ms = new MemoryStream(imageData);
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
                bitmap.StreamSource = ms;
                bitmap.EndInit();
                bitmap.Freeze(); // важно! делает изображение потокобезопасным
                return bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}");
                return null;
            }
        }

        private void Label_MouseDown(object sender, MouseButtonEventArgs e)
        {
            new Catalog(CurrentUserId).Show();
            this.Close();
        }

        private async void LoadPersonalPhoto()
        {
            using var http = new HttpClient();
            HttpResponseMessage response = await http.GetAsync($"http://localhost:3000/api/User/userById?UserId={CurrentUserId}");
            string content = await response.Content.ReadAsStringAsync();
            User user = JsonSerializer.Deserialize<User>(content, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
            CurrentUser = user;
            if (user?.Photo != null && user.Photo.Length > 0)
            {
                AvatarBrush.ImageSource = ConvertToImage(user.Photo);
            }

            if (user?.Nickname != null && user.Nickname.Length > 0)
            {
                ProfileName.Content = "Профиль " + user.Nickname;
            }
        }


        private async void Photo()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Выберите изображение аватара",
                Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                Multiselect = false
            };

            bool? result = dlg.ShowDialog();
            if (result != true)
                return;

            string filePath = dlg.FileName;
            var userId = CurrentUserId;

            using var http = new HttpClient();
            using var form = new MultipartFormDataContent();

            using var fileStream = File.OpenRead(filePath);
            var fileContent = new StreamContent(fileStream);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");

            form.Add(fileContent, "FormFile", System.IO.Path.GetFileName(filePath));
            form.Add(new StringContent(userId.ToString()), "UserId");

            var response = await http.PostAsync("http://localhost:3000/api/User/imageUser", form);

            if (response.IsSuccessStatusCode)
            {
                // Обновляем круглый ImageBrush
                AvatarBrush.ImageSource = new BitmapImage(new Uri(filePath));
            }
            else
            {
                string error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Ошибка загрузки: {error}");
            }
        }

        private async void AvatarImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Photo();
        }

        private async void SaveUserData_Click(object sender, RoutedEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(EmailTb.Text))
            {
                try
                {
                    var mail = new MailAddress(EmailTb.Text);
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

            }

            var body = new
            {
                Email = EmailTb.Text,
                NickName = UserNameTb.Text,
                idUser = CurrentUserId
            };
            var responce = await StrikeballContext.HttpClient.PostAsJsonAsync("http://localhost:3000/api/User/redactUser", body);

            if (responce.IsSuccessStatusCode)
            {
                if(!string.IsNullOrWhiteSpace(UserNameTb.Text))
                    ProfileName.Content = "Профиль: " + UserNameTb.Text;
                CustomMessageBox.Show(
                        "Успешно",
                        $"Данные обновлены",
                        new[] { "Ок" },
                        bg: "#212121",
                        btnColor: "#B0BEC5"
                        );
                return;

                
            }
            else
            {
                string errorMessage = await responce.Content.ReadAsStringAsync();
                CustomMessageBox.Show(
                        "Ошибка",
                        $"{errorMessage}",
                        new[] { "Ок" },
                        bg: "#212121",
                        btnColor: "#B0BEC5"
                        );
                return;
            }


            
        }

        private void LogOutBtn_Click(object sender, RoutedEventArgs e)
        {
            
            new Welcome().Show();
            this.Close();
        }

        private void ChangePhoto_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Photo();
        }
    }
}
