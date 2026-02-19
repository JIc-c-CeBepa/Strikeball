using Strikeball.DTO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Strikeball
{
    /// <summary>
    /// Логика взаимодействия для CartGoodControl.xaml
    /// </summary>
    public partial class CartGoodControl : UserControl

        
    {
        public event EventHandler<CartItemViewModel> deletButtonClicked;
        public event EventHandler<CartItemViewModel> amountGoodInCart;
        public event EventHandler<CartItemViewModel> amountGoodInCartIncrease;
        public event EventHandler<CartItemViewModel> amountGoodInCartDecrease;

        CartItemViewModel goodCart;

        public CartGoodControl()
        {
            InitializeComponent();
            goodCart = DataContext as CartItemViewModel;
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is CartItemViewModel model)
                deletButtonClicked?.Invoke(this, model);

        }

        private void ItemCount_TextChanged(object sender, TextChangedEventArgs e)
        {

            if (int.TryParse(ItemCount.Text, out int value))
            {
                if (value > 99)
                    ItemCount.Text = "99";
                if (value == 0)
                {
                    ItemCount.Text = "1";
                }
            }
            if (DataContext is CartItemViewModel model)
                amountGoodInCart?.Invoke(this, model); 

            
        }

        private void ItemCount_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                if (e.Key == Key.V || e.Key == Key.C || e.Key == Key.X)
                {
                    e.Handled = true;
                }
            }

            
            if (e.Key == Key.Insert)
                e.Handled = true;
        }


        private void ItemCount_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!Regex.IsMatch(e.Text, "^[0-9]+$"))
            {
                e.Handled = true;
                return;
            }

            // Проверяем, что не больше 99
            string newText = ItemCount.Text.Insert(ItemCount.SelectionStart, e.Text);

            if (int.TryParse(newText, out int value))
            {
                if (value > 99)
                    e.Handled = true;
            }
        }

        private void IncreaseAmount_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is CartItemViewModel model)
                amountGoodInCartIncrease?.Invoke(this, model);
        }

        private void DecreaseAmount_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is CartItemViewModel model)
                amountGoodInCartDecrease?.Invoke(this, model);
        }
    }
}
