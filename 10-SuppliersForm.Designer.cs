namespace PharmacySystem.UI.Partners
{
    partial class SuppliersForm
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
            tabs = new TabControl();
            tabEdit = new TabPage();
            headerPanel = new Panel();
            label8 = new Label();
            lblSupplierCode = new Label();
            txtSupplierCode = new TextBox();
            lblArabicName = new Label();
            txtArabicName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblCurrentBalance = new Label();
            txtCurrentBalance = new TextBox();
            tabList = new TabPage();
            label3 = new Label();
            textBox1 = new TextBox();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            txtSearch = new TextBox();
            grid = new DataGridView();
            SupplierID = new DataGridViewTextBoxColumn();
            SupplierName = new DataGridViewTextBoxColumn();
            SupplierPhone = new DataGridViewTextBoxColumn();
            SupplierAdress = new DataGridViewTextBoxColumn();
            footerPanel = new Panel();
            btnAdd = new Button();
            btnSave = new Button();
            btnSaveChanges = new Button();
            btnDelete = new Button();
            btnClose = new Button();
            tabs.SuspendLayout();
            tabEdit.SuspendLayout();
            headerPanel.SuspendLayout();
            tabList.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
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
            tabs.Margin = new Padding(3, 5, 3, 5);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(984, 551);
            tabs.TabIndex = 0;
            // 
            // tabEdit
            // 
            tabEdit.BackColor = Color.White;
            tabEdit.Controls.Add(headerPanel);
            tabEdit.Controls.Add(lblSupplierCode);
            tabEdit.Controls.Add(txtSupplierCode);
            tabEdit.Controls.Add(lblArabicName);
            tabEdit.Controls.Add(txtArabicName);
            tabEdit.Controls.Add(lblPhone);
            tabEdit.Controls.Add(txtPhone);
            tabEdit.Controls.Add(lblAddress);
            tabEdit.Controls.Add(txtAddress);
            tabEdit.Controls.Add(lblCurrentBalance);
            tabEdit.Controls.Add(txtCurrentBalance);
            tabEdit.Location = new Point(4, 33);
            tabEdit.Margin = new Padding(3, 5, 3, 5);
            tabEdit.Name = "tabEdit";
            tabEdit.Size = new Size(976, 514);
            tabEdit.TabIndex = 0;
            tabEdit.Text = "الإضافة والتعديل";
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.BorderStyle = BorderStyle.FixedSingle;
            headerPanel.Controls.Add(label8);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(3, 5, 3, 5);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(6, 12, 6, 12);
            headerPanel.Size = new Size(976, 29);
            headerPanel.TabIndex = 107;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = SystemColors.Window;
            label8.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Navy;
            label8.Location = new Point(440, 4);
            label8.Name = "label8";
            label8.Size = new Size(157, 24);
            label8.TabIndex = 2;
            label8.Text = "إضافة وتعديل بيانات مورد";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSupplierCode
            // 
            lblSupplierCode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSupplierCode.AutoSize = true;
            lblSupplierCode.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblSupplierCode.Location = new Point(879, 70);
            lblSupplierCode.Name = "lblSupplierCode";
            lblSupplierCode.RightToLeft = RightToLeft.Yes;
            lblSupplierCode.Size = new Size(71, 24);
            lblSupplierCode.TabIndex = 2;
            lblSupplierCode.Text = "كود المورد";
            // 
            // txtSupplierCode
            // 
            txtSupplierCode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSupplierCode.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtSupplierCode.Location = new Point(680, 65);
            txtSupplierCode.Margin = new Padding(3, 5, 3, 5);
            txtSupplierCode.Name = "txtSupplierCode";
            txtSupplierCode.RightToLeft = RightToLeft.Yes;
            txtSupplierCode.Size = new Size(150, 32);
            txtSupplierCode.TabIndex = 3;
            txtSupplierCode.Text = "1";
            // 
            // lblArabicName
            // 
            lblArabicName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblArabicName.AutoSize = true;
            lblArabicName.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblArabicName.Location = new Point(865, 107);
            lblArabicName.Name = "lblArabicName";
            lblArabicName.RightToLeft = RightToLeft.Yes;
            lblArabicName.Size = new Size(85, 24);
            lblArabicName.TabIndex = 4;
            lblArabicName.Text = "الاسم العربي";
            // 
            // txtArabicName
            // 
            txtArabicName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtArabicName.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtArabicName.Location = new Point(504, 107);
            txtArabicName.Margin = new Padding(3, 5, 3, 5);
            txtArabicName.Name = "txtArabicName";
            txtArabicName.RightToLeft = RightToLeft.Yes;
            txtArabicName.Size = new Size(326, 32);
            txtArabicName.TabIndex = 5;
            // 
            // lblPhone
            // 
            lblPhone.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblPhone.Location = new Point(879, 148);
            lblPhone.Name = "lblPhone";
            lblPhone.RightToLeft = RightToLeft.Yes;
            lblPhone.Size = new Size(59, 24);
            lblPhone.TabIndex = 8;
            lblPhone.Text = "التليفون";
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtPhone.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtPhone.Location = new Point(504, 149);
            txtPhone.Margin = new Padding(3, 5, 3, 5);
            txtPhone.Name = "txtPhone";
            txtPhone.RightToLeft = RightToLeft.Yes;
            txtPhone.Size = new Size(326, 32);
            txtPhone.TabIndex = 9;
            // 
            // lblAddress
            // 
            lblAddress.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblAddress.Location = new Point(895, 194);
            lblAddress.Name = "lblAddress";
            lblAddress.RightToLeft = RightToLeft.Yes;
            lblAddress.Size = new Size(52, 24);
            lblAddress.TabIndex = 10;
            lblAddress.Text = "العنوان";
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtAddress.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtAddress.Location = new Point(504, 191);
            txtAddress.Margin = new Padding(3, 5, 3, 5);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.RightToLeft = RightToLeft.Yes;
            txtAddress.Size = new Size(326, 62);
            txtAddress.TabIndex = 11;
            // 
            // lblCurrentBalance
            // 
            lblCurrentBalance.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCurrentBalance.AutoSize = true;
            lblCurrentBalance.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            lblCurrentBalance.Location = new Point(864, 270);
            lblCurrentBalance.Name = "lblCurrentBalance";
            lblCurrentBalance.RightToLeft = RightToLeft.Yes;
            lblCurrentBalance.Size = new Size(83, 24);
            lblCurrentBalance.TabIndex = 41;
            lblCurrentBalance.Text = "الرصيد الحالي";
            // 
            // txtCurrentBalance
            // 
            txtCurrentBalance.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtCurrentBalance.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtCurrentBalance.Location = new Point(504, 267);
            txtCurrentBalance.Margin = new Padding(3, 5, 3, 5);
            txtCurrentBalance.Name = "txtCurrentBalance";
            txtCurrentBalance.RightToLeft = RightToLeft.Yes;
            txtCurrentBalance.Size = new Size(326, 32);
            txtCurrentBalance.TabIndex = 42;
            txtCurrentBalance.Text = "1674.00";
            txtCurrentBalance.TextAlign = HorizontalAlignment.Right;
            // 
            // tabList
            // 
            tabList.BackColor = Color.White;
            tabList.Controls.Add(label3);
            tabList.Controls.Add(textBox1);
            tabList.Controls.Add(panel1);
            tabList.Controls.Add(label1);
            tabList.Controls.Add(txtSearch);
            tabList.Controls.Add(grid);
            tabList.Location = new Point(4, 33);
            tabList.Margin = new Padding(3, 5, 3, 5);
            tabList.Name = "tabList";
            tabList.Size = new Size(976, 514);
            tabList.TabIndex = 1;
            tabList.Text = "البحث";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            label3.Location = new Point(883, 92);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(85, 24);
            label3.TabIndex = 109;
            label3.Text = "الاسم العربي";
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox1.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            textBox1.Location = new Point(627, 84);
            textBox1.Margin = new Padding(3, 5, 3, 5);
            textBox1.Name = "textBox1";
            textBox1.RightToLeft = RightToLeft.Yes;
            textBox1.Size = new Size(245, 32);
            textBox1.TabIndex = 110;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Font = new Font("Cairo", 7.2F, FontStyle.Bold);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 5, 3, 5);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(6, 12, 6, 12);
            panel1.Size = new Size(976, 29);
            panel1.TabIndex = 108;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Window;
            label2.Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(424, 4);
            label2.Name = "label2";
            label2.Size = new Size(60, 24);
            label2.TabIndex = 2;
            label2.Text = "الموردين";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            label1.Location = new Point(897, 53);
            label1.Name = "label1";
            label1.Size = new Size(71, 24);
            label1.TabIndex = 4;
            label1.Text = "كود المورد";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            txtSearch.Location = new Point(627, 45);
            txtSearch.Margin = new Padding(3, 5, 3, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(245, 32);
            txtSearch.TabIndex = 5;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 250);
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
            grid.Columns.AddRange(new DataGridViewColumn[] { SupplierID, SupplierName, SupplierPhone, SupplierAdress });
            grid.Dock = DockStyle.Bottom;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(220, 220, 220);
            grid.Location = new Point(0, 126);
            grid.Margin = new Padding(3, 5, 3, 5);
            grid.Name = "grid";
            grid.RightToLeft = RightToLeft.Yes;
            grid.RowHeadersVisible = false;
            grid.RowHeadersWidth = 51;
            grid.RowTemplate.Height = 30;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(976, 388);
            grid.TabIndex = 0;
            grid.CellContentClick += grid_CellContentClick;
            grid.CellDoubleClick += grid_CellDoubleClick;
            // 
            // SupplierID
            // 
            SupplierID.HeaderText = "الكود";
            SupplierID.MinimumWidth = 6;
            SupplierID.Name = "SupplierID";
            // 
            // SupplierName
            // 
            SupplierName.HeaderText = "الاسم";
            SupplierName.MinimumWidth = 6;
            SupplierName.Name = "SupplierName";
            // 
            // SupplierPhone
            // 
            SupplierPhone.HeaderText = "الهاتف";
            SupplierPhone.MinimumWidth = 6;
            SupplierPhone.Name = "SupplierPhone";
            // 
            // SupplierAdress
            // 
            SupplierAdress.HeaderText = "العنوان";
            SupplierAdress.MinimumWidth = 6;
            SupplierAdress.Name = "SupplierAdress";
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
            footerPanel.Location = new Point(0, 551);
            footerPanel.Margin = new Padding(3, 5, 3, 5);
            footerPanel.Name = "footerPanel";
            footerPanel.Size = new Size(984, 76);
            footerPanel.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(46, 125, 50);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(800, 13);
            btnAdd.Margin = new Padding(3, 5, 3, 5);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 48);
            btnAdd.TabIndex = 45;
            btnAdd.Text = "إضافة";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(33, 150, 243);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(690, 13);
            btnSave.Margin = new Padding(3, 5, 3, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 48);
            btnSave.TabIndex = 46;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.BackColor = Color.FromArgb(33, 150, 243);
            btnSaveChanges.FlatAppearance.BorderSize = 0;
            btnSaveChanges.FlatStyle = FlatStyle.Flat;
            btnSaveChanges.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.Location = new Point(580, 13);
            btnSaveChanges.Margin = new Padding(3, 5, 3, 5);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(100, 48);
            btnSaveChanges.TabIndex = 47;
            btnSaveChanges.Text = "حفظ التعديل";
            btnSaveChanges.UseVisualStyleBackColor = false;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(244, 67, 54);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(470, 13);
            btnDelete.Margin = new Padding(3, 5, 3, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 48);
            btnDelete.TabIndex = 48;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(192, 0, 192);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Cairo", 7.8F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(20, 13);
            btnClose.Margin = new Padding(3, 5, 3, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 48);
            btnClose.TabIndex = 49;
            btnClose.Text = "إغلاق";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // SuppliersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 627);
            Controls.Add(tabs);
            Controls.Add(footerPanel);
            Font = new Font("Cairo", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 5, 3, 5);
            Name = "SuppliersForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "الموردين";
            Load += SuppliersForm_Load;
            tabs.ResumeLayout(false);
            tabEdit.ResumeLayout(false);
            tabEdit.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            tabList.ResumeLayout(false);
            tabList.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            footerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabs;
        private TabPage tabEdit;
        private TabPage tabList;
        private DataGridView grid;
        private Panel footerPanel;
        private Label lblSupplierCode;
        private TextBox txtSupplierCode;
        private Label lblArabicName;
        private TextBox txtArabicName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblCurrentBalance;
        private TextBox txtCurrentBalance;
        private Button btnAdd;
        private Button btnSave;
        private Button btnSaveChanges;
        private Button btnDelete;
        private Button btnClose;
        private Label label1;
        private TextBox txtSearch;
        private DataGridViewTextBoxColumn SupplierID;
        private DataGridViewTextBoxColumn SupplierName;
        private DataGridViewTextBoxColumn SupplierPhone;
        private DataGridViewTextBoxColumn SupplierAdress;
        private Panel headerPanel;
        private Label label8;
        private Label label3;
        private TextBox textBox1;
        private Panel panel1;
        private Label label2;
    }
}
