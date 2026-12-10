namespace cc105_pose_proj.UserControls
{
    partial class UserTicket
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
            userProfilePictureBox = new PictureBox();
            businessLabel = new Label();
            usernameLabel = new Label();
            userTypeLabel = new Label();
            editBtn = new Krypton.Toolkit.KryptonButton();
            buttonPanel = new Panel();
            deleteBtn = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)userProfilePictureBox).BeginInit();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // userProfilePictureBox
            // 
            userProfilePictureBox.Location = new Point(45, 20);
            userProfilePictureBox.Margin = new Padding(0, 0, 0, 10);
            userProfilePictureBox.Name = "userProfilePictureBox";
            userProfilePictureBox.Size = new Size(125, 125);
            userProfilePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            userProfilePictureBox.TabIndex = 0;
            userProfilePictureBox.TabStop = false;
            // 
            // businessLabel
            // 
            businessLabel.AutoSize = true;
            businessLabel.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            businessLabel.Location = new Point(45, 155);
            businessLabel.Name = "businessLabel";
            businessLabel.Size = new Size(107, 22);
            businessLabel.TabIndex = 1;
            businessLabel.Text = "My Company";
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            usernameLabel.Location = new Point(64, 177);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(65, 17);
            usernameLabel.TabIndex = 2;
            usernameLabel.Text = "username";
            // 
            // userTypeLabel
            // 
            userTypeLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            userTypeLabel.AutoSize = true;
            userTypeLabel.Font = new Font("Inter", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            userTypeLabel.Location = new Point(71, 194);
            userTypeLabel.Name = "userTypeLabel";
            userTypeLabel.Size = new Size(42, 18);
            userTypeLabel.TabIndex = 3;
            userTypeLabel.Text = "USER";
            // 
            // editBtn
            // 
            editBtn.Location = new Point(0, 0);
            editBtn.Margin = new Padding(0, 0, 2, 0);
            editBtn.Name = "editBtn";
            editBtn.OverrideDefault.Back.Color1 = Color.Goldenrod;
            editBtn.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            editBtn.Size = new Size(60, 30);
            editBtn.StateCommon.Back.Color1 = Color.Goldenrod;
            editBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            editBtn.StateCommon.Border.Rounding = 5F;
            editBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            editBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editBtn.TabIndex = 6;
            editBtn.Values.DropDownArrowColor = Color.Empty;
            editBtn.Values.Text = "Edit";
            // 
            // buttonPanel
            // 
            buttonPanel.Controls.Add(deleteBtn);
            buttonPanel.Controls.Add(editBtn);
            buttonPanel.Location = new Point(45, 222);
            buttonPanel.Margin = new Padding(0);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Size = new Size(125, 33);
            buttonPanel.TabIndex = 7;
            // 
            // deleteBtn
            // 
            deleteBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            deleteBtn.Location = new Point(65, 0);
            deleteBtn.Margin = new Padding(2, 0, 0, 0);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.OverrideDefault.Back.Color1 = Color.Brown;
            deleteBtn.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            deleteBtn.Size = new Size(60, 30);
            deleteBtn.StateCommon.Back.Color1 = Color.Brown;
            deleteBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            deleteBtn.StateCommon.Border.Rounding = 5F;
            deleteBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            deleteBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deleteBtn.TabIndex = 7;
            deleteBtn.Values.DropDownArrowColor = Color.Empty;
            deleteBtn.Values.Text = "Delete";
            // 
            // UserTicket
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(userTypeLabel);
            Controls.Add(usernameLabel);
            Controls.Add(businessLabel);
            Controls.Add(userProfilePictureBox);
            Controls.Add(buttonPanel);
            Margin = new Padding(7);
            Name = "UserTicket";
            Padding = new Padding(20);
            Size = new Size(200, 275);
            ((System.ComponentModel.ISupportInitialize)userProfilePictureBox).EndInit();
            buttonPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox userProfilePictureBox;
        private Label businessLabel;
        private Label usernameLabel;
        private Label userTypeLabel;
        public Krypton.Toolkit.KryptonButton editBtn;
        private Panel buttonPanel;
        public Krypton.Toolkit.KryptonButton deleteBtn;
    }
}
