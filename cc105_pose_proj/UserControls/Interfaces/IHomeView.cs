using cc105_pose_proj.Models;
using cc105_pose_proj.Navigation;
using cc105_pose_proj.Services.Interfaces;

namespace cc105_pose_proj.UserControls.Interfaces
{
    public interface IHomeView
    {
        bool AdminMode { set; }
        string DisplayName { set; }
        Image? ProfileImage { set; }
        void OpenSettingsDialog();
        Business? OpenSelectBusinessDialog(IBusinessService businessService, IDialogService dialogService);

        event EventHandler<NavigationEventArgs>? NavigationRequest;
        event EventHandler? SettingsRequest;

    }
}
