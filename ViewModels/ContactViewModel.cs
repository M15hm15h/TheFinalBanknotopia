using BanknotopiaFirebase.Models;
using System.Windows.Input;

namespace BanknotopiaFirebase.ViewModels
{
    public class ContactViewModel : ViewModelBase
    {
        private readonly User _owner;

        public string FullName => $"{_owner.FirstName} {_owner.LastName}";
        public string Initials => $"{_owner.FirstName?[0]}{_owner.LastName?[0]}".ToUpper();
        public string Mobile => _owner.UserMobile ?? "Not set";

        public ICommand CallCommand { get; }

        public ContactViewModel(User owner)
        {
            _owner = owner;
            CallCommand = new Command(() =>
            {
                if (!string.IsNullOrEmpty(_owner.UserMobile))
                    Launcher.Default.OpenAsync(new Uri($"tel:{_owner.UserMobile}"));
            });
        }
    }
}