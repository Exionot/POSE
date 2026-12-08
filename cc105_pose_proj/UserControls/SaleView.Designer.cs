namespace cc105_pose_proj.UserControls
{
    partial class SaleView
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
            mainViewPanel = new cc105_pose_proj.Controls.RoundedKryptonPanel();
            leftPanel = new Panel();
            salesGrid = new Krypton.Toolkit.KryptonDataGridView();
            salesLabel = new Label();
            rightPanel = new Panel();
            revenueStatPanel = new Panel();
            label1 = new Label();
            revenueBoxContainer = new Panel();
            yearlyPanel = new cc105_pose_proj.Controls.RoundedKryptonPanel();
            yearLabel = new Label();
            yearlyRevenueLabel = new Label();
            dailyPanel = new cc105_pose_proj.Controls.RoundedKryptonPanel();
            dayLabel = new Label();
            dailyRevenueLabel = new Label();
            monthlyPanel = new cc105_pose_proj.Controls.RoundedKryptonPanel();
            monthLabel = new Label();
            monthlyRevenueLabel = new Label();
            productStatPanel = new Panel();
            selectRangeLabel = new Label();
            topProductLabel = new Label();
            topProductGrid = new Krypton.Toolkit.KryptonDataGridView();
            rangeComboBox = new Krypton.Toolkit.KryptonComboBox();
            headerPanel = new cc105_pose_proj.Controls.RoundedKryptonPanel();
            backBtn = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).BeginInit();
            kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mainViewPanel).BeginInit();
            mainViewPanel.SuspendLayout();
            leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)salesGrid).BeginInit();
            rightPanel.SuspendLayout();
            revenueStatPanel.SuspendLayout();
            revenueBoxContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)yearlyPanel).BeginInit();
            yearlyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dailyPanel).BeginInit();
            dailyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)monthlyPanel).BeginInit();
            monthlyPanel.SuspendLayout();
            productStatPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)topProductGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rangeComboBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)headerPanel).BeginInit();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // kryptonPanel1
            // 
            kryptonPanel1.Controls.Add(mainViewPanel);
            kryptonPanel1.Controls.Add(headerPanel);
            kryptonPanel1.Dock = DockStyle.Fill;
            kryptonPanel1.Location = new Point(0, 0);
            kryptonPanel1.Name = "kryptonPanel1";
            kryptonPanel1.Size = new Size(1059, 675);
            kryptonPanel1.StateCommon.Color1 = Color.FromArgb(192, 0, 0, 0);
            kryptonPanel1.TabIndex = 1;
            // 
            // mainViewPanel
            // 
            mainViewPanel.Controls.Add(leftPanel);
            mainViewPanel.Controls.Add(rightPanel);
            mainViewPanel.CornerRadius = 20;
            mainViewPanel.Location = new Point(30, 160);
            mainViewPanel.Margin = new Padding(60, 30, 60, 30);
            mainViewPanel.Name = "mainViewPanel";
            mainViewPanel.Padding = new Padding(30);
            mainViewPanel.Size = new Size(969, 485);
            mainViewPanel.StateCommon.Color1 = SystemColors.Control;
            mainViewPanel.TabIndex = 1;
            // 
            // leftPanel
            // 
            leftPanel.BackColor = SystemColors.Control;
            leftPanel.Controls.Add(salesGrid);
            leftPanel.Controls.Add(salesLabel);
            leftPanel.Location = new Point(30, 30);
            leftPanel.Margin = new Padding(0, 0, 15, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(415, 425);
            leftPanel.TabIndex = 1;
            // 
            // salesGrid
            // 
            salesGrid.AllowUserToAddRows = false;
            salesGrid.AllowUserToDeleteRows = false;
            salesGrid.AllowUserToResizeRows = false;
            salesGrid.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            salesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            salesGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            salesGrid.BorderStyle = BorderStyle.None;
            salesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            salesGrid.Location = new Point(0, 42);
            salesGrid.Margin = new Padding(0, 15, 0, 0);
            salesGrid.MultiSelect = false;
            salesGrid.Name = "salesGrid";
            salesGrid.ReadOnly = true;
            salesGrid.RowHeadersVisible = false;
            salesGrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            salesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            salesGrid.Size = new Size(415, 383);
            salesGrid.StateCommon.Background.Color1 = SystemColors.Control;
            salesGrid.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            salesGrid.StateCommon.DataCell.Back.Color1 = SystemColors.Control;
            salesGrid.StateCommon.DataCell.Border.Color1 = SystemColors.ActiveBorder;
            salesGrid.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom;
            salesGrid.StateCommon.DataCell.Content.Font = new Font("Inter", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            salesGrid.StateCommon.DataCell.Content.Padding = new Padding(5);
            salesGrid.StateCommon.HeaderColumn.Back.Color1 = Color.Goldenrod;
            salesGrid.StateCommon.HeaderColumn.Back.Color2 = Color.Goldenrod;
            salesGrid.StateCommon.HeaderColumn.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            salesGrid.StateCommon.HeaderColumn.Content.Color1 = SystemColors.Control;
            salesGrid.StateCommon.HeaderColumn.Content.Font = new Font("Inter", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            salesGrid.StateCommon.HeaderRow.Back.Color1 = SystemColors.Control;
            salesGrid.StateCommon.HeaderRow.Back.Color2 = SystemColors.Control;
            salesGrid.StateSelected.DataCell.Back.Color1 = Color.Wheat;
            salesGrid.TabIndex = 12;
            salesGrid.CellContentClick += salesGrid_CellContentClick;
            // 
            // salesLabel
            // 
            salesLabel.AutoSize = true;
            salesLabel.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            salesLabel.Location = new Point(0, 0);
            salesLabel.Margin = new Padding(0);
            salesLabel.Name = "salesLabel";
            salesLabel.Size = new Size(62, 27);
            salesLabel.TabIndex = 13;
            salesLabel.Text = "Sales";
            // 
            // rightPanel
            // 
            rightPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rightPanel.BackColor = SystemColors.Control;
            rightPanel.Controls.Add(revenueStatPanel);
            rightPanel.Controls.Add(productStatPanel);
            rightPanel.Location = new Point(475, 30);
            rightPanel.Margin = new Padding(15, 0, 0, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(464, 425);
            rightPanel.TabIndex = 0;
            // 
            // revenueStatPanel
            // 
            revenueStatPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            revenueStatPanel.BackColor = SystemColors.Control;
            revenueStatPanel.Controls.Add(label1);
            revenueStatPanel.Controls.Add(revenueBoxContainer);
            revenueStatPanel.Location = new Point(0, 0);
            revenueStatPanel.Margin = new Padding(0);
            revenueStatPanel.Name = "revenueStatPanel";
            revenueStatPanel.Size = new Size(549, 199);
            revenueStatPanel.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(146, 27);
            label1.TabIndex = 12;
            label1.Text = "Sales Revenue";
            // 
            // revenueBoxContainer
            // 
            revenueBoxContainer.BackColor = SystemColors.Control;
            revenueBoxContainer.Controls.Add(yearlyPanel);
            revenueBoxContainer.Controls.Add(dailyPanel);
            revenueBoxContainer.Controls.Add(monthlyPanel);
            revenueBoxContainer.Location = new Point(27, 48);
            revenueBoxContainer.Name = "revenueBoxContainer";
            revenueBoxContainer.Size = new Size(421, 127);
            revenueBoxContainer.TabIndex = 0;
            // 
            // yearlyPanel
            // 
            yearlyPanel.Controls.Add(yearLabel);
            yearlyPanel.Controls.Add(yearlyRevenueLabel);
            yearlyPanel.CornerRadius = 20;
            yearlyPanel.Location = new Point(225, 17);
            yearlyPanel.Margin = new Padding(10);
            yearlyPanel.Name = "yearlyPanel";
            yearlyPanel.Padding = new Padding(0, 10, 0, 0);
            yearlyPanel.Size = new Size(100, 100);
            yearlyPanel.StateCommon.Color1 = SystemColors.ControlLight;
            yearlyPanel.TabIndex = 1;
            // 
            // yearLabel
            // 
            yearLabel.AutoSize = true;
            yearLabel.BackColor = Color.Transparent;
            yearLabel.Font = new Font("Inter", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            yearLabel.Location = new Point(33, 10);
            yearLabel.Margin = new Padding(0);
            yearLabel.Name = "yearLabel";
            yearLabel.Size = new Size(40, 23);
            yearLabel.TabIndex = 16;
            yearLabel.Text = "Top";
            // 
            // yearlyRevenueLabel
            // 
            yearlyRevenueLabel.AutoSize = true;
            yearlyRevenueLabel.BackColor = Color.Transparent;
            yearlyRevenueLabel.Font = new Font("Inter", 14.25F, FontStyle.Bold);
            yearlyRevenueLabel.Location = new Point(0, 50);
            yearlyRevenueLabel.Margin = new Padding(0);
            yearlyRevenueLabel.Name = "yearlyRevenueLabel";
            yearlyRevenueLabel.Size = new Size(137, 27);
            yearlyRevenueLabel.TabIndex = 15;
            yearlyRevenueLabel.Text = "Top Products";
            // 
            // dailyPanel
            // 
            dailyPanel.Controls.Add(dayLabel);
            dailyPanel.Controls.Add(dailyRevenueLabel);
            dailyPanel.CornerRadius = 20;
            dailyPanel.Location = new Point(10, 17);
            dailyPanel.Margin = new Padding(10);
            dailyPanel.Name = "dailyPanel";
            dailyPanel.Padding = new Padding(0, 10, 0, 0);
            dailyPanel.Size = new Size(100, 100);
            dailyPanel.StateCommon.Color1 = SystemColors.ControlLight;
            dailyPanel.TabIndex = 0;
            // 
            // dayLabel
            // 
            dayLabel.AutoSize = true;
            dayLabel.BackColor = Color.Transparent;
            dayLabel.Font = new Font("Inter", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dayLabel.Location = new Point(33, 10);
            dayLabel.Margin = new Padding(0);
            dayLabel.Name = "dayLabel";
            dayLabel.Size = new Size(40, 23);
            dayLabel.TabIndex = 12;
            dayLabel.Text = "Top";
            // 
            // dailyRevenueLabel
            // 
            dailyRevenueLabel.AutoSize = true;
            dailyRevenueLabel.BackColor = Color.Transparent;
            dailyRevenueLabel.Font = new Font("Inter", 14.25F, FontStyle.Bold);
            dailyRevenueLabel.Location = new Point(0, 50);
            dailyRevenueLabel.Margin = new Padding(0);
            dailyRevenueLabel.Name = "dailyRevenueLabel";
            dailyRevenueLabel.Size = new Size(137, 27);
            dailyRevenueLabel.TabIndex = 11;
            dailyRevenueLabel.Text = "Top Products";
            // 
            // monthlyPanel
            // 
            monthlyPanel.Controls.Add(monthLabel);
            monthlyPanel.Controls.Add(monthlyRevenueLabel);
            monthlyPanel.CornerRadius = 20;
            monthlyPanel.Location = new Point(116, 17);
            monthlyPanel.Margin = new Padding(10);
            monthlyPanel.Name = "monthlyPanel";
            monthlyPanel.Padding = new Padding(0, 10, 0, 0);
            monthlyPanel.Size = new Size(100, 100);
            monthlyPanel.StateCommon.Color1 = SystemColors.ControlLight;
            monthlyPanel.TabIndex = 1;
            // 
            // monthLabel
            // 
            monthLabel.AutoSize = true;
            monthLabel.BackColor = Color.Transparent;
            monthLabel.Font = new Font("Inter", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            monthLabel.Location = new Point(33, 10);
            monthLabel.Margin = new Padding(0);
            monthLabel.Name = "monthLabel";
            monthLabel.Size = new Size(40, 23);
            monthLabel.TabIndex = 14;
            monthLabel.Text = "Top";
            // 
            // monthlyRevenueLabel
            // 
            monthlyRevenueLabel.AutoSize = true;
            monthlyRevenueLabel.BackColor = Color.Transparent;
            monthlyRevenueLabel.Font = new Font("Inter", 14.25F, FontStyle.Bold);
            monthlyRevenueLabel.Location = new Point(0, 50);
            monthlyRevenueLabel.Margin = new Padding(0);
            monthlyRevenueLabel.Name = "monthlyRevenueLabel";
            monthlyRevenueLabel.Size = new Size(137, 27);
            monthlyRevenueLabel.TabIndex = 13;
            monthlyRevenueLabel.Text = "Top Products";
            // 
            // productStatPanel
            // 
            productStatPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            productStatPanel.BackColor = SystemColors.Control;
            productStatPanel.Controls.Add(selectRangeLabel);
            productStatPanel.Controls.Add(topProductLabel);
            productStatPanel.Controls.Add(topProductGrid);
            productStatPanel.Controls.Add(rangeComboBox);
            productStatPanel.Location = new Point(0, 199);
            productStatPanel.Margin = new Padding(0);
            productStatPanel.Name = "productStatPanel";
            productStatPanel.Padding = new Padding(0, 15, 0, 0);
            productStatPanel.Size = new Size(464, 226);
            productStatPanel.TabIndex = 0;
            // 
            // selectRangeLabel
            // 
            selectRangeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            selectRangeLabel.AutoSize = true;
            selectRangeLabel.Font = new Font("Inter", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectRangeLabel.Location = new Point(227, 15);
            selectRangeLabel.Margin = new Padding(0);
            selectRangeLabel.Name = "selectRangeLabel";
            selectRangeLabel.Size = new Size(105, 22);
            selectRangeLabel.TabIndex = 11;
            selectRangeLabel.Text = "Select Range";
            // 
            // topProductLabel
            // 
            topProductLabel.AutoSize = true;
            topProductLabel.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            topProductLabel.Location = new Point(0, 15);
            topProductLabel.Margin = new Padding(0);
            topProductLabel.Name = "topProductLabel";
            topProductLabel.Size = new Size(137, 27);
            topProductLabel.TabIndex = 10;
            topProductLabel.Text = "Top Products";
            // 
            // topProductGrid
            // 
            topProductGrid.AllowUserToAddRows = false;
            topProductGrid.AllowUserToDeleteRows = false;
            topProductGrid.AllowUserToResizeRows = false;
            topProductGrid.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            topProductGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            topProductGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            topProductGrid.BorderStyle = BorderStyle.None;
            topProductGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            topProductGrid.Location = new Point(0, -6);
            topProductGrid.Margin = new Padding(0, 15, 0, 0);
            topProductGrid.MultiSelect = false;
            topProductGrid.Name = "topProductGrid";
            topProductGrid.ReadOnly = true;
            topProductGrid.RowHeadersVisible = false;
            topProductGrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            topProductGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            topProductGrid.Size = new Size(464, 232);
            topProductGrid.StateCommon.Background.Color1 = SystemColors.Control;
            topProductGrid.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            topProductGrid.StateCommon.DataCell.Back.Color1 = SystemColors.Control;
            topProductGrid.StateCommon.DataCell.Border.Color1 = SystemColors.ActiveBorder;
            topProductGrid.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom;
            topProductGrid.StateCommon.DataCell.Content.Font = new Font("Inter", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            topProductGrid.StateCommon.DataCell.Content.Padding = new Padding(5);
            topProductGrid.StateCommon.HeaderColumn.Back.Color1 = Color.Goldenrod;
            topProductGrid.StateCommon.HeaderColumn.Back.Color2 = Color.Goldenrod;
            topProductGrid.StateCommon.HeaderColumn.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            topProductGrid.StateCommon.HeaderColumn.Content.Color1 = SystemColors.Control;
            topProductGrid.StateCommon.HeaderColumn.Content.Font = new Font("Inter", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            topProductGrid.StateCommon.HeaderRow.Back.Color1 = SystemColors.Control;
            topProductGrid.StateCommon.HeaderRow.Back.Color2 = SystemColors.Control;
            topProductGrid.StateSelected.DataCell.Back.Color1 = Color.Wheat;
            topProductGrid.TabIndex = 9;
            // 
            // rangeComboBox
            // 
            rangeComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rangeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            rangeComboBox.Location = new Point(332, 15);
            rangeComboBox.Margin = new Padding(0);
            rangeComboBox.MinimumSize = new Size(0, 30);
            rangeComboBox.Name = "rangeComboBox";
            rangeComboBox.Size = new Size(132, 30);
            rangeComboBox.StateCommon.ComboBox.Border.Rounding = 5F;
            rangeComboBox.StateCommon.ComboBox.Content.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rangeComboBox.StateCommon.ComboBox.Content.Padding = new Padding(5, -1, 15, -1);
            rangeComboBox.StateCommon.Item.Content.Padding = new Padding(5);
            rangeComboBox.StateCommon.Item.Content.ShortText.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rangeComboBox.TabIndex = 8;
            // 
            // headerPanel
            // 
            headerPanel.Controls.Add(backBtn);
            headerPanel.CornerRadius = 20;
            headerPanel.Location = new Point(30, 30);
            headerPanel.Margin = new Padding(60, 30, 60, 30);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(30, 15, 30, 15);
            headerPanel.Size = new Size(751, 70);
            headerPanel.StateCommon.Color1 = SystemColors.Control;
            headerPanel.TabIndex = 0;
            // 
            // backBtn
            // 
            backBtn.Location = new Point(30, 15);
            backBtn.Margin = new Padding(0);
            backBtn.Name = "backBtn";
            backBtn.OverrideDefault.Back.Color1 = Color.Brown;
            backBtn.OverrideDefault.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            backBtn.Size = new Size(40, 40);
            backBtn.StateCommon.Back.Color1 = Color.Brown;
            backBtn.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            backBtn.StateCommon.Border.Rounding = 5F;
            backBtn.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            backBtn.StateCommon.Content.ShortText.Font = new Font("Inter Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backBtn.TabIndex = 2;
            backBtn.Values.DropDownArrowColor = Color.Empty;
            backBtn.Values.Text = "↩";
            // 
            // SaleView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.discount_bg;
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(kryptonPanel1);
            DoubleBuffered = true;
            Name = "SaleView";
            Size = new Size(1059, 675);
            Load += SaleView_Load;
            Resize += SaleView_Resize;
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).EndInit();
            kryptonPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)mainViewPanel).EndInit();
            mainViewPanel.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)salesGrid).EndInit();
            rightPanel.ResumeLayout(false);
            revenueStatPanel.ResumeLayout(false);
            revenueStatPanel.PerformLayout();
            revenueBoxContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)yearlyPanel).EndInit();
            yearlyPanel.ResumeLayout(false);
            yearlyPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dailyPanel).EndInit();
            dailyPanel.ResumeLayout(false);
            dailyPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)monthlyPanel).EndInit();
            monthlyPanel.ResumeLayout(false);
            monthlyPanel.PerformLayout();
            productStatPanel.ResumeLayout(false);
            productStatPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)topProductGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)rangeComboBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)headerPanel).EndInit();
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Controls.RoundedKryptonPanel mainViewPanel;
        private Controls.RoundedKryptonPanel headerPanel;
        private Krypton.Toolkit.KryptonButton backBtn;
        private Panel revenueStatPanel;
        private Panel rightPanel;
        private Controls.RoundedKryptonPanel yearlyPanel;
        private Panel revenueBoxContainer;
        private Controls.RoundedKryptonPanel monthlyPanel;
        private Controls.RoundedKryptonPanel dailyPanel;
        private Panel productStatPanel;
        private Krypton.Toolkit.KryptonComboBox rangeComboBox;
        private Label topProductLabel;
        private Krypton.Toolkit.KryptonDataGridView topProductGrid;
        private Label selectRangeLabel;
        private Label dayLabel;
        private Label dailyRevenueLabel;
        private Label monthLabel;
        private Label monthlyRevenueLabel;
        private Label yearLabel;
        private Label yearlyRevenueLabel;
        private Label label1;
        private Panel leftPanel;
        private Krypton.Toolkit.KryptonDataGridView salesGrid;
        private Label salesLabel;
    }
}
