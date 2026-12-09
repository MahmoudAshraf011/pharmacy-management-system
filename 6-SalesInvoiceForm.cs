using Microsoft.EntityFrameworkCore;
using PharmacySystem.Models;
using PharmacySystem.Services;
using PharmacySystem.Services.UI;
using PharmacySystem.UI.Items;
using PharmacySystem.UI.Partners;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Windows.Forms;

namespace PharmacySystem.UI.Sales
{
    public partial class SalesInvoiceForm : Form
    {
        private Customer? _currentCustomer;
        private SalesInvoice? _currentInvoice;
        private readonly StockService _stockService;
        private readonly WarehouseService _warehouseService;
        private readonly CustomersService _CustomersService;
        private readonly SalesService _sales_service;
        private readonly PharmacyDbContext _dbContext;

        private int _currentCustomerId = 1; // 0 = العميل النقدي
        public SalesInvoiceForm()
        {
            _dbContext = DbConfig.CreateContext();
            _CustomersService = new CustomersService(_dbContext); // تهيئة الخدمة
            _warehouseService = new WarehouseService(_dbContext);
            _stockService = new StockService(_dbContext);
            _sales_service = new SalesService(_dbContext);
            InitializeComponent();

            LoadWarehouses();
            LoadPaymentMethods();

            // أحداث الجريد
            gridDetails.CellDoubleClick += gridDetails_CellDoubleClick;
            gridDetails.CellEndEdit += gridDetails_CellEndEdit;
            gridDetails.KeyDown += gridDetails_KeyDown;
            gridDetails.CellValueChanged += gridDetails_CellValueChanged;
            gridDetails.EditingControlShowing += GridDetails_EditingControlShowing;

            gridHeader.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (gridHeader.IsCurrentCellDirty)
                    gridHeader.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };


            txtWarehouseId.Text = "1";


        }

        #region --- UI actions ---

        private void btnPickCustomer_Click(object sender, EventArgs e)
        {
            using var dlg = new CustomerSearchDialog();
            if (dlg.ShowDialog() == DialogResult.OK && dlg.SelectedItem != null)
            {
                _currentCustomer = dlg.SelectedItem;
                txtCustomerName.Text = _currentCustomer.Name;
                txtCustomerId.Text = _currentCustomer.Id.ToString();
                textBox2.Text = _currentCustomer.Phone;
                textBox1.Text = _currentCustomer.Name;

                // تحديث currentCustomerId لكي تُستخدم عند إنشاء الفاتورة
                _currentCustomerId = _currentCustomer.Id;
            }
        }


        private void btnNewInvoice_Click(object sender, EventArgs e) => NewInvoice();

        private int GetSelectedPaymentMethodId()
        {
            if (rb_PaymentCash.Checked) return 1;
            else if (rb_PaymentCedit.Checked) return 2;
            else if (rb_PaymentVisa.Checked) return 3;
            else if (rb_PaymentDelvery.Checked) return 4;

            // افتراضي لو مفيش واحد متعلم عليه
            return 1;
        }


