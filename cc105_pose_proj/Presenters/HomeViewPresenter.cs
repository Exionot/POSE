using cc105_pose_proj.Forms;
using cc105_pose_proj.Navigation;
using cc105_pose_proj.Services;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.UserControls;
using cc105_pose_proj.UserControls.Interfaces;
using cc105_pose_proj.Util;

namespace cc105_pose_proj.Presenters
{
    public class HomeViewPresenter
    {
        private readonly IHomeView _view;
        private readonly INavigator _nav;
        private readonly IBusinessService _businessService;
        private readonly IDialogService _dialogService;

        public HomeViewPresenter(
            IHomeView view, 
            INavigator nav, 
            IBusinessService businessService, 
            IDialogService dialogService)
        {
            _view = view;
            _nav = nav;
            _businessService = businessService;
            _dialogService = dialogService;

            _view.NavigationRequest += NavigationRequest;
            _view.SettingsRequest += SettingsRequest;

            LoadUserData();
        }

        public void LoadUserData()
        {
            var user = Session.CurrentUser;
            if (user == null) return;

            _view.AdminMode = user.IsAdmin;

            _view.DisplayName = user.Business?.Name ?? user.Username;

            _view.ProfileImage = LoadProfileImage(user.Image);
        }

        private Image? LoadProfileImage(string? imageName)
        {
            if (string.IsNullOrWhiteSpace(imageName)) return null;

            string fullPath = Path.Combine(AppPaths.ResourceDir, imageName);
            if (!File.Exists(fullPath)) return null;

            using var temp = Image.FromFile(fullPath);
            return new Bitmap(temp);
        }

        private void NavigationRequest(object? sender, NavigationEventArgs e)
        {
            switch (e.Target)
            {
                case NavigationTarget.MainTransaction:
                {
                    var business = ResolveTargetBusiness();
                    if (business != null)
                        _nav.NavigateTo<MainTransaction>(tx => tx.Initialize(business));
                    break;
                }

                case NavigationTarget.Inventory:
                    _nav.NavigateTo<Inventory>();
                    break;

                case NavigationTarget.DiscountView:
                    _nav.NavigateTo<DiscountView>();
                    break;

                case NavigationTarget.MovementView:
                    _nav.NavigateTo<InventoryMovementView>();
                    break;

                case NavigationTarget.SaleView:
                {
                    var business = ResolveTargetBusiness();
                    if (business != null)
                        _nav.NavigateTo<SaleView>(sv => sv.Initialize(business));
                    break;
                }
                
                case NavigationTarget.AdminManageUserView:
                    if (!Session.CurrentUser!.IsAdmin) break;
                    _nav.NavigateTo<AdminManageUserView>();
                    break;

                case NavigationTarget.Login:
                    if (_dialogService.Confirm("Are you sure you want to logout?", "Log Out"))
                    {
                        Session.SignOut();
                        _nav.NavigateTo<Login>();
                    }
                    break;
            }
        }

        private void SettingsRequest(object? sender, EventArgs e)
        {
            _view.OpenSettingsDialog();
            LoadUserData(); 
        }

        private Models.Business? ResolveTargetBusiness()
        {
            var user = Session.CurrentUser;
            if (user == null) return null;

            return user.IsAdmin
                ? _view.OpenSelectBusinessDialog(_businessService, _dialogService)
                : user.Business;
        }
    }
}
