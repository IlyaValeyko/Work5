using ConsoleApp;
using woofapp1.Services;
using DataAccessLayer;
using woofapp1.Services;
using laba1.BusinessLogic;
using logic.IoC;
using logic.Logic;
using model.Entities;
using Ninject;
using Presenter;
using Shared.Interfaces;
using System;
using System.Windows.Forms;
using winforms;
using woofapp1;
using woofapp1.Services;
using woofapp1.ViewModel;

namespace StartMain
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Console.WriteLine("Выберите режим запуска:");
            Console.WriteLine("1. Графический интерфейс (WinForms)");
            Console.WriteLine("2. Консольный интерфейс");
            Console.WriteLine("3. WPF (MVVM)");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();
            string connString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=UniversityDB;Integrated Security=True";

            IKernel kernel = new StandardKernel(new SimpleConfigModule(connString));
            IModel model = kernel.Get<IModel>();

            if (choice == "1")
            {
                IView view = new formandq();
                var presenter = new AbsolutePresenter(view, model);
                Application.Run((Form)view);
            }
            else if (choice == "2")
            {
                var view = new ConsoleView();
                var presenter = new AbsolutePresenter(view, model);
                view.Start();
            }
            else if (choice == "3")
            {
                IDialogService dialogService = new DialogService();
                IApplicationController appController = new ApplicationController();

                ViewModelManager vmManager = new ViewModelManager(model, dialogService, appController);
                MainWindowViewModel mainViewModel = vmManager.CreateMainViewModel();

                var wpfApp = new woofapp1.App();
                var mainWindow = new woofapp1.MainWindow();
                mainWindow.DataContext = mainViewModel;
                wpfApp.Run(mainWindow);
            }
            else
            {
                Console.WriteLine("Неверный выбор. Программа завершена.");
            }
        }
    }
}