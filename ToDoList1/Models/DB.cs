using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using ToDoList1.Models;

namespace ToDoList1.Models
{
    public class DB
    {
        private List<Project> projects = new();
        private List<Tasks> tasks = new();

        // Загрузка всех данных один раз при старте
        public async Task LoadAllAsync()
        {
            await LoadProjectsAsync();
            await LoadTasksAsync();
        }

        // === PROJECTS ===

        public async Task LoadProjectsAsync()
        {
            string projectFile = Path.Combine(FileSystem.AppDataDirectory, "projects.json");
            if (File.Exists(projectFile))
            {
                string json = await File.ReadAllTextAsync(projectFile);
                var loadedProjects = JsonSerializer.Deserialize<List<Project>>(json) ?? new List<Project>();
                projects = loadedProjects;
            }
            else
            {
                projects = new List<Project>();
            }
        }

        public async Task SaveProjectsAsync()
        {
            string projectFile = Path.Combine(FileSystem.AppDataDirectory, "projects.json");
            string projectsJson = JsonSerializer.Serialize(projects, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(projectFile, projectsJson);
        }

        public async Task<List<Project>> GetProjectsAsync()
        {
            return projects.ToList(); // безопасная копия
        }

        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            return projects.FirstOrDefault(p => p.Id == id);
        }

        public async Task AddProjectsAsync(Project project)
        {
            projects.Add(project);
            await SaveProjectsAsync();
        }

        public async Task UpdateProjectAsync(Project updatedProject)
        {
            var index = projects.FindIndex(p => p.Id == updatedProject.Id);
            if (index == -1)
                throw new ArgumentException("Проект не найден");

            projects[index] = updatedProject;
            await SaveProjectsAsync();
        }

        public async Task DeleteProjectAsync(int projectId)
        {
            // Проверяем наличие задач — можно вынести в отдельный метод
            var hasTasks = tasks.Any(t => t.ProjectId == projectId);
            if (hasTasks)
            {
                // Лучше выбрасывать исключение или возвращать результат, а не вызывать UI из DB
                throw new InvalidOperationException("Невозможно удалить проект: у него есть задачи.");
            }

            projects.RemoveAll(p => p.Id == projectId);
            await SaveProjectsAsync();
        }

        public async Task<int> GetNextProjectIdAsync()
        {
            return projects.Count > 0 ? projects.Max(p => p.Id) + 1 : 1;
        }

        // === TASKS ===

        public async Task LoadTasksAsync()
        {
            string taskFile = Path.Combine(FileSystem.AppDataDirectory, "tasks.json");
            if (File.Exists(taskFile))
            {
                string json = await File.ReadAllTextAsync(taskFile);
                var loadedTasks = JsonSerializer.Deserialize<List<Tasks>>(json) ?? new List<Tasks>();
                tasks = loadedTasks;
            }
            else
            {
                tasks = new List<Tasks>();
            }
        }

        public async Task SaveTasksAsync()
        {
            string taskFile = Path.Combine(FileSystem.AppDataDirectory, "tasks.json");
            string tasksJson = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(taskFile, tasksJson);
        }

        public async Task<ObservableCollection<Tasks>> GetTasksAsync(int projectId)
        {
            var projectTasks = tasks.Where(t => t.ProjectId == projectId).ToList();
            return new ObservableCollection<Tasks>(projectTasks);
        }

        public async Task<Tasks?> GetTaskByIdAsync(int id)
        {
            return tasks.FirstOrDefault(t => t.Id == id);
        }

        public async Task AddTaskAsync(Tasks task)
        {
            tasks.Add(task);
            await SaveTasksAsync();
        }

        public async Task UpdateTaskAsync(Tasks updatedTask)
        {
            var index = tasks.FindIndex(t => t.Id == updatedTask.Id);
            if (index == -1)
                throw new ArgumentException("Задача не найдена");

            tasks[index] = updatedTask;
            await SaveTasksAsync();
        }

        public async Task DeleteTaskAsync(int taskId)
        {
            tasks.RemoveAll(t => t.Id == taskId);
            await SaveTasksAsync();
        }

        public async Task<int> GetNextTaskIdAsync()
        {
            return tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
        }
    }
}