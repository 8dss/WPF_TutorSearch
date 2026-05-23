using System.Windows;
using System.Windows.Threading;
using WPF_TutorSearch.Models;
using WPF_TutorSearch.DataAccess;

namespace WPF_TutorSearch;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
       
        base.OnStartup(e);
        Log("DB init start");
        Log("CS = " + DatabaseInitializer.GetConnectionString()); 
        SetupCrashLogging();
        Log("OnStartup begin");

        try
        {
            Log("DB init start");
            await DatabaseInitializer.ApplyMigrationsAsync();
            Log("DB migrations ok");
        }
        catch (Exception ex)
        {
            Log("DB init error: " + ex);
            MessageBox.Show(
                "Не удалось инициализировать базу данных.\n\n" + ex.Message,
                "База данных",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        string cursorPath = System.IO.Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Assets", "cursor.cur");
        if (System.IO.File.Exists(cursorPath))
        {
            var cursor = new System.Windows.Input.Cursor(cursorPath);
            System.Windows.Input.Mouse.OverrideCursor = cursor;
        }

        Log("Show LoginWindow");
        var login = new Views.LoginWindow();
        if (login.ShowDialog() == true)
        {
            Log("Login ok, role=" + login.SelectedRole);
            string? userEmail = login.LoggedClient?.Email ?? login.LoggedTutor?.Email;
            if (login.SelectedRole == "Tutor")
            {
                var tutorMain = new Views.TutorDashboardWindow(userEmail ?? "");
                tutorMain.Show();
                Log("TutorDashboardWindow shown");
            }
            else
            {
                var main = new MainWindow(login.SelectedRole, userEmail, login.LoggedClient);
                main.Show();
                Log("MainWindow shown");
            }
        }
        else
        {
            Log("Login cancelled, shutdown");
            Shutdown();
        }
    }

    private void SetupCrashLogging()
    {
        DispatcherUnhandledException += (_, args) =>
        {
            Log("DispatcherUnhandledException: " + args.Exception);
            MessageBox.Show(args.Exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            Log("UnhandledException: " + args.ExceptionObject);
        };

        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            Log("UnobservedTaskException: " + args.Exception);
            args.SetObserved();
        };
    }

    private static void Log(string text)
    {
        try
        {
            string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "startup.log");
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {text}";
            System.IO.File.AppendAllText(path, line + Environment.NewLine);
        }
        catch
        {
            
        }
    }
}