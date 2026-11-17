namespace woofapp1.ViewModel
{
    public enum MessageKind { Information, Warning, Error }

    public interface IDialogService
    {
        string? ShowInputDialog(string title, string prompt);
        void ShowMessage(string message, string title = "Сообщение", MessageKind kind = MessageKind.Information);
    }
}