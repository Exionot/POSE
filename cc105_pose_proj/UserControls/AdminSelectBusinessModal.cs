using cc105_pose_proj.Forms;
using cc105_pose_proj.Models;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.Util;

namespace cc105_pose_proj.UserControls
{
    public partial class AdminSelectBusinessModal : UserControl, IDialogControl
    {
        public event EventHandler<DialogResult>? RequestClose;

        private readonly IBusinessService _businessService;
        private readonly IDialogService _dialogService;
        public Business? SelectedBusiness { get; private set; }
        public AdminSelectBusinessModal(IBusinessService businessService, IDialogService dialogService)
        {
            _businessService = businessService;
            _dialogService = dialogService;
            InitializeComponent();
        }

        private void AdminSelectBusinessModal_Load(object sender, EventArgs e)
        {
            businessComboBox.CenterVertically(this);
            selectBusinessLabel.Top = businessComboBox.Top - selectBusinessLabel.Margin.Bottom - selectBusinessLabel.Height;
            buttonPanel.CenterHorizontally(this);

            businessComboBox.DataSource = _businessService.GetBusinesses();
            businessComboBox.SelectedIndex = -1;
        }

        private void confirmBtn_Click(object sender, EventArgs e)
        {
            SelectedBusiness = businessComboBox.SelectedItem as Business;
            if (SelectedBusiness != null) RequestClose?.Invoke(this, DialogResult.OK);
            else _dialogService.ShowError("A business must be selected");
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            RequestClose?.Invoke(this, DialogResult.Cancel);
        }
    }
}
