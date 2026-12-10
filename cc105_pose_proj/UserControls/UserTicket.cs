using cc105_pose_proj.Models;
using cc105_pose_proj.Util;

namespace cc105_pose_proj.UserControls
{
    public partial class UserTicket : UserControl
    {
        public event EventHandler? EditRequest;
        public event EventHandler? DeleteRequest;

        private readonly User _user;
        public UserTicket(User user)
        {
            _user = user;
            InitializeComponent();
            LoadData();
            AlignItems();

            editBtn.Click += (_, _) => EditRequest?.Invoke(this, EventArgs.Empty);
            deleteBtn.Click += (_, _) => DeleteRequest?.Invoke(this, EventArgs.Empty);
        }

        private void LoadData()
        {
            if (_user is null) return;

            userProfilePictureBox.Image = LoadProfileImage();

            businessLabel.Text = _user.Business?.Name ?? "ADMIN";
            usernameLabel.Text = _user.Username;
            userTypeLabel.Text = _user.IsAdmin ? "ADMIN" : "USER";

            this.BackColor = SystemColors.Control;
        }

        private Image? LoadProfileImage()
        {
            if (_user is null || string.IsNullOrWhiteSpace(_user.Image)) return null;

            string path = Path.Combine(AppPaths.ResourceDir, _user.Image);
            if (!File.Exists(path)) return null;

            using var temp = Image.FromFile(path);
            return new Bitmap(temp);
        }

        private void AlignItems()
        {
            userProfilePictureBox.Top = this.Padding.Top;
            userProfilePictureBox.CenterHorizontally(this);

            businessLabel.Top = userProfilePictureBox.Bottom + userProfilePictureBox.Margin.Bottom;
            businessLabel.CenterHorizontally(this);

            usernameLabel.Top = businessLabel.Bottom + businessLabel.Margin.Bottom;
            usernameLabel.CenterHorizontally(this);

            userTypeLabel.Top = usernameLabel.Bottom + usernameLabel.Margin.Bottom;
            userTypeLabel.CenterHorizontally(this);

            buttonPanel.Height = Math.Max(editBtn.Height, deleteBtn.Height);
            buttonPanel.Width = editBtn.Width + editBtn.Margin.Right + deleteBtn.Width + deleteBtn.Margin.Left;
            buttonPanel.Top = this.Bottom - this.Padding.Bottom - buttonPanel.Height;
            buttonPanel.CenterHorizontally(this);
        }
    }
}