        private void NewInvoice()
        {
            //  _currentCustomerId = 3; // 0 = العميل النقدي
            //  cmbWarehouses.Items = 1;

            gridHeader.DefaultCellStyle.SelectionBackColor = Color.White;
            gridHeader.DefaultCellStyle.SelectionForeColor = Color.Black;



            if (cmbWarehouses.SelectedItem == null)//|| cmbPaymentSystem.SelectedValue == null  || _currentCustomer == null
            {
                MessageBox.Show("يرجى اختيار المخزن والعميل  أولاً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _currentCustomerId = 1; // أو 3 لو عايز رقم آخر

            var warehouse = (Warehouse)cmbWarehouses.SelectedItem;
            if (warehouse == null)
            {
                MessageBox.Show("يرجى اختيار المخزن أولاً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // إنشاء الفاتورة مع العميل النقدي (Id = 0)
            _currentInvoice = _sales_service.CreateInvoice(new SalesInvoice
            {
                WarehouseId = warehouse.Id,
                CustomerId = _currentCustomerId, // هنا الرقم مباشرة
                                                 //  Date = dtpInvoiceDate.Value,
                Date = DateTime.Now,
                PaymentMethodId = GetSelectedPaymentMethodId(),
                Lines = new List<SalesInvoiceLine>()
            });

            txtInvoiceNumber.Text = _currentInvoice.Id.ToString();
            gridDetails.Rows.Clear();
            gridHeader.Rows.Clear();
            gridHeader.Rows.Add();

            // ✅ إضافة السطر الأول تلقائي عند إنشاء الفاتورة الجديدة
            int firstRowIndex = gridDetails.Rows.Add();
            gridDetails.CurrentCell = gridDetails.Rows[firstRowIndex].Cells["colItemCode"];
            gridDetails.BeginEdit(true);


            if (gridHeader.Rows.Count == 0)
                gridHeader.Rows.Add();

            // تعيين القيم إلى صفر
            var row = gridHeader.Rows[0];
            row.Cells["colItemCount"].Value = 0;
            row.Cells["colTotalValue"].Value = 0;
            row.Cells["colDiscountValue"].Value = 0;
            row.Cells["colDiscountPercent"].Value = 0;
            row.Cells["colNetTotal"].Value = 0;


            //   MessageBox.Show($"تم إنشاء فاتورة جديدة رقم {_currentInvoice.Id} بنجاح.");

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



        // دالة لاستدعاء نافذة البحث وتعبئة الصف
        private void OpenItemSearchAndFillRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= gridDetails.Rows.Count)
                return;

            using var dlg = new ItemSearchDialog();
            if (dlg.ShowDialog() == DialogResult.OK && dlg.SelectedItem != null)
            {
                FillRowWithItem(gridDetails.Rows[rowIndex], dlg.SelectedItem);
                AddOrUpdateLine(gridDetails.Rows[rowIndex]);
            }
        }

        #endregion

        #region --- Load lists ---

        public List<PaymentMethod> GetPaymentMethods() => _dbContext.PaymentMethods.ToList();

        private void LoadPaymentMethods()
        {
            cmbPaymentSystem.DataSource = GetPaymentMethods();
            cmbPaymentSystem.DisplayMember = "Name";
            cmbPaymentSystem.ValueMember = "Id";
        }

        private void LoadWarehouses()
        {
            cmbWarehouses.DataSource = _warehouseService.GetAll().ToList();
            cmbWarehouses.DisplayMember = "Name";
            cmbWarehouses.ValueMember = "Id";

            if (cmbWarehouses.SelectedItem is Warehouse w)
                txtWarehouseId.Text = w.Id.ToString();
        }

        #endregion

        #region --- Helpers ---

        private SalesInvoiceLine? GetLineByRow(DataGridViewRow row)
        {
            if (row.Tag != null && int.TryParse(row.Tag.ToString(), out int lineId))
                return _dbContext.SalesInvoiceLines.FirstOrDefault(l => l.Id == lineId);
            return null;
        }

        private bool RowIsComplete(DataGridViewRow row)
        {
            return row.Cells["colItemCode"].Value != null &&
                   row.Cells["colUnitId"].Value != null &&
                   row.Cells["colQuantity"].Value != null &&
                   row.Cells["colSalesPrice"].Value != null &&
                   row.Cells["colExpiryDate"].Value != null &&
                   decimal.TryParse(row.Cells["colQuantity"].Value?.ToString(), out decimal q) && q > 0 &&
                   decimal.TryParse(row.Cells["colSalesPrice"].Value?.ToString(), out decimal p) && p > 0;
        }

        private void FillRowWithItem(DataGridViewRow row, Item item)
        {
            row.Cells["colItemCode"].Value = item.Id;
            row.Cells["colItemName"].Value = item.Name;

            // وحدات
            var units = _sales_service.GetItemUnitSalesOptions(item.Id);
            if (row.Cells["colUnitId"] is DataGridViewComboBoxCell unitCell)
            {
                unitCell.DataSource = units;
                unitCell.DisplayMember = "UnitName";
                unitCell.ValueMember = "Id";
                var def = units.FirstOrDefault(u => u.IsDefault) ?? units.First();
                unitCell.Value = def.Id;
                row.Cells["colSalesPrice"].Value = def.SalesPrice;
            }

            // تواريخ صلاحية
            var expiry = (cmbWarehouses.SelectedValue != null)
                ? _sales_service.GetExpiryBatchOptions(item.Id, (int)cmbWarehouses.SelectedValue)
                : new List<ExpiryBatchOption>();

            if (row.Cells["colExpiryDate"] is DataGridViewComboBoxCell expiryCell)
            {
                expiryCell.DataSource = expiry;
                expiryCell.DisplayMember = "Expiry";
                expiryCell.ValueMember = "Id";
                if (expiry.Any()) expiryCell.Value = expiry.First().Id;
            }

            // 🧮 حساب الرصيد المتاح
            int warehouseId = Convert.ToInt32(txtWarehouseId.Text);
            int unitId = (int)((DataGridViewComboBoxCell)row.Cells["colUnitId"]).Value;

            decimal available = _stockService.GetAvailable(item.Id, unitId, warehouseId);
            row.Cells["item_stock"].Value = available;


            gridDetails.CurrentCell = row.Cells["colQuantity"];


            gridDetails.BeginEdit(true);
        }

        private void AddOrUpdateLine(DataGridViewRow row)
        {
            if (_currentInvoice == null) return;
            if (!RowIsComplete(row)) return;

            string code = row.Cells["colItemCode"].Value.ToString()!;
            var item = _sales_service.FindItemByCodeOrId(code);
            if (item == null) return;

            int unitId = Convert.ToInt32(row.Cells["colUnitId"].Value);
            decimal qty = Convert.ToDecimal(row.Cells["colQuantity"].Value);
            decimal price = Convert.ToDecimal(row.Cells["colSalesPrice"].Value);
            int batchId = Convert.ToInt32(row.Cells["colExpiryDate"].Value);

            // تحديث السعر لو المستخدم غير الوحدة
            var unitOption = _sales_service.GetItemUnitSalesOptions(item.Id).FirstOrDefault(u => u.Id == unitId);
            if (unitOption != null && price != unitOption.SalesPrice)
            {
                price = unitOption.SalesPrice;
                row.Cells["colSalesPrice"].Value = price;
            }

            decimal lineTotal = qty * price;
            row.Cells["colLineTotal"].Value = lineTotal;

            if (row.Tag == null)
            {
                var line = _sales_service.AddLineToInvoice(_currentInvoice.Id, item.Id, unitId, qty, price, batchId);
                if (line != null)
                {
                    row.Tag = line.Id;
                    row.Cells["colLineTotal"].Value = line.LineTotal;
                }
            }
            else
            {
                var line = GetLineByRow(row);
                if (line != null)
                {
                    line.ItemId = item.Id;
                    line.ItemUnitId = unitId;
                    line.Quantity = qty;
                    line.SalesPrice = price;
                    line.StockBatchId = batchId;
                    line.LineTotal = lineTotal;
                    _dbContext.SaveChanges();
                }
            }

            UpdateInvoiceHeaderSummary();
        }

        private void UpdateInvoiceHeaderSummary()
        {
            decimal total = gridDetails.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["colLineTotal"].Value != null)
                .Sum(r => Convert.ToDecimal(r.Cells["colLineTotal"].Value));

            if (gridHeader.Rows.Count == 0) gridHeader.Rows.Add();
            var header = gridHeader.Rows[0];
            decimal.TryParse(header.Cells["colDiscountPercent"].Value?.ToString(), out decimal discP);
            decimal.TryParse(header.Cells["colDiscountValue"].Value?.ToString(), out decimal discV);

            decimal net = total - (total * discP / 100) - discV;
            header.Cells["colTotalValue"].Value = total;
            header.Cells["colNetTotal"].Value = net;
        }

        #endregion

        #region --- Events ---

        private void gridDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && gridDetails.Columns[e.ColumnIndex].Name == "colItemCode")
            {
                using var dlg = new ItemSearchDialog();
                if (dlg.ShowDialog() == DialogResult.OK && dlg.SelectedItem != null)
                {
                    FillRowWithItem(gridDetails.Rows[e.RowIndex], dlg.SelectedItem);
                    AddOrUpdateLine(gridDetails.Rows[e.RowIndex]);
                }
            }
        }

