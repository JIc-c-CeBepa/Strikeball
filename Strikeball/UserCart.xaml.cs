using Strikeball.Api.DTO;
using Strikeball.DTO;
using StrikeBall.Core.Model;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace Strikeball
{
    /// <summary>
    /// Логика взаимодействия для UserCart.xaml
    /// </summary>
    public partial class UserCart : Window
    {
        public static int idUser;
        public UserCart(int idUser)
        {
            InitializeComponent();
            UserCart.idUser = idUser;
            LoadCart(null);
        }

        private void CatalogBackClick_MouseDown(object sender, MouseButtonEventArgs e)
        {
            new Catalog(UserCart.idUser).Show();
            this.Close();
        }

        private async void ConfirmOrder_Click(object sender, RoutedEventArgs e)
        {
            //

            try
            {
                using var client = new HttpClient();

                
                string url = $"http://localhost:3000/api/Cart/ConfirmIrder?idUser={idUser}";

                
                var pdfBytes = await client.GetByteArrayAsync(url);


                
                string filePath = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "receipt.pdf"
                );

                
                await File.WriteAllBytesAsync(filePath, pdfBytes);

                MessageBox.Show($"Файл сохранён: {filePath}");

                
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });

                new Catalog(idUser).Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private async void LoadCart(int? goodId)
        {
            if (goodId != null)
            {
                HttpClient httpClient = new HttpClient();
                HttpResponseMessage response2 = await httpClient.PostAsync(
                    $"http://localhost:3000/api/Cart/DeleteItemsByUser?idUser={idUser}&goodId={goodId}", null);

                if (response2.IsSuccessStatusCode)
                    MessageBox.Show($"Товар удален из корзины!");
                else
                    MessageBox.Show($"Ошибка при добавлении: {response2.StatusCode}");

            }

            var response = await StrikeballContext.HttpClient.GetAsync(
                $"http://localhost:3000/api/Cart/getCardItemsByUser?idUser={idUser}");

            var json = await response.Content.ReadAsStringAsync();

            var cartItems = JsonSerializer.Deserialize<List<CartItemDTO>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var items = cartItems.Select(c => new CartItemViewModel
            {
                Name = c.NameGood,
                Image = new Catalog().ConvertToImage(c.ImageGood),
                Amount = c.Amount,
                Price = c.Price * c.Amount,
                GoodId = c.GoodId,
                Category = c.Category


            }).ToList();

            totalSumLb.Content =$"Общая стоимость:\n{items.Sum(i => i.Price)} руб." ;

            var categoryTotals = items
                .GroupBy(i => i.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalPrice = g.Sum(x => x.Price)
                })
                .ToList();

            goodsInCartCategoies.Content = "Товары:\n";

            foreach (var item in categoryTotals)
            {
                goodsInCartCategoies.Content = goodsInCartCategoies.Content + $"{item.Category} ------ {item.TotalPrice}\n";
            }

            CartList.ItemsSource = null;

            CartList.ItemsSource = items;
        }

        private async void CartGoodControl_deletButtonClicked(object sender, CartItemViewModel e)
        {
            LoadCart(e.GoodId);
        }

        private void CartGoodControl_amountGoodInCart(object sender, CartItemViewModel e)
        {
            
        }

        public async void CartGoodControl_amountGoodInCartIncrease(object sender, CartItemViewModel e)
        {
            //
            
            var responce = await StrikeballContext.HttpClient.PostAsync($"http://localhost:3000/api/Cart/AddItemsByUser?idUser={idUser}&goodId={e.GoodId}", null);
            LoadCart(null);

        }

        public async void CartGoodControl_amountGoodInCartDecrease(object sender, CartItemViewModel e)
        {
            //http://localhost:3000/api/Cart/DeleteItemsByUser
            var responce = await StrikeballContext.HttpClient.PostAsync($"http://localhost:3000/api/Cart/DeleteItemsByUser?idUser={idUser}&goodId={e.GoodId}", null);
            LoadCart(null);
        }
    }
}
