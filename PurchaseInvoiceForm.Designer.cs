namespace PharmacySystem.UI.Purchases
{
    partial class PurchaseInvoiceForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            headerPanel = new Panel();
            lblTitle = new Label();
            lblInvoiceDate = new Label();
            dtpInvoiceDate = new DateTimePicker();
            lblInvoiceNumber = new Label();
            txtInvoiceNumber = new TextBox();
            lblSupplier = new Label();
            txtSupplierId = new TextBox();
            txtSupplierName = new TextBox();
            btnPickSupplier = new Button();
            lblWarehouse = new Label();
            txtWarehouseId = new TextBox();
            cmbWarehouses = new ComboBox();
            lblPaymentSystem = new Label();
            cmbPaymentSystem = new ComboBox();
            lblSerial = new Label();
            txtSerial = new TextBox();
            lblInvoiceNotes = new Label();
            txtInvoiceNotes = new TextBox();
            leftMenuPanel = new Panel();
            btnNew = new Button();
            btnSave = new Button();
            btnSuspend = new Button();
            btnPrint = new Button();
            btnRetrieve = new Button();
            btnNewRow = new Button();
            btnDeleteRow = new Button();
            btnIncompleteInvoices = new Button();
            btnClose = new Button();
            panelTotals = new Panel();
            panelMain = new Panel();
            gridDetails = new DataGridView();
            colItemCode = new DataGridViewTextBoxColumn();
            colItemName = new DataGridViewTextBoxColumn();
            colUnitId = new DataGridViewComboBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colPurchasePrice = new DataGridViewTextBoxColumn();
            colExpiry = new DataGridViewTextBoxColumn();
            colLineTotal = new DataGridViewTextBoxColumn();
            panelItemEntry = new FlowLayoutPanel();
            gridHeader = new DataGridView();
            colItemCount = new DataGridViewTextBoxColumn();
            colTotalValue = new DataGridViewTextBoxColumn();
            colDiscountValue = new DataGridViewTextBoxColumn();
            colDiscountPercent = new DataGridViewTextBoxColumn();
            colNetTotal = new DataGridViewTextBoxColumn();
            colNotes = new DataGridViewTextBoxColumn();
            headerPanel.SuspendLayout();
            leftMenuPanel.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDetails).BeginInit();
            panelItemEntry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridHeader).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(248, 249, 250);
            headerPanel.BorderStyle = BorderStyle.FixedSingle;
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblInvoiceDate);
            headerPanel.Controls.Add(dtpInvoiceDate);
            headerPanel.Controls.Add(lblInvoiceNumber);
            headerPanel.Controls.Add(txtInvoiceNumber);
            headerPanel.Controls.Add(lblSupplier);
            headerPanel.Controls.Add(txtSupplierId);
            headerPanel.Controls.Add(txtSupplierName);
            headerPanel.Controls.Add(btnPickSupplier);
            headerPanel.Controls.Add(lblWarehouse);
            headerPanel.Controls.Add(txtWarehouseId);
            headerPanel.Controls.Add(cmbWarehouses);
            headerPanel.Controls.Add(lblPaymentSystem);
            headerPanel.Controls.Add(cmbPaymentSystem);
            headerPanel.Controls.Add(lblSerial);
            headerPanel.Controls.Add(txtSerial);
            headerPanel.Controls.Add(lblInvoiceNotes);
            headerPanel.Controls.Add(txtInvoiceNotes);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(3, 4, 3, 4);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(9, 11, 9, 11);
            headerPanel.RightToLeft = RightToLeft.Yes;
            headerPanel.Size = new Size(1137, 244);
            headerPanel.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Cairo", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(0, 0, 192);
            lblTitle.Location = new Point(9, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1117, 34);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "فاتورة مشتريات";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblInvoiceDate
            // 
            lblInvoiceDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblInvoiceDate.AutoSize = true;
            lblInvoiceDate.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblInvoiceDate.Location = new Point(1033, 63);
            lblInvoiceDate.Name = "lblInvoiceDate";
            lblInvoiceDate.Size = new Size(87, 24);
            lblInvoiceDate.TabIndex = 15;
            lblInvoiceDate.Text = "تاريخ الفاتورة";
            // 
            // dtpInvoiceDate
            // 
            dtpInvoiceDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpInvoiceDate.CustomFormat = "dd/MM/yyyy HH:mm tt";
            dtpInvoiceDate.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            dtpInvoiceDate.Format = DateTimePickerFormat.Short;
            dtpInvoiceDate.Location = new Point(840, 66);
            dtpInvoiceDate.Margin = new Padding(3, 4, 3, 4);
            dtpInvoiceDate.Name = "dtpInvoiceDate";
            dtpInvoiceDate.Size = new Size(174, 32);
            dtpInvoiceDate.TabIndex = 16;
            dtpInvoiceDate.Value = new DateTime(2025, 9, 17, 0, 0, 0, 0);
            // 
            // lblInvoiceNumber
            // 
            lblInvoiceNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblInvoiceNumber.AutoSize = true;
            lblInvoiceNumber.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblInvoiceNumber.Location = new Point(1043, 106);
            lblInvoiceNumber.Name = "lblInvoiceNumber";
            lblInvoiceNumber.Size = new Size(80, 24);
            lblInvoiceNumber.TabIndex = 9;
            lblInvoiceNumber.Text = "رقم الفاتورة";
            // 
            // txtInvoiceNumber
            // 
            txtInvoiceNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtInvoiceNumber.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtInvoiceNumber.Location = new Point(845, 106);
            txtInvoiceNumber.Margin = new Padding(3, 4, 3, 4);
            txtInvoiceNumber.Name = "txtInvoiceNumber";
            txtInvoiceNumber.Size = new Size(169, 32);
            txtInvoiceNumber.TabIndex = 10;
            // 
            // lblSupplier
            // 
            lblSupplier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSupplier.AutoSize = true;
            lblSupplier.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblSupplier.Location = new Point(1075, 146);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(45, 24);
            lblSupplier.TabIndex = 101;
            lblSupplier.Text = "المورد";
            // 
            // txtSupplierId
            // 
            txtSupplierId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSupplierId.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtSupplierId.Location = new Point(907, 146);
            txtSupplierId.Margin = new Padding(3, 4, 3, 4);
            txtSupplierId.Name = "txtSupplierId";
            txtSupplierId.Size = new Size(107, 32);
            txtSupplierId.TabIndex = 103;
            // 
            // txtSupplierName
            // 
            txtSupplierName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSupplierName.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtSupplierName.Location = new Point(685, 146);
            txtSupplierName.Margin = new Padding(3, 4, 3, 4);
            txtSupplierName.Name = "txtSupplierName";
            txtSupplierName.Size = new Size(169, 32);
            txtSupplierName.TabIndex = 104;
            // 
            // btnPickSupplier
            // 
            btnPickSupplier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPickSupplier.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnPickSupplier.Location = new Point(582, 146);
            btnPickSupplier.Margin = new Padding(3, 4, 3, 4);
            btnPickSupplier.Name = "btnPickSupplier";
            btnPickSupplier.Size = new Size(107, 31);
            btnPickSupplier.TabIndex = 105;
            btnPickSupplier.Text = "اختر مورد";
            btnPickSupplier.UseVisualStyleBackColor = true;
            btnPickSupplier.Click += btnPickSupplier_Click;
            // 
            // lblWarehouse
            // 
            lblWarehouse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblWarehouse.AutoSize = true;
            lblWarehouse.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblWarehouse.Location = new Point(507, 67);
            lblWarehouse.Name = "lblWarehouse";
            lblWarehouse.Size = new Size(49, 24);
            lblWarehouse.TabIndex = 2;
            lblWarehouse.Text = "المخزن";
            // 
            // txtWarehouseId
            // 
            txtWarehouseId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtWarehouseId.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtWarehouseId.Location = new Point(383, 67);
            txtWarehouseId.Margin = new Padding(3, 4, 3, 4);
            txtWarehouseId.Name = "txtWarehouseId";
            txtWarehouseId.Size = new Size(107, 32);
            txtWarehouseId.TabIndex = 102;
            // 
            // cmbWarehouses
            // 
            cmbWarehouses.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbWarehouses.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWarehouses.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            cmbWarehouses.FormattingEnabled = true;
            cmbWarehouses.Location = new Point(252, 67);
            cmbWarehouses.Margin = new Padding(3, 4, 3, 4);
            cmbWarehouses.Name = "cmbWarehouses";
            cmbWarehouses.Size = new Size(107, 32);
            cmbWarehouses.TabIndex = 101;
            // 
            // lblPaymentSystem
            // 
            lblPaymentSystem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPaymentSystem.AutoSize = true;
            lblPaymentSystem.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblPaymentSystem.Location = new Point(507, 107);
            lblPaymentSystem.Name = "lblPaymentSystem";
            lblPaymentSystem.Size = new Size(102, 24);
            lblPaymentSystem.TabIndex = 11;
            lblPaymentSystem.Text = "نظام السداد اجل";
            // 
            // cmbPaymentSystem
            // 
            cmbPaymentSystem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbPaymentSystem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentSystem.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            cmbPaymentSystem.FormattingEnabled = true;
            cmbPaymentSystem.Location = new Point(252, 107);
            cmbPaymentSystem.Margin = new Padding(3, 4, 3, 4);
            cmbPaymentSystem.Name = "cmbPaymentSystem";
            cmbPaymentSystem.Size = new Size(238, 32);
            cmbPaymentSystem.TabIndex = 12;
            // 
            // lblSerial
            // 
            lblSerial.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSerial.AutoSize = true;
            lblSerial.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblSerial.Location = new Point(507, 147);
            lblSerial.Name = "lblSerial";
            lblSerial.Size = new Size(66, 24);
            lblSerial.TabIndex = 7;
            lblSerial.Text = "المسلسل";
            // 
            // txtSerial
            // 
            txtSerial.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSerial.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtSerial.Location = new Point(252, 147);
            txtSerial.Margin = new Padding(3, 4, 3, 4);
            txtSerial.Name = "txtSerial";
            txtSerial.ReadOnly = true;
            txtSerial.Size = new Size(238, 32);
            txtSerial.TabIndex = 8;
            txtSerial.Text = "2523";
            // 
            // lblInvoiceNotes
            // 
            lblInvoiceNotes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblInvoiceNotes.AutoSize = true;
            lblInvoiceNotes.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblInvoiceNotes.Location = new Point(840, 186);
            lblInvoiceNotes.Name = "lblInvoiceNotes";
            lblInvoiceNotes.Size = new Size(110, 24);
            lblInvoiceNotes.TabIndex = 17;
            lblInvoiceNotes.Text = "ملاحظات الفاتورة";
            // 
            // txtInvoiceNotes
            // 
            txtInvoiceNotes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtInvoiceNotes.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtInvoiceNotes.Location = new Point(582, 186);
            txtInvoiceNotes.Margin = new Padding(3, 4, 3, 4);
            txtInvoiceNotes.Multiline = true;
            txtInvoiceNotes.Name = "txtInvoiceNotes";
            txtInvoiceNotes.Size = new Size(432, 52);
            txtInvoiceNotes.TabIndex = 18;
            // 
            // leftMenuPanel
            // 
            leftMenuPanel.BackColor = Color.FromArgb(52, 73, 94);
            leftMenuPanel.BorderStyle = BorderStyle.FixedSingle;
            leftMenuPanel.Controls.Add(btnNew);
            leftMenuPanel.Controls.Add(btnSave);
            leftMenuPanel.Controls.Add(btnSuspend);
            leftMenuPanel.Controls.Add(btnPrint);
            leftMenuPanel.Controls.Add(btnRetrieve);
            leftMenuPanel.Controls.Add(btnNewRow);
            leftMenuPanel.Controls.Add(btnDeleteRow);
            leftMenuPanel.Controls.Add(btnIncompleteInvoices);
            leftMenuPanel.Controls.Add(btnClose);
            leftMenuPanel.Dock = DockStyle.Right;
            leftMenuPanel.Location = new Point(1137, 0);
            leftMenuPanel.Margin = new Padding(3, 4, 3, 4);
            leftMenuPanel.Name = "leftMenuPanel";
            leftMenuPanel.Padding = new Padding(9, 11, 9, 11);
            leftMenuPanel.Size = new Size(178, 705);
            leftMenuPanel.TabIndex = 1;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(46, 125, 50);
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(11, 27);
            btnNew.Margin = new Padding(3, 4, 3, 4);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(160, 47);
            btnNew.TabIndex = 50;
            btnNew.Text = "جديد";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(33, 150, 243);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(11, 87);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 47);
            btnSave.TabIndex = 51;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnSuspend
            // 
            btnSuspend.BackColor = Color.FromArgb(255, 152, 0);
            btnSuspend.FlatAppearance.BorderSize = 0;
            btnSuspend.FlatStyle = FlatStyle.Flat;
            btnSuspend.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSuspend.ForeColor = Color.White;
            btnSuspend.Location = new Point(11, 147);
            btnSuspend.Margin = new Padding(3, 4, 3, 4);
            btnSuspend.Name = "btnSuspend";
            btnSuspend.Size = new Size(160, 47);
            btnSuspend.TabIndex = 52;
            btnSuspend.Text = "تعليق الفاتورة";
            btnSuspend.UseVisualStyleBackColor = false;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(96, 125, 139);
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(11, 207);
            btnPrint.Margin = new Padding(3, 4, 3, 4);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(160, 47);
            btnPrint.TabIndex = 53;
            btnPrint.Text = "طباعة";
            btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnRetrieve
            // 
            btnRetrieve.BackColor = Color.FromArgb(156, 39, 176);
            btnRetrieve.FlatAppearance.BorderSize = 0;
            btnRetrieve.FlatStyle = FlatStyle.Flat;
            btnRetrieve.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRetrieve.ForeColor = Color.White;
            btnRetrieve.Location = new Point(11, 267);
            btnRetrieve.Margin = new Padding(3, 4, 3, 4);
            btnRetrieve.Name = "btnRetrieve";
            btnRetrieve.Size = new Size(160, 47);
            btnRetrieve.TabIndex = 54;
            btnRetrieve.Text = "استرجاع";
            btnRetrieve.UseVisualStyleBackColor = false;
            btnRetrieve.Click += btnRetrieve_Click;
            // 
            // btnNewRow
            // 
            btnNewRow.BackColor = Color.FromArgb(255, 152, 0);
            btnNewRow.FlatAppearance.BorderSize = 0;
            btnNewRow.FlatStyle = FlatStyle.Flat;
            btnNewRow.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNewRow.ForeColor = Color.White;
            btnNewRow.Location = new Point(11, 328);
            btnNewRow.Margin = new Padding(3, 4, 3, 4);
            btnNewRow.Name = "btnNewRow";
            btnNewRow.Size = new Size(160, 47);
            btnNewRow.TabIndex = 56;
            btnNewRow.Text = "سطر جديد";
            btnNewRow.UseVisualStyleBackColor = false;
            btnNewRow.Click += btnNewRow_Click;
            // 
            // btnDeleteRow
            // 
            btnDeleteRow.BackColor = Color.FromArgb(244, 67, 54);
            btnDeleteRow.FlatAppearance.BorderSize = 0;
            btnDeleteRow.FlatStyle = FlatStyle.Flat;
            btnDeleteRow.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteRow.ForeColor = Color.White;
            btnDeleteRow.Location = new Point(11, 388);
            btnDeleteRow.Margin = new Padding(3, 4, 3, 4);
            btnDeleteRow.Name = "btnDeleteRow";
            btnDeleteRow.Size = new Size(160, 47);
            btnDeleteRow.TabIndex = 57;
            btnDeleteRow.Text = "حذف سطر";
            btnDeleteRow.UseVisualStyleBackColor = false;
            btnDeleteRow.Click += btnDeleteRow_Click;
            // 
            // btnIncompleteInvoices
            // 
            btnIncompleteInvoices.BackColor = Color.FromArgb(156, 39, 176);
            btnIncompleteInvoices.FlatAppearance.BorderSize = 0;
            btnIncompleteInvoices.FlatStyle = FlatStyle.Flat;
            btnIncompleteInvoices.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIncompleteInvoices.ForeColor = Color.White;
            btnIncompleteInvoices.Location = new Point(11, 448);
            btnIncompleteInvoices.Margin = new Padding(3, 4, 3, 4);
            btnIncompleteInvoices.Name = "btnIncompleteInvoices";
            btnIncompleteInvoices.Size = new Size(160, 47);
            btnIncompleteInvoices.TabIndex = 58;
            btnIncompleteInvoices.Text = "فواتير غير مكتملة";
            btnIncompleteInvoices.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(158, 158, 158);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(11, 508);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(160, 47);
            btnClose.TabIndex = 59;
            btnClose.Text = "إغلاق";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // panelTotals
            // 
            panelTotals.Dock = DockStyle.Bottom;
            panelTotals.Location = new Point(0, 618);
            panelTotals.Margin = new Padding(3, 4, 3, 4);
            panelTotals.Name = "panelTotals";
            panelTotals.Padding = new Padding(9, 11, 9, 11);
            panelTotals.Size = new Size(1137, 87);
            panelTotals.TabIndex = 2;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(gridDetails);
            panelMain.Controls.Add(panelItemEntry);
            panelMain.Controls.Add(headerPanel);
            panelMain.Controls.Add(panelTotals);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Margin = new Padding(3, 4, 3, 4);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1137, 705);
            panelMain.TabIndex = 4;
            // 
            // gridDetails
            // 
            gridDetails.AllowUserToAddRows = false;
            gridDetails.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 250);
            gridDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            gridDetails.BackgroundColor = Color.White;
            gridDetails.BorderStyle = BorderStyle.Fixed3D;
            gridDetails.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(33, 150, 243);
            dataGridViewCellStyle2.Font = new Font("Cairo", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(156, 39, 176);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            gridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            gridDetails.ColumnHeadersHeight = 40;
            gridDetails.Columns.AddRange(new DataGridViewColumn[] { colItemCode, colItemName, colUnitId, colQuantity, colPurchasePrice, colExpiry, colLineTotal });
            gridDetails.Dock = DockStyle.Fill;
            gridDetails.EnableHeadersVisualStyles = false;
            gridDetails.GridColor = Color.FromArgb(220, 220, 220);
            gridDetails.Location = new Point(0, 379);
            gridDetails.Margin = new Padding(3, 4, 3, 4);
            gridDetails.Name = "gridDetails";
            gridDetails.RightToLeft = RightToLeft.Yes;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Cairo", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            gridDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            gridDetails.RowHeadersVisible = false;
            gridDetails.RowHeadersWidth = 51;
            gridDetails.RowTemplate.Height = 30;
            gridDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDetails.Size = new Size(1137, 239);
            gridDetails.TabIndex = 0;
            gridDetails.CellDoubleClick += gridDetails_CellDoubleClick;
            gridDetails.CellEndEdit += gridDetails_CellEndEdit;
            gridDetails.KeyDown += gridDetails_KeyDown;
            // 
            // colItemCode
            // 
            colItemCode.DataPropertyName = "Item.Code";
            colItemCode.HeaderText = "كود الصنف";
            colItemCode.MinimumWidth = 6;
            colItemCode.Name = "colItemCode";
            colItemCode.Width = 125;
            // 
            // colItemName
            // 
            colItemName.DataPropertyName = "Item.Name";
            colItemName.HeaderText = "اسم الصنف";
            colItemName.MinimumWidth = 6;
            colItemName.Name = "colItemName";
            colItemName.Width = 125;
            // 
            // colUnitId
            // 
            colUnitId.DataPropertyName = "ItemUnit.Unit.Name";
            colUnitId.HeaderText = "الوحدة";
            colUnitId.MinimumWidth = 6;
            colUnitId.Name = "colUnitId";
            colUnitId.Resizable = DataGridViewTriState.True;
            colUnitId.SortMode = DataGridViewColumnSortMode.Automatic;
            colUnitId.Width = 125;
            // 
            // colQuantity
            // 
            colQuantity.DataPropertyName = "Quantity";
            colQuantity.HeaderText = "الكمية";
            colQuantity.MinimumWidth = 6;
            colQuantity.Name = "colQuantity";
            colQuantity.Width = 125;
            // 
            // colPurchasePrice
            // 
            colPurchasePrice.DataPropertyName = "PurchasePrice";
            colPurchasePrice.HeaderText = "سعر الشراء";
            colPurchasePrice.MinimumWidth = 6;
            colPurchasePrice.Name = "colPurchasePrice";
            colPurchasePrice.Width = 125;
            // 
            // colExpiry
            // 
            colExpiry.DataPropertyName = "StockBatch.ExpiryDate";
            colExpiry.HeaderText = "تاريخ الصلاحية";
            colExpiry.MinimumWidth = 6;
            colExpiry.Name = "colExpiry";
            colExpiry.Width = 125;
            // 
            // colLineTotal
            // 
            colLineTotal.DataPropertyName = "LineTotal";
            colLineTotal.HeaderText = "الإجمالي";
            colLineTotal.MinimumWidth = 6;
            colLineTotal.Name = "colLineTotal";
            colLineTotal.Width = 125;
            // 
            // panelItemEntry
            // 
            panelItemEntry.Controls.Add(gridHeader);
            panelItemEntry.Dock = DockStyle.Top;
            panelItemEntry.Location = new Point(0, 244);
            panelItemEntry.Margin = new Padding(3, 4, 3, 4);
            panelItemEntry.Name = "panelItemEntry";
            panelItemEntry.Padding = new Padding(9, 11, 9, 11);
            panelItemEntry.Size = new Size(1137, 135);
            panelItemEntry.TabIndex = 4;
            // 
            // gridHeader
            // 
            gridHeader.AllowUserToAddRows = false;
            gridHeader.AllowUserToDeleteRows = false;
            gridHeader.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            gridHeader.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHeader.BackgroundColor = Color.White;
            gridHeader.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(40, 167, 69);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(46, 125, 50);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            gridHeader.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            gridHeader.ColumnHeadersHeight = 40;
            gridHeader.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridHeader.Columns.AddRange(new DataGridViewColumn[] { colItemCount, colTotalValue, colDiscountValue, colDiscountPercent, colNetTotal, colNotes });
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = SystemColors.Window;
            dataGridViewCellStyle10.Font = new Font("Cairo", 9F, FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle10.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            gridHeader.DefaultCellStyle = dataGridViewCellStyle10;
            gridHeader.EnableHeadersVisualStyles = false;
            gridHeader.GridColor = Color.FromArgb(200, 200, 200);
            gridHeader.Location = new Point(-287, 14);
            gridHeader.Margin = new Padding(5, 3, 5, 3);
            gridHeader.MultiSelect = false;
            gridHeader.Name = "gridHeader";
            gridHeader.RightToLeft = RightToLeft.Yes;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = Color.White;
            dataGridViewCellStyle11.Font = new Font("Cairo", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle11.ForeColor = Color.Black;
            dataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(200, 230, 255);
            dataGridViewCellStyle11.SelectionForeColor = Color.Black;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            gridHeader.RowHeadersDefaultCellStyle = dataGridViewCellStyle11;
            gridHeader.RowHeadersVisible = false;
            gridHeader.RowHeadersWidth = 51;
            gridHeader.RowTemplate.Height = 35;
            gridHeader.ScrollBars = ScrollBars.Horizontal;
            gridHeader.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridHeader.Size = new Size(1401, 89);
            gridHeader.TabIndex = 113;
            gridHeader.CellContentClick += gridHeader_CellContentClick;
            gridHeader.CellValueChanged += gridHeader_CellValueChanged;
            // 
            // colItemCount
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(33, 150, 243);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(156, 39, 176);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            colItemCount.DefaultCellStyle = dataGridViewCellStyle5;
            colItemCount.HeaderText = "عدد الاصناف";
            colItemCount.MinimumWidth = 6;
            colItemCount.Name = "colItemCount";
            colItemCount.ReadOnly = true;
            // 
            // colTotalValue
            // 
            colTotalValue.DefaultCellStyle = dataGridViewCellStyle4;
            colTotalValue.HeaderText = "الاجمالى";
            colTotalValue.MinimumWidth = 6;
            colTotalValue.Name = "colTotalValue";
            colTotalValue.ReadOnly = true;
            // 
            // colDiscountValue
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDiscountValue.DefaultCellStyle = dataGridViewCellStyle6;
            colDiscountValue.HeaderText = "خصم ق";
            colDiscountValue.MinimumWidth = 6;
            colDiscountValue.Name = "colDiscountValue";
            // 
            // colDiscountPercent
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDiscountPercent.DefaultCellStyle = dataGridViewCellStyle7;
            colDiscountPercent.HeaderText = "خصم ن";
            colDiscountPercent.MinimumWidth = 6;
            colDiscountPercent.Name = "colDiscountPercent";
            // 
            // colNetTotal
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colNetTotal.DefaultCellStyle = dataGridViewCellStyle8;
            colNetTotal.HeaderText = "الصافى";
            colNetTotal.MinimumWidth = 6;
            colNetTotal.Name = "colNetTotal";
            colNetTotal.ReadOnly = true;
            // 
            // colNotes
            // 
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colNotes.DefaultCellStyle = dataGridViewCellStyle9;
            colNotes.FillWeight = 200F;
            colNotes.HeaderText = "ملاحظات";
            colNotes.MinimumWidth = 6;
            colNotes.Name = "colNotes";
            // 
            // PurchaseInvoiceForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1315, 705);
            Controls.Add(panelMain);
            Controls.Add(leftMenuPanel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "PurchaseInvoiceForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "فاتورة مشتريات";
            Load += PurchaseInvoiceForm_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            leftMenuPanel.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridDetails).EndInit();
            panelItemEntry.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridHeader).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private Panel headerPanel;
        private Panel leftMenuPanel;
        private Panel panelTotals;
        private Label lblTitle;
        private Label lblWarehouse;
        private Label lblInvoiceDate;
        private DateTimePicker dtpInvoiceDate;
        private Label lblInvoiceNumber;
        private TextBox txtInvoiceNumber;
        private Label lblPaymentSystem;
        private ComboBox cmbPaymentSystem;
        private Label lblSerial;
        private TextBox txtSerial;
        private Label lblInvoiceNotes;
        private Button btnNew;
        private Button btnSave;
        private Button btnSuspend;
        private Button btnPrint;
        private Button btnRetrieve;
        private Button btnNewRow;
        private Button btnDeleteRow;
        private Button btnIncompleteInvoices;
        private Button btnClose;
        private TextBox txtInvoiceNotes;
        private Panel panelMain;
        private DataGridView gridDetails;
        private Button btnPickSupplier;
        private Label lblSupplier;
        private TextBox txtSupplierId;
        private TextBox txtSupplierName;
        private TextBox txtWarehouseId;
        private ComboBox cmbWarehouses;
        private FlowLayoutPanel panelItemEntry;
        private DataGridView gridHeader;
        private DataGridViewTextBoxColumn colItemCount;
        private DataGridViewTextBoxColumn colTotalValue;
        private DataGridViewTextBoxColumn colDiscountValue;
        private DataGridViewTextBoxColumn colDiscountPercent;
        private DataGridViewTextBoxColumn colNetTotal;
        private DataGridViewTextBoxColumn colNotes;
        private DataGridViewTextBoxColumn colItemCode;
        private DataGridViewTextBoxColumn colItemName;
        private DataGridViewComboBoxColumn colUnitId;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colPurchasePrice;
        private DataGridViewTextBoxColumn colExpiry;
        private DataGridViewTextBoxColumn colLineTotal;
    }
}
