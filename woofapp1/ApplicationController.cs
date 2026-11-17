using System.Windows;
using woofapp1.ViewModel;

namespace woofapp1.Services
{
    public class ApplicationController : IApplicationController
    {
        public void Shutdown() => Application.Current.Shutdown();
    }
}