namespace CXMF61.Interfaces;

public interface IUserInterface
{
    string ReadText(string prompt);

    int ReadNumber(string prompt);

    void ShowMessage(string message);

    void ShowError(string errorMessage);
}
