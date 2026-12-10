namespace cc105_pose_proj.UserControls
{
    partial class Home
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            adminButtonPanel = new cc105_pose_proj.Controls.RoundedKryptonPanel();
            manageUserBtn = new Krypton.Toolkit.KryptonButton();
            profilePanel = new cc105_pose_proj.Controls.RoundedKryptonPanel();
            settingBtn = new Krypton.Toolkit.KryptonButton();
            businessNameLabel = new Label();
            logoutBtn = new Krypton.Toolkit.KryptonButton();
            userProfilePictureBox = new PictureBox();
            mainButtonPanel = new cc105_pose_proj.Controls.RoundedKryptonPanel();
            viewMovementBtn = new Krypton.Toolkit.KryptonButton();
            viewInventoryBtn = new Krypton.Toolkit.KryptonButton();
            viewDiscountsBtn = new Krypton.Toolkit.KryptonButton();
            viewSalesBtn = new Krypton.Toolkit.KryptonButton();
            newTransactionBtn = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).BeginInit();
            kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)adminButtonPanel).BeginInit();
            adminButtonPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)profilePanel).BeginInit();
            profilePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)userProfilePictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)mainButtonPanel).BeginInit();
            mainButtonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // kryptonPanel1
            // 
            kryptonPanel1.Controls.Add(adminButtonPanel);
            kryptonPanel1.Controls.Add(profilePanel);
            kryptonPanel1.Controls.Add(mainButtonPanel);
            kryptonPanel1.Dock = DockStyle.Fill;
            kryptonPanel1.Location = new Point(0, 0);
            kryptonPanel1.Name = "kryptonPanel1";
            kryptonPanel1.Size = new Size(998, 725);
            kryptonPanel1.StateCommon.Color1 = Color.FromArgb(192, 0, 0, 0);
            kryptonPanel1.TabIndex = 0;
            // 
            // adminButtonPanel
            // 
            adminButtonPanel.Controls.Add(manageUserBtn);
            adminButtonPanel.CornerRadius = 20;
            adminButtonPanel.Location = new Point(259, 625);
            adminButtonPanel.Margin = new Padding(0, 0, 0, 30);
            adminButtonPanel.Name = "adminButtonPanel";
            adminButtonPanel.Padding = new Padding(30, 5, 30, 5);
            adminButtonPanel.Size = new Size(436, 70);
            adminButtonPanel.StateCommon.Color1 = SystemColors.Control;
            adminButtonPanel.TabIndex = 2;
            // 
            // manageUserBtn
            // 
            manageUserBtn.Location = new Point(116, 10);
            manageUserBtn.Margin = new Padding(5);
            manageUserBtn.Name = "manageUserBtn";
            manageUserBtn.OverrideDefault.Back.Color1 = Color.Goldenrod;
            manageUserBtn.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            manageUserBtn.OverrideFocus.Back.Color1 = Color.Khaki;
            manageUserBtn.OverrideFocus.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            manageUserBtn.Size = new Size(211, 50);
            manageUserBtn.StateCommon.Back.Color1 = Color.FromArgb(230, 191, 93);
            manageUserBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            manageUserBtn.StateCommon.Border.Rounding = 10F;
            manageUserBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            manageUserBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 12F, FontStyle.Bold);
            manageUserBtn.TabIndex = 4;
            manageUserBtn.Values.DropDownArrowColor = Color.Empty;
            manageUserBtn.Values.Text = "Manage Users";
            // 
            // profilePanel
            // 
            profilePanel.Controls.Add(settingBtn);
            profilePanel.Controls.Add(businessNameLabel);
            profilePanel.Controls.Add(logoutBtn);
            profilePanel.Controls.Add(userProfilePictureBox);
            profilePanel.CornerRadius = 20;
            profilePanel.Location = new Point(29, 68);
            profilePanel.Margin = new Padding(0, 30, 0, 0);
            profilePanel.Name = "profilePanel";
            profilePanel.Padding = new Padding(30, 5, 30, 5);
            profilePanel.Size = new Size(812, 70);
            profilePanel.StateCommon.Color1 = SystemColors.Control;
            profilePanel.TabIndex = 1;
            // 
            // settingBtn
            // 
            settingBtn.Location = new Point(652, 15);
            settingBtn.Margin = new Padding(10, 10, 0, 10);
            settingBtn.Name = "settingBtn";
            settingBtn.OverrideDefault.Back.Color1 = SystemColors.ControlDarkDark;
            settingBtn.Size = new Size(40, 40);
            settingBtn.StateCommon.Back.Color1 = SystemColors.ControlDarkDark;
            settingBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            settingBtn.StateCommon.Back.ImageAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            settingBtn.StateCommon.Back.ImageStyle = Krypton.Toolkit.PaletteImageStyle.CenterMiddle;
            settingBtn.StateCommon.Border.Rounding = 10F;
            settingBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            settingBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 9F, FontStyle.Bold);
            settingBtn.TabIndex = 2;
            settingBtn.Values.DropDownArrowColor = Color.Empty;
            settingBtn.Values.Text = "";
            // 
            // businessNameLabel
            // 
            businessNameLabel.AutoSize = true;
            businessNameLabel.Font = new Font("Inter", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            businessNameLabel.Location = new Point(95, 20);
            businessNameLabel.Margin = new Padding(5, 0, 0, 0);
            businessNameLabel.Name = "businessNameLabel";
            businessNameLabel.Size = new Size(82, 35);
            businessNameLabel.TabIndex = 3;
            businessNameLabel.Text = "label1";
            // 
            // logoutBtn
            // 
            logoutBtn.Location = new Point(702, 15);
            logoutBtn.Margin = new Padding(10, 10, 0, 10);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.OverrideDefault.Back.Color1 = Color.Brown;
            logoutBtn.Size = new Size(80, 40);
            logoutBtn.StateCommon.Back.Color1 = Color.Brown;
            logoutBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            logoutBtn.StateCommon.Border.Rounding = 10F;
            logoutBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            logoutBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 9F, FontStyle.Bold);
            logoutBtn.TabIndex = 1;
            logoutBtn.Values.DropDownArrowColor = Color.Empty;
            logoutBtn.Values.Text = "Logout";
            // 
            // userProfilePictureBox
            // 
            userProfilePictureBox.BackColor = Color.Transparent;
            userProfilePictureBox.Location = new Point(33, 8);
            userProfilePictureBox.Name = "userProfilePictureBox";
            userProfilePictureBox.Size = new Size(54, 54);
            userProfilePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            userProfilePictureBox.TabIndex = 0;
            userProfilePictureBox.TabStop = false;
            // 
            // mainButtonPanel
            // 
            mainButtonPanel.Controls.Add(viewMovementBtn);
            mainButtonPanel.Controls.Add(viewInventoryBtn);
            mainButtonPanel.Controls.Add(viewDiscountsBtn);
            mainButtonPanel.Controls.Add(viewSalesBtn);
            mainButtonPanel.Controls.Add(newTransactionBtn);
            mainButtonPanel.CornerRadius = 20;
            mainButtonPanel.Location = new Point(32, 148);
            mainButtonPanel.Margin = new Padding(0, 0, 0, 20);
            mainButtonPanel.Name = "mainButtonPanel";
            mainButtonPanel.Padding = new Padding(30);
            mainButtonPanel.Size = new Size(809, 452);
            mainButtonPanel.StateCommon.Color1 = SystemColors.Control;
            mainButtonPanel.TabIndex = 0;
            // 
            // viewMovementBtn
            // 
            viewMovementBtn.Location = new Point(626, 309);
            viewMovementBtn.Margin = new Padding(11, 5, 5, 5);
            viewMovementBtn.Name = "viewMovementBtn";
            viewMovementBtn.OverrideDefault.Back.Color1 = Color.Goldenrod;
            viewMovementBtn.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewMovementBtn.OverrideFocus.Back.Color1 = Color.Khaki;
            viewMovementBtn.OverrideFocus.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewMovementBtn.Size = new Size(148, 110);
            viewMovementBtn.StateCommon.Back.Color1 = Color.FromArgb(230, 191, 93);
            viewMovementBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewMovementBtn.StateCommon.Border.Rounding = 10F;
            viewMovementBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            viewMovementBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 12F, FontStyle.Bold);
            viewMovementBtn.StateCommon.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            viewMovementBtn.TabIndex = 4;
            viewMovementBtn.Values.DropDownArrowColor = Color.Empty;
            viewMovementBtn.Values.Text = "Product\r\nMovement";
            // 
            // viewInventoryBtn
            // 
            viewInventoryBtn.Location = new Point(454, 33);
            viewInventoryBtn.Margin = new Padding(5);
            viewInventoryBtn.Name = "viewInventoryBtn";
            viewInventoryBtn.OverrideDefault.Back.Color1 = Color.Goldenrod;
            viewInventoryBtn.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewInventoryBtn.OverrideFocus.Back.Color1 = Color.Khaki;
            viewInventoryBtn.OverrideFocus.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewInventoryBtn.Size = new Size(320, 110);
            viewInventoryBtn.StateCommon.Back.Color1 = Color.FromArgb(230, 191, 93);
            viewInventoryBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewInventoryBtn.StateCommon.Border.Rounding = 10F;
            viewInventoryBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            viewInventoryBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 12F, FontStyle.Bold);
            viewInventoryBtn.TabIndex = 3;
            viewInventoryBtn.Values.DropDownArrowColor = Color.Empty;
            viewInventoryBtn.Values.Text = "Inventory";
            // 
            // viewDiscountsBtn
            // 
            viewDiscountsBtn.Location = new Point(454, 171);
            viewDiscountsBtn.Margin = new Padding(5, 23, 5, 23);
            viewDiscountsBtn.Name = "viewDiscountsBtn";
            viewDiscountsBtn.OverrideDefault.Back.Color1 = Color.Goldenrod;
            viewDiscountsBtn.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewDiscountsBtn.OverrideFocus.Back.Color1 = Color.Khaki;
            viewDiscountsBtn.OverrideFocus.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewDiscountsBtn.Size = new Size(320, 110);
            viewDiscountsBtn.StateCommon.Back.Color1 = Color.FromArgb(230, 191, 93);
            viewDiscountsBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewDiscountsBtn.StateCommon.Border.Rounding = 10F;
            viewDiscountsBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            viewDiscountsBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 12F, FontStyle.Bold);
            viewDiscountsBtn.TabIndex = 2;
            viewDiscountsBtn.Values.DropDownArrowColor = Color.Empty;
            viewDiscountsBtn.Values.Text = "Discounts";
            // 
            // viewSalesBtn
            // 
            viewSalesBtn.Location = new Point(454, 309);
            viewSalesBtn.Margin = new Padding(5, 5, 11, 5);
            viewSalesBtn.Name = "viewSalesBtn";
            viewSalesBtn.OverrideDefault.Back.Color1 = Color.Goldenrod;
            viewSalesBtn.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewSalesBtn.OverrideFocus.Back.Color1 = Color.Khaki;
            viewSalesBtn.OverrideFocus.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewSalesBtn.Size = new Size(148, 110);
            viewSalesBtn.StateCommon.Back.Color1 = Color.FromArgb(230, 191, 93);
            viewSalesBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            viewSalesBtn.StateCommon.Border.Rounding = 10F;
            viewSalesBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            viewSalesBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 12F, FontStyle.Bold);
            viewSalesBtn.TabIndex = 1;
            viewSalesBtn.Values.DropDownArrowColor = Color.Empty;
            viewSalesBtn.Values.Text = "Sales";
            // 
            // newTransactionBtn
            // 
            newTransactionBtn.Location = new Point(33, 33);
            newTransactionBtn.Margin = new Padding(3, 3, 30, 3);
            newTransactionBtn.Name = "newTransactionBtn";
            newTransactionBtn.OverrideDefault.Back.Color1 = Color.Goldenrod;
            newTransactionBtn.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            newTransactionBtn.OverrideFocus.Back.Color1 = Color.Khaki;
            newTransactionBtn.OverrideFocus.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            newTransactionBtn.Size = new Size(386, 386);
            newTransactionBtn.StateCommon.Back.Color1 = Color.Goldenrod;
            newTransactionBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            newTransactionBtn.StateCommon.Border.Rounding = 10F;
            newTransactionBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            newTransactionBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            newTransactionBtn.StateCommon.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            newTransactionBtn.TabIndex = 0;
            newTransactionBtn.Values.DropDownArrowColor = Color.Empty;
            newTransactionBtn.Values.Text = "New\r\nTransaction\r\n";
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.home_bg;
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(kryptonPanel1);
            DoubleBuffered = true;
            Name = "Home";
            Size = new Size(998, 725);
            Load += Home_Load;
            Resize += Home_Resize;
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).EndInit();
            kryptonPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)adminButtonPanel).EndInit();
            adminButtonPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)profilePanel).EndInit();
            profilePanel.ResumeLayout(false);
            profilePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)userProfilePictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)mainButtonPanel).EndInit();
            mainButtonPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Controls.RoundedKryptonPanel mainButtonPanel;
        private Krypton.Toolkit.KryptonButton newTransactionBtn;
        private Krypton.Toolkit.KryptonButton viewInventoryBtn;
        private Krypton.Toolkit.KryptonButton viewDiscountsBtn;
        private Krypton.Toolkit.KryptonButton viewSalesBtn;
        private Krypton.Toolkit.KryptonButton viewMovementBtn;
        private Controls.RoundedKryptonPanel profilePanel;
        private PictureBox userProfilePictureBox;
        private Krypton.Toolkit.KryptonButton logoutBtn;
        private Krypton.Toolkit.KryptonButton settingBtn;
        private Label businessNameLabel;
        private Controls.RoundedKryptonPanel adminButtonPanel;
        private Krypton.Toolkit.KryptonButton manageUserBtn;
    }
}
