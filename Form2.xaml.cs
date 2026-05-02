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
using System.Text.Json;
using System.IO;




namespace WpfApp1
{

    public partial class Form2 : Window
    {
        private string currentUserId;
        private string dataFilePath;
        private List<string> appName = new List<string>();
        private List<string> password = new List<string>();

        public Form2(string userId)
        {
            InitializeComponent();
            currentUserId = userId;
            dataFilePath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                $"userdata_{currentUserId}.json"
            );

            LoadDataFromFile();
            DisplayDataToTextBoxes();
        }

        public Form2() : this("default") { }

        private void LoadDataFromFile()
        {
            try
            {
                if (File.Exists(dataFilePath))
                {
                    string jsonContent = File.ReadAllText(dataFilePath);
                    var loadedData = JsonSerializer.Deserialize<UserData>(jsonContent);

                    if (loadedData != null)
                    {
                        appName = loadedData.AppName ?? new List<string>();
                        password = loadedData.Password ?? new List<string>();

                        while (appName.Count < 1) appName.Add("");
                        while (password.Count < 1) password.Add("");
                    }
                    else
                    {
                        InitializeEmptyData();
                    }
                }
                else
                {
                    InitializeEmptyData();
                }
            }
            catch (Exception ex)
            {
                InitializeEmptyData();
                MessageBox.Show($"Download error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SaveDataToFile()
        {
            try
            {
                var dataToSave = new UserData { AppName = appName, Password = password };
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(dataToSave, options);
                File.WriteAllText(dataFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InitializeEmptyData()
        {
           appName = new List<string> { "" };
            password = new List<string> { "" };
        }

        private void DisplayDataToTextBoxes()
        {
            try
            {
                if (Name1 != null) Name1.Text = appName[0];
                if (Password1 != null) Password1.Password = password[0];

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Display error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void UpdateArraysFromTextBoxes()
        {
            try
            {
                while (appName.Count < 1) appName.Add("");
                while (password.Count < 1) password.Add("");

                if (Name1 != null) appName[0] = Name1.Text;
                if (Password1 != null) password[0] = Password1.Password;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void TogglePassword1_Click(object sender, RoutedEventArgs e)
        {
            if (Password1.Visibility == Visibility.Visible)
            {
               
                VisiblePassword1.Text = Password1.Password;
                Password1.Visibility = Visibility.Collapsed;
                VisiblePassword1.Visibility = Visibility.Visible;
                ToggleButton1.Content = "👁";
            }
            else
            {
               
                Password1.Password = VisiblePassword1.Text;
                VisiblePassword1.Visibility = Visibility.Collapsed;
                Password1.Visibility = Visibility.Visible;
                ToggleButton1.Content = "🔒";
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

       
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = MessageBox.Show("Are you sure you have deleted all the data?",
                                            "Confirm deletion",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    if (File.Exists(dataFilePath))
                    {
                        File.Delete(dataFilePath);
                    }

                    InitializeEmptyData();
                    DisplayDataToTextBoxes();

                    MessageBox.Show("All data has been deleted 🗑",
                                    "delete",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Deletion error ❌: {ex.Message}",
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

       
        private void Save_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateArraysFromTextBoxes();
                SaveDataToFile();

                MessageBox.Show("Data saved successfully ✅!",
                                "save",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

               
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error ❌: {ex.Message}",
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void Password1_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void End_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }

    public class UserData
        {
            public List<string> AppName { get; set; }
            public List<string> Password { get; set; }
        }
}


