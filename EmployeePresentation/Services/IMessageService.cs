namespace EmployeePresentation.Services
{
    public interface IMessageService
    {
        void ShowSuccessMessage(string message);
        void ShowErrorMessage(string message);
        void MemberAlreadyBookedMessage(string message);
        void MemberNotBookedMessage(string message);
    }
}
