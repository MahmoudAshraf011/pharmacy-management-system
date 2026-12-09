using PharmacySystem.Models;
using PharmacySystem.Services;

namespace PharmacySystem.UI.Partners
{
    public partial class SuppliersForm : Form
    {
        private readonly SuppliersService _service;


        private Supplier? _currentSupplier;
        public SuppliersForm()
        {
            InitializeComponent();


            // ????? DbContext ??????? ????????
            var db = DbConfig.CreateContext();
            _service = new SuppliersService(db);

            // ??? ??? DataGridView
            grid.AutoGenerateColumns = false;


            // ????? ???????? ??? ?? ?????? ????
            this.Load += async (s, e) => LoadSuppliers();

        }
        private void LoadSuppliers(string? search = null)
        {
            var suppliers = _service.Get(search);
            grid.Rows.Clear();

            foreach (var s in suppliers)
            {
                int rowIndex = grid.Rows.Add();
                grid.Rows[rowIndex].Cells["SupplierID"].Value = s.Id;
                grid.Rows[rowIndex].Cells["SupplierName"].Value = s.Name;
                grid.Rows[rowIndex].Cells["SupplierPhone"].Value = s.Phone;
                grid.Rows[rowIndex].Cells["SupplierAdress"].Value = s.Address;
            }
        }




        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearForm();
            _currentSupplier = null; // ?????? ???? ????
            tabs.SelectedTab = tabEdit;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            var supplier = GetFormData();
            supplier.Id = 0;
            _service.AddOrUpdate(supplier);
            LoadSuppliers();
            MessageBox.Show("?? ????? ?????");
            tabs.SelectedTab = tabList;
            ClearForm();
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentSupplier == null)
            {
                MessageBox.Show("???? ?????? ?????");
                return;
            }

            var confirm = MessageBox.Show("?? ???? ??? ???????", "?????", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                _service.Delete(_currentSupplier.Id);
                LoadSuppliers();
                ClearForm();
                MessageBox.Show("?? ?????");
            }
        }


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadSuppliers(txtSearch.Text);
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _currentSupplier = new Supplier
                {
                    Id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["SupplierID"].Value),
                    Name = grid.Rows[e.RowIndex].Cells["SupplierName"].Value?.ToString(),
                    Phone = grid.Rows[e.RowIndex].Cells["SupplierPhone"].Value?.ToString(),
                    Address = grid.Rows[e.RowIndex].Cells["SupplierAdress"].Value?.ToString()
                };

                FillForm(_currentSupplier);
                tabs.SelectedTab = tabEdit;
            }
        }


        private void FillForm(Supplier s)
        {
            txtSupplierCode.Text = s.Id.ToString();
            txtArabicName.Text = s.Name;
            txtPhone.Text = s.Phone;
            txtAddress.Text = s.Address;
            //txtCurrentBalance.Text = s.CurrentBalance.ToString();
            //txtTransactionLimit.Text = s.TransactionLimit.ToString();
            // ???? ???? ??????...
        }

        private Supplier GetFormData()
        {
            return new Supplier
            {
                Name = txtArabicName.Text,
                Phone = txtPhone.Text,
                Address = txtAddress.Text
            };
        }


        private void ClearForm()
        {
            foreach (Control c in tabEdit.Controls)
            {
                if (c is TextBox txt) txt.Clear();
                if (c is ComboBox cmb) cmb.SelectedIndex = -1;
                if (c is CheckBox chk) chk.Checked = false;
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (_currentSupplier == null)
            {
                MessageBox.Show("???? ?????? ?????");
                return;
            }

            var supplier = GetFormData();
            supplier.Id = _currentSupplier.Id;

            _service.AddOrUpdate(supplier);
            LoadSuppliers();
            MessageBox.Show("?? ???????");
            tabs.SelectedTab = tabList;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SuppliersForm_Load(object sender, EventArgs e)
        {

        }

        private void grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}




