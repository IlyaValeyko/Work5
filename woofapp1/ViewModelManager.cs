using Shared.Interfaces;
using woofapp1.ViewModel;

namespace woofapp1.Services
{
    public class ViewModelManager
    {
        private readonly IModel _model;
        private readonly IDialogService _dialogService;
        private readonly IApplicationController _appController;

        public ViewModelManager(IModel model, IDialogService dialogService, IApplicationController appController)
        {
            _model = model;
            _dialogService = dialogService;
            _appController = appController;
        }

        public MainWindowViewModel CreateMainViewModel()
        {
            return new MainWindowViewModel(_model, _dialogService, _appController);
        }
    }
}