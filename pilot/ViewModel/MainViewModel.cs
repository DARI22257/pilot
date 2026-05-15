using pilot.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace pilot.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly StorageServices _storage;

        public ObservableCollection<Project> Projects { get; } = new();
        public ObservableCollection<TaskItem> Tasks { get; } = new();

        private Project? _selectedProject;
        public Project? SelectedProject
        {
            get => _selectedProject;
            set
            {
                if (Set(ref _selectedProject, value))
                {
                    RefreshTasks();
                }
            }
        }

        private TaskItem? _selectedTask;
        public TaskItem? SelectedTask
        {
            get => _selectedTask;
            set => Set(ref _selectedTask, value);
        }

        private string _newProjectName = "";
        public string NewProjectName
        {
            get => _newProjectName;
            set => Set(ref _newProjectName, value);
        }

        private string _newTaskTitle = "";
        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set => Set(ref _newTaskTitle, value);
        }

        private string _employee = "";
        public string Employee
        {
            get => _employee;
            set => Set(ref _employee, value);
        }

        private string _priority = "Средний";
        public string Priority
        {
            get => _priority;
            set => Set(ref _priority, value);
        }

        private DateTime _deadline = DateTime.Now.AddDays(3);
        public DateTime Deadline
        {
            get => _deadline;
            set => Set(ref _deadline, value);
        }

        public int TotalProjects => Projects.Count;
        public int TotalTasks => Tasks.Count;

        public int DoneTasks =>
            Tasks.Count(x => x.Status == WorkStatus.Done);

        public int OverdueTasks =>
            Tasks.Count(x => x.IsOverdue);

        public RelayCommand AddProjectCommand { get; }
        public RelayCommand DeleteProjectCommand { get; }
        public RelayCommand AddTaskCommand { get; }
        public RelayCommand DeleteTaskCommand { get; }
        public RelayCommand NextStatusCommand { get; }

        public MainViewModel()
        {
            _storage = new StorageServices("projects.json");

            var loadedProjects = _storage.Load();

            foreach (var project in loadedProjects)
            {
                Projects.Add(project);
            }

            AddProjectCommand = new RelayCommand(_ => AddProject());
            DeleteProjectCommand = new RelayCommand(_ => DeleteProject());
            AddTaskCommand = new RelayCommand(_ => AddTask());
            DeleteTaskCommand = new RelayCommand(_ => DeleteTask());
            NextStatusCommand = new RelayCommand(_ => NextStatus());

            if (Projects.Count > 0)
            {
                SelectedProject = Projects[0];
            }

            NotifyStatistics();
        }

        private void AddProject()
        {
            if (string.IsNullOrWhiteSpace(NewProjectName))
                return;

            var project = new Project
            {
                Name = NewProjectName,
                Description = "Новый проект",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30)
            };

            Projects.Add(project);
            SelectedProject = project;

            NewProjectName = "";

            Save();
            NotifyStatistics();
        }

        private void DeleteProject()
        {
            if (SelectedProject == null)
                return;

            Projects.Remove(SelectedProject);

            SelectedProject = Projects.FirstOrDefault();

            RefreshTasks();

            Save();
            NotifyStatistics();
        }

        private void AddTask()
        {
            if (SelectedProject == null)
                return;

            if (string.IsNullOrWhiteSpace(NewTaskTitle))
                return;

            var task = new TaskItem
            {
                Title = NewTaskTitle,
                Description = "Описание задачи",
                Employee = Employee,
                Priority = Priority,
                Deadline = Deadline,
                Status = WorkStatus.ToDo
            };

            SelectedProject.Tasks.Add(task);

            RefreshTasks();

            NewTaskTitle = "";
            Employee = "";
            Priority = "Средний";
            Deadline = DateTime.Now.AddDays(3);

            Save();
            NotifyStatistics();
        }

        private void DeleteTask()
        {
            if (SelectedProject == null || SelectedTask == null)
                return;

            SelectedProject.Tasks.Remove(SelectedTask);

            SelectedTask = null;

            RefreshTasks();

            Save();
            NotifyStatistics();
        }

        private void NextStatus()
        {
            if (SelectedTask == null)
                return;

            SelectedTask.Status = SelectedTask.Status switch
            {
                WorkStatus.ToDo => WorkStatus.InProgress,
                WorkStatus.InProgress => WorkStatus.Done,
                WorkStatus.Done => WorkStatus.ToDo,
                _ => WorkStatus.ToDo
            };

            RefreshTasks();

            Save();
            NotifyStatistics();
        }

        private void RefreshTasks()
        {
            Tasks.Clear();

            if (SelectedProject == null)
                return;

            foreach (var task in SelectedProject.Tasks)
            {
                Tasks.Add(task);
            }

            NotifyStatistics();
        }

        private void Save()
        {
            _storage.Save(Projects.ToList());
        }

        private void NotifyStatistics()
        {
            OnPropertyChanged(nameof(TotalProjects));
            OnPropertyChanged(nameof(TotalTasks));
            OnPropertyChanged(nameof(DoneTasks));
            OnPropertyChanged(nameof(OverdueTasks));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        protected bool Set<T>(
            ref T field,
            T value,
            [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;

            OnPropertyChanged(propertyName);

            return true;
        }
    }
}