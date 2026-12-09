namespace cc105_pose_proj.UserControls
{
    partial class OpenSale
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
            headerPanel = new Panel();
            saleCashierLabel = new Label();
            saleDateLabel = new Label();
            saleIdLabel = new Label();
            saleLabel = new Label();
            saleItemGrid = new Krypton.Toolkit.KryptonDataGridView();
            subtotalPanel = new Panel();
            subtotalPriceLabel = new Label();
            subtotalLabel = new Label();
            grandTotalPanel = new Panel();
            totalPriceLabel = new Label();
            grandTotalLabel = new Label();
            discountTotalPanel = new Panel();
            discountAmountLabel = new Label();
            discountTotalLabel = new Label();
            changePanel = new Panel();
            changeAmountLabel = new Label();
            changeLabel = new Label();
            amountPaidPanel = new Panel();
            paidAmountLabel = new Label();
            amountPaidLabel = new Label();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)saleItemGrid).BeginInit();
            subtotalPanel.SuspendLayout();
            grandTotalPanel.SuspendLayout();
            discountTotalPanel.SuspendLayout();
            changePanel.SuspendLayout();
            amountPaidPanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            headerPanel.BackColor = SystemColors.Control;
            headerPanel.Controls.Add(saleCashierLabel);
            headerPanel.Controls.Add(saleDateLabel);
            headerPanel.Controls.Add(saleIdLabel);
            headerPanel.Controls.Add(saleLabel);
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(0, 20, 0, 20);
            headerPanel.Size = new Size(450, 119);
            headerPanel.TabIndex = 0;
            // 
            // saleCashierLabel
            // 
            saleCashierLabel.AutoSize = true;
            saleCashierLabel.Font = new Font("Inter", 12F);
            saleCashierLabel.Location = new Point(162, 83);
            saleCashierLabel.Margin = new Padding(0);
            saleCashierLabel.Name = "saleCashierLabel";
            saleCashierLabel.Size = new Size(149, 23);
            saleCashierLabel.TabIndex = 3;
            saleCashierLabel.Text = "Endfield Industries";
            // 
            // saleDateLabel
            // 
            saleDateLabel.AutoSize = true;
            saleDateLabel.Font = new Font("Inter", 12F);
            saleDateLabel.Location = new Point(162, 65);
            saleDateLabel.Margin = new Padding(0);
            saleDateLabel.Name = "saleDateLabel";
            saleDateLabel.Size = new Size(147, 23);
            saleDateLabel.TabIndex = 2;
            saleDateLabel.Text = "12-12-2026 00:00";
            // 
            // saleIdLabel
            // 
            saleIdLabel.AutoSize = true;
            saleIdLabel.Font = new Font("Inter", 12F);
            saleIdLabel.Location = new Point(193, 47);
            saleIdLabel.Margin = new Padding(0);
            saleIdLabel.Name = "saleIdLabel";
            saleIdLabel.Size = new Size(85, 23);
            saleIdLabel.TabIndex = 1;
            saleIdLabel.Text = "12398587";
            // 
            // saleLabel
            // 
            saleLabel.AutoSize = true;
            saleLabel.Font = new Font("Inter", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            saleLabel.Location = new Point(162, 20);
            saleLabel.Margin = new Padding(0);
            saleLabel.Name = "saleLabel";
            saleLabel.Size = new Size(151, 30);
            saleLabel.TabIndex = 0;
            saleLabel.Text = "Sales Invoice";
            // 
            // saleItemGrid
            // 
            saleItemGrid.AllowUserToAddRows = false;
            saleItemGrid.AllowUserToDeleteRows = false;
            saleItemGrid.AllowUserToResizeRows = false;
            saleItemGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            saleItemGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            saleItemGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            saleItemGrid.BorderStyle = BorderStyle.None;
            saleItemGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            saleItemGrid.Location = new Point(20, 119);
            saleItemGrid.Margin = new Padding(0);
            saleItemGrid.MultiSelect = false;
            saleItemGrid.Name = "saleItemGrid";
            saleItemGrid.ReadOnly = true;
            saleItemGrid.RowHeadersVisible = false;
            saleItemGrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            saleItemGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            saleItemGrid.Size = new Size(410, 292);
            saleItemGrid.StateCommon.Background.Color1 = SystemColors.Control;
            saleItemGrid.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            saleItemGrid.StateCommon.DataCell.Back.Color1 = SystemColors.Control;
            saleItemGrid.StateCommon.DataCell.Border.Color1 = SystemColors.ActiveBorder;
            saleItemGrid.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom;
            saleItemGrid.StateCommon.DataCell.Content.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            saleItemGrid.StateCommon.DataCell.Content.Padding = new Padding(5);
            saleItemGrid.StateCommon.HeaderColumn.Back.Color1 = Color.Goldenrod;
            saleItemGrid.StateCommon.HeaderColumn.Back.Color2 = Color.Goldenrod;
            saleItemGrid.StateCommon.HeaderColumn.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None;
            saleItemGrid.StateCommon.HeaderColumn.Content.Color1 = SystemColors.Control;
            saleItemGrid.StateCommon.HeaderColumn.Content.Font = new Font("Inter", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            saleItemGrid.StateCommon.HeaderRow.Back.Color1 = SystemColors.Control;
            saleItemGrid.StateCommon.HeaderRow.Back.Color2 = SystemColors.Control;
            saleItemGrid.StateSelected.DataCell.Back.Color1 = Color.Wheat;
            saleItemGrid.TabIndex = 1;
            // 
            // subtotalPanel
            // 
            subtotalPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            subtotalPanel.BackColor = SystemColors.Control;
            subtotalPanel.Controls.Add(subtotalPriceLabel);
            subtotalPanel.Controls.Add(subtotalLabel);
            subtotalPanel.Location = new Point(0, 411);
            subtotalPanel.Margin = new Padding(0);
            subtotalPanel.Name = "subtotalPanel";
            subtotalPanel.Padding = new Padding(20, 10, 20, 10);
            subtotalPanel.Size = new Size(450, 39);
            subtotalPanel.TabIndex = 4;
            // 
            // subtotalPriceLabel
            // 
            subtotalPriceLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            subtotalPriceLabel.AutoSize = true;
            subtotalPriceLabel.Font = new Font("Inter", 12F);
            subtotalPriceLabel.Location = new Point(414, 10);
            subtotalPriceLabel.Margin = new Padding(0);
            subtotalPriceLabel.Name = "subtotalPriceLabel";
            subtotalPriceLabel.Size = new Size(19, 23);
            subtotalPriceLabel.TabIndex = 3;
            subtotalPriceLabel.Text = "5";
            // 
            // subtotalLabel
            // 
            subtotalLabel.AutoSize = true;
            subtotalLabel.Font = new Font("Inter", 12F, FontStyle.Bold);
            subtotalLabel.Location = new Point(20, 10);
            subtotalLabel.Margin = new Padding(0);
            subtotalLabel.Name = "subtotalLabel";
            subtotalLabel.Size = new Size(80, 23);
            subtotalLabel.TabIndex = 2;
            subtotalLabel.Text = "Subtotal:";
            // 
            // grandTotalPanel
            // 
            grandTotalPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grandTotalPanel.BackColor = SystemColors.Control;
            grandTotalPanel.Controls.Add(totalPriceLabel);
            grandTotalPanel.Controls.Add(grandTotalLabel);
            grandTotalPanel.Location = new Point(0, 489);
            grandTotalPanel.Margin = new Padding(0);
            grandTotalPanel.Name = "grandTotalPanel";
            grandTotalPanel.Padding = new Padding(20, 10, 20, 10);
            grandTotalPanel.Size = new Size(450, 39);
            grandTotalPanel.TabIndex = 6;
            // 
            // totalPriceLabel
            // 
            totalPriceLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            totalPriceLabel.AutoSize = true;
            totalPriceLabel.Font = new Font("Inter", 12F);
            totalPriceLabel.Location = new Point(414, 11);
            totalPriceLabel.Margin = new Padding(0);
            totalPriceLabel.Name = "totalPriceLabel";
            totalPriceLabel.Size = new Size(19, 23);
            totalPriceLabel.TabIndex = 3;
            totalPriceLabel.Text = "5";
            // 
            // grandTotalLabel
            // 
            grandTotalLabel.AutoSize = true;
            grandTotalLabel.Font = new Font("Inter", 12F, FontStyle.Bold);
            grandTotalLabel.Location = new Point(20, 11);
            grandTotalLabel.Margin = new Padding(0);
            grandTotalLabel.Name = "grandTotalLabel";
            grandTotalLabel.Size = new Size(106, 23);
            grandTotalLabel.TabIndex = 2;
            grandTotalLabel.Text = "Grand Total:";
            // 
            // discountTotalPanel
            // 
            discountTotalPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            discountTotalPanel.BackColor = SystemColors.Control;
            discountTotalPanel.Controls.Add(discountAmountLabel);
            discountTotalPanel.Controls.Add(discountTotalLabel);
            discountTotalPanel.Location = new Point(0, 450);
            discountTotalPanel.Margin = new Padding(0);
            discountTotalPanel.Name = "discountTotalPanel";
            discountTotalPanel.Padding = new Padding(20, 10, 20, 10);
            discountTotalPanel.Size = new Size(450, 39);
            discountTotalPanel.TabIndex = 5;
            // 
            // discountAmountLabel
            // 
            discountAmountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            discountAmountLabel.AutoSize = true;
            discountAmountLabel.Font = new Font("Inter", 12F);
            discountAmountLabel.Location = new Point(414, 11);
            discountAmountLabel.Margin = new Padding(0);
            discountAmountLabel.Name = "discountAmountLabel";
            discountAmountLabel.Size = new Size(19, 23);
            discountAmountLabel.TabIndex = 3;
            discountAmountLabel.Text = "5";
            // 
            // discountTotalLabel
            // 
            discountTotalLabel.AutoSize = true;
            discountTotalLabel.Font = new Font("Inter", 12F, FontStyle.Bold);
            discountTotalLabel.Location = new Point(20, 11);
            discountTotalLabel.Margin = new Padding(0);
            discountTotalLabel.Name = "discountTotalLabel";
            discountTotalLabel.Size = new Size(128, 23);
            discountTotalLabel.TabIndex = 2;
            discountTotalLabel.Text = "Discount Total:";
            // 
            // changePanel
            // 
            changePanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            changePanel.BackColor = SystemColors.Control;
            changePanel.Controls.Add(changeAmountLabel);
            changePanel.Controls.Add(changeLabel);
            changePanel.Location = new Point(0, 567);
            changePanel.Margin = new Padding(0);
            changePanel.Name = "changePanel";
            changePanel.Padding = new Padding(20, 10, 20, 10);
            changePanel.Size = new Size(450, 39);
            changePanel.TabIndex = 8;
            // 
            // changeAmountLabel
            // 
            changeAmountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            changeAmountLabel.AutoSize = true;
            changeAmountLabel.Font = new Font("Inter", 12F);
            changeAmountLabel.Location = new Point(414, 11);
            changeAmountLabel.Margin = new Padding(0);
            changeAmountLabel.Name = "changeAmountLabel";
            changeAmountLabel.Size = new Size(19, 23);
            changeAmountLabel.TabIndex = 3;
            changeAmountLabel.Text = "5";
            // 
            // changeLabel
            // 
            changeLabel.AutoSize = true;
            changeLabel.Font = new Font("Inter", 12F, FontStyle.Bold);
            changeLabel.Location = new Point(20, 11);
            changeLabel.Margin = new Padding(0);
            changeLabel.Name = "changeLabel";
            changeLabel.Size = new Size(76, 23);
            changeLabel.TabIndex = 2;
            changeLabel.Text = "Change:";
            // 
            // amountPaidPanel
            // 
            amountPaidPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            amountPaidPanel.BackColor = SystemColors.Control;
            amountPaidPanel.Controls.Add(paidAmountLabel);
            amountPaidPanel.Controls.Add(amountPaidLabel);
            amountPaidPanel.Location = new Point(0, 528);
            amountPaidPanel.Margin = new Padding(0);
            amountPaidPanel.Name = "amountPaidPanel";
            amountPaidPanel.Padding = new Padding(20, 10, 20, 10);
            amountPaidPanel.Size = new Size(450, 39);
            amountPaidPanel.TabIndex = 7;
            // 
            // paidAmountLabel
            // 
            paidAmountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            paidAmountLabel.AutoSize = true;
            paidAmountLabel.Font = new Font("Inter", 12F);
            paidAmountLabel.Location = new Point(414, 11);
            paidAmountLabel.Margin = new Padding(0);
            paidAmountLabel.Name = "paidAmountLabel";
            paidAmountLabel.Size = new Size(19, 23);
            paidAmountLabel.TabIndex = 3;
            paidAmountLabel.Text = "5";
            // 
            // amountPaidLabel
            // 
            amountPaidLabel.AutoSize = true;
            amountPaidLabel.Font = new Font("Inter", 12F, FontStyle.Bold);
            amountPaidLabel.Location = new Point(20, 11);
            amountPaidLabel.Margin = new Padding(0);
            amountPaidLabel.Name = "amountPaidLabel";
            amountPaidLabel.Size = new Size(115, 23);
            amountPaidLabel.TabIndex = 2;
            amountPaidLabel.Text = "Amount Paid:";
            // 
            // OpenSale
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(changePanel);
            Controls.Add(grandTotalPanel);
            Controls.Add(amountPaidPanel);
            Controls.Add(subtotalPanel);
            Controls.Add(discountTotalPanel);
            Controls.Add(saleItemGrid);
            Controls.Add(headerPanel);
            Name = "OpenSale";
            Padding = new Padding(20, 0, 20, 0);
            Size = new Size(450, 700);
            Resize += OpenSale_Resize;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)saleItemGrid).EndInit();
            subtotalPanel.ResumeLayout(false);
            subtotalPanel.PerformLayout();
            grandTotalPanel.ResumeLayout(false);
            grandTotalPanel.PerformLayout();
            discountTotalPanel.ResumeLayout(false);
            discountTotalPanel.PerformLayout();
            changePanel.ResumeLayout(false);
            changePanel.PerformLayout();
            amountPaidPanel.ResumeLayout(false);
            amountPaidPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel;
        private Label saleIdLabel;
        private Label saleLabel;
        private Label saleCashierLabel;
        private Label saleDateLabel;
        private Krypton.Toolkit.KryptonDataGridView saleItemGrid;
        private Panel subtotalPanel;
        private Label subtotalPriceLabel;
        private Label subtotalLabel;
        private Panel grandTotalPanel;
        private Label totalPriceLabel;
        private Label grandTotalLabel;
        private Panel discountTotalPanel;
        private Label discountAmountLabel;
        private Label discountTotalLabel;
        private Panel changePanel;
        private Label changeAmountLabel;
        private Label changeLabel;
        private Panel amountPaidPanel;
        private Label paidAmountLabel;
        private Label amountPaidLabel;
    }
}
