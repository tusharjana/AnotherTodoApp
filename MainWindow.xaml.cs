using System.Windows.Input;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace AnotherTodoApp
{ 
    public partial class MainWindow : Window
    {
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        static readonly IntPtr HWND_BOTTOM = new IntPtr(1);
        const uint SWP_NOSIZE = 0x0001;
        const uint SWP_NOMOVE = 0x0002;
        const uint SWP_NOACTIVATE = 0x0010;

        public ObservableCollection<TodoItem> MyTasks { get; set; } = new ObservableCollection<TodoItem>();
        private string filepath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tasks.json");

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            LoadTasks();
        }

        private void TaskInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !string.IsNullOrWhiteSpace(TaskInput.Text))
            {
                MyTasks.Add(new TodoItem { Title = TaskInput.Text, IsCompleted = false });
                TaskInput.Text = "";
                SaveTasks();
            }
        }
        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is TodoItem task)
            {
                MyTasks.Remove(task);
                SaveTasks();
            }
        }
        private void SaveTasks()
        {
            try
            {
                string json = JsonSerializer.Serialize(MyTasks);
                File.WriteAllText(filepath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving tasks : {ex.Message}");
            }

        }

        private void LoadTasks()
        {
            if (File.Exists(filepath))
            {
                try
                {
                    string json = File.ReadAllText(filepath);
                    var savedTasks = JsonSerializer.Deserialize<ObservableCollection<TodoItem>>(json);
                    if (savedTasks != null)
                    {
                        foreach (var item in savedTasks) MyTasks.Add(item);
                    }
                } catch { /* start over if the file's corrupted */}
            }
        }

        private void Window_SourceInitialized(object sender, EventArgs e)
        {
            IntPtr hWnd = new WindowInteropHelper(this).Handle;
            SetWindowPos(hWnd, HWND_BOTTOM, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }

        private void Window_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            SaveTasks();
            base.OnClosing(e);
        }
    }
}