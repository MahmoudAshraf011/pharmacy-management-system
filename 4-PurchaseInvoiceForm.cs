using Microsoft.EntityFrameworkCore;
using PharmacySystem.Models;
using PharmacySystem.Services;
using PharmacySystem.Services.UI;
using PharmacySystem.UI.Items;
using PharmacySystem.UI.Partners;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PharmacySystem.UI.Purchases
{
    public partial class PurchaseInvoiceForm : Form
    {
        private Supplier? _currentSupplier;
        private PurchaseInvoice? _currentInvoice;

        private readonly PharmacyDbContext _dbContext;
        private readonly WarehouseService _warehouseService;
        private readonly PurchasesService _purchases_service;
        private readonly ItemUnitService _itemUnitService;

        public PurchaseInvoiceForm()
        {
            InitializeComponent();

            _dbContext = DbConfig.CreateContext();
            _warehouseService = new WarehouseService(_dbContext);
            _purchases_service = new PurchasesService(_dbContext);
            _itemUnitService = new ItemUnitService(_dbContext);

            LoadWarehouses();
            LoadPaymentMethods();
            SetupGrid();
            gridDetails.EditingControlShowing += gridDetails_EditingControlShowing;

        }

        #region === Initialization ===

        private void LoadWarehouses()
        {
            cmbWarehouses.DataSource = _warehouseService.GetAll().ToList();
            cmbWarehouses.DisplayMember = "Name";
            cmbWarehouses.ValueMember = "Id";
        }

        private void LoadPaymentMethods()
        {
            cmbPaymentSystem.DataSource = _dbContext.PaymentMethods.ToList();
            cmbPaymentSystem.DisplayMember = "Name";
            cmbPaymentSystem.ValueMember = "Id";
        }

        private void SetupGrid()
        {
            gridDetails.AutoGenerateColumns = false;
            gridDetails.AllowUserToAddRows = false;
            gridDetails.RowHeadersVisible = false;

            gridDetails.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (gridDetails.IsCurrentCellDirty)
                    gridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };

            gridHeader.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (gridHeader.IsCurrentCellDirty)
                    gridHeader.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
        }

        #endregion

        #region === Supplier & Invoice ===

        private void btnPickSupplier_Click(object sender, EventArgs e) => PickSupplier();

        private void PickSupplier()
        {
            using var dlg = new SupplierSearchDialog();
            if (dlg.ShowDialog() == DialogResult.OK && dlg.SelectedItem != null)
            {
                _currentSupplier = dlg.SelectedItem;
                txtSupplierName.Text = _currentSupplier.Name;
                txtSupplierId.Text = _currentSupplier.Id.ToString();
            }
        }

        private void btnNew_Click(object sender, EventArgs e) => NewInvoice();

        private void NewInvoice()
        {
            if (cmbWarehouses.SelectedItem == null || _currentSupplier == null || cmbPaymentSystem.SelectedValue == null)
            {
                MessageBox.Show("يرجى اختيار المخزن والمورد وطريقة الدفع أولاً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var warehouse = (Warehouse)cmbWarehouses.SelectedItem;
            _currentInvoice = _purchases_service.CreateInvoice(new PurchaseInvoice
            {
                WarehouseId = warehouse.Id,
                SupplierId = _currentSupplier.Id,
                Date = dtpInvoiceDate.Value,
                PaymentMethodId = (int)cmbPaymentSystem.SelectedValue,
                Lines = new List<PurchaseInvoiceLine>()
            });

            txtInvoiceNumber.Text = _currentInvoice.Id.ToString();
            gridDetails.Rows.Clear();
            gridHeader.Rows.Clear();
            gridHeader.Rows.Add();

            // ✅ إضافة السطر الأول تلقائي عند إنشاء الفاتورة الجديدة
            int firstRowIndex = gridDetails.Rows.Add();
            gridDetails.CurrentCell = gridDetails.Rows[firstRowIndex].Cells["colItemCode"];
            gridDetails.BeginEdit(true);

            MessageBox.Show($"تم إنشاء فاتورة جديدة رقم {_currentInvoice.Id} بنجاح.");
        }

        private void btnSave_Click(object sender, EventArgs e) => SaveInvoice();

        private void SaveInvoice()
        {
            if (_currentInvoice == null)
            {
                MessageBox.Show("لا يوجد فاتورة حالية.");
                return;
            }

            var inv = _dbContext.PurchaseInvoices
                .Include(i => i.Lines)
                .FirstOrDefault(i => i.Id == _currentInvoice.Id);
            if (inv == null) return;

            // ✅ التحقق من وجود أصناف
            if (inv.Lines == null || !inv.Lines.Any())
            {
                MessageBox.Show("لا يمكن حفظ الفاتورة بدون أصناف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ التحقق من الكميات
            if (inv.Lines.Any(l => l.Quantity <= 0))
            {
                MessageBox.Show("هناك أصناف بكميات صفرية. الرجاء تعديل الكميات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ التحقق من الإجمالي
            decimal total = inv.Lines.Sum(l => l.LineTotal);
            if (total <= 0)
            {
                MessageBox.Show("إجمالي الفاتورة صفر. الرجاء التحقق من الأسعار والكميات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ تحديث الهيدر
            var hdr = gridHeader.Rows[0];
            inv.DiscountValue = decimal.TryParse(hdr.Cells["colDiscountValue"].Value?.ToString(), out var dv) ? dv : 0;
            inv.DiscountPercent = decimal.TryParse(hdr.Cells["colDiscountPercent"].Value?.ToString(), out var dp) ? dp : 0;
            inv.Notes = hdr.Cells["colNotes"].Value?.ToString() ?? "";



            // 🔸 اسأل المستخدم عن نوع الحفظ
            var result = MessageBox.Show(
                "هل تريد حفظ الفاتورة الآن؟\nاختر 'نعم' للحفظ، 'لا' لتعليق الفاتورة، أو 'إلغاء' للعودة.",
                "خيارات الحفظ",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button1);

            if (result == DialogResult.Cancel)
                return; // رجوع بدون أي شيء

            if (result == DialogResult.No)
            {
                // 🟡 تعليق الفاتورة
                inv.IsSuspended = true; // خاصية جديدة نضيفها للموديل (لو مش موجودة)
                _purchases_service.UpdateInvoiceTotals(inv);

                MessageBox.Show($"تم تعليق الفاتورة رقم {inv.Id} بنجاح.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
                return;
            }

            // ✅ في حالة الحفظ العادي
            inv.IsSuspended = false;
            _purchases_service.UpdateInvoiceTotals(inv);
            _purchases_service.ReceiveInvoiceItems(inv);
            _purchases_service.RegisterSupplierLedger(inv);

            MessageBox.Show($"تم حفظ فاتورة المشتريات رقم {inv.Id} بنجاح.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetForm();
        }



        private void ResetForm()
        {
            _currentInvoice = null;
            _currentSupplier = null;

            txtInvoiceNumber.Clear();
            txtSupplierName.Clear();
            txtSupplierId.Clear();

            gridDetails.Rows.Clear();
            gridHeader.Rows.Clear();
            gridHeader.Rows.Add();

            cmbWarehouses.SelectedIndex = -1;
            cmbPaymentSystem.SelectedIndex = -1;
            dtpInvoiceDate.Value = DateTime.Now;
        }

        #endregion
        #region === Grid Events ===

        // تحديث الخصائص عند تغيير أي شيء في الهيدر
        private void gridHeader_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = gridHeader.Rows[e.RowIndex];
            decimal total = 0;

            foreach (DataGridViewRow detailRow in gridDetails.Rows)
            {
                if (detailRow.IsNewRow) continue;
                if (decimal.TryParse(detailRow.Cells["colLineTotal"].Value?.ToString(), out var lineTotal))
                    total += lineTotal;
            }

            decimal discountValue = decimal.TryParse(row.Cells["colDiscountValue"].Value?.ToString(), out var dv) ? dv : 0;
            decimal discountPercent = decimal.TryParse(row.Cells["colDiscountPercent"].Value?.ToString(), out var dp) ? dp : 0;

            var netTotal = total - discountValue - (total * discountPercent / 100m);
            row.Cells["colNetTotal"].Value = netTotal;
        }

        private void gridDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || gridDetails.Columns[e.ColumnIndex].Name != "colItemCode") return;

            using var dlg = new ItemSearchDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedItem != null)
                LoadItemToRow(gridDetails.Rows[e.RowIndex], dlg.SelectedItem);
        }


        private void gridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = gridDetails.Rows[e.RowIndex];
            var colName = gridDetails.Columns[e.ColumnIndex].Name;

            switch (colName)
            {
                case "colItemCode":
                    HandleItemCodeEntered(row);
                    break;
                case "colQuantity":
                case "colPurchasePrice":
                    UpdateLineTotal(row);
                    SaveOrUpdateLine(row);
                    break;
                case "colExpiry":
                    // معالجة التاريخ وتحويله فورًا للصيغة MM/yyyy
                    DateTime? expiry = ParseExpiryDate(row.Cells["colExpiry"].Value?.ToString());
                    if (expiry != null)
                    {
                        row.Cells["colExpiry"].Value = expiry.Value.ToString("MM/yyyy"); // هنا الصيغة المطلوبة
                    }
                    SaveOrUpdateLine(row);
                    break;
                case "colUnitId":
                    HandleUnitChanged(row);
                    break;
            }

            UpdateInvoiceTotals();
        }

        private void gridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;

            var row = gridDetails.CurrentRow;
            if (row == null) return;

            if (IsRowComplete(row))
            {
                SaveOrUpdateLine(row);
                AddNewRowBelow(row.Index);
            }
            else
            {
                gridDetails.CurrentCell = row.Cells["colQuantity"];
                gridDetails.BeginEdit(true);
            }
        }

        private void btnNewRow_Click(object sender, EventArgs e)
        {
            if (_currentInvoice == null)
            {
                MessageBox.Show("من فضلك أنشئ فاتورة جديدة أولاً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int newRowIndex = gridDetails.Rows.Add();
            var newRow = gridDetails.Rows[newRowIndex];
            gridDetails.CurrentCell = newRow.Cells["colItemCode"];
            gridDetails.BeginEdit(true);
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            var row = gridDetails.CurrentRow;
            if (row == null || row.IsNewRow) return;

            if (row.Tag != null && int.TryParse(row.Tag.ToString(), out int lineId))
            {
                var line = _dbContext.PurchaseInvoiceLines.FirstOrDefault(l => l.Id == lineId);
                if (line != null)
                {
                    _dbContext.PurchaseInvoiceLines.Remove(line);
                    _dbContext.SaveChanges();
                }
            }

            gridDetails.Rows.Remove(row);
            UpdateInvoiceTotals();
        }

        // === حدث جديد: التحكم في اختيار الوحدة فورًا ===
        private void gridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (gridDetails.CurrentCell.ColumnIndex == gridDetails.Columns["colUnitId"].Index &&
                e.Control is ComboBox combo)
            {
                combo.SelectedIndexChanged -= UnitCombo_SelectedIndexChanged;
                combo.SelectedIndexChanged += UnitCombo_SelectedIndexChanged;
            }
        }

        private void UnitCombo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (sender is ComboBox && gridDetails.CurrentRow != null)
            {
                HandleUnitChanged(gridDetails.CurrentRow); // تحديث السعر والـ LineTotal مباشرة
            }
        }

        #endregion

        #region === Row Handling Helpers ===

        private void HandleItemCodeEntered(DataGridViewRow row)
        {
            if (row.Tag != null && int.TryParse(row.Tag.ToString(), out int oldLineId))
            {
                var oldLine = _dbContext.PurchaseInvoiceLines.FirstOrDefault(l => l.Id == oldLineId);
                if (oldLine != null)
                {
                    _dbContext.PurchaseInvoiceLines.Remove(oldLine);
                    _dbContext.SaveChanges();
                }
                row.Tag = null;
            }

            row.Cells["colItemName"].Value = "";
            row.Cells["colPurchasePrice"].Value = 0;
            row.Cells["colQuantity"].Value = null;
            row.Cells["colLineTotal"].Value = 0;
            row.Cells["colExpiry"].Value = "";

            var codeText = row.Cells["colItemCode"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(codeText)) return;

            var item = _purchases_service.FindItemByCodeOrId(codeText);
            if (item != null)
                LoadItemToRow(row, item);
            else
                MessageBox.Show("كود الصنف غير موجود", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            UpdateInvoiceTotals();
        }

        private void LoadItemToRow(DataGridViewRow row, Item item)
        {
            row.Cells["colItemCode"].Value = item.Id;
            row.Cells["colItemName"].Value = item.Name;

            var units = _purchases_service.GetItemUnitPurchaseOptions(item.Id);
            if (row.Cells["colUnitId"] is DataGridViewComboBoxCell unitCell)
            {
                unitCell.DataSource = units;
                unitCell.DisplayMember = "UnitName";
                unitCell.ValueMember = "Id";

                var defaultUnit = units.FirstOrDefault(u => u.IsDefault) ?? units.First();
                unitCell.Value = defaultUnit.Id;
                row.Cells["colPurchasePrice"].Value = defaultUnit.PurchasePrice;
            }

            row.Cells["colQuantity"].Value = 1;
            UpdateLineTotal(row);
            row.Cells["colExpiry"].Value = $"{DateTime.Now.Month:D2}/{DateTime.Now.Year}";

            gridDetails.CurrentCell = row.Cells["colQuantity"];
            gridDetails.BeginEdit(true);
        }

        private void UpdateLineTotal(DataGridViewRow row)
        {
            decimal.TryParse(row.Cells["colQuantity"].Value?.ToString(), out var qty);
            decimal.TryParse(row.Cells["colPurchasePrice"].Value?.ToString(), out var price);
            row.Cells["colLineTotal"].Value = qty * price;
        }

        private void SaveOrUpdateLine(DataGridViewRow row)
        {
            if (_currentInvoice == null || !IsRowComplete(row)) return;

            var codeText = row.Cells["colItemCode"].Value.ToString();
            var item = _dbContext.Items.Include(i => i.ItemUnits)
                         .FirstOrDefault(i => i.Code == codeText || i.Id.ToString() == codeText);
            if (item == null) return;

            int unitId = Convert.ToInt32(row.Cells["colUnitId"].Value);
            decimal qty = Convert.ToDecimal(row.Cells["colQuantity"].Value);
            decimal price = Convert.ToDecimal(row.Cells["colPurchasePrice"].Value);

            DateTime? expiry = ParseExpiryDate(row.Cells["colExpiry"].Value?.ToString());

            if (row.Tag == null)
            {
                var line = _purchases_service.AddLineToInvoice(_currentInvoice.Id, item.Id, unitId, qty, price, expiry);
                if (line != null) row.Tag = line.Id;
            }
            else
            {
                if (int.TryParse(row.Tag.ToString(), out int lineId))
                {
                    var line = _dbContext.PurchaseInvoiceLines.FirstOrDefault(l => l.Id == lineId);
                    if (line != null)
                    {
                        line.Quantity = qty;
                        line.PurchasePrice = price;
                        line.LineTotal = qty * price;
                        line.ItemUnitId = unitId;
                        line.ExpiryDate = expiry;
                        _dbContext.SaveChanges();
                    }
                }
            }
        }

        private DateTime? ParseExpiryDate(string? expiryText)
        {
            if (string.IsNullOrWhiteSpace(expiryText)) return null;

            expiryText = expiryText.Trim();

            if (DateTime.TryParseExact(expiryText, "MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime dt1))
            {
                return new DateTime(dt1.Year, dt1.Month, 1);
            }

            if (expiryText.Length == 6 &&
                int.TryParse(expiryText.Substring(0, 2), out int month6) &&
                int.TryParse(expiryText.Substring(2, 4), out int year6))
            {
                if (month6 >= 1 && month6 <= 12)
                    return new DateTime(year6, month6, 1);
            }

            if (expiryText.Length == 4 &&
                int.TryParse(expiryText.Substring(0, 2), out int month4) &&
                int.TryParse(expiryText.Substring(2, 2), out int year4))
            {
                if (month4 >= 1 && month4 <= 12)
                {
                    int fullYear = 2000 + year4;
                    return new DateTime(fullYear, month4, 1);
                }
            }

            MessageBox.Show("تنسيق تاريخ انتهاء الصلاحية غير صالح. الرجاء إدخال الشهر والسنة مثل 10/2025 أو 102025 أو 1250.",
                            "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            return null;
        }

        private void HandleUnitChanged(DataGridViewRow row)
        {
            if (int.TryParse(row.Cells["colUnitId"].Value?.ToString(), out int unitId) &&
                decimal.TryParse(row.Cells["colQuantity"].Value?.ToString(), out decimal qty))
            {
                var updated = _purchases_service.UpdateLinePricesOnUnitChange(
                    row.Tag != null && int.TryParse(row.Tag.ToString(), out var lineId) ? lineId : 0,
                    unitId, qty);

                row.Cells["colPurchasePrice"].Value = updated.purchasePrice;
                row.Cells["colLineTotal"].Value = updated.lineTotal;
            }

            SaveOrUpdateLine(row);
        }

        private void AddNewRowBelow(int currentRowIndex)
        {
            int newRowIndex = (currentRowIndex == gridDetails.Rows.Count - 1)
                ? gridDetails.Rows.Add()
                : currentRowIndex + 1;

            gridDetails.CurrentCell = gridDetails.Rows[newRowIndex].Cells["colItemCode"];
            gridDetails.BeginEdit(true);
        }

        private bool IsRowComplete(DataGridViewRow row)
        {
            return !string.IsNullOrWhiteSpace(row.Cells["colItemCode"].Value?.ToString()) &&
                   decimal.TryParse(row.Cells["colQuantity"].Value?.ToString(), out var q) && q > 0 &&
                   decimal.TryParse(row.Cells["colPurchasePrice"].Value?.ToString(), out var p) && p > 0 &&
                   !string.IsNullOrWhiteSpace(row.Cells["colExpiry"].Value?.ToString());
        }

        private void UpdateInvoiceTotals()
        {
            decimal total = 0;
            int itemCount = 0;

            foreach (DataGridViewRow row in gridDetails.Rows)
            {
                if (row.IsNewRow) continue;
                if (decimal.TryParse(row.Cells["colLineTotal"].Value?.ToString(), out var lineTotal))
                    total += lineTotal;
                itemCount++;
            }

            if (gridHeader.Rows.Count == 0) gridHeader.Rows.Add();
            var hdr = gridHeader.Rows[0];

            hdr.Cells["colItemCount"].Value = itemCount;
            hdr.Cells["colTotalValue"].Value = total;

            decimal discountValue = decimal.TryParse(hdr.Cells["colDiscountValue"].Value?.ToString(), out var dv) ? dv : 0;
            decimal discountPercent = decimal.TryParse(hdr.Cells["colDiscountPercent"].Value?.ToString(), out var dp) ? dp : 0;

            hdr.Cells["colNetTotal"].Value = total - discountValue - (total * discountPercent / 100m);
        }

        #endregion
        private void LoadInvoiceToForm(PurchaseInvoice invoice)
        {
            _currentInvoice = invoice;
            _currentSupplier = invoice.Supplier;

            txtInvoiceNumber.Text = invoice.Id.ToString();
            txtSupplierName.Text = invoice.Supplier?.Name ?? "";
            txtSupplierId.Text = invoice.SupplierId.ToString();

            cmbWarehouses.SelectedValue = invoice.WarehouseId;
            cmbPaymentSystem.SelectedValue = invoice.PaymentMethodId;
            dtpInvoiceDate.Value = invoice.Date;

            gridHeader.Rows.Clear();
            gridDetails.Rows.Clear();

            var hdrRow = gridHeader.Rows.Add();
            var hdr = gridHeader.Rows[hdrRow];
            hdr.Cells["colDiscountValue"].Value = invoice.DiscountValue;
            hdr.Cells["colDiscountPercent"].Value = invoice.DiscountPercent;
            hdr.Cells["colNotes"].Value = invoice.Notes;
            hdr.Cells["colItemCount"].Value = invoice.Lines.Count;
            hdr.Cells["colTotalValue"].Value = invoice.Total;
            hdr.Cells["colNetTotal"].Value = invoice.NetTotal;

            foreach (var line in invoice.Lines)
            {
                int idx = gridDetails.Rows.Add();
                var row = gridDetails.Rows[idx];
                row.Tag = line.Id;

                row.Cells["colItemCode"].Value = line.ItemId;
                row.Cells["colItemName"].Value = line.Item?.Name ?? "";
                row.Cells["colQuantity"].Value = line.Quantity;
                row.Cells["colPurchasePrice"].Value = line.PurchasePrice;
                row.Cells["colLineTotal"].Value = line.LineTotal;
                row.Cells["colExpiry"].Value = line.ExpiryDate?.ToString("MM/yyyy");

                var units = _purchases_service.GetItemUnitPurchaseOptions(line.ItemId);
                if (row.Cells["colUnitId"] is DataGridViewComboBoxCell unitCell)
                {
                    unitCell.DataSource = units;
                    unitCell.DisplayMember = "UnitName";
                    unitCell.ValueMember = "Id";
                    unitCell.Value = line.ItemUnitId;
                }
            }

            MessageBox.Show($"تم تحميل فاتورة رقم {invoice.Id} بنجاح.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRetrieve_Click(object sender, EventArgs e)
        {
            using var dlg = new PurchaseInvoicePickerDialog();
            if (dlg.ShowDialog() == DialogResult.OK && dlg.SelectedInvoice != null)
            {
                LoadInvoiceToForm(dlg.SelectedInvoice);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PurchaseInvoiceForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyFormStyle(this);
        }

        private void gridHeader_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
