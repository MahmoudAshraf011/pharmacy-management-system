
namespace PharmacySystem.UI.Reports
{
	partial class SalesInvoicesReportForm
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            footerPanel = new Panel();
            lblSummary = new Label();
            btnClose = new Button();
            btnPrintSummary = new Button();
            btnPrintAll = new Button();
            btnPrintSelected = new Button();
            btnPrintA4 = new Button();
            btnPrintReceipt = new Button();
            btnAddToShortages = new Button();
            headerPanel = new Panel();
            lbltital = new Label();
            filterPanel = new Panel();
            lblFromDate = new Label();
            dtpFromDate = new DateTimePicker();
            lblToDate = new Label();
            dtpToDate = new DateTimePicker();
            lblInvoiceNumber = new Label();
            txtInvoiceNumber = new TextBox();
            btnSearch = new Button();
            lblItemCode = new Label();
            txtItemCode = new TextBox();
            groupBox1 = new GroupBox();
            gridInvoices = new DataGridView();
            groupBox2 = new GroupBox();
            gridInvoiceLines = new DataGridView();
            footerPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            filterPanel.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridInvoices).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridInvoiceLines).BeginInit();
            SuspendLayout();
            // 
            // footerPanel
            // 
            footerPanel.BackColor = Color.Teal;
            footerPanel.Controls.Add(lblSummary);
            footerPanel.Controls.Add(btnClose);
            footerPanel.Controls.Add(btnPrintSummary);
            footerPanel.Controls.Add(btnPrintAll);
            footerPanel.Controls.Add(btnPrintSelected);
            footerPanel.Controls.Add(btnPrintA4);
            footerPanel.Controls.Add(btnPrintReceipt);
            footerPanel.Controls.Add(btnAddToShortages);
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Location = new Point(0, 611);
            footerPanel.Margin = new Padding(3, 4, 3, 4);
            footerPanel.Name = "footerPanel";
            footerPanel.Padding = new Padding(17, 20, 17, 20);
            footerPanel.Size = new Size(1058, 64);
            footerPanel.TabIndex = 1;
            // 
            // lblSummary
            // 
            lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblSummary.ForeColor = Color.White;
            lblSummary.Location = new Point(864, 20);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(165, 24);
            lblSummary.TabIndex = 0;
            lblSummary.Text = "عدد الفواتير: 0 | الإجمالي: 0.00";
            lblSummary.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(192, 0, 192);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(81, 8);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(95, 40);
            btnClose.TabIndex = 28;
            btnClose.Text = "إغلاق";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnPrintSummary
            // 
            btnPrintSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrintSummary.BackColor = Color.FromArgb(96, 125, 139);
            btnPrintSummary.FlatAppearance.BorderSize = 0;
            btnPrintSummary.FlatStyle = FlatStyle.Flat;
            btnPrintSummary.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnPrintSummary.ForeColor = Color.White;
            btnPrintSummary.Location = new Point(182, 8);
            btnPrintSummary.Margin = new Padding(3, 4, 3, 4);
            btnPrintSummary.Name = "btnPrintSummary";
            btnPrintSummary.Size = new Size(95, 40);
            btnPrintSummary.TabIndex = 29;
            btnPrintSummary.Text = "طباعة مختصر";
            btnPrintSummary.UseVisualStyleBackColor = false;
            // 
            // btnPrintAll
            // 
            btnPrintAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrintAll.BackColor = Color.FromArgb(46, 125, 50);
            btnPrintAll.FlatAppearance.BorderSize = 0;
            btnPrintAll.FlatStyle = FlatStyle.Flat;
            btnPrintAll.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnPrintAll.ForeColor = Color.White;
            btnPrintAll.Location = new Point(283, 8);
            btnPrintAll.Margin = new Padding(3, 4, 3, 4);
            btnPrintAll.Name = "btnPrintAll";
            btnPrintAll.Size = new Size(95, 40);
            btnPrintAll.TabIndex = 30;
            btnPrintAll.Text = "طباعة الكل";
            btnPrintAll.UseVisualStyleBackColor = false;
            // 
            // btnPrintSelected
            // 
            btnPrintSelected.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrintSelected.BackColor = Color.FromArgb(255, 152, 0);
            btnPrintSelected.FlatAppearance.BorderSize = 0;
            btnPrintSelected.FlatStyle = FlatStyle.Flat;
            btnPrintSelected.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnPrintSelected.ForeColor = Color.White;
            btnPrintSelected.Location = new Point(384, 8);
            btnPrintSelected.Margin = new Padding(3, 4, 3, 4);
            btnPrintSelected.Name = "btnPrintSelected";
            btnPrintSelected.Size = new Size(103, 40);
            btnPrintSelected.TabIndex = 31;
            btnPrintSelected.Text = "طباعة المحددة";
            btnPrintSelected.UseVisualStyleBackColor = false;
            // 
            // btnPrintA4
            // 
            btnPrintA4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrintA4.BackColor = Color.Silver;
            btnPrintA4.FlatAppearance.BorderSize = 0;
            btnPrintA4.FlatStyle = FlatStyle.Flat;
            btnPrintA4.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnPrintA4.ForeColor = Color.Black;
            btnPrintA4.Location = new Point(493, 8);
            btnPrintA4.Margin = new Padding(3, 4, 3, 4);
            btnPrintA4.Name = "btnPrintA4";
            btnPrintA4.Size = new Size(95, 40);
            btnPrintA4.TabIndex = 32;
            btnPrintA4.Text = "طباعة A4";
            btnPrintA4.UseVisualStyleBackColor = false;
            btnPrintA4.Click += btnPrintA4_Click;
            // 
            // btnPrintReceipt
            // 
            btnPrintReceipt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrintReceipt.BackColor = Color.FromArgb(33, 150, 243);
            btnPrintReceipt.FlatAppearance.BorderSize = 0;
            btnPrintReceipt.FlatStyle = FlatStyle.Flat;
            btnPrintReceipt.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnPrintReceipt.ForeColor = Color.Black;
            btnPrintReceipt.Location = new Point(594, 8);
            btnPrintReceipt.Margin = new Padding(3, 4, 3, 4);
            btnPrintReceipt.Name = "btnPrintReceipt";
            btnPrintReceipt.Size = new Size(95, 40);
            btnPrintReceipt.TabIndex = 33;
            btnPrintReceipt.Text = "طباعة ريسيت";
            btnPrintReceipt.UseVisualStyleBackColor = false;
            btnPrintReceipt.Click += btnPrintReceipt_Click;
            // 
            // btnAddToShortages
            // 
            btnAddToShortages.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddToShortages.BackColor = Color.FromArgb(244, 67, 54);
            btnAddToShortages.FlatAppearance.BorderSize = 0;
            btnAddToShortages.FlatStyle = FlatStyle.Flat;
            btnAddToShortages.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnAddToShortages.ForeColor = Color.White;
            btnAddToShortages.Location = new Point(695, 8);
            btnAddToShortages.Margin = new Padding(3, 4, 3, 4);
            btnAddToShortages.Name = "btnAddToShortages";
            btnAddToShortages.Size = new Size(107, 40);
            btnAddToShortages.TabIndex = 34;
            btnAddToShortages.Text = "إضافة للنواقص";
            btnAddToShortages.UseVisualStyleBackColor = false;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.BorderStyle = BorderStyle.FixedSingle;
            headerPanel.Controls.Add(lbltital);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(8);
            headerPanel.Size = new Size(1058, 40);
            headerPanel.TabIndex = 105;
            // 
            // lbltital
            // 
            lbltital.Anchor = AnchorStyles.None;
            lbltital.AutoSize = true;
            lbltital.BackColor = SystemColors.Window;
            lbltital.Font = new Font("Cairo", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltital.ForeColor = Color.Navy;
            lbltital.Location = new Point(435, 7);
            lbltital.Name = "lbltital";
            lbltital.Size = new Size(192, 36);
            lbltital.TabIndex = 2;
            lbltital.Text = "تقرير فواتير المبيعات";
            lbltital.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // filterPanel
            // 
            filterPanel.BackColor = Color.FromArgb(248, 249, 250);
            filterPanel.BorderStyle = BorderStyle.FixedSingle;
            filterPanel.Controls.Add(lblFromDate);
            filterPanel.Controls.Add(dtpFromDate);
            filterPanel.Controls.Add(lblToDate);
            filterPanel.Controls.Add(dtpToDate);
            filterPanel.Controls.Add(lblInvoiceNumber);
            filterPanel.Controls.Add(txtInvoiceNumber);
            filterPanel.Controls.Add(btnSearch);
            filterPanel.Controls.Add(lblItemCode);
            filterPanel.Controls.Add(txtItemCode);
            filterPanel.Dock = DockStyle.Top;
            filterPanel.Location = new Point(0, 40);
            filterPanel.Margin = new Padding(3, 4, 3, 4);
            filterPanel.Name = "filterPanel";
            filterPanel.Padding = new Padding(17, 20, 17, 20);
            filterPanel.Size = new Size(1058, 105);
            filterPanel.TabIndex = 106;
            // 
            // lblFromDate
            // 
            lblFromDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFromDate.AutoSize = true;
            lblFromDate.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblFromDate.ForeColor = Color.FromArgb(52, 73, 94);
            lblFromDate.Location = new Point(739, 20);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(60, 24);
            lblFromDate.TabIndex = 1;
            lblFromDate.Text = "من تاريخ";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpFromDate.CustomFormat = "dd/MM/yyyy HH:mm tt";
            dtpFromDate.Font = new Font("Cairo", 6F, FontStyle.Bold);
            dtpFromDate.Format = DateTimePickerFormat.Custom;
            dtpFromDate.Location = new Point(564, 18);
            dtpFromDate.Margin = new Padding(3, 4, 3, 4);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(169, 26);
            dtpFromDate.TabIndex = 2;
            dtpFromDate.Value = new DateTime(2025, 9, 16, 0, 12, 0, 0);
            // 
            // lblToDate
            // 
            lblToDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblToDate.ForeColor = Color.FromArgb(52, 73, 94);
            lblToDate.Location = new Point(740, 49);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(59, 24);
            lblToDate.TabIndex = 3;
            lblToDate.Text = "إلى تاريخ";
            // 
            // dtpToDate
            // 
            dtpToDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpToDate.CustomFormat = "dd/MM/yyyy HH:mm tt";
            dtpToDate.Font = new Font("Cairo", 6F, FontStyle.Bold);
            dtpToDate.Format = DateTimePickerFormat.Custom;
            dtpToDate.Location = new Point(564, 52);
            dtpToDate.Margin = new Padding(3, 4, 3, 4);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(169, 26);
            dtpToDate.TabIndex = 4;
            dtpToDate.Value = new DateTime(2025, 9, 17, 23, 59, 11, 0);
            // 
            // lblInvoiceNumber
            // 
            lblInvoiceNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblInvoiceNumber.AutoSize = true;
            lblInvoiceNumber.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblInvoiceNumber.Location = new Point(947, 18);
            lblInvoiceNumber.Name = "lblInvoiceNumber";
            lblInvoiceNumber.Size = new Size(80, 24);
            lblInvoiceNumber.TabIndex = 5;
            lblInvoiceNumber.Text = "رقم الفاتورة";
            // 
            // txtInvoiceNumber
            // 
            txtInvoiceNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtInvoiceNumber.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtInvoiceNumber.Location = new Point(812, 15);
            txtInvoiceNumber.Margin = new Padding(3, 4, 3, 4);
            txtInvoiceNumber.Name = "txtInvoiceNumber";
            txtInvoiceNumber.Size = new Size(129, 32);
            txtInvoiceNumber.TabIndex = 6;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = Color.FromArgb(33, 150, 243);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(393, 32);
            btnSearch.Margin = new Padding(3, 4, 3, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(137, 47);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "بحث";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click_1;
            // 
            // lblItemCode
            // 
            lblItemCode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblItemCode.AutoSize = true;
            lblItemCode.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblItemCode.Location = new Point(954, 54);
            lblItemCode.Name = "lblItemCode";
            lblItemCode.Size = new Size(73, 24);
            lblItemCode.TabIndex = 17;
            lblItemCode.Text = "كود الصنف";
            // 
            // txtItemCode
            // 
            txtItemCode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtItemCode.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtItemCode.Location = new Point(812, 51);
            txtItemCode.Margin = new Padding(3, 4, 3, 4);
            txtItemCode.Name = "txtItemCode";
            txtItemCode.Size = new Size(128, 32);
            txtItemCode.TabIndex = 18;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(gridInvoices);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(0, 145);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1058, 466);
            groupBox1.TabIndex = 113;
            groupBox1.TabStop = false;
            groupBox1.Text = "الفواتير   ";
            // 
            // gridInvoices
            // 
            gridInvoices.AllowUserToAddRows = false;
            gridInvoices.AllowUserToDeleteRows = false;
            gridInvoices.AllowUserToOrderColumns = true;
            gridInvoices.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 250);
            dataGridViewCellStyle1.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gridInvoices.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            gridInvoices.BackgroundColor = Color.White;
            gridInvoices.BorderStyle = BorderStyle.Fixed3D;
            gridInvoices.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.PaleTurquoise;
            dataGridViewCellStyle2.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(156, 39, 176);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            gridInvoices.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            gridInvoices.ColumnHeadersHeight = 40;
            gridInvoices.Dock = DockStyle.Fill;
            gridInvoices.EnableHeadersVisualStyles = false;
            gridInvoices.GridColor = Color.FromArgb(220, 220, 220);
            gridInvoices.Location = new Point(3, 28);
            gridInvoices.Margin = new Padding(3, 4, 3, 4);
            gridInvoices.Name = "gridInvoices";
            gridInvoices.RightToLeft = RightToLeft.Yes;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            gridInvoices.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            gridInvoices.RowHeadersVisible = false;
            gridInvoices.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            gridInvoices.RowsDefaultCellStyle = dataGridViewCellStyle4;
            gridInvoices.RowTemplate.Height = 30;
            gridInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridInvoices.Size = new Size(1052, 435);
            gridInvoices.TabIndex = 111;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(gridInvoiceLines);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            groupBox2.Location = new Point(0, 393);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1058, 218);
            groupBox2.TabIndex = 114;
            groupBox2.TabStop = false;
            groupBox2.Text = "الاصناف";
            // 
            // gridInvoiceLines
            // 
            gridInvoiceLines.AllowUserToAddRows = false;
            gridInvoiceLines.AllowUserToDeleteRows = false;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(248, 249, 250);
            dataGridViewCellStyle5.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            gridInvoiceLines.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            gridInvoiceLines.BackgroundColor = Color.White;
            gridInvoiceLines.BorderStyle = BorderStyle.Fixed3D;
            gridInvoiceLines.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.PaleTurquoise;
            dataGridViewCellStyle6.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(156, 39, 176);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            gridInvoiceLines.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            gridInvoiceLines.ColumnHeadersHeight = 40;
            gridInvoiceLines.Dock = DockStyle.Fill;
            gridInvoiceLines.EnableHeadersVisualStyles = false;
            gridInvoiceLines.GridColor = Color.FromArgb(220, 220, 220);
            gridInvoiceLines.Location = new Point(3, 28);
            gridInvoiceLines.Margin = new Padding(3, 4, 3, 4);
            gridInvoiceLines.Name = "gridInvoiceLines";
            gridInvoiceLines.RightToLeft = RightToLeft.Yes;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = SystemColors.Control;
            dataGridViewCellStyle7.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            gridInvoiceLines.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            gridInvoiceLines.RowHeadersVisible = false;
            gridInvoiceLines.RowHeadersWidth = 51;
            dataGridViewCellStyle8.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            gridInvoiceLines.RowsDefaultCellStyle = dataGridViewCellStyle8;
            gridInvoiceLines.RowTemplate.Height = 30;
            gridInvoiceLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridInvoiceLines.Size = new Size(1052, 187);
            gridInvoiceLines.TabIndex = 111;
            // 
            // SalesInvoicesReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 248, 255);
            ClientSize = new Size(1058, 675);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(filterPanel);
            Controls.Add(headerPanel);
            Controls.Add(footerPanel);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "SalesInvoicesReportForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "تقرير فواتير المبيعات";
            Load += SalesInvoicesReportForm_Load;
            footerPanel.ResumeLayout(false);
            footerPanel.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridInvoices).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridInvoiceLines).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label lblSummary;
		private Panel footerPanel;
		private Button btnClose;
		private Button btnPrintSummary;
		private Button btnPrintAll;
		private Button btnPrintSelected;
		private Button btnPrintA4;
		private Button btnPrintReceipt;
		private Button btnAddToShortages;
        private Label label1;
        private Panel headerPanel;
        private Label lbltital;
        private Panel filterPanel;
        private Label lblFromDate;
        private DateTimePicker dtpFromDate;
        private Label lblToDate;
        private DateTimePicker dtpToDate;
        private Label lblInvoiceNumber;
        private TextBox txtInvoiceNumber;
        private Button btnSearch;
        private Label lblItemCode;
        private TextBox txtItemCode;
        private GroupBox groupBox1;
        private DataGridView gridInvoices;
        private GroupBox groupBox2;
        private DataGridView gridInvoiceLines;
    }
}
