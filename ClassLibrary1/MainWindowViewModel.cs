using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Shared.DTO;
using Shared.Interfaces;
using Shared.EventArguments;


namespace woofapp1.ViewModel
{
    public class MainWindowViewModel : BaseViewModel
    {
        private readonly IModel _model;
        private readonly IDialogService _dialogService;
        private readonly IApplicationController _appController;

        public ObservableCollection<SushnostWPFDTO> Items { get; }

        private double _stability;
        public double Stability
        {
            get => _stability;
            set { _stability = value; OnPropertyChanged(); }
        }

        private SushnostWPFDTO? _selectedItem;
        public SushnostWPFDTO? SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand UpdateRequestCommand { get; }
        public ICommand AddCommand { get; }
        public RelayCommand<SushnostWPFDTO> DeleteCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand RiftCommand { get; }
        public ICommand StabilizeCommand { get; }
        public ICommand GuideCommand { get; }
        public ICommand ExitCommand { get; }

        public MainWindowViewModel(IModel model, IDialogService dialogService, IApplicationController appController)
        {
            _model = model;
            _dialogService = dialogService;
            _appController = appController;

            Items = new ObservableCollection<SushnostWPFDTO>();

            _model.DataLoaded += OnDataLoaded;
            _model.MessageShown += OnMessageShown;

            
            UpdateRequestCommand = new RelayCommand(LoadData);
            AddCommand = new RelayCommand(AddItem);
            DeleteCommand = new RelayCommand<SushnostWPFDTO>(DeleteItem, CanDeleteItem);
            EditCommand = new RelayCommand(EditItem, CanEditItem);
            RiftCommand = new RelayCommand(ApplyRift);
            StabilizeCommand = new RelayCommand(ApplyStabilize);
            GuideCommand = new RelayCommand(ShowGuide);
            ExitCommand = new RelayCommand(ExitApplication);

            _model.LoadData();
        }

        private void LoadData()
        {
            _model.LoadData();
        }

        private void AddItem()
        {
           
            string? name = _dialogService.ShowInputDialog("Добавление", "Введите имя сущности:");
            if (name != null)
            {
                _model.Add(name);
            }
        }

        private void DeleteItem(SushnostWPFDTO? item)
        {
            if (item != null)
            {
                _model.Delete(item.Id);
            }
        }

        private bool CanDeleteItem(SushnostWPFDTO? item)
        {
            return item != null;
        }

        private void EditItem()
        {
            if (SelectedItem != null)
            {
                string? newName = _dialogService.ShowInputDialog("Изменение", "Введите новое имя:");
                if (newName != null)
                {
                    _model.Edit(SelectedItem.Id, newName);
                }
            }
        }

        private bool CanEditItem()
        {
            return SelectedItem != null;
        }

        private void ApplyRift()
        {
            _model.Rift();
        }

        private void ApplyStabilize()
        {
            _model.Stabilize();
        }

        private void ShowGuide()
        {
          
            string guideText =
                "1. Кнопка 'Добавить' позволяет задать имя сущности и добавить её в список.\n" +
                "2. Кнопка 'Удалить' позволяет удалить сущность по введённому Id.\n" +
                "3. Кнопка 'Изменить' позволяет изменить имя сущности по введённому Id.\n" +
                "4. Кнопка 'Обновить' декорационная.\n" +
                "5. 'Разлом' - проверка сущностей на удачу, есть шанс умереть или пройти в следующее поколение и стать сильнее.\n" +
                "6. 'Стабилизация' уменьшает нестабильность, убивающую сущности.\n" +
                "7. Кнопка 'Выход' закрывает программу.";

            _dialogService.ShowMessage(guideText, "Гайд");
        }

        private void ExitApplication()
        {
            _appController.Shutdown();
        }

        private void OnDataLoaded(object? sender, DataTransferEventArgs e)
        {
            UpdateItems(e);
        }

        private void UpdateItems(DataTransferEventArgs e)
        {
            Items.Clear();
            foreach (var dto in e.Data)
            {
                var item = new SushnostWPFDTO
                {
                    Id = dto.Id,
                    Name = dto.Name,
                    Transcendence = dto.Transcendence,
                    Age = dto.Age
                };
                Items.Add(item);
            }
            Stability = e.Stability;
        }

        private void OnMessageShown(object? sender, ShowMessageEventArgs e)
        {
            var kind = e.IsError ? MessageKind.Error : MessageKind.Information;
            var title = e.IsError ? "Ошибка" : "Сообщение";

            _dialogService.ShowMessage(e.Message, title, kind);
        }
    }
}