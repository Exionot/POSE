using cc105_pose_proj.Forms;
using cc105_pose_proj.Models;
using cc105_pose_proj.Presenters;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.UserControls.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;

namespace cc105_pose_proj.UserControls
{
    public partial class ProfileSettingView : UserControl, IDialogControl, IProfileSettingView
    {
        public event EventHandler<DialogResult>? RequestClose;
        public event EventHandler? ImageSelectRequest;
        public event EventHandler? EditPasswordRequest;
        public event EventHandler? SaveRequest;
        public event EventHandler? ToggleShowPasswordRequest;
        public event EventHandler? AdminToggleRequest;
        public event EventHandler? BackRequest;


        private readonly ProfileSettingViewPresenter _presenter;
        private string _selectedImage = string.Empty;
        public ProfileSettingView(
            IBusinessService businessService,
            IDialogService dialogService,
            IUserService userService,
            User? user = null)
        {
            InitializeComponent();
            _presenter = new ProfileSettingViewPresenter(
                this, 
                businessService,
                dialogService,
                userService,
                user);

            saveBtn.Click += (_, _) => SaveRequest?.Invoke(this, EventArgs.Empty);
            selectImgBtn.Click += (_, _) => ImageSelectRequest?.Invoke(this, EventArgs.Empty);
            editPasswordBtn.Click += (_, _) => EditPasswordRequest?.Invoke(this, EventArgs.Empty);
            backBtn.Click += (_, _) => BackRequest?.Invoke(this, EventArgs.Empty);
            showPasswordCheckBox.Click += (_, _) => ToggleShowPasswordRequest?.Invoke(this, EventArgs.Empty);
            adminCheckBox.Click += (_, _) => AdminToggleRequest?.Invoke(this, EventArgs.Empty);
        }

        public void Close(DialogResult dialogResult) => RequestClose?.Invoke(this, dialogResult);
 
        public void OpenEditPasswordDialog(User user)
        {
            var dialog = ActivatorUtilities.CreateInstance<EditPasswordView>(
                Program.ServiceProvider, user);
            PopupForm.Open(this, dialog, "Edit Password", customSize: true);
        }

        private void ProfileSettingView_Resize(object sender, EventArgs e)
        {
            int pictureBoxSize = (int)(this.ClientSize.Width / 2);
            profilePictureBox.Size = new Size(pictureBoxSize, pictureBoxSize);
            profilePictureBox.Left = (this.ClientSize.Width - profilePictureBox.Width) / 2;

            selectImgBtn.Top = profilePictureBox.Bottom + selectImgBtn.Margin.Top;
            selectImgBtn.Left = (this.ClientSize.Width - selectImgBtn.Width) / 2;

            nameRowpanel.Top = selectImgBtn.Bottom + selectImgBtn.Margin.Bottom;
            passwordRowPanel.Top = nameRowpanel.Bottom;
            businessRowPanel.Top = passwordRowPanel.Bottom;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Username
        {
            get => nameField.Text;
            set => nameField.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]

        public string Password
        {
            get => passwordField.Text;
            set => passwordField.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]

        public Image? SelectedImage
        {
            get => profilePictureBox.Image;
            set
            {
                var old = profilePictureBox.Image;
                profilePictureBox.Image = value;
                old?.Dispose();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool PasswordControlEnabled
        {
            set 
            {
                passwordField.Enabled = value;
                showPasswordCheckBox.Enabled = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool EditPasswordButtonVisible
        {
            set
            {
                editPasswordBtn.Visible = value;

                int rightEdge = value
                    ? editPasswordBtn.Left - editPasswordBtn.Margin.Left
                    : passwordRowPanel.ClientSize.Width - passwordRowPanel.Padding.Right;

                passwordField.Width = rightEdge - passwordField.Left;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string BusinessName
        {
            get => businessField.Text;
            set => businessField.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool BusinessRowVisible
        {
            set => businessRowPanel.Visible = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsPasswordShown
        {
            get => showPasswordCheckBox.Checked;
            set => showPasswordCheckBox.Checked = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsAdmin
        {
            get => adminCheckBox.Checked;
            set => adminCheckBox.Checked = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AdminControlVisible
        {
            set => adminCheckBox.Visible = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public char PasswordChar
        {
            set => passwordField.PasswordChar = value;
        }
    }
}
