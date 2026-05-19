using CarApp.Core.Repositories;
using CarApp.Wpf.ViewModels;
using System.Configuration;
using System.Data;
using System.Windows;
using CarApp.Wpf.Views;

namespace CarApp.Wpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ICarRepository repository = new InMemoryCarRepository();
            var viewModel = new CarViewModel(repository);
            var view = new CarView();
            view.DataContext = viewModel;
            view.Show();
        }

    }

}
