using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
    /// Логика взаимодействия для CustomMessageBox.xaml
    /// </summary>
    public partial class CustomMessageBox : Window
    {
        public string Result { get; private set; }

        public CustomMessageBox(string title, string message, string[] buttons, Brush backgroundColor = null, Brush buttonColor = null)
        {
            InitializeComponent();

            TitleText.Text = title;
            MessageText.Text = message;

            if (backgroundColor != null)
                MainBorder.Background = backgroundColor;

            foreach (var btnText in buttons)
            {
                var btn = new Button
                {
                    Content = btnText,
                    Width = 80,
                    Height = 30,
                    Margin = new Thickness(5, 0, 0, 0),
                    Background = buttonColor ?? Brushes.Gray,
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.Bold
                };

                if (ButtonPanel.Children.Count == 0)
                    btn.Margin = new Thickness(0, 0, 0, 0); // без отступа у первой кнопки

                btn.Click += (s, e) =>
                {
                    Result = btnText;
                    DialogResult = true;
                    Close();
                };

                ButtonPanel.Children.Add(btn);
            }
        }

        public static string Show(string title, string message, string[] buttons, string bg = "#000", string btnColor = "#fff")
        {
            var dialog = new CustomMessageBox(
                title,
                message,
                buttons,
                (Brush)new BrushConverter().ConvertFromString(bg),
                (Brush)new BrushConverter().ConvertFromString(btnColor)
                );
            dialog.ShowDialog();
            return dialog.Result;
        }
    }
}
