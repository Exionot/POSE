using cc105_pose_proj.Forms;
using cc105_pose_proj.Models;
using cc105_pose_proj.Navigation;
using cc105_pose_proj.Presenters;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.UserControls.Interfaces;
using cc105_pose_proj.Util;
using Microsoft.Extensions.DependencyInjection;

namespace cc105_pose_proj.UserControls
{
    public partial class AdminManageUserView : UserControl, IManageUserView
    {
        public event EventHandler<User>? OpenDialogRequest;
        public event EventHandler<User>? DeleteUserRequest;
        public event EventHandler? BackRequest;

        private readonly AdminManageUserPresenter _presenter;

        public AdminManageUserView(
            INavigator nav, 
            IUserService userService, 
            IBusinessService businessService,
            IDialogService dialogService)
        {
            InitializeComponent();

            _presenter = new AdminManageUserPresenter(this, nav, userService, businessService, dialogService);

            addButton.Click += (_, _) => OpenDialogRequest?.Invoke(this, null!);
            backBtn.Click += (_, _) => BackRequest?.Invoke(this, EventArgs.Empty);
        }

        public void SetupUsers(List<User> users)
        {
            userTicketFlowPanel.Controls.Clear();
            foreach (var user in users)
            {
                var userTicket = new UserTicket(user);
                userTicket.EditRequest += (_, _) => OpenDialogRequest?.Invoke(this, user);
                userTicket.DeleteRequest += (_, _) => DeleteUserRequest?.Invoke(this, user);
                userTicketFlowPanel.Controls.Add(userTicket);
            }
        }

        public void OpenEditUserDialog(User user)
        {
            var view = ActivatorUtilities.CreateInstance<ProfileSettingView>(Program.ServiceProvider, user);

            PopupForm.Open(this, view, "Settings", customSize: true);
        }

        public void OpenCreateUserDialog()
        {
            var view = ActivatorUtilities.CreateInstance<ProfileSettingView>(Program.ServiceProvider);

            PopupForm.Open(this, view, "Settings", customSize:true);
        }

        private void AdminManageUserView_Resize(object sender, EventArgs e)
        {
            headerPanel.Width = this.ClientSize.Width - headerPanel.Margin.Left - headerPanel.Margin.Right;
            headerPanel.Top = headerPanel.Margin.Top;
            headerPanel.Left = headerPanel.Margin.Left;

            mainViewPanel.Width = this.ClientSize.Width - mainViewPanel.Margin.Left - mainViewPanel.Margin.Right;
            mainViewPanel.Height =
                this.ClientSize.Height - headerPanel.Height -
                mainViewPanel.Margin.Bottom - mainViewPanel.Margin.Top -
                headerPanel.Margin.Bottom - headerPanel.Margin.Top;
            mainViewPanel.Top = headerPanel.Bottom + headerPanel.Margin.Bottom + mainViewPanel.Margin.Top;
            mainViewPanel.Left = mainViewPanel.Margin.Left;

            userTicketFlowPanel.Width = mainViewPanel.Width - mainViewPanel.Padding.Left - mainViewPanel.Padding.Right;
            userTicketFlowPanel.Height = mainViewPanel.Height - mainViewPanel.Padding.Top - mainViewPanel.Padding.Bottom;
            userTicketFlowPanel.Top = mainViewPanel.Padding.Top;
            userTicketFlowPanel.Left = mainViewPanel.Padding.Left;
        }
    }
}
