namespace PharmacySystem.UI.Sales
{
	partial class SalesInvoiceForm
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
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            panMain = new Panel();
            bottomPanel = new Panel();
            gridDetails = new DataGridView();
            colItemCode = new DataGridViewTextBoxColumn();
            colItemName = new DataGridViewTextBoxColumn();
            colExpiryDate = new DataGridViewComboBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colUnitId = new DataGridViewComboBoxColumn();
            item_stock = new DataGridViewTextBoxColumn();
            colSalesPrice = new DataGridViewTextBoxColumn();
            colLineTotal = new DataGridViewTextBoxColumn();
            topPanel = new Panel();
            gridHeader = new DataGridView();
            colItemCount = new DataGridViewTextBoxColumn();
            colTotalValue = new DataGridViewTextBoxColumn();
            colDiscountValue = new DataGridViewTextBoxColumn();
            colDiscountPercent = new DataGridViewTextBoxColumn();
            colNetTotal = new DataGridViewTextBoxColumn();
            colNotes = new DataGridViewTextBoxColumn();
            headerPanel = new Panel();
            panel3 = new Panel();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            txtBalance = new TextBox();
            lblBalance = new Label();
            lblSupplier = new Label();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            btnPickCustomer = new Button();
            panel2 = new Panel();
            txtWarehouseId = new TextBox();
            cmbWarehouses = new ComboBox();
            groupBox1 = new GroupBox();
            rb_PaymentDelvery = new RadioButton();
            rb_PaymentVisa = new RadioButton();
            rb_PaymentCedit = new RadioButton();
            rb_PaymentCash = new RadioButton();
            lblInvoiceDate = new Label();
            dtpInvoiceDate = new DateTimePicker();
            lblInvoiceNumber = new Label();
            txtInvoiceNumber = new TextBox();
            label3 = new Label();
            cmbPaymentSystem = new ComboBox();
            lblSerial = new Label();
            txtSerial = new TextBox();
            label2 = new Label();
            btn_select_customer = new Button();
            txtIdStore = new TextBox();
            label1 = new Label();
            btnClose = new Button();
            btnPrintPreparation = new Button();
            btnIncompleteInvoices = new Button();
            btnDeleteRow = new Button();
            btnNewRow = new Button();
            btnSaveInvoice = new Button();
            btnNewInvoice = new Button();
            rightPanel = new Panel();
            panMain.SuspendLayout();
            bottomPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDetails).BeginInit();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridHeader).BeginInit();
            headerPanel.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            rightPanel.SuspendLayout();
            SuspendLayout();
            // 
            // panMain
            // 
            panMain.BackColor = Color.FromArgb(240, 248, 255);
            panMain.Controls.Add(bottomPanel);
            panMain.Controls.Add(topPanel);
            panMain.Dock = DockStyle.Fill;
            panMain.Location = new Point(0, 0);
            panMain.Margin = new Padding(3, 5, 3, 5);
            panMain.Name = "panMain";
            panMain.Padding = new Padding(8, 13, 8, 13);
            panMain.Size = new Size(1192, 685);
            panMain.TabIndex = 4;
            // 
            // bottomPanel
            // 
            bottomPanel.BackColor = Color.White;
            bottomPanel.BorderStyle = BorderStyle.FixedSingle;
            bottomPanel.Controls.Add(gridDetails);
            bottomPanel.Dock = DockStyle.Fill;
            bottomPanel.Location = new Point(8, 268);
            bottomPanel.Margin = new Padding(3, 5, 3, 5);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Padding = new Padding(8, 13, 8, 13);
            bottomPanel.Size = new Size(1176, 404);
            bottomPanel.TabIndex = 5;
            // 
            // gridDetails
            // 
            gridDetails.AllowUserToAddRows = false;
            gridDetails.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 250);
            dataGridViewCellStyle1.Font = new Font("Cairo", 7.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gridDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            gridDetails.BackgroundColor = Color.White;
            gridDetails.BorderStyle = BorderStyle.Fixed3D;
            gridDetails.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.LightSeaGreen;
            dataGridViewCellStyle2.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(156, 39, 176);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            gridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            gridDetails.ColumnHeadersHeight = 40;
            gridDetails.Columns.AddRange(new DataGridViewColumn[] { colItemCode, colItemName, colExpiryDate, colQuantity, colUnitId, item_stock, colSalesPrice, colLineTotal });
            gridDetails.Dock = DockStyle.Fill;
            gridDetails.EnableHeadersVisualStyles = false;
            gridDetails.GridColor = Color.FromArgb(220, 220, 220);
            gridDetails.Location = new Point(8, 13);
            gridDetails.Margin = new Padding(3, 5, 3, 5);
            gridDetails.Name = "gridDetails";
            gridDetails.RightToLeft = RightToLeft.Yes;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            gridDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            gridDetails.RowHeadersVisible = false;
            gridDetails.RowHeadersWidth = 51;
            gridDetails.RowTemplate.Height = 30;
            gridDetails.SelectionMode = DataGridViewSelectionMode.CellSelect;
            gridDetails.Size = new Size(1158, 376);
            gridDetails.TabIndex = 3;
            gridDetails.CellContentClick += gridDetails_CellValueChanged;
            // 
            // colItemCode
            // 
            colItemCode.DataPropertyName = "Item.Code";
            colItemCode.HeaderText = "كود الصنف";
            colItemCode.MinimumWidth = 6;
            colItemCode.Name = "colItemCode";
            colItemCode.Width = 120;
            // 
            // colItemName
            // 
            colItemName.DataPropertyName = "Item.Name";
            colItemName.HeaderText = "اسم الصنف";
            colItemName.MinimumWidth = 6;
            colItemName.Name = "colItemName";
            colItemName.Width = 200;
            // 
            // colExpiryDate
            // 
            colExpiryDate.DataPropertyName = "StockBatch.ExpiryDate";
            colExpiryDate.HeaderText = "تاريخ الصلاحية";
            colExpiryDate.MinimumWidth = 6;
            colExpiryDate.Name = "colExpiryDate";
            colExpiryDate.Resizable = DataGridViewTriState.True;
            colExpiryDate.SortMode = DataGridViewColumnSortMode.Automatic;
            colExpiryDate.Width = 120;
            // 
            // colQuantity
            // 
            colQuantity.DataPropertyName = "Quantity";
            colQuantity.HeaderText = "الكمية";
            colQuantity.MinimumWidth = 6;
            colQuantity.Name = "colQuantity";
            colQuantity.Width = 125;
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
            // item_stock
            // 
            item_stock.HeaderText = "الرصيد";
            item_stock.MinimumWidth = 6;
            item_stock.Name = "item_stock";
            item_stock.ReadOnly = true;
            item_stock.Width = 125;
            // 
            // colSalesPrice
            // 
            colSalesPrice.DataPropertyName = "SalesPrice";
            colSalesPrice.HeaderText = "سعر البيع";
            colSalesPrice.MinimumWidth = 6;
            colSalesPrice.Name = "colSalesPrice";
            colSalesPrice.Width = 120;
            // 
            // colLineTotal
            // 
            colLineTotal.DataPropertyName = "LineTotal";
            colLineTotal.HeaderText = "الإجمالي";
            colLineTotal.MinimumWidth = 6;
            colLineTotal.Name = "colLineTotal";
            colLineTotal.Width = 120;
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.White;
            topPanel.BorderStyle = BorderStyle.FixedSingle;
            topPanel.Controls.Add(gridHeader);
            topPanel.Controls.Add(headerPanel);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(8, 13);
            topPanel.Margin = new Padding(3, 5, 3, 5);
            topPanel.Name = "topPanel";
            topPanel.Padding = new Padding(8, 13, 8, 13);
            topPanel.RightToLeft = RightToLeft.Yes;
            topPanel.Size = new Size(1176, 255);
            topPanel.TabIndex = 6;
            // 
            // gridHeader
            // 
            gridHeader.AllowUserToAddRows = false;
            gridHeader.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.Font = new Font("Cairo", 7.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gridHeader.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            gridHeader.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            gridHeader.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHeader.BackgroundColor = Color.White;
            gridHeader.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = Color.LightSeaGreen;
            dataGridViewCellStyle5.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.CornflowerBlue;
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            gridHeader.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            gridHeader.ColumnHeadersHeight = 40;
            gridHeader.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridHeader.Columns.AddRange(new DataGridViewColumn[] { colItemCount, colTotalValue, colDiscountValue, colDiscountPercent, colNetTotal, colNotes });
            gridHeader.EnableHeadersVisualStyles = false;
            gridHeader.GridColor = Color.FromArgb(200, 200, 200);
            gridHeader.Location = new Point(396, 173);
            gridHeader.Margin = new Padding(4);
            gridHeader.MultiSelect = false;
            gridHeader.Name = "gridHeader";
            gridHeader.RightToLeft = RightToLeft.Yes;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.BackColor = Color.White;
            dataGridViewCellStyle12.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle12.ForeColor = Color.Black;
            dataGridViewCellStyle12.SelectionBackColor = Color.White;
            dataGridViewCellStyle12.SelectionForeColor = Color.Black;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
            gridHeader.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            gridHeader.RowHeadersVisible = false;
            gridHeader.RowHeadersWidth = 51;
            gridHeader.RowTemplate.Height = 35;
            gridHeader.ScrollBars = ScrollBars.Horizontal;
            gridHeader.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridHeader.Size = new Size(770, 82);
            gridHeader.TabIndex = 114;
            gridHeader.CellValueChanged += gridHeader_CellValueChanged_1;
            // 
            // colItemCount
            // 
            colItemCount.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colItemCount.DefaultCellStyle = dataGridViewCellStyle6;
            colItemCount.Frozen = true;
            colItemCount.HeaderText = "عدد الاصناف";
            colItemCount.MinimumWidth = 6;
            colItemCount.Name = "colItemCount";
            colItemCount.ReadOnly = true;
            colItemCount.Width = 110;
            // 
            // colTotalValue
            // 
            colTotalValue.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            colTotalValue.DefaultCellStyle = dataGridViewCellStyle7;
            colTotalValue.Frozen = true;
            colTotalValue.HeaderText = "الاجمالى";
            colTotalValue.MinimumWidth = 6;
            colTotalValue.Name = "colTotalValue";
            colTotalValue.ReadOnly = true;
            colTotalValue.Width = 109;
            // 
            // colDiscountValue
            // 
            colDiscountValue.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            colDiscountValue.DefaultCellStyle = dataGridViewCellStyle8;
            colDiscountValue.Frozen = true;
            colDiscountValue.HeaderText = "خصم ق";
            colDiscountValue.MinimumWidth = 6;
            colDiscountValue.Name = "colDiscountValue";
            colDiscountValue.Width = 110;
            // 
            // colDiscountPercent
            // 
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            colDiscountPercent.DefaultCellStyle = dataGridViewCellStyle9;
            colDiscountPercent.HeaderText = "خصم ن";
            colDiscountPercent.MinimumWidth = 6;
            colDiscountPercent.Name = "colDiscountPercent";
            // 
            // colNetTotal
            // 
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            colNetTotal.DefaultCellStyle = dataGridViewCellStyle10;
            colNetTotal.HeaderText = "الصافى";
            colNetTotal.MinimumWidth = 6;
            colNetTotal.Name = "colNetTotal";
            colNetTotal.ReadOnly = true;
            // 
            // colNotes
            // 
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            colNotes.DefaultCellStyle = dataGridViewCellStyle11;
            colNotes.FillWeight = 200F;
            colNotes.HeaderText = "ملاحظات";
            colNotes.MinimumWidth = 6;
            colNotes.Name = "colNotes";
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(248, 249, 250);
            headerPanel.BorderStyle = BorderStyle.FixedSingle;
            headerPanel.Controls.Add(panel3);
            headerPanel.Controls.Add(panel2);
            headerPanel.Controls.Add(groupBox1);
            headerPanel.Controls.Add(lblInvoiceDate);
            headerPanel.Controls.Add(dtpInvoiceDate);
            headerPanel.Controls.Add(lblInvoiceNumber);
            headerPanel.Controls.Add(txtInvoiceNumber);
            headerPanel.Controls.Add(label3);
            headerPanel.Controls.Add(cmbPaymentSystem);
            headerPanel.Controls.Add(lblSerial);
            headerPanel.Controls.Add(txtSerial);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(8, 13);
            headerPanel.Margin = new Padding(3, 5, 3, 5);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(8, 13, 8, 13);
            headerPanel.RightToLeft = RightToLeft.Yes;
            headerPanel.Size = new Size(1158, 160);
            headerPanel.TabIndex = 62;
            // 
            // panel3
            // 
            panel3.Controls.Add(textBox2);
            panel3.Controls.Add(textBox1);
            panel3.Controls.Add(txtBalance);
            panel3.Controls.Add(lblBalance);
            panel3.Controls.Add(lblSupplier);
            panel3.Controls.Add(txtCustomerId);
            panel3.Controls.Add(txtCustomerName);
            panel3.Controls.Add(btnPickCustomer);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(8, 50);
            panel3.Margin = new Padding(3, 5, 3, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(1140, 31);
            panel3.TabIndex = 110;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox2.Font = new Font("Cairo", 6F, FontStyle.Bold);
            textBox2.Location = new Point(406, 2);
            textBox2.Margin = new Padding(3, 5, 3, 5);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(141, 26);
            textBox2.TabIndex = 114;
            textBox2.TextAlign = HorizontalAlignment.Center;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox1.Font = new Font("Cairo", 6F, FontStyle.Bold);
            textBox1.Location = new Point(822, 2);
            textBox1.Margin = new Padding(3, 5, 3, 5);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 26);
            textBox1.TabIndex = 113;
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // txtBalance
            // 
            txtBalance.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtBalance.BackColor = Color.FromArgb(255, 255, 255);
            txtBalance.BorderStyle = BorderStyle.FixedSingle;
            txtBalance.Font = new Font("Segoe UI", 9F);
            txtBalance.Location = new Point(580, 1);
            txtBalance.Margin = new Padding(3, 5, 3, 5);
            txtBalance.Name = "txtBalance";
            txtBalance.Size = new Size(103, 27);
            txtBalance.TabIndex = 107;
            // 
            // lblBalance
            // 
            lblBalance.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBalance.AutoSize = true;
            lblBalance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBalance.ForeColor = Color.FromArgb(52, 73, 94);
            lblBalance.Location = new Point(689, 5);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(51, 20);
            lblBalance.TabIndex = 106;
            lblBalance.Text = "الرصيد";
            // 
            // lblSupplier
            // 
            lblSupplier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSupplier.AutoSize = true;
            lblSupplier.Location = new Point(1085, 4);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(51, 24);
            lblSupplier.TabIndex = 108;
            lblSupplier.Text = "العميل";
            // 
            // txtCustomerId
            // 
            txtCustomerId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtCustomerId.Font = new Font("Cairo", 6F, FontStyle.Bold);
            txtCustomerId.Location = new Point(994, 4);
            txtCustomerId.Margin = new Padding(3, 5, 3, 5);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(85, 26);
            txtCustomerId.TabIndex = 109;
            txtCustomerId.TextChanged += txtCustomerId_TextChanged;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtCustomerName.Font = new Font("Cairo", 6F, FontStyle.Bold);
            txtCustomerName.Location = new Point(953, 3);
            txtCustomerName.Margin = new Padding(3, 5, 3, 5);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(19, 26);
            txtCustomerName.TabIndex = 110;
            txtCustomerName.TextAlign = HorizontalAlignment.Right;
            // 
            // btnPickCustomer
            // 
            btnPickCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPickCustomer.Font = new Font("Cairo", 7F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPickCustomer.Location = new Point(746, 2);
            btnPickCustomer.Margin = new Padding(3, 5, 3, 5);
            btnPickCustomer.Name = "btnPickCustomer";
            btnPickCustomer.Size = new Size(70, 27);
            btnPickCustomer.TabIndex = 111;
            btnPickCustomer.Text = "اختر عميل ";
            btnPickCustomer.TextAlign = ContentAlignment.TopCenter;
            btnPickCustomer.UseVisualStyleBackColor = true;
            btnPickCustomer.Click += btnPickCustomer_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtWarehouseId);
            panel2.Controls.Add(cmbWarehouses);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(8, 13);
            panel2.Margin = new Padding(3, 5, 3, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1140, 37);
            panel2.TabIndex = 109;
            // 
            // txtWarehouseId
            // 
            txtWarehouseId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtWarehouseId.Font = new Font("Cairo", 6F, FontStyle.Bold);
            txtWarehouseId.Location = new Point(994, 6);
            txtWarehouseId.Margin = new Padding(3, 5, 3, 5);
            txtWarehouseId.Name = "txtWarehouseId";
            txtWarehouseId.Size = new Size(85, 26);
            txtWarehouseId.TabIndex = 105;
            txtWarehouseId.TextChanged += txtWarehouseId_TextChanged;
            // 
            // cmbWarehouses
            // 
            cmbWarehouses.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbWarehouses.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWarehouses.Font = new Font("Cairo", 6F, FontStyle.Bold);
            cmbWarehouses.FormattingEnabled = true;
            cmbWarehouses.Location = new Point(822, 6);
            cmbWarehouses.Margin = new Padding(3, 5, 3, 5);
            cmbWarehouses.Name = "cmbWarehouses";
            cmbWarehouses.Size = new Size(150, 27);
            cmbWarehouses.TabIndex = 104;
            cmbWarehouses.SelectedIndexChanged += cmbWarehouses_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox1.Controls.Add(rb_PaymentDelvery);
            groupBox1.Controls.Add(rb_PaymentVisa);
            groupBox1.Controls.Add(rb_PaymentCedit);
            groupBox1.Controls.Add(rb_PaymentCash);
            groupBox1.Font = new Font("Cairo", 7F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(834, 88);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(314, 64);
            groupBox1.TabIndex = 108;
            groupBox1.TabStop = false;
            groupBox1.Text = "نوع البيع";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // rb_PaymentDelvery
            // 
            rb_PaymentDelvery.AutoSize = true;
            rb_PaymentDelvery.ForeColor = Color.Black;
            rb_PaymentDelvery.Location = new Point(6, 28);
            rb_PaymentDelvery.Name = "rb_PaymentDelvery";
            rb_PaymentDelvery.Size = new Size(98, 27);
            rb_PaymentDelvery.TabIndex = 111;
            rb_PaymentDelvery.Text = "توصيل منزلى";
            rb_PaymentDelvery.UseVisualStyleBackColor = true;
            // 
            // rb_PaymentVisa
            // 
            rb_PaymentVisa.AutoSize = true;
            rb_PaymentVisa.Location = new Point(118, 27);
            rb_PaymentVisa.Name = "rb_PaymentVisa";
            rb_PaymentVisa.Size = new Size(52, 27);
            rb_PaymentVisa.TabIndex = 110;
            rb_PaymentVisa.Text = "فيزا";
            rb_PaymentVisa.UseVisualStyleBackColor = true;
            // 
            // rb_PaymentCedit
            // 
            rb_PaymentCedit.Location = new Point(182, 28);
            rb_PaymentCedit.Name = "rb_PaymentCedit";
            rb_PaymentCedit.Size = new Size(51, 27);
            rb_PaymentCedit.TabIndex = 109;
            rb_PaymentCedit.Text = "أجل";
            rb_PaymentCedit.UseVisualStyleBackColor = true;
            // 
            // rb_PaymentCash
            // 
            rb_PaymentCash.AutoSize = true;
            rb_PaymentCash.BackColor = Color.White;
            rb_PaymentCash.Checked = true;
            rb_PaymentCash.ForeColor = Color.Blue;
            rb_PaymentCash.Location = new Point(239, 27);
            rb_PaymentCash.Name = "rb_PaymentCash";
            rb_PaymentCash.Size = new Size(61, 27);
            rb_PaymentCash.TabIndex = 108;
            rb_PaymentCash.TabStop = true;
            rb_PaymentCash.Text = "نقدى";
            rb_PaymentCash.UseVisualStyleBackColor = false;
            // 
            // lblInvoiceDate
            // 
            lblInvoiceDate.AutoSize = true;
            lblInvoiceDate.Location = new Point(340, 91);
            lblInvoiceDate.Name = "lblInvoiceDate";
            lblInvoiceDate.Size = new Size(87, 24);
            lblInvoiceDate.TabIndex = 15;
            lblInvoiceDate.Text = "تاريخ الفاتورة";
            lblInvoiceDate.Visible = false;
            // 
            // dtpInvoiceDate
            // 
            dtpInvoiceDate.Format = DateTimePickerFormat.Short;
            dtpInvoiceDate.Location = new Point(216, 86);
            dtpInvoiceDate.Margin = new Padding(3, 5, 3, 5);
            dtpInvoiceDate.Name = "dtpInvoiceDate";
            dtpInvoiceDate.Size = new Size(118, 32);
            dtpInvoiceDate.TabIndex = 16;
            dtpInvoiceDate.Value = new DateTime(2025, 9, 17, 0, 0, 0, 0);
            dtpInvoiceDate.Visible = false;
            // 
            // lblInvoiceNumber
            // 
            lblInvoiceNumber.AutoSize = true;
            lblInvoiceNumber.Location = new Point(552, 91);
            lblInvoiceNumber.Name = "lblInvoiceNumber";
            lblInvoiceNumber.Size = new Size(80, 24);
            lblInvoiceNumber.TabIndex = 9;
            lblInvoiceNumber.Text = "رقم الفاتورة";
            lblInvoiceNumber.Visible = false;
            // 
            // txtInvoiceNumber
            // 
            txtInvoiceNumber.Location = new Point(433, 88);
            txtInvoiceNumber.Margin = new Padding(3, 5, 3, 5);
            txtInvoiceNumber.Name = "txtInvoiceNumber";
            txtInvoiceNumber.Size = new Size(113, 32);
            txtInvoiceNumber.TabIndex = 10;
            txtInvoiceNumber.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(264, 128);
            label3.Name = "label3";
            label3.Size = new Size(102, 24);
            label3.TabIndex = 11;
            label3.Text = "نظام السداد اجل";
            label3.Visible = false;
            // 
            // cmbPaymentSystem
            // 
            cmbPaymentSystem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentSystem.FormattingEnabled = true;
            cmbPaymentSystem.Location = new Point(108, 120);
            cmbPaymentSystem.Margin = new Padding(3, 5, 3, 5);
            cmbPaymentSystem.Name = "cmbPaymentSystem";
            cmbPaymentSystem.Size = new Size(150, 32);
            cmbPaymentSystem.TabIndex = 12;
            cmbPaymentSystem.Visible = false;
            // 
            // lblSerial
            // 
            lblSerial.AutoSize = true;
            lblSerial.Location = new Point(397, 123);
            lblSerial.Name = "lblSerial";
            lblSerial.Size = new Size(66, 24);
            lblSerial.TabIndex = 7;
            lblSerial.Text = "المسلسل";
            lblSerial.Visible = false;
            // 
            // txtSerial
            // 
            txtSerial.Location = new Point(97, 83);
            txtSerial.Margin = new Padding(3, 5, 3, 5);
            txtSerial.Name = "txtSerial";
            txtSerial.ReadOnly = true;
            txtSerial.Size = new Size(76, 32);
            txtSerial.TabIndex = 8;
            txtSerial.Text = "2523";
            txtSerial.TextAlign = HorizontalAlignment.Center;
            txtSerial.Visible = false;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Right;
            label2.Font = new Font("Cairo", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(20, 20);
            label2.Name = "label2";
            label2.Size = new Size(49, 24);
            label2.TabIndex = 103;
            label2.Text = "المخزن";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btn_select_customer
            // 
            btn_select_customer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_select_customer.Location = new Point(1867, 54);
            btn_select_customer.Margin = new Padding(4, 3, 4, 3);
            btn_select_customer.Name = "btn_select_customer";
            btn_select_customer.Size = new Size(35, 23);
            btn_select_customer.TabIndex = 50;
            btn_select_customer.Text = "...";
            btn_select_customer.UseVisualStyleBackColor = true;
            // 
            // txtIdStore
            // 
            txtIdStore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtIdStore.Location = new Point(1523, 73);
            txtIdStore.Margin = new Padding(4, 3, 4, 3);
            txtIdStore.Name = "txtIdStore";
            txtIdStore.Size = new Size(40, 27);
            txtIdStore.TabIndex = 51;
            // 
            // label1
            // 
            label1.BackColor = Color.WhiteSmoke;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Cairo", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1192, 40);
            label1.TabIndex = 108;
            label1.Text = "فاتورة البيع";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(192, 0, 192);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(7, 368);
            btnClose.Margin = new Padding(3, 5, 3, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(92, 50);
            btnClose.TabIndex = 42;
            btnClose.Text = "إغلاق";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnPrintPreparation
            // 
            btnPrintPreparation.BackColor = Color.DarkKhaki;
            btnPrintPreparation.FlatAppearance.BorderSize = 0;
            btnPrintPreparation.FlatStyle = FlatStyle.Flat;
            btnPrintPreparation.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            btnPrintPreparation.ForeColor = Color.Black;
            btnPrintPreparation.Location = new Point(7, 307);
            btnPrintPreparation.Margin = new Padding(3, 5, 3, 5);
            btnPrintPreparation.Name = "btnPrintPreparation";
            btnPrintPreparation.Size = new Size(92, 51);
            btnPrintPreparation.TabIndex = 41;
            btnPrintPreparation.Text = "تقرير البيع";
            btnPrintPreparation.UseVisualStyleBackColor = false;
            btnPrintPreparation.Click += btnPrintPreparation_Click;
            // 
            // btnIncompleteInvoices
            // 
            btnIncompleteInvoices.BackColor = Color.Pink;
            btnIncompleteInvoices.FlatAppearance.BorderSize = 0;
            btnIncompleteInvoices.FlatStyle = FlatStyle.Flat;
            btnIncompleteInvoices.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            btnIncompleteInvoices.ForeColor = Color.Black;
            btnIncompleteInvoices.Location = new Point(7, 247);
            btnIncompleteInvoices.Margin = new Padding(3, 5, 3, 5);
            btnIncompleteInvoices.Name = "btnIncompleteInvoices";
            btnIncompleteInvoices.Size = new Size(92, 50);
            btnIncompleteInvoices.TabIndex = 40;
            btnIncompleteInvoices.Text = "فواتير غير مكتملة";
            btnIncompleteInvoices.UseVisualStyleBackColor = false;
            btnIncompleteInvoices.Click += btnIncompleteInvoices_Click;
            // 
            // btnDeleteRow
            // 
            btnDeleteRow.BackColor = Color.FromArgb(244, 67, 54);
            btnDeleteRow.FlatAppearance.BorderSize = 0;
            btnDeleteRow.FlatStyle = FlatStyle.Flat;
            btnDeleteRow.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            btnDeleteRow.ForeColor = Color.Black;
            btnDeleteRow.Location = new Point(7, 187);
            btnDeleteRow.Margin = new Padding(3, 5, 3, 5);
            btnDeleteRow.Name = "btnDeleteRow";
            btnDeleteRow.Size = new Size(92, 50);
            btnDeleteRow.TabIndex = 39;
            btnDeleteRow.Text = "حذف السطر";
            btnDeleteRow.UseVisualStyleBackColor = false;
            btnDeleteRow.Click += btnDeleteRow_Click;
            // 
            // btnNewRow
            // 
            btnNewRow.BackColor = Color.FromArgb(255, 152, 0);
            btnNewRow.FlatAppearance.BorderSize = 0;
            btnNewRow.FlatStyle = FlatStyle.Flat;
            btnNewRow.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            btnNewRow.ForeColor = Color.Black;
            btnNewRow.Location = new Point(7, 126);
            btnNewRow.Margin = new Padding(3, 5, 3, 5);
            btnNewRow.Name = "btnNewRow";
            btnNewRow.Size = new Size(92, 50);
            btnNewRow.TabIndex = 38;
            btnNewRow.Text = "إضافة سطر";
            btnNewRow.UseVisualStyleBackColor = false;
            btnNewRow.Click += btnNewRow_Click;
            // 
            // btnSaveInvoice
            // 
            btnSaveInvoice.BackColor = Color.FromArgb(33, 150, 243);
            btnSaveInvoice.FlatAppearance.BorderSize = 0;
            btnSaveInvoice.FlatStyle = FlatStyle.Flat;
            btnSaveInvoice.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            btnSaveInvoice.ForeColor = Color.Black;
            btnSaveInvoice.Location = new Point(7, 66);
            btnSaveInvoice.Margin = new Padding(3, 5, 3, 5);
            btnSaveInvoice.Name = "btnSaveInvoice";
            btnSaveInvoice.Size = new Size(92, 50);
            btnSaveInvoice.TabIndex = 36;
            btnSaveInvoice.Text = "حفظ الفاتورة";
            btnSaveInvoice.UseVisualStyleBackColor = false;
            btnSaveInvoice.Click += btnSaveInvoice_Click;
            // 
            // btnNewInvoice
            // 
            btnNewInvoice.BackColor = Color.Lime;
            btnNewInvoice.FlatAppearance.BorderSize = 0;
            btnNewInvoice.FlatStyle = FlatStyle.Flat;
            btnNewInvoice.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            btnNewInvoice.ForeColor = Color.Black;
            btnNewInvoice.Location = new Point(7, 6);
            btnNewInvoice.Margin = new Padding(3, 5, 3, 5);
            btnNewInvoice.Name = "btnNewInvoice";
            btnNewInvoice.Size = new Size(92, 50);
            btnNewInvoice.TabIndex = 35;
            btnNewInvoice.Text = "فاتورة جديدة";
            btnNewInvoice.UseVisualStyleBackColor = false;
            btnNewInvoice.Click += btnNewInvoice_Click;
            // 
            // rightPanel
            // 
            rightPanel.BackColor = Color.WhiteSmoke;
            rightPanel.BorderStyle = BorderStyle.FixedSingle;
            rightPanel.Controls.Add(btnNewInvoice);
            rightPanel.Controls.Add(btnSaveInvoice);
            rightPanel.Controls.Add(btnNewRow);
            rightPanel.Controls.Add(btnDeleteRow);
            rightPanel.Controls.Add(btnIncompleteInvoices);
            rightPanel.Controls.Add(btnPrintPreparation);
            rightPanel.Controls.Add(btnClose);
            rightPanel.Dock = DockStyle.Left;
            rightPanel.Location = new Point(0, 40);
            rightPanel.Margin = new Padding(3, 5, 3, 5);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(8, 13, 8, 13);
            rightPanel.Size = new Size(109, 645);
            rightPanel.TabIndex = 109;
            // 
            // SalesInvoiceForm
            // 
            AutoScaleDimensions = new SizeF(7F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 248, 255);
            ClientSize = new Size(1192, 685);
            Controls.Add(rightPanel);
            Controls.Add(label1);
            Controls.Add(panMain);
            Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            Margin = new Padding(3, 5, 3, 5);
            Name = "SalesInvoiceForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "فاتورة البيع - نظام إدارة الصيدلية";
            Load += SalesInvoiceForm_Load;
            KeyDown += SalesInvoiceForm_KeyDown;
            panMain.ResumeLayout(false);
            bottomPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridDetails).EndInit();
            topPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridHeader).EndInit();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            rightPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panMain;
        private Panel bottomPanel;
        private Button btn_select_customer;
        private TextBox txtIdStore;
        private TextBox txtAddress;
        private Label lblWarehouse;
        private Label lblSeller;
        private TextBox txtSeller;
        private Label lblNetRequired;
        private TextBox txtNetRequired;
        private Label lblPaymentSystem;
        private TextBox txtSupplierId;
        private TextBox txtSupplierName;
        private Button btnPickSupplier;
        private Panel topPanel;
        private DataGridView gridHeader;
        private DataGridViewTextBoxColumn colItemCount;
        private DataGridViewTextBoxColumn colTotalValue;
        private DataGridViewTextBoxColumn colDiscountValue;
        private DataGridViewTextBoxColumn colDiscountPercent;
        private DataGridViewTextBoxColumn colNetTotal;
        private DataGridViewTextBoxColumn colNotes;
        private Panel headerPanel;
        private Panel panel3;
        private TextBox textBox2;
        private TextBox textBox1;
        private TextBox txtBalance;
        private Label lblBalance;
        private Label lblSupplier;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private Button btnPickCustomer;
        private Panel panel2;
        private Label label2;
        private TextBox txtWarehouseId;
        private ComboBox cmbWarehouses;
        private GroupBox groupBox1;
        private RadioButton rb_PaymentDelvery;
        private RadioButton rb_PaymentVisa;
        private RadioButton rb_PaymentCedit;
        private RadioButton rb_PaymentCash;
        private Label lblInvoiceDate;
        private DateTimePicker dtpInvoiceDate;
        private Label lblInvoiceNumber;
        private TextBox txtInvoiceNumber;
        private Label label3;
        private ComboBox cmbPaymentSystem;
        private Label lblSerial;
        private TextBox txtSerial;
        private Label label1;
        private Button btnClose;
        private Button btnPrintPreparation;
        private Button btnIncompleteInvoices;
        private Button btnDeleteRow;
        private Button btnNewRow;
        private Button btnSaveInvoice;
        private Button btnNewInvoice;
        private Panel rightPanel;
        private DataGridView gridDetails;
        private DataGridViewTextBoxColumn colItemCode;
        private DataGridViewTextBoxColumn colItemName;
        private DataGridViewComboBoxColumn colExpiryDate;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewComboBoxColumn colUnitId;
        private DataGridViewTextBoxColumn item_stock;
        private DataGridViewTextBoxColumn colSalesPrice;
        private DataGridViewTextBoxColumn colLineTotal;
    }
}
