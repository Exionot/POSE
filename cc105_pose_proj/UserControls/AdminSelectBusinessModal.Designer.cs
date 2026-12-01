namespace cc105_pose_proj.UserControls
{
    partial class AdminSelectBusinessModal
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
            buttonPanel = new Panel();
            confirmBtn = new Krypton.Toolkit.KryptonButton();
            cancelBtn = new Krypton.Toolkit.KryptonButton();
            businessComboBox = new Krypton.Toolkit.KryptonComboBox();
            selectBusinessLabel = new Label();
            buttonPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)businessComboBox).BeginInit();
            SuspendLayout();
            // 
            // buttonPanel
            // 
            buttonPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonPanel.Controls.Add(confirmBtn);
            buttonPanel.Controls.Add(cancelBtn);
            buttonPanel.Location = new Point(67, 138);
            buttonPanel.Margin = new Padding(0);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Size = new Size(215, 42);
            buttonPanel.TabIndex = 10;
            // 
            // confirmBtn
            // 
            confirmBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            confirmBtn.Location = new Point(5, 6);
            confirmBtn.Margin = new Padding(5);
            confirmBtn.Name = "confirmBtn";
            confirmBtn.OverrideDefault.Back.Color1 = Color.Goldenrod;
            confirmBtn.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            confirmBtn.Size = new Size(97, 31);
            confirmBtn.StateCommon.Back.Color1 = Color.Goldenrod;
            confirmBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            confirmBtn.StateCommon.Border.Rounding = 5F;
            confirmBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            confirmBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            confirmBtn.StateDisabled.Back.Color1 = Color.Khaki;
            confirmBtn.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            confirmBtn.TabIndex = 4;
            confirmBtn.Values.DropDownArrowColor = Color.Empty;
            confirmBtn.Values.Text = "Confirm";
            confirmBtn.Click += confirmBtn_Click;
            // 
            // cancelBtn
            // 
            cancelBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cancelBtn.Location = new Point(113, 6);
            cancelBtn.Margin = new Padding(5);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.OverrideDefault.Back.Color1 = SystemColors.ControlLight;
            cancelBtn.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            cancelBtn.Size = new Size(97, 31);
            cancelBtn.StateCommon.Back.Color1 = SystemColors.ControlLight;
            cancelBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            cancelBtn.StateCommon.Border.Rounding = 5F;
            cancelBtn.StateCommon.Content.ShortText.Color1 = SystemColors.ControlText;
            cancelBtn.StateCommon.Content.ShortText.Font = new Font("Inter", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cancelBtn.TabIndex = 3;
            cancelBtn.Values.DropDownArrowColor = Color.Empty;
            cancelBtn.Values.Text = "Cancel";
            cancelBtn.Click += cancelBtn_Click;
            // 
            // businessComboBox
            // 
            businessComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            businessComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            businessComboBox.Location = new Point(20, 82);
            businessComboBox.Margin = new Padding(0);
            businessComboBox.MinimumSize = new Size(0, 30);
            businessComboBox.Name = "businessComboBox";
            businessComboBox.Size = new Size(300, 30);
            businessComboBox.StateCommon.ComboBox.Border.Rounding = 5F;
            businessComboBox.StateCommon.ComboBox.Content.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            businessComboBox.StateCommon.ComboBox.Content.Padding = new Padding(5, -1, 15, -1);
            businessComboBox.StateCommon.Item.Content.Padding = new Padding(5);
            businessComboBox.StateCommon.Item.Content.ShortText.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            businessComboBox.TabIndex = 11;
            // 
            // selectBusinessLabel
            // 
            selectBusinessLabel.AutoSize = true;
            selectBusinessLabel.Font = new Font("Inter", 11.25F, FontStyle.Bold);
            selectBusinessLabel.Location = new Point(109, 50);
            selectBusinessLabel.Margin = new Padding(0, 0, 0, 10);
            selectBusinessLabel.Name = "selectBusinessLabel";
            selectBusinessLabel.Size = new Size(125, 22);
            selectBusinessLabel.TabIndex = 12;
            selectBusinessLabel.Text = "Select Business\r\n";
            // 
            // AdminSelectBusinessModal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(selectBusinessLabel);
            Controls.Add(businessComboBox);
            Controls.Add(buttonPanel);
            Name = "AdminSelectBusinessModal";
            Padding = new Padding(20);
            Size = new Size(340, 200);
            Load += AdminSelectBusinessModal_Load;
            buttonPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)businessComboBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel buttonPanel;
        private Krypton.Toolkit.KryptonButton confirmBtn;
        private Krypton.Toolkit.KryptonButton cancelBtn;
        private Krypton.Toolkit.KryptonComboBox businessComboBox;
        private Label selectBusinessLabel;
    }
}
