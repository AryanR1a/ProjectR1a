using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ProjectR1a
{
    public class TaskItem : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string title = string.Empty;
        private string description = string.Empty;
        private bool isCompleted;
        private DateTime updatedAt = DateTime.Now;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string Title
        {
            get => title;
            set
            {
                if (title != value)
                {
                    title = value ?? string.Empty; 
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DisplayString)); 
                }
            }
        }

        public string Description
        {
            get => description;
            set
            {
                if (description != value)
                {
                    description = value ?? string.Empty; 
                    OnPropertyChanged();
                }
            }
        }

        public bool IsCompleted
        {
            get => isCompleted;
            set
            {
                if (isCompleted != value)
                {
                    isCompleted = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DisplayString));
                }
            }
        }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt
        {
            get => updatedAt;
            set
            {
                if (updatedAt != value)
                {
                    updatedAt = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DisplayString)); 
                }
            }
        }

        public string DisplayString
        {
            get
            {
                return $"{Title} (Update at: {UpdatedAt:dd.MM.yyyy HH:mm})";
            }
        }

        public override string ToString()
        {
            return DisplayString;
        }
    }
}