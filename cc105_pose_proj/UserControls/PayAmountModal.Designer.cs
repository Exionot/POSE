namespace cc105_pose_proj.UserControls
{
    partial class PayAmountModal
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
            paidAmountField = new Krypton.Toolkit.KryptonTextBox();
            paidAmountLabel = new Label();
            label1 = new Label();
            changeLabel = new Label();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // buttonPanel
            // 
            buttonPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonPanel.Controls.Add(confirmBtn);
            buttonPanel.Controls.Add(cancelBtn);
            buttonPanel.Location = new Point(62, 128);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Size = new Size(215, 42);
            buttonPanel.TabIndex = 9;
            // 
            // confirmBtn
            // 
            confirmBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            confirmBtn.Location = new Point(5, 5);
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
            cancelBtn.Location = new Point(113, 5);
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
            // paidAmountField
            // 
            paidAmountField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            paidAmountField.Location = new Point(20, 52);
            paidAmountField.Margin = new Padding(0, 0, 0, 10);
            paidAmountField.Name = "paidAmountField";
            paidAmountField.Size = new Size(300, 31);
            paidAmountField.StateCommon.Border.Color1 = SystemColors.ControlDark;
            paidAmountField.StateCommon.Border.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            paidAmountField.StateCommon.Border.Rounding = 5F;
            paidAmountField.StateCommon.Content.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            paidAmountField.StateCommon.Content.Padding = new Padding(5);
            paidAmountField.TabIndex = 11;
            paidAmountField.TextChanged += paidAmountField_TextChanged;
            // 
            // paidAmountLabel
            // 
            paidAmountLabel.AutoSize = true;
            paidAmountLabel.Font = new Font("Inter", 11.25F, FontStyle.Bold);
            paidAmountLabel.Location = new Point(101, 20);
            paidAmountLabel.Margin = new Padding(0, 0, 0, 10);
            paidAmountLabel.Name = "paidAmountLabel";
            paidAmountLabel.Size = new Size(145, 22);
            paidAmountLabel.TabIndex = 10;
            paidAmountLabel.Text = "Enter Paid Amount";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Inter", 11.25F, FontStyle.Bold);
            label1.Location = new Point(20, 93);
            label1.Margin = new Padding(0, 0, 0, 10);
            label1.Name = "label1";
            label1.Size = new Size(71, 22);
            label1.TabIndex = 12;
            label1.Text = "Change:\r\n";
            // 
            // changeLabel
            // 
            changeLabel.AutoSize = true;
            changeLabel.Font = new Font("Inter", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            changeLabel.Location = new Point(91, 93);
            changeLabel.Margin = new Padding(0, 0, 0, 10);
            changeLabel.Name = "changeLabel";
            changeLabel.Size = new Size(51, 22);
            changeLabel.TabIndex = 13;
            changeLabel.Text = "P0.00";
            // 
            // PayAmountModal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(changeLabel);
            Controls.Add(label1);
            Controls.Add(paidAmountField);
            Controls.Add(paidAmountLabel);
            Controls.Add(buttonPanel);
            Name = "PayAmountModal";
            Padding = new Padding(20);
            Size = new Size(340, 200);
            Load += PayAmountModal_Load;
            buttonPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel buttonPanel;
        private Krypton.Toolkit.KryptonButton confirmBtn;
        private Krypton.Toolkit.KryptonButton cancelBtn;
        private Krypton.Toolkit.KryptonTextBox paidAmountField;
        private Label paidAmountLabel;
        private Label label1;
        private Label changeLabel;
    }
}
