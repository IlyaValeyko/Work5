using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared.DTO
{
    
    public class SushnostWPFDTO : INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private int _transcendence;
        private int _age;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public int Transcendence
        {
            get => _transcendence;
            set { _transcendence = value; OnPropertyChanged(); }
        }

        public int Age
        {
            get => _age;
            set { _age = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}