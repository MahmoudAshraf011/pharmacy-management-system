using FastReport;
using Microsoft.EntityFrameworkCore;
using PharmacySystem.Services;
using PharmacySystem.Services.UI;
using System.Data;



namespace PharmacySystem.UI.Reports
{
    public partial class SalesInvoicesReportForm : Form
    {
        public SalesInvoicesReportForm()
        {
            InitializeComponent();
            InitializeEvents();
        }

        #region 🔹 Event Initialization
        private void InitializeEvents()
        {
            btnSearch.Click += async (s, e) => await LoadInvoicesAsync();
            this.Load += async (s, e) => await LoadInvoicesAsync();
            gridInvoices.SelectionChanged += async (s, e) => await LoadSelectedInvoiceLinesAsync();

            //foreach (DataGridViewColumn col in gridInvoices.Columns)
            //{
            //    col.SortMode = DataGridViewColumnSortMode.Automatic;
            //}


            //foreach (DataGridViewColumn col in gridInvoiceLines.Columns)
            //{
            //    col.SortMode = DataGridViewColumnSortMode.Automatic;
            //}

        }
        #endregion

        #region 🔹 Invoices Loading Logic
        private async Task LoadInvoicesAsync()
        {
            using var db = Services.DbConfig.CreateContext();
            var service = new SalesService(db);

            // 🧭 فلترة البحث
            var from = dtpFromDate.Value.Date;
            var to = dtpToDate.Value.Date.AddDays(1).AddTicks(-1);
            var invoiceNo = txtInvoiceNumber.Text.Trim();
            var itemCode = txtItemCode.Text.Trim();

            // 📦 استعلام الفواتير
            var query = service.GetInvoices(from, to);

            if (!string.IsNullOrEmpty(invoiceNo))
                query = query.Where(i => i.Id.ToString().Contains(invoiceNo));

            if (!string.IsNullOrEmpty(itemCode))
                query = query.Where(i => i.Lines.Any(l => l.Item.Code.Contains(itemCode)));

            var invoices = await query
    .OrderByDescending(i => i.Id) // ← ترتيب تنازلي حسب رقم الفاتورة
    .Select(i => new
    {
        i.Id,
        i.Date,
        Customer = i.Customer != null ? i.Customer.Name : "نقدي",
        Warehouse = i.Warehouse != null ? i.Warehouse.Name : "",
        i.Total,
        i.DiscountValue,
        i.DiscountPercent,
        i.NetTotal
    })
    .ToListAsync();


            // 🧾 عرض النتائج
            gridInvoices.DataSource = invoices;
            SetInvoicesGridHeaders();

            // 📊 تحديث الملخص
            UpdateSummary(invoices);

            // 🔹 تحميل أول فاتورة افتراضيًا
            if (invoices.Any())
                await LoadInvoiceLinesAsync(invoices.First().Id);
            else
                gridInvoiceLines.DataSource = null;
        }
        #endregion

        #region 🔹 Invoice Lines Loading Logic
        private async Task LoadSelectedInvoiceLinesAsync()
        {
            if (gridInvoices.CurrentRow == null) return;

            if (gridInvoices.CurrentRow.Cells["Id"]?.Value is int invoiceId)
                await LoadInvoiceLinesAsync(invoiceId);
        }

        private async Task LoadInvoiceLinesAsync(int invoiceId)
        {
            using var db = Services.DbConfig.CreateContext();

            var invoice = await db.SalesInvoices
                .Include(i => i.Lines)
                    .ThenInclude(l => l.Item)
                .Include(i => i.Lines)
                    .ThenInclude(l => l.ItemUnit)
                        .ThenInclude(u => u.Unit)
                .Include(i => i.Lines)
                    .ThenInclude(l => l.StockBatch)
                .FirstOrDefaultAsync(i => i.Id == invoiceId);

            if (invoice == null)
            {
                gridInvoiceLines.DataSource = null;
                return;
            }

            var lines = invoice.Lines.Select(l => new
            {
                ItemCode = l.Item?.Code ?? "",
                ItemName = l.Item?.Name ?? "",
                UnitName = l.ItemUnit?.Unit?.Name ?? "",
                Quantity = l.Quantity,
                Price = l.SalesPrice,
                Expiry = l.StockBatch?.ExpiryDate != null
                    ? l.StockBatch.ExpiryDate.ToString("yyyy-MM-dd")
                    : "",
                Total = l.LineTotal
            }).ToList();

            gridInvoiceLines.DataSource = lines;
            SetInvoiceLinesGridHeaders();
        }
        #endregion

        #region 🔹 UI Helpers
        private void SetInvoicesGridHeaders()
        {
            if (gridInvoices.Columns.Count == 0) return;

            gridInvoices.Columns["Id"].HeaderText = "رقم الفاتورة";
            gridInvoices.Columns["Date"].HeaderText = "التاريخ";
            gridInvoices.Columns["Customer"].HeaderText = "العميل";
            gridInvoices.Columns["Warehouse"].HeaderText = "المخزن";
            gridInvoices.Columns["Total"].HeaderText = "الإجمالي";
            gridInvoices.Columns["DiscountValue"].HeaderText = "قيمة الخصم";
            gridInvoices.Columns["DiscountPercent"].HeaderText = "نسبة الخصم";
            gridInvoices.Columns["NetTotal"].HeaderText = "الصافي";
        }

        private void SetInvoiceLinesGridHeaders()
        {
            if (gridInvoiceLines.Columns.Count == 0) return;

            gridInvoiceLines.Columns["ItemCode"].HeaderText = "كود الصنف";
            gridInvoiceLines.Columns["ItemName"].HeaderText = "اسم الصنف";
            gridInvoiceLines.Columns["UnitName"].HeaderText = "الوحدة";
            gridInvoiceLines.Columns["Quantity"].HeaderText = "الكمية";
            gridInvoiceLines.Columns["Price"].HeaderText = "السعر";
            gridInvoiceLines.Columns["Expiry"].HeaderText = "تاريخ الصلاحية";
            gridInvoiceLines.Columns["Total"].HeaderText = "الإجمالي";
        }

        private void UpdateSummary(IEnumerable<dynamic> invoices)
        {
            var totalCount = invoices.Count();
            var totalNet = invoices.Sum(i => (decimal)i.NetTotal);
            lblSummary.Text = $"عدد الفواتير: {totalCount:N0} | الإجمالي: {totalNet:N2}";
        }
        #endregion

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {

            string reportPath = Path.Combine(Application.StartupPath, @"..\..\..\UI\Reports\InvoiceReceipt80mm.frx");


            if (!File.Exists(reportPath))
            {
                MessageBox.Show($"❌ ملف التقرير غير موجود:\n{reportPath}");
                return;
            }

            using Report report = new Report();
            report.Load(reportPath);
            report.Prepare(); // أو report.Print();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void filterPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SalesInvoicesReportForm_Load(object sender, EventArgs e)
        {
            // UIHelper.StyleFormTitle(lbltital);
            UIHelper.ApplyFormStyle(this);

            dtpFromDate.Value = DateTime.Now;
            dtpToDate.Value = DateTime.Now;


        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {

        }

        private void btnPrintA4_Click(object sender, EventArgs e)
        {

        }
    }
}
