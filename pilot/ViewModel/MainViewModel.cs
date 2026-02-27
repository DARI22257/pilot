using pilot.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace pilot.ViewModel
{

        public class MainViewModel : INotifyPropertyChanged
        {
            private readonly StorageServices _storage;

            public ObservableCollection<Project> Projects { get; } = new();

            private Project? _selectedProject;
            public Project? SelectedProject
            {
                get => _selectedProject;
                set
                {
                    if (Set(ref _selectedProject, value))
                    {
                        RefreshTasks();
                        AddTaskCommand.RaiseCanExecuteChanged();
                        DeleteProjectCommand.RaiseCanExecuteChanged();
                    }
                }
            }

            public ObservableCollection<TaskItem> Tasks { get; } = new();

            private TaskItem? _selectedTask;
            public TaskItem? SelectedTask
            {
                get => _selectedTask;
                set
                {
                    if (Set(ref _selectedTask, value))
                    {
                        DeleteTaskCommand.RaiseCanExecuteChanged();
                        NextStatusCommand.RaiseCanExecuteChanged();
                    }
                }
            }

            private string _newProjectName = "";
            public string NewProjectName
            {
                get => _newProjectName;
                set
                {
                    if (Set(ref _newProjectName, value))
                        AddProjectCommand.RaiseCanExecuteChanged();
                }
            }

            private string _newTaskTitle = "";
            public string NewTaskTitle
            {
                get => _newTaskTitle;
                set
                {
                    if (Set(ref _newTaskTitle, value))
                        AddTaskCommand.RaiseCanExecuteChanged();
                }
            }

            public RelayCommand AddProjectCommand { get; }
            public RelayCommand DeleteProjectCommand { get; }
            public RelayCommand AddTaskCommand { get; }
            public RelayCommand DeleteTaskCommand { get; }
            public RelayCommand NextStatusCommand { get; }

            public MainViewModel()
            {
                _storage = new StorageServices("projects.json");

                var loaded = _storage.Load();
                foreach (var p in loaded)
                    Projects.Add(p);

                RefreshTasks();

                AddProjectCommand = new RelayCommand(_ => AddProject(),
                    _ => !string.IsNullOrWhiteSpace(NewProjectName));

                DeleteProjectCommand = new RelayCommand(_ => DeleteProject(),
                    _ => SelectedProject != null);

                AddTaskCommand = new RelayCommand(_ => AddTask(),
                    _ => SelectedProject != null && !string.IsNullOrWhiteSpace(NewTaskTitle));

                DeleteTaskCommand = new RelayCommand(_ => DeleteTask(),
                    _ => SelectedProject != null && SelectedTask != null);

            NextStatusCommand = new RelayCommand(_ => NextStatus(),
                _ => SelectedTask != null);
        }

            private void AddProject()
            {
                var p = new Project { Name = NewProjectName.Trim() };
                Projects.Add(p);
                NewProjectName = "";
                Save();
            }

            private void DeleteProject()
            {
                if (SelectedProject == null) return;

                var toRemove = SelectedProject;
                Projects.Remove(toRemove);
                SelectedProject = null;
                Tasks.Clear();

                Save();
            }

            private void AddTask()
            {
                if (SelectedProject == null) return;

                var t = new TaskItem { Title = NewTaskTitle.Trim(), Status = WorkStatus.ToDo };
                SelectedProject.Tasks.Add(t);

                NewTaskTitle = "";
                RefreshTasks();
                Save();
            }

            private void DeleteTask()
            {
                if (SelectedProject == null || SelectedTask == null) return;

                SelectedProject.Tasks.Remove(SelectedTask);
                SelectedTask = null;

                RefreshTasks();
                Save();
            }

        private void NextStatus()
        {
            if (SelectedTask == null) return;

            SelectedTask.Status = SelectedTask.Status switch
            {
                WorkStatus.ToDo => WorkStatus.InProgress,
                WorkStatus.InProgress => WorkStatus.Done,
                _ => WorkStatus.ToDo
            };

            // обновить список, чтобы UI перерисовал строку (самый простой способ)
            RefreshTasks();
            Save();
        }

        private void RefreshTasks()
            {
                Tasks.Clear();
                if (SelectedProject == null) return;

                foreach (var t in SelectedProject.Tasks)
                    Tasks.Add(t);
            }

            private void Save()
            {
                _storage.Save(Projects.ToList());
            }

            public event PropertyChangedEventHandler? PropertyChanged;
            private bool Set<T>(ref T field, T value, [CallerMemberName] string? prop = null)
            {
                if (Equals(field, value)) return false;
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
                return true;
            }
        }
}
