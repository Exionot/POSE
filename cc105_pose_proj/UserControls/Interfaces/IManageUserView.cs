using cc105_pose_proj.Models;

namespace cc105_pose_proj.UserControls.Interfaces
{
    public interface IManageUserView
    {
        void SetupUsers(List<User> users);
        void OpenEditUserDialog(User user);
        void OpenCreateUserDialog();

        event EventHandler<User>? OpenDialogRequest; 
        event EventHandler<User>? DeleteUserRequest;
        event EventHandler? BackRequest;
    }
}
