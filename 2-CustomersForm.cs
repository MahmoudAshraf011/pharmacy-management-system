using PharmacySystem.Models;
using PharmacySystem.Services;

namespace PharmacySystem.UI.Partners
{
    public partial class CustomersForm : Form
    {
        private readonly CustomersService _service;
        private Customer? _currentCustomer;

        public CustomersForm()
        {
            InitializeComponent();

            // إنشاء DbContext وتمريره للسيرفيس
            var db = DbConfig.CreateContext();
            _service = new CustomersService(db);

            // منع الإنشاء التلقائي للأعمدة
            grid.AutoGenerateColumns = false;

            // تحميل البيانات عند فتح الفورم
            this.Load += (s, e) => LoadCustomers();
        }

        private void LoadCustomers(string? search = null)
        {
            var customers = _service.Get(search);

            grid.Rows.Clear();

            foreach (var c in customers)
            {
                int rowIndex = grid.Rows.Add();
                grid.Rows[rowIndex].Cells["CustomerID"].Value = c.Id;
                grid.Rows[rowIndex].Cells["CustomerName"].Value = c.Name;
                grid.Rows[rowIndex].Cells["CustomerPhone"].Value = c.Phone;
                grid.Rows[rowIndex].Cells["CustomerAdress"].Value = c.Address;
            }
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = grid.Rows[e.RowIndex];
                _currentCustomer = new Customer
                {
                    Id = Convert.ToInt32(row.Cells["CustomerID"].Value),
                    Name = row.Cells["CustomerName"].Value?.ToString() ?? "",
                    Phone = row.Cells["CustomerPhone"].Value?.ToString() ?? "",
                    Address = row.Cells["CustomerAdress"].Value?.ToString() ?? ""
                };

                FillForm(_currentCustomer);
                tabs.SelectedTab = tabEdit;
            }
        }

        private void FillForm(Customer c)
        {
            txtCustomerCode.Text = c.Id.ToString();
            txtArabicName.Text = c.Name;
            txtPhone.Text = c.Phone;
            txtAddress.Text = c.Address;
        }

        private Customer GetFormData()
        {
            return new Customer
            {
                Name = txtArabicName.Text,
                Phone = txtPhone.Text,
                Address = txtAddress.Text
            };
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // عميل جديد
            var customer = GetFormData();
            customer.Id = 0; // إضافة جديدة

            _service.AddOrUpdate(customer);
            LoadCustomers();
            MessageBox.Show("تم الحفظ بنجاح");
            ClearForm();
            tabs.SelectedTab = tabList;
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null)
            {
                MessageBox.Show("اختر عميل للتعديل أولاً");
                return;
            }

            var customer = GetFormData();
            customer.Id = _currentCustomer.Id; // تعديل

            _service.AddOrUpdate(customer);
            LoadCustomers();
            MessageBox.Show("تم التعديل بنجاح");
            ClearForm();
            tabs.SelectedTab = tabList;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null)
            {
                MessageBox.Show("اختر عميل أولاً");
                return;
            }

            var confirm = MessageBox.Show("هل تريد حذف العميل؟", "تأكيد", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                _service.Delete(_currentCustomer.Id);
                LoadCustomers();
                ClearForm();
                MessageBox.Show("تم الحذف");
            }
        }

        private void ClearForm()
        {
            foreach (Control c in detailsPanel.Controls)
            {
                if (c is TextBox txt) txt.Clear();
                if (c is ComboBox cmb) cmb.SelectedIndex = -1;
                if (c is CheckBox chk) chk.Checked = false;
            }
        }

        private void txtEnterCodeName_TextChanged(object sender, EventArgs e)
        {
            LoadCustomers(txtEnterCodeName.Text);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearForm();
            _currentCustomer = null;
            tabs.SelectedTab = tabEdit;
        }

        private void lblEnterCodeName_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CustomersForm_Load(object sender, EventArgs e)
        {

        }
    }
}
