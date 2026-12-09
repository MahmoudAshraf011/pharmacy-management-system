namespace PharmacySystem.UI.Partners
{
    partial class CustomersForm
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
            tabs = new TabControl();
            tabEdit = new TabPage();
            detailsPanel = new Panel();
            lblCustomerCode = new Label();
            txtCustomerCode = new TextBox();
            lblArabicName = new Label();
            txtArabicName = new TextBox();
            lblEnglishName = new Label();
            txtEnglishName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblCurrentBalance = new Label();
            txtCurrentBalance = new TextBox();
            headerPanel = new Panel();
            label2 = new Label();
            tabList = new TabPage();
            grid = new DataGridView();
            searchPanel = new Panel();
            panel1 = new Panel();
            lblTitle = new Label();
            lblEnterCodeName = new Label();
            txtEnterCodeName = new TextBox();
            footerPanel = new Panel();
            btnAdd = new Button();
            btnSave = new Button();
            btnSaveChanges = new Button();
            btnDelete = new Button();
            btnClose = new Button();
            CustomerID = new DataGridViewTextBoxColumn();
            CustomerName = new DataGridViewTextBoxColumn();
            CustomerPhone = new DataGridViewTextBoxColumn();
            CustomerAdress = new DataGridViewTextBoxColumn();
            tabs.SuspendLayout();
            tabEdit.SuspendLayout();
            detailsPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            tabList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            searchPanel.SuspendLayout();
            panel1.SuspendLayout();
            footerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // tabs
            // 
            tabs.Controls.Add(tabEdit);
            tabs.Controls.Add(tabList);
            tabs.Dock = DockStyle.Fill;
            tabs.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabs.Location = new Point(0, 0);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(978, 625);
            tabs.TabIndex = 1;
            // 
            // tabEdit
            // 
            tabEdit.Controls.Add(detailsPanel);
            tabEdit.Controls.Add(headerPanel);
            tabEdit.Location = new Point(4, 33);
            tabEdit.Name = "tabEdit";
            tabEdit.Size = new Size(970, 588);
            tabEdit.TabIndex = 0;
            tabEdit.Text = "الإضافة والتعديل";
            // 
            // detailsPanel
            // 
            detailsPanel.BackColor = Color.White;
            detailsPanel.Controls.Add(lblCustomerCode);
            detailsPanel.Controls.Add(txtCustomerCode);
            detailsPanel.Controls.Add(lblArabicName);
            detailsPanel.Controls.Add(txtArabicName);
            detailsPanel.Controls.Add(lblEnglishName);
            detailsPanel.Controls.Add(txtEnglishName);
            detailsPanel.Controls.Add(lblPhone);
            detailsPanel.Controls.Add(txtPhone);
            detailsPanel.Controls.Add(lblAddress);
            detailsPanel.Controls.Add(txtAddress);
            detailsPanel.Controls.Add(lblCurrentBalance);
            detailsPanel.Controls.Add(txtCurrentBalance);
            detailsPanel.Dock = DockStyle.Fill;
            detailsPanel.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            detailsPanel.Location = new Point(0, 31);
            detailsPanel.Name = "detailsPanel";
            detailsPanel.Padding = new Padding(8);
            detailsPanel.Size = new Size(970, 557);
            detailsPanel.TabIndex = 5;
            // 
            // lblCustomerCode
            // 
            lblCustomerCode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCustomerCode.AutoSize = true;
            lblCustomerCode.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            lblCustomerCode.Location = new Point(867, 31);
            lblCustomerCode.Name = "lblCustomerCode";
            lblCustomerCode.RightToLeft = RightToLeft.Yes;
            lblCustomerCode.Size = new Size(72, 23);
            lblCustomerCode.TabIndex = 6;
            lblCustomerCode.Text = "كود العميل";
            // 
            // txtCustomerCode
            // 
            txtCustomerCode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtCustomerCode.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            txtCustomerCode.Location = new Point(401, 20);
            txtCustomerCode.Name = "txtCustomerCode";
            txtCustomerCode.ReadOnly = true;
            txtCustomerCode.RightToLeft = RightToLeft.Yes;
            txtCustomerCode.Size = new Size(408, 30);
            txtCustomerCode.TabIndex = 7;
            txtCustomerCode.Text = "4213";
            // 
            // lblArabicName
            // 
            lblArabicName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblArabicName.AutoSize = true;
            lblArabicName.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            lblArabicName.Location = new Point(854, 61);
            lblArabicName.Name = "lblArabicName";
            lblArabicName.RightToLeft = RightToLeft.Yes;
            lblArabicName.Size = new Size(79, 23);
            lblArabicName.TabIndex = 8;
            lblArabicName.Text = "الاسم العربي";
            // 
            // txtArabicName
            // 
            txtArabicName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtArabicName.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            txtArabicName.Location = new Point(401, 50);
            txtArabicName.Name = "txtArabicName";
            txtArabicName.RightToLeft = RightToLeft.Yes;
            txtArabicName.Size = new Size(408, 30);
            txtArabicName.TabIndex = 9;
            txtArabicName.Text = "/ محمد حامد";
            // 
            // lblEnglishName
            // 
            lblEnglishName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblEnglishName.AutoSize = true;
            lblEnglishName.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            lblEnglishName.Location = new Point(842, 91);
            lblEnglishName.Name = "lblEnglishName";
            lblEnglishName.RightToLeft = RightToLeft.Yes;
            lblEnglishName.Size = new Size(91, 23);
            lblEnglishName.TabIndex = 10;
            lblEnglishName.Text = "الاسم الانجليزي";
            // 
            // txtEnglishName
            // 
            txtEnglishName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtEnglishName.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            txtEnglishName.Location = new Point(401, 80);
            txtEnglishName.Name = "txtEnglishName";
            txtEnglishName.RightToLeft = RightToLeft.Yes;
            txtEnglishName.Size = new Size(408, 30);
            txtEnglishName.TabIndex = 11;
            // 
            // lblPhone
            // 
            lblPhone.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            lblPhone.Location = new Point(884, 121);
            lblPhone.Name = "lblPhone";
            lblPhone.RightToLeft = RightToLeft.Yes;
            lblPhone.Size = new Size(55, 23);
            lblPhone.TabIndex = 12;
            lblPhone.Text = "التليفون";
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtPhone.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            txtPhone.Location = new Point(401, 110);
            txtPhone.Name = "txtPhone";
            txtPhone.RightToLeft = RightToLeft.Yes;
            txtPhone.Size = new Size(408, 30);
            txtPhone.TabIndex = 13;
            txtPhone.Text = "01221490557";
            // 
            // lblAddress
            // 
            lblAddress.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            lblAddress.Location = new Point(889, 151);
            lblAddress.Name = "lblAddress";
            lblAddress.RightToLeft = RightToLeft.Yes;
            lblAddress.Size = new Size(49, 23);
            lblAddress.TabIndex = 14;
            lblAddress.Text = "العنوان";
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtAddress.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            txtAddress.Location = new Point(401, 140);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.RightToLeft = RightToLeft.Yes;
            txtAddress.Size = new Size(408, 56);
            txtAddress.TabIndex = 15;
            txtAddress.Text = "1 ش السويس برج الاندلس د 7 ش 702 ( الزهراء )";
            // 
            // lblCurrentBalance
            // 
            lblCurrentBalance.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCurrentBalance.AutoSize = true;
            lblCurrentBalance.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            lblCurrentBalance.Location = new Point(849, 202);
            lblCurrentBalance.Name = "lblCurrentBalance";
            lblCurrentBalance.RightToLeft = RightToLeft.Yes;
            lblCurrentBalance.Size = new Size(79, 23);
            lblCurrentBalance.TabIndex = 32;
            lblCurrentBalance.Text = "الرصيد الحالي";
            // 
            // txtCurrentBalance
            // 
            txtCurrentBalance.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtCurrentBalance.BackColor = Color.White;
            txtCurrentBalance.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            txtCurrentBalance.Location = new Point(401, 202);
            txtCurrentBalance.Name = "txtCurrentBalance";
            txtCurrentBalance.ReadOnly = true;
            txtCurrentBalance.RightToLeft = RightToLeft.Yes;
            txtCurrentBalance.Size = new Size(408, 30);
            txtCurrentBalance.TabIndex = 33;
            txtCurrentBalance.Text = "0.00";
            txtCurrentBalance.TextAlign = HorizontalAlignment.Right;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.BorderStyle = BorderStyle.FixedSingle;
            headerPanel.Controls.Add(label2);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(8);
            headerPanel.Size = new Size(970, 31);
            headerPanel.TabIndex = 3;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Window;
            label2.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(456, 1);
            label2.Name = "label2";
            label2.Size = new Size(116, 24);
            label2.TabIndex = 2;
            label2.Text = "تعديل بيانات عميل";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Click += label2_Click;
            // 
            // tabList
            // 
            tabList.Controls.Add(grid);
            tabList.Controls.Add(searchPanel);
            tabList.Location = new Point(4, 33);
            tabList.Name = "tabList";
            tabList.Size = new Size(970, 588);
            tabList.TabIndex = 1;
            tabList.Text = "البحث";
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 250);
            dataGridViewCellStyle1.Font = new Font("Cairo", 7.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.Fixed3D;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(33, 150, 243);
            dataGridViewCellStyle2.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(156, 39, 176);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            grid.ColumnHeadersHeight = 40;
            grid.Columns.AddRange(new DataGridViewColumn[] { CustomerID, CustomerName, CustomerPhone, CustomerAdress });
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(220, 220, 220);
            grid.Location = new Point(0, 112);
            grid.Name = "grid";
            grid.RightToLeft = RightToLeft.Yes;
            grid.RowHeadersVisible = false;
            grid.RowHeadersWidth = 51;
            grid.RowTemplate.Height = 30;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(970, 476);
            grid.TabIndex = 32;
            grid.CellDoubleClick += grid_CellDoubleClick;
            // 
            // searchPanel
            // 
            searchPanel.BackColor = Color.FromArgb(248, 249, 250);
            searchPanel.BorderStyle = BorderStyle.FixedSingle;
            searchPanel.Controls.Add(panel1);
            searchPanel.Controls.Add(lblEnterCodeName);
            searchPanel.Controls.Add(txtEnterCodeName);
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Location = new Point(0, 0);
            searchPanel.Name = "searchPanel";
            searchPanel.Padding = new Padding(8);
            searchPanel.Size = new Size(970, 112);
            searchPanel.TabIndex = 31;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(33, 150, 243);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            panel1.Location = new Point(8, 8);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(8);
            panel1.Size = new Size(952, 31);
            panel1.TabIndex = 7;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(535, 2);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(89, 24);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "قائمة العملاء";
            // 
            // lblEnterCodeName
            // 
            lblEnterCodeName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblEnterCodeName.AutoSize = true;
            lblEnterCodeName.Font = new Font("Cairo", 7.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEnterCodeName.Location = new Point(843, 52);
            lblEnterCodeName.Name = "lblEnterCodeName";
            lblEnterCodeName.Size = new Size(111, 23);
            lblEnterCodeName.TabIndex = 5;
            lblEnterCodeName.Text = "ادخل الكود / الاسم";
            lblEnterCodeName.TextAlign = ContentAlignment.MiddleCenter;
            lblEnterCodeName.Click += lblEnterCodeName_Click;
            // 
            // txtEnterCodeName
            // 
            txtEnterCodeName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtEnterCodeName.Font = new Font("Cairo", 7.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEnterCodeName.Location = new Point(650, 52);
            txtEnterCodeName.Name = "txtEnterCodeName";
            txtEnterCodeName.Size = new Size(187, 30);
            txtEnterCodeName.TabIndex = 6;
            txtEnterCodeName.TextAlign = HorizontalAlignment.Right;
            txtEnterCodeName.TextChanged += txtEnterCodeName_TextChanged;
            // 
            // footerPanel
            // 
            footerPanel.BackColor = Color.FromArgb(52, 73, 94);
            footerPanel.Controls.Add(btnAdd);
            footerPanel.Controls.Add(btnSave);
            footerPanel.Controls.Add(btnSaveChanges);
            footerPanel.Controls.Add(btnDelete);
            footerPanel.Controls.Add(btnClose);
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Location = new Point(0, 573);
            footerPanel.Name = "footerPanel";
            footerPanel.Size = new Size(978, 52);
            footerPanel.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.AutoSize = true;
            btnAdd.BackColor = Color.FromArgb(46, 125, 50);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(847, 8);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 34);
            btnAdd.TabIndex = 45;
            btnAdd.Text = "إضافة";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.AutoSize = true;
            btnSave.BackColor = Color.FromArgb(33, 150, 243);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(737, 8);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 34);
            btnSave.TabIndex = 46;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveChanges.AutoSize = true;
            btnSaveChanges.BackColor = Color.FromArgb(33, 150, 243);
            btnSaveChanges.FlatAppearance.BorderSize = 0;
            btnSaveChanges.FlatStyle = FlatStyle.Flat;
            btnSaveChanges.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.Location = new Point(627, 8);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(100, 34);
            btnSaveChanges.TabIndex = 47;
            btnSaveChanges.Text = "حفظ التعديل";
            btnSaveChanges.UseVisualStyleBackColor = false;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.AutoSize = true;
            btnDelete.BackColor = Color.FromArgb(244, 67, 54);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(517, 8);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 34);
            btnDelete.TabIndex = 48;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.AutoSize = true;
            btnClose.BackColor = Color.Purple;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(411, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 34);
            btnClose.TabIndex = 49;
            btnClose.Text = "إغلاق";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // CustomerID
            // 
            CustomerID.HeaderText = "الكود";
            CustomerID.MinimumWidth = 6;
            CustomerID.Name = "CustomerID";
            // 
            // CustomerName
            // 
            CustomerName.HeaderText = "الاسم";
            CustomerName.MinimumWidth = 6;
            CustomerName.Name = "CustomerName";
            // 
            // CustomerPhone
            // 
            CustomerPhone.HeaderText = "الهاتف";
            CustomerPhone.MinimumWidth = 6;
            CustomerPhone.Name = "CustomerPhone";
            // 
            // CustomerAdress
            // 
            CustomerAdress.HeaderText = "العنوان";
            CustomerAdress.MinimumWidth = 6;
            CustomerAdress.Name = "CustomerAdress";
            // 
            // CustomersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 625);
            Controls.Add(footerPanel);
            Controls.Add(tabs);
            Font = new Font("Calibri", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "CustomersForm";
            Text = "CustomersForm";
            Load += CustomersForm_Load;
            tabs.ResumeLayout(false);
            tabEdit.ResumeLayout(false);
            detailsPanel.ResumeLayout(false);
            detailsPanel.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            tabList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            footerPanel.ResumeLayout(false);
            footerPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabs;
        private TabPage tabEdit;
        private TabPage tabList;
        private Panel searchPanel;
        private Label lblEnterCodeName;
        private TextBox txtEnterCodeName;
        private DataGridView grid;
        private Panel headerPanel;
        private Panel detailsPanel;
        private Label lblCustomerCode;
        private TextBox txtCustomerCode;
        private Label lblArabicName;
        private TextBox txtArabicName;
        private Label lblEnglishName;
        private TextBox txtEnglishName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblCurrentBalance;
        private TextBox txtCurrentBalance;
        private Panel footerPanel;
        private Button btnAdd;
        private Button btnSave;
        private Button btnSaveChanges;
        private Button btnDelete;
        private Button btnClose;
        private Panel panel1;
        private Label lblTitle;
        private Label label2;
        private DataGridViewTextBoxColumn CustomerID;
        private DataGridViewTextBoxColumn CustomerName;
        private DataGridViewTextBoxColumn CustomerPhone;
        private DataGridViewTextBoxColumn CustomerAdress;
    }
}
