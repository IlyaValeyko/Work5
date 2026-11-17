using System.Windows;
using woofapp1.ViewModel;

namespace woofapp1.Services
{
    public class DialogService : IDialogService
    {
        public string? ShowInputDialog(string title, string prompt)
        {
            var result = Microsoft.VisualBasic.Interaction.InputBox(prompt, title, "");
            return string.IsNullOrWhiteSpace(result) ? null : result;
        }

        public void ShowMessage(string message, string title = "Сообщение", MessageKind kind = MessageKind.Information)
        {
            var image = kind switch
            {
                MessageKind.Error => MessageBoxImage.Error,
                MessageKind.Warning => MessageBoxImage.Warning,
                _ => MessageBoxImage.Information
            };
            MessageBox.Show(message, title, MessageBoxButton.OK, image);
        }
    }
}