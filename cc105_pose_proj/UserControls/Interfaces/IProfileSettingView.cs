using cc105_pose_proj.Models;

namespace cc105_pose_proj.UserControls.Interfaces
{
    public interface IProfileSettingView
    {
        string Username { get; set; }
        string Password { get; set; }
        string BusinessName { get; set; }
        bool BusinessRowVisible { set; }
        Image? SelectedImage { get; set; }
        bool PasswordControlEnabled { set; }
        bool EditPasswordButtonVisible { set; }
        bool IsAdmin { get; set; }
        bool AdminControlVisible { set; }
        bool IsPasswordShown { get; set; }
        char PasswordChar { set; }

        void Close(DialogResult dialogResult);
        void OpenEditPasswordDialog(User user);

        event EventHandler? ImageSelectRequest;
        event EventHandler? EditPasswordRequest;
        event EventHandler? SaveRequest;
        event EventHandler? ToggleShowPasswordRequest;
        event EventHandler? AdminToggleRequest;
        event EventHandler? BackRequest;
    }
}
