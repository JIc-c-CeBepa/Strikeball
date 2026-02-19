using Strikeball.Api.DTO;
using StrikeBall.Core.Model;
using System.IO;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Strikeball
{
    /// <summary>
    /// Логика взаимодействия для AdminEditGood.xaml
    /// </summary>
    public partial class AdminEditGood : Window
    {
        public byte[] SelectedImageBytes { get; set; }
        bool IsNew { get; set; }
        List<string> cats { get; set; }
        Good good;
        public AdminEditGood(Good good)
        {
            InitializeComponent();
            this.good = good;
            if (good != null) 
            {
                LoadCategory();
                LoadGood(good);
                IsNew = false;
            }
            else
            {
                this.Title = "Добавление товара";
                IsNew = true;
                LoadCategory();
            }
            
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Images|*.png;*.jpg;*.jpeg";

            if (dialog.ShowDialog() == true)
            {
                var bytes = File.ReadAllBytes(dialog.FileName);
                SelectedImageBytes = bytes;

                using (var ms = new MemoryStream(bytes))
                {
                    var img = new BitmapImage();
                    img.BeginInit();
                    img.StreamSource = ms;
                    img.CacheOption = BitmapCacheOption.OnLoad;
                    img.EndInit();
                    GoodImage.Source = img;
                }
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (IsNew)
            {
                var model = new CreateGoodRequest
                {
                    Name = NameBox.Text,
                    Manufacturer = ManufacturerBox.Text,
                    Material = MaterialBox.Text,
                    Description = DescriptionBox.Text,
                    Photo = SelectedImageBytes,
                    Price = decimal.TryParse(PriceBox.Text, out var price) ? price : 0,
                    AmountOnStorage = int.TryParse(AmountBox.Text, out var count) ? count : 0,

                    CategoryId = CategoryBox.SelectedIndex >= 0
                ? CategoryBox.SelectedIndex + 1
                : 0,

                    Active = ActiveCheck.IsChecked == true
                };

                try
                {
                    var response = await StrikeballContext.HttpClient
                        .PostAsJsonAsync("http://localhost:3000/api/Good", model);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Товар успешно добавлен!", "Готово",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        this.Close();
                    }
                    else
                    {
                        string error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Ошибка сервера:\n{error}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка отправки запроса:\n{ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                var model = new UpdateGoodRequest
                {
                    Name = NameBox.Text,
                    Manufacturer = ManufacturerBox.Text,
                    Material = MaterialBox.Text,
                    Description = DescriptionBox.Text,
                    Photo = SelectedImageBytes,
                    Price = decimal.TryParse(PriceBox.Text, out var price) ? price : 0,
                    AmountOnStorage = int.TryParse(AmountBox.Text, out var count) ? count : 0,

                    CategoryId = CategoryBox.SelectedIndex >= 0 ?
                CategoryBox.SelectedIndex + 1 : 0,

                    Active = ActiveCheck.IsChecked == true,
                };

                try
                {
                    var response = await StrikeballContext.HttpClient
                        .PutAsJsonAsync($"http://localhost:3000/api/Good/{good.IdGood}", model);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Товар успешно обновлён!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.Close();
                    }
                    else
                    {
                        string error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Ошибка сервера:\n{error}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка отправки запроса:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

        }

        private void NumberOnly(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private async void LoadCategory()
        {
            var categories = await StrikeballContext.HttpClient.GetFromJsonAsync<List<string>>("http://localhost:3000/api/Good/categories");
            CategoryBox.ItemsSource = categories;
            cats = categories.ToList();
        }

        private async void LoadGood(Good good)
        {
            var categories = await StrikeballContext.HttpClient.GetFromJsonAsync<List<string>>("http://localhost:3000/api/Good/categories");
            CategoryBox.ItemsSource = categories;




            var image = new BitmapImage();
            if (good.ImageGood is byte[] bytes && bytes.Length > 0)
            {
                using var ms = new MemoryStream(bytes);
                
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = ms;
                image.EndInit();
                
            }
            SelectedImageBytes = good.ImageGood;
            GoodImage.Source = image;
            NameBox.Text = good.NameGood;
            ManufacturerBox.Text = good.NameProdGood;
            MaterialBox.Text = good.Material;
            PriceBox.Text = good.Price.ToString();
            AmountBox.Text = good.AmountOnStorage.ToString();
            CategoryBox.SelectedIndex = categories.IndexOf(good.IdCategoryNavigation.NameCategories);
            DescriptionBox.Text = good.DescriptionGood;
            if ((bool)good.Active)
            {
                ActiveCheck.IsChecked = true;
            }
            else
            {
                ActiveCheck.IsChecked = false;
            }
            

        }
    }
}
