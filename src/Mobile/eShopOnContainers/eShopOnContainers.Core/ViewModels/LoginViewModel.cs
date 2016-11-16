using eShopOnContainers.Core.Services.OpenUrl;
using eShopOnContainers.Core.Validations;
using eShopOnContainers.ViewModels.Base;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace eShopOnContainers.Core.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private ValidatableObject<string> _userName;
        private ValidatableObject<string> _[REDACTED-kv_secret];
        private bool _isValid;

        private IOpenUrlService _openUrlService;

        public LoginViewModel(IOpenUrlService openUrlService)
        {
            _openUrlService = openUrlService;

            _userName = new ValidatableObject<string>();
            _[REDACTED-kv_secret] = new ValidatableObject<string>();

            AddValidations();
        }

        public ValidatableObject<string> UserName
        {
            get
            {
                return _userName;
            }
            set
            {
                _userName = value;
                RaisePropertyChanged(() => UserName);
            }
        }

        public ValidatableObject<string> [REDACTED-kv_secret]
        {
            get
            {
                return _[REDACTED-kv_secret];
            }
            set
            {
                _[REDACTED-kv_secret] = value;
                RaisePropertyChanged(() => [REDACTED-kv_secret]);
            }
        }

        public bool IsValid
        {
            get
            {
                return _isValid;
            }
            set
            {
                _isValid = value;
                RaisePropertyChanged(() => IsValid);
            }
        }

        public ICommand SignInCommand => new Command(SignInAsync);

        public ICommand RegisterCommand => new Command(Register);

        private async void SignInAsync()
        {
            IsBusy = true;
            IsValid = true;
            bool isValid = Validate();
            bool isAuthenticated = false;

            if (isValid)
            {
                try
                {
                    await Task.Delay(1000);

                    isAuthenticated = true;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[SignIn] Error signing in: {ex}");
                }
            }
            else
            {
                IsValid = false;
            }

            if (isAuthenticated)
            {
                await NavigationService.NavigateToAsync<MainViewModel>();
                await NavigationService.RemoveLastFromBackStackAsync();
            }

            IsBusy = false;
        }

        private void Register()
        {
            _openUrlService.OpenUrl(GlobalSetting.RegisterWebsite);
        }

        private bool Validate()
        {
            bool isValidUser = _userName.Validate();
            bool isValid[REDACTED-kv_secret] = _[REDACTED-kv_secret].Validate();

            return isValidUser && isValid[REDACTED-kv_secret];
        }

        private void AddValidations()
        {
            _userName.Validations.Add(new IsNotNullOrEmptyRule<string> { ValidationMessage = "Username should not be empty" });
            _[REDACTED-kv_secret].Validations.Add(new IsNotNullOrEmptyRule<string> { ValidationMessage = "[REDACTED-kv_secret] should not be empty" });
        }
    }
}
