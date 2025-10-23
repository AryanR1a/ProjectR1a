using Microsoft.VisualBasic;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using ProjectR1a; 

namespace ProjectR1a
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<TaskItem> Tasks { get; set; }
        private readonly TaskStorage storage; 

        public MainWindow()
        {
            InitializeComponent();

            storage = new TaskStorage("tasks.json");
            Tasks = new ObservableCollection<TaskItem>(storage.Load());

            Tasklist.ItemsSource = Tasks;

        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            var task = new TaskItem
            {
                Title = "New Task",
                Description = "No description",
                IsCompleted = false,
            };

            Tasks.Add(task);
            SaveTasks();
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (Tasklist.SelectedItem is TaskItem selectedTask)
            {
                Tasks.Remove(selectedTask);
                ClearDetails(); 
                SaveTasks();
            }
        }

        private void CompleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (Tasklist.SelectedItem is TaskItem selectedTask)
            {
                selectedTask.IsCompleted = true;
                selectedTask.UpdatedAt = DateTime.Now;
                SaveTasks();
            }
        }

        private void EditTask_Click(object sender, RoutedEventArgs e)
        {
            if (Tasklist.SelectedItem is TaskItem selectedTask)
            {
                var inputTitle = Microsoft.VisualBasic.Interaction.InputBox(
                    "Edit Task Title:", "Edit Task", selectedTask.Title);
                if (!string.IsNullOrWhiteSpace(inputTitle))
                    selectedTask.Title = inputTitle; 

                var inputDescription = Microsoft.VisualBasic.Interaction.InputBox(
                    "Edit Task Description:", "Edit Task", selectedTask.Description);
                if (!string.IsNullOrWhiteSpace(inputDescription))
                    selectedTask.Description = inputDescription; 

                selectedTask.UpdatedAt = DateTime.Now; 

                SaveTasks();
            }
        }

        private void Tasklist_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Tasklist.SelectedItem == null)
                ClearDetails();
        }

        private void ClearDetails()
        {
            TaskTitle.Text = "Title";
            TaskDescription.Text = "Description";
            TaskStatus.Text = "Status";
            TaskCreatedAt.Text = "Created at";
            TaskUpdatedAt.Text = "Updated at";
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            SaveTasks(); 
        }

        private void SaveTasks()
        {
            storage.Save(new List<TaskItem>(Tasks));
        }
    }
}