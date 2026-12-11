using cc105_pose_proj.Models;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.UserControls.Interfaces;
using cc105_pose_proj.Util;

namespace cc105_pose_proj.Presenters
{
    public class ProfileSettingViewPresenter
    {
        private readonly IProfileSettingView _view;
        private readonly IBusinessService _businessService;
        private readonly IDialogService _dialogService;
        private readonly IUserService _userService;
        private readonly User? _user;
        private bool IsCreate => _user is null;
        private string? _selectedImagePath;

        public ProfileSettingViewPresenter(
            IProfileSettingView view, 
            IBusinessService businessService,
            IDialogService dialogService,
            IUserService userService,
            User? user = null)
        {
            _view = view;
            _businessService = businessService;
            _dialogService = dialogService;
            _userService = userService;
            _user = user;
            _selectedImagePath = null;

            _view.BackRequest += BackRequest;
            _view.SaveRequest += SaveRequest;
            _view.ImageSelectRequest += ImageSelectRequest;
            _view.ToggleShowPasswordRequest += ToggleShowPasswordRequest;
            _view.EditPasswordRequest += EditPasswordRequest;
            _view.AdminToggleRequest += AdminToggleRequest;

            LoadData();
        }

        private void LoadData()
        {
            var currentUser = Session.CurrentUser;

            _view.SelectedImage = LoadProfileImage();

            _view.BusinessName = _user?.Business?.Name ?? string.Empty;
            _view.BusinessRowVisible = _user is null || !_user.IsAdmin;
            _view.Username = _user?.Username ?? string.Empty;

            _view.PasswordControlEnabled = _user == null;
            _view.EditPasswordButtonVisible = _user != null;
            _view.IsAdmin = _user?.IsAdmin ?? false;
            _view.AdminControlVisible = IsCreate;
            _view.PasswordChar = '●';
        }

        private Image? LoadProfileImage()
        {
            if (_user is null || string.IsNullOrWhiteSpace(_user.Image)) return null;

            string path = Path.Combine(AppPaths.ResourceDir, _user.Image);
            return ImgUtil.TryLoadImage(path);
        }

        private bool HasUnsavedChanges() =>
            _view.Username.Trim() != (_user?.Username ?? string.Empty)
            || _view.BusinessName.Trim() != (_user?.Business?.Name ?? string.Empty)
            || _view.IsAdmin != (_user?.IsAdmin ?? false)
            || _selectedImagePath != null
            || !string.IsNullOrEmpty(_view.Password);

        private void ImageSelectRequest(object? sender, EventArgs e)
        {
            string? imgPath = ImgUtil.SelectImage();
            if (imgPath == null) return;

            var preview = ImgUtil.TryLoadImage(imgPath);
            if (preview == null)
            {
                _dialogService.ShowError("Selected file is not a valid image.", "Invalid Image");
                return;
            }

            _selectedImagePath = imgPath;
            _view.SelectedImage = preview;
        }

        private void ToggleShowPasswordRequest(object? sender, EventArgs e)
        {
            _view.PasswordChar = _view.IsPasswordShown ? '\0' : '●';
        }

        private void AdminToggleRequest(object? sender, EventArgs e)
        {
            if (IsCreate)
                _view.BusinessRowVisible = !_view.IsAdmin;
        }

        private void BackRequest(object? sender, EventArgs e)
        {
            if (!HasUnsavedChanges()
                || _dialogService.Confirm("Close this window? Unsaved changes will be lost!", "Exit"))
            {
                _view.Close(DialogResult.Cancel);
            }
        }

        private void EditPasswordRequest(object? sender, EventArgs e)
        {
            if (_user == null) return;
            _view.OpenEditPasswordDialog(_user);
        }

        private void SaveRequest(object? sender, EventArgs e)
        {
            string username = _view.Username.Trim();
            string password = _view.Password.Trim();
            string businessName = _view.BusinessName.Trim();

            bool isAdmin = IsCreate && _view.IsAdmin;
            bool showBusiness = !isAdmin && (IsCreate || !_user!.IsAdmin);

            if (string.IsNullOrEmpty(username))
            {
                _dialogService.ShowWarning("Username cannot be blank!", "Save");
                return;
            }

            if (_userService.UsernameExists(username, _user?.Id))
            {
                _dialogService.ShowWarning("Username already exists!", "Save");
                return;
            }

            if (showBusiness && string.IsNullOrWhiteSpace(businessName))
            {
                _dialogService.ShowWarning("Business cannot be blank!", "Save");
                return;
            }

            if (showBusiness && _businessService.BusinessNameExists(businessName, _user?.Business?.Id))
            {
                _dialogService.ShowWarning("Business name already exists!", "Save");
                return;
            }

            if (IsCreate && string.IsNullOrEmpty(password))
            {
                _dialogService.ShowWarning("Password cannot be blank!", "Save");
                return;
            }

            if (IsCreate && password.Length < 8)
            {
                _dialogService.ShowWarning("Password must be at least 8 characters!", "Save");
                return;
            }

            if (IsCreate && string.IsNullOrEmpty(_selectedImagePath))
            {
                _dialogService.ShowWarning("Please select a profile image!", "Save");
                return;
            }

            if (!IsCreate && !HasUnsavedChanges()) { _view.Close(DialogResult.Cancel); return; }

            bool success;

            if (IsCreate)
            {
                Business? newBusiness = null;
                if (!isAdmin)
                {
                    newBusiness = new Business { Name = businessName };
                    if (!_businessService.CreateBusiness(newBusiness))
                    {
                        _dialogService.ShowError("Failed to create business. Please try again.", "Save");
                        return;
                    }
                }

                var newUser = new User
                {
                    Username = username,
                    IsAdmin = isAdmin,
                    Business = newBusiness
                };

                success = _userService.CreateUser(newUser, password, _selectedImagePath!);

                if (!success && newBusiness != null)
                    _businessService.DeleteBusiness(newBusiness.Id);
            }
            else
            {
                Business? businessForUser = _user!.Business;

                if (showBusiness && businessForUser == null)
                {
                    businessForUser = new Business { Name = businessName };
                    if (!_businessService.CreateBusiness(businessForUser))
                    {
                        _dialogService.ShowError("Failed to create business. Please try again.", "Save");
                        return;
                    }
                }
                else if (showBusiness && businessName != businessForUser!.Name)
                {
                    businessForUser = new Business { Id = businessForUser.Id, Name = businessName };
                    if (!_businessService.UpdateBusiness(businessForUser))
                    {
                        _dialogService.ShowError("Failed to update business. Please try again.", "Save");
                        return;
                    }
                }

                var updatedUser = new User
                {
                    Id = _user.Id,
                    Username = username,
                    IsAdmin = _user.IsAdmin,
                    Business = businessForUser
                };

                success = _userService.UpdateUser(updatedUser, _selectedImagePath);
            }

            if (!success)
            {
                _dialogService.ShowError("Failed to save user. Please try again.", "Save");
                return;
            }

            _view.Close(DialogResult.OK);
        }
    }
}
