using ToDoList1.Models;

namespace ToDoList1;

public partial class MainPage : ContentPage
{
    private readonly DB db = new();

    public MainPage()
    {
        InitializeComponent();
        LoadData();
    }

    private async void LoadData()
    {
        await db.LoadAllAsync();
        var projects = await db.GetProjectsAsync();
        ProjectsList.ItemsSource = projects;
    }

    private async void AddProject_Clicked(object sender, EventArgs e)
    {
        // Создаём новый проект с ID
        var newProject = new Project
        {
            Id = await db.GetNextProjectIdAsync(),
            Name = "",
            Description = ""
        };
        await Navigation.PushAsync(new ProjectEditPage(newProject, isCreateMode: true));
    }

    private async void OpenProject_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var project = (Project)button.CommandParameter;
        await Navigation.PushAsync(new ProjectDetailsPage(project.Id)); // передаём только ID
    }

    private async void EditProject_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var project = (Project)button.CommandParameter;

        var projectToEdit = await db.GetProjectByIdAsync(project.Id);
        if (projectToEdit == null)
        {
            await DisplayAlert("Ошибка", "Проект не найден", "OK");
            return;
        }

        var clone = projectToEdit.Clone();
        await Navigation.PushAsync(new ProjectEditPage(clone, isCreateMode: false));
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();
    }

    private async void DeleteProject_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var project = (Project)button.CommandParameter;

        bool confirm = await DisplayAlert("Удаление", $"Удалить проект '{project.Name}'?", "Да", "Нет");
        if (!confirm) return;

        try
        {
            await db.DeleteProjectAsync(project.Id);
            LoadData();
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }
}