        private void gridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = gridDetails.Rows[e.RowIndex];
            string col = gridDetails.Columns[e.ColumnIndex].Name;

            if (col == "colItemCode")
            {
                var code = row.Cells["colItemCode"].Value?.ToString();
                if (string.IsNullOrWhiteSpace(code)) return;

                var item = _sales_service.FindItemByCodeOrId(code);
                if (item == null)
                {
                    MessageBox.Show("كود الصنف غير موجود");
                    return;
                }

                // لو السطر قديم → امسحه
                var oldLine = GetLineByRow(row);
                if (oldLine != null)
                {
                    _dbContext.SalesInvoiceLines.Remove(oldLine);
                    _dbContext.SaveChanges();
                    row.Tag = null;
                }

                FillRowWithItem(row, item);
                AddOrUpdateLine(row);
            }
            else
            {
                AddOrUpdateLine(row);
            }

        }

        private void gridDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            AddOrUpdateLine(gridDetails.Rows[e.RowIndex]);
        }

        private void gridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                if (RowIsComplete(gridDetails.CurrentRow)) AddOrUpdateLine(gridDetails.CurrentRow);

                int idx = gridDetails.Rows.Add();
                gridDetails.CurrentCell = gridDetails.Rows[idx].Cells["colItemCode"];
                gridDetails.BeginEdit(true);
            }
        }

        private void GridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (gridDetails.CurrentCell == null) return;

            // ✅ لو العمود الحالي وحدة
            if (gridDetails.CurrentCell.OwningColumn.Name == "colUnitId" && e.Control is ComboBox cbUnit)
            {
                cbUnit.SelectedIndexChanged -= UnitComboBox_SelectedIndexChanged;
                cbUnit.SelectedIndexChanged += UnitComboBox_SelectedIndexChanged;
            }

            // ✅ لو العمود الحالي تاريخ صلاحية
            if (gridDetails.CurrentCell.OwningColumn.Name == "colExpiryDate" && e.Control is ComboBox cbExpiry)
            {
                cbExpiry.SelectedIndexChanged -= ExpiryComboBox_SelectedIndexChanged;
                cbExpiry.SelectedIndexChanged += ExpiryComboBox_SelectedIndexChanged;
            }
        }

        private void UnitComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (gridDetails.CurrentRow == null) return;
            var row = gridDetails.CurrentRow;
            var line = GetLineByRow(row);
            if (line == null || sender is not ComboBox cb || cb.SelectedValue == null) return;

            int unitId = 0;
            ItemUnitSalesOption? unitOpt = null;

            // ✅ الحالة الأولى: SelectedValue بيرجع int (لو ValueMember = "Id")
            if (cb.SelectedValue is int idValue)
            {
                unitId = idValue;
                unitOpt = _sales_service.GetItemUnitSalesOptions(line.ItemId).FirstOrDefault(u => u.Id == unitId);
            }


            if (unitOpt == null) return;

            /// تحديث القيم
            line.ItemUnitId = unitId;
            line.SalesPrice = unitOpt.SalesPrice;
            line.LineTotal = line.Quantity * line.SalesPrice;
            _dbContext.SaveChanges();

            // تحديث الجريد
            row.Cells["colSalesPrice"].Value = unitOpt.SalesPrice;
            row.Cells["colLineTotal"].Value = line.Quantity * unitOpt.SalesPrice;
            UpdateInvoiceHeaderSummary();
        }


        private void ExpiryComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (gridDetails.CurrentRow == null) return;
            var row = gridDetails.CurrentRow;
            var line = GetLineByRow(row);
            if (line == null || sender is not ComboBox cb || cb.SelectedValue == null) return;

            int batchId = 0;

            // ✅ الحالة الأولى: SelectedValue بيرجع int (لو ValueMember = "Id" مضبوط صح)
            if (cb.SelectedValue is int idValue)
            {
                batchId = idValue;
            }
            // ✅ الحالة الثانية: SelectedValue بيرجع object (مثلاً ExpiryBatchOption)
            else if (cb.SelectedValue is ExpiryBatchOption opt)
            {
                batchId = opt.Id;
            }
            // لو لأي سبب حاجة غير كده
            else
            {
                return;
            }

            var batch = _dbContext.StockBatches.FirstOrDefault(b => b.Id == batchId);
            if (batch == null) return;

            // تحديث القيم في السطر و الـ DB
            line.StockBatchId = batch.Id;
            line.ExpiryDate = batch.ExpiryDate;
            _dbContext.SaveChanges();

            // تحديث واجهة المستخدم
            row.Cells["colExpiryDate"].Value = batch.Id;
            UpdateInvoiceHeaderSummary();
        }



        #endregion

        #region --- حفظ / حذف ---


        private async void SaveInvoice()
        {
            if (_currentInvoice == null)
            {
                MessageBox.Show("لا توجد فاتورة لحفظها.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // التحقق من وجود سطور صالحة
            var hasValidLines = gridDetails.Rows
                .Cast<DataGridViewRow>()
                .Any(r => !r.IsNewRow
                          && RowIsComplete(r)
                          && Convert.ToDecimal(r.Cells["colQuantity"].Value ?? 0) > 0
                          && Convert.ToDecimal(r.Cells["colSalesPrice"].Value ?? 0) > 0);

            if (!hasValidLines)
            {
                MessageBox.Show("لا يمكن حفظ فاتورة بدون أصناف صحيحة (الكمية والسعر أكبر من صفر).",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal discountPercent = 0;
            decimal discountValue = 0;

            if (gridHeader.Rows.Count > 0)
            {
                var headerRow = gridHeader.Rows[0];
                decimal.TryParse(headerRow.Cells["colDiscountPercent"].Value?.ToString(), out discountPercent);
                decimal.TryParse(headerRow.Cells["colDiscountValue"].Value?.ToString(), out discountValue);
            }
            // حساب إجمالي الفاتورة من سطور الجريد
            decimal total = gridDetails.Rows
                .Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow && r.Cells["colLineTotal"].Value != null)
                .Sum(r => Convert.ToDecimal(r.Cells["colLineTotal"].Value));

            // حساب صافي الفاتورة بعد الخصم
            decimal netTotal = total - (total * discountPercent / 100) - discountValue;

            // تحديث الفاتورة
            _currentInvoice.Total = total;
            _currentInvoice.NetTotal = netTotal;
            _currentInvoice.DiscountPercent = discountPercent;
            _currentInvoice.DiscountValue = discountValue;
            _currentInvoice.Date = DateTime.Now;


            // ✅ إضافة حركات المخزون
            foreach (DataGridViewRow row in gridDetails.Rows)
            {
                if (row.IsNewRow) continue;
                if (!RowIsComplete(row)) continue;

                //   int itemId = Convert.ToInt32(row.Cells["colItemId"].Value);
                int itemId = Convert.ToInt32(row.Cells["colItemCode"].Value);
                int warehouseId = 1;
                decimal qty = Convert.ToDecimal(row.Cells["colQuantity"].Value);
                int batchId = Convert.ToInt32(row.Cells["colExpiryDate"].Value);

                // 1️⃣ إنشاء حركة مخزون (خروج)
                var txn = new InventoryTransaction
                {
                    Date = DateTime.Now,
                    Type = InventoryTxnType.Out, // بيع = خروج من المخزون
                    ItemId = itemId,
                    WarehouseId = warehouseId,
                    StockBatchId = batchId,
                    QuantityBase = qty,
                    Reference = $"فاتورة مبيعات رقم {_currentInvoice.Id}",
                    SourceType = InventorySourceType.SalesInvoice,
                    SourceId = _currentInvoice.Id
                };

                _dbContext.InventoryTransactions.Add(txn);

                // 2️⃣ تحديث رصيد الدفعة (طرح الكمية المباعة)
                var batch = _dbContext.StockBatches.FirstOrDefault(b => b.Id == batchId);
                if (batch != null)
                {
                    batch.Quantity -= qty;
                    if (batch.Quantity < 0) batch.Quantity = 0;
                }
            }

            // حفظ التغييرات في قاعدة البيانات
            _dbContext.SaveChanges();

            // إرسال رسالة واتساب (كما في كودك)
            try
            {
                if (!string.IsNullOrWhiteSpace(txtCustomerId.Text) && gridHeader.Rows.Count > 0)
                {
                    string phone = textBox2.Text.Trim();
                    string customerName = textBox1.Text.Trim();
                    string total_grid = gridHeader.Rows[0].Cells["colTotalValue"].Value?.ToString() ?? "0";
                    string total_dise = gridHeader.Rows[0].Cells["colDiscountValue"].Value?.ToString() ?? "0";
                    string total_net_grid = gridHeader.Rows[0].Cells["colNetTotal"].Value?.ToString() ?? "0";


                    if (!string.IsNullOrWhiteSpace(phone))
                    {
                        string msg = $"👋 أهلاً وسهلاً يا {customerName}!\n" +
                          $"..\n" +
                          $"🧾 *فاتورتك رقم:* {_currentInvoice.Id}\n" +
                          $"💰 *الإجمالي:* {total_grid} جنيه\n" +
                          $"..\n";

                        // ✅ فقط أضف سطور الكوبون لو فيها قيمة أكبر من صفر
                        if (decimal.TryParse(total_dise, out decimal diseValue) && diseValue > 0)
                        {
                            msg += $"🎁 *وعملنا لحضرتك كوبون بقيمة:* {diseValue} جنيه\n" +
                                   $"💰 *علشان يكون الصافي:* {total_net_grid} جنيه\n";
                        }
                        //else
                        //{
                        //    msg += $"💰 *الصافي:* {total_net_grid} جنيه\n";
                        //}

                        msg += $"🌿 شكرًا لتعاملك معنا 💚\n" +
                               $"نتمنى لك دوام الصحة والعافية 🌸";


                        await WhatsAppHelper.SendInvoiceWhatsApp(phone, customerName, msg);

                        await Task.Delay(2000);
                        // ✅ بعد الإرسال رجّع التركيز للفورم والجريد
                        this.Activate();
                        gridDetails.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"⚠️ حدث خطأ أثناء محاولة إرسال رسالة الواتساب:\n{ex.Message}",
                    "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


            // ✅ فتح فاتورة جديدة مباشرة مع فوكس على أول خلية
            NewInvoice();



        }


        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (gridDetails.CurrentRow == null || gridDetails.CurrentRow.IsNewRow) return;
            var row = gridDetails.CurrentRow;

            if (row.Tag != null && int.TryParse(row.Tag.ToString(), out int lineId))
            {
                var line = _dbContext.SalesInvoiceLines.FirstOrDefault(l => l.Id == lineId);
                if (line != null)
                {
                    _dbContext.SalesInvoiceLines.Remove(line);
                    _dbContext.SaveChanges();
                }
            }


            gridDetails.Rows.Remove(row);
            UpdateInvoiceHeaderSummary();
        }

        private void ResetForm()
        {
            //        _currentInvoice = null;
            //      _currentCustomer = null;

            txtInvoiceNumber.Clear();
            txtCustomerName.Clear();
            txtCustomerId.Clear();

            gridDetails.Rows.Clear();
            gridHeader.Rows.Clear();
            gridHeader.Rows.Add();

            //    cmbWarehouses.SelectedIndex = -1;
            //      cmbPaymentSystem.SelectedIndex = -1;
            dtpInvoiceDate.Value = DateTime.Now;



        }

        private void gridHeader_CellValueChanged_1(object sender, DataGridViewCellEventArgs e)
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

            row.Cells["colNetTotal"].Value = total - discountValue - (total * discountPercent / 100m);
        }

        #endregion

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtWarehouseId_TextChanged(object sender, EventArgs e)
        {

            if (int.TryParse(txtWarehouseId.Text, out int id))
            {
                var warehouse = _warehouseService.GetAll().FirstOrDefault(w => w.Id == id);
                if (warehouse != null)
                    cmbWarehouses.SelectedItem = warehouse;
            }

        }

        private void cmbWarehouses_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbWarehouses.SelectedItem is Warehouse w)
            {
                txtWarehouseId.Text = w.Id.ToString();
            }
        }

        private void txtCustomerId_TextChanged(object sender, EventArgs e)
        {

            // لو الخانة فاضية أو فيها نص غير رقم، نفرغ الحقول ونخرج
            if (!int.TryParse(txtCustomerId.Text.Trim(), out int id))
            {
                txtCustomerName.Clear();
                textBox1.Text = "مش موجود هذا الكود";
                return;
            }

            // نحاول نجيب العميل
            var cust = _CustomersService.Get(id.ToString())
                                        .FirstOrDefault(c => c.Id == id);

            if (cust != null)
            {
                // ✅ العميل موجود
                txtCustomerName.Text = cust.Name;
                textBox1.Text = cust.Name;
                textBox2.Text = cust.Phone;
            }
            else
            {
                // ❌ العميل غير موجود
                txtCustomerName.Clear();
                textBox1.Text = "مش موجود هذا الكود";
            }

        }

        private void btnIncompleteInvoices_Click(object sender, EventArgs e)
        {

        }

        private void btnPrintPreparation_Click(object sender, EventArgs e)
        {

        }

        private void btnSaveInvoice_Click(object sender, EventArgs e)
        {
            SaveInvoice();
        }

        private void SalesInvoiceForm_Load(object sender, EventArgs e)
        {
            UIHelper.ApplyFormStyle(this);
            NewInvoice();
        }

        private void SalesInvoiceForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl + N أو Ctrl + F1 → إضافة
            if (e.Control && (e.KeyCode == Keys.N || e.KeyCode == Keys.F1))
            {
                btnNewRow.PerformClick();
                e.Handled = true;
                return;
            }

            // Ctrl + S أو Ctrl + F10 → حفظ
            if (e.Control && (e.KeyCode == Keys.S || e.KeyCode == Keys.F10))
            {
                btnSaveInvoice.PerformClick();
                e.Handled = true;
                return;
            }

            // Ctrl + F2 → حذف (استخدم دالة مستقلة)
            if (e.Control && e.KeyCode == Keys.F2)
            {
                int rowIndex = gridDetails.CurrentCell?.RowIndex ?? -1;
                OpenItemSearchAndFillRow(rowIndex);
                e.Handled = true;
            }

            if (e.Control && e.KeyCode == Keys.D)
            {
                btnDeleteRow.PerformClick();
                e.Handled = true;
                return;
            }


            // Ctrl + C → إغلاق
            if (e.Control && e.KeyCode == Keys.C)
            {
                btnClose.PerformClick();
                e.Handled = true;
                return;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
