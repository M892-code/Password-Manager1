using Microsoft.SqlServer.Server;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }





        private void button1_Click(object sender, RoutedEventArgs e)
        {
            string enteredText = TextID.Text.Trim();
            if (enteredText.Length == 14 && IsAllDigits(enteredText))
            {
                Form2 textForm = new Form2();
                textForm.Show();
                this.Hide();
            }
            else
            {
                
                MessageBox.Show("Please enter 14 digits", "Input error",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private bool IsAllDigits(string text)
            {
                foreach (char c in text)
                {
                    if (!char.IsDigit(c))
                        return false;
                }
                return true;
            }

        private void TextBox1_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
    }