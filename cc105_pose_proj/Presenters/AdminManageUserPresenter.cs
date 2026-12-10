using cc105_pose_proj.Models;
using cc105_pose_proj.Navigation;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.UserControls;
using cc105_pose_proj.UserControls.Interfaces;
using cc105_pose_proj.Util;

namespace cc105_pose_proj.Presenters
{
    public class AdminManageUserPresenter
    {
        private readonly IManageUserView _view;
        private readonly INavigator _nav;
        private readonly IUserService _userService;
        private readonly IBusinessService _businessService;
        public AdminManageUserPresenter(
            IManageUserView view, 
            INavigator nav,
            IUserService userService,
            IBusinessService businessService) 
        {
            _view = view;
            _nav = nav;
            _userService = userService;
            _businessService = businessService;

            _view.OpenDialogRequest += OpenDialogRequest;
            _view.BackRequest += (_, _) => _nav.NavigateTo<Home>();
            LoadUsers();
        }

        private void LoadUsers()
        {
            var user = Session.CurrentUser;
            if (user == null) return;

            var allUsers = _userService.GetUsers();
            var sortedUsers = allUsers
                .Where(u => u.Id != user.Id)
                .OrderByDescending(u => u.IsAdmin)
                .ToList();
            _view.SetupUsers(sortedUsers);
        }

        private void OpenDialogRequest(object? sender, User? user)
        {
            if (user == null)
            {
                _view.OpenCreateUserDialog(); 
                return;
            }
            _view.OpenEditUserDialog(user);
        }
    }
}
