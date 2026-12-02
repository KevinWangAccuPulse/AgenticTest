using System.IO;
using System.Text.Json;
using System.Windows;

namespace AgenticTestApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly RequirementStore _store = new(RequirementStore.DefaultFilePath);

        public MainWindow()
        {
            InitializeComponent();
            LoadRequirements();
        }

        private void LoadRequirements()
        {
            try
            {
                RequirementsListBox.ItemsSource = _store.Load().ToList();
                StatusTextBlock.Text = $"存储文件：{_store.FilePath}";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                StatusTextBlock.Text = $"读取需求失败：{ex.Message}";
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            TitleTextBox.Clear();
            DescriptionTextBox.Clear();
        }

        private void WriteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var requirement = _store.Add(TitleTextBox.Text, DescriptionTextBox.Text);
                TitleTextBox.Clear();
                DescriptionTextBox.Clear();
                RequirementsListBox.ItemsSource = _store.Load().ToList();
                StatusTextBlock.Text = $"已写入需求 #{requirement.Id}：{_store.FilePath}";
            }
            catch (ArgumentException ex)
            {
                StatusTextBlock.Text = ex.Message;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                StatusTextBlock.Text = $"写入失败：{ex.Message}";
            }
        }
    }
}