using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BL.BlApi;
using BL.BO;

namespace UI
{
    public partial class CashierForm : Form
    {
        private readonly IBl _bl = Factory.Get;
        private Order _order = new Order();

        private ComboBox _cmbProducts = null!;
        private TextBox _txtProductId = null!;
        private NumericUpDown _nudQuantity = null!;
        private CheckBox _chkPreferred = null!;
        private DataGridView _dgvOrder = null!;
        private Label _lblTotal = null!;
        private Label _lblStatus = null!;

        private static readonly Color PrimaryBlue = Color.FromArgb(28, 58, 110);
        private static readonly Color ButtonBlue = Color.FromArgb(42, 114, 191);
        private static readonly Color SuccessGreen = Color.FromArgb(38, 128, 56);
        private static readonly Color ErrorRed = Color.FromArgb(175, 45, 45);
        private static readonly Font UiFont = new Font("Segoe UI", 9.5F);

        public CashierForm()
        {
            InitializeComponent();
            BuildUI();
            ResetOrder();
        }

        private void BuildUI()
        {
            // Header
            var header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = PrimaryBlue };
            var lblTitle = new Label
            {
                Text = "ממשק קופאי",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold)
            };
            var btnBack = new Button
            {
                Text = "חזור",
                Size = new Size(80, 30),
                Location = new Point(10, 11),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(50, 88, 148),
                ForeColor = Color.White,
                Font = UiFont,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (_, _) => Close();
            header.Controls.Add(lblTitle);
            header.Controls.Add(btnBack);
            btnBack.BringToFront();

            // Product selection group
            var selectionGroup = new GroupBox
            {
                Text = "בחירת מוצרים",
                Dock = DockStyle.Top,
                Height = 168,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.White,
                Padding = new Padding(12, 18, 12, 8)
            };

            // Row 1: select from list + preferred checkbox
            var lblSelect = new Label { Text = "בחר מוצר:", Location = new Point(14, 30), AutoSize = true, Font = UiFont };
            _cmbProducts = new ComboBox
            {
                Location = new Point(105, 27),
                Size = new Size(300, 23),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UiFont
            };
            _cmbProducts.SelectedIndexChanged += (_, _) =>
            {
                if (_cmbProducts.SelectedItem is Product p)
                    _txtProductId.Text = p.Id.ToString();
            };

            _chkPreferred = new CheckBox
            {
                Text = "לקוח מועדון",
                Location = new Point(430, 29),
                AutoSize = true,
                Font = UiFont
            };

            // Row 2: manual ID + quantity + action buttons
            var lblId = new Label { Text = "קוד מוצר:", Location = new Point(14, 72), AutoSize = true, Font = UiFont };
            _txtProductId = new TextBox { Location = new Point(105, 68), Size = new Size(105, 23), Font = UiFont };

            var lblQty = new Label { Text = "כמות:", Location = new Point(228, 72), AutoSize = true, Font = UiFont };
            _nudQuantity = new NumericUpDown
            {
                Location = new Point(278, 68),
                Size = new Size(65, 23),
                Minimum = 1,
                Maximum = 100,
                Value = 1,
                Font = UiFont
            };

            var btnAdd = new Button
            {
                Text = "הוסף להזמנה",
                Location = new Point(365, 60),
                Size = new Size(140, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = ButtonBlue,
                ForeColor = Color.White,
                Font = UiFont,
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAddProduct_Click;

            var btnFinish = new Button
            {
                Text = "סיים הזמנה",
                Location = new Point(520, 60),
                Size = new Size(140, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(48, 138, 60),
                ForeColor = Color.White,
                Font = UiFont,
                Cursor = Cursors.Hand
            };
            btnFinish.FlatAppearance.BorderSize = 0;
            btnFinish.Click += BtnFinishOrder_Click;

            var btnDelete = new Button
            {
                Text = "הסר מוצר נבחר",
                Location = new Point(365, 108),
                Size = new Size(295, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(175, 45, 45),
                ForeColor = Color.White,
                Font = UiFont,
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDeleteProduct_Click;

            selectionGroup.Controls.Add(lblSelect);
            selectionGroup.Controls.Add(_cmbProducts);
            selectionGroup.Controls.Add(_chkPreferred);
            selectionGroup.Controls.Add(lblId);
            selectionGroup.Controls.Add(_txtProductId);
            selectionGroup.Controls.Add(lblQty);
            selectionGroup.Controls.Add(_nudQuantity);
            selectionGroup.Controls.Add(btnAdd);
            selectionGroup.Controls.Add(btnFinish);
            selectionGroup.Controls.Add(btnDelete);

            // Order grid
            _dgvOrder = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                GridColor = Color.FromArgb(215, 222, 235),
                Font = new Font("Segoe UI", 9F),
                RowTemplate = { Height = 26 }
            };
            _dgvOrder.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(42, 114, 191);
            _dgvOrder.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dgvOrder.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _dgvOrder.EnableHeadersVisualStyles = false;
            _dgvOrder.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 253);
            _dgvOrder.DefaultCellStyle.SelectionBackColor = Color.FromArgb(175, 210, 248);
            _dgvOrder.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 20, 20);

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 6, 10, 0), BackColor = Color.White };
            gridPanel.Controls.Add(_dgvOrder);

            // Footer
            var footer = new Panel { Dock = DockStyle.Bottom, Height = 58, BackColor = Color.White };
            footer.Paint += (s, e) =>
                e.Graphics.DrawLine(new Pen(Color.FromArgb(210, 215, 228)), 0, 0, footer.Width, 0);
            _lblTotal = new Label
            {
                Location = new Point(16, 14),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = PrimaryBlue
            };
            _lblStatus = new Label
            {
                Location = new Point(16, 38),
                AutoSize = true,
                Font = UiFont,
                ForeColor = SuccessGreen
            };
            footer.Controls.Add(_lblTotal);
            footer.Controls.Add(_lblStatus);

            Controls.Add(gridPanel);
            Controls.Add(footer);
            Controls.Add(selectionGroup);
            Controls.Add(header);
        }

        private void ResetOrder()
        {
            _order = new Order { IsPreferredCustomer = false, Items = new List<ProductInOrder>() };
            LoadProducts();
            RefreshOrderGrid();
            _lblStatus.Text = "מוכן לקבלת הזמנה";
            _lblStatus.ForeColor = Color.FromArgb(90, 100, 120);
        }

        private void LoadProducts()
        {
            var products = _bl.Product.ReadAll().ToList();
            _cmbProducts.DataSource = null;
            _cmbProducts.DataSource = products;
            _cmbProducts.DisplayMember = "Name";
            _cmbProducts.ValueMember = "Id";
            _cmbProducts.SelectedIndex = products.Count > 0 ? 0 : -1;
        }

        private void RefreshOrderGrid()
        {
            var rows = (_order.Items ?? new List<ProductInOrder>()).Select(i => new
            {
                קוד = i.ProductId,
                מוצר = i.ProductName,
                כמות = i.QuantityInOrder,
                מחיר_בסיס = i.BasePrice.ToString("0.00"),
                מחיר_סופי = i.TotalPrice.ToString("0.00"),
                מבצעים = BuildSalesText(i)
            }).ToList();

            _dgvOrder.DataSource = null;
            _dgvOrder.DataSource = rows;
            _lblTotal.Text = $"סכום לתשלום: {_order.TotalPrice:0.00} ₪";
        }

        private string BuildSalesText(ProductInOrder item)
        {
            if (item.Sales != null && item.Sales.Any())
                return string.Join(" | ", item.Sales.Select(s => $"{s.CountForSale} יח' ב-{s.TotalPrice:0.00}"));

            try
            {
                var avail = _bl.Sale.ReadAll(s => s.IdProduct == item.ProductId).ToList();
                if (!avail.Any()) return "אין מבצעים";
                return string.Join(" | ", avail.Select(s =>
                    $"כל {s.CountForSale} ב-{s.TotalPrice:0.00}" + (s.NeedClub ? " [מועדון]" : "")));
            }
            catch { return "-"; }
        }

        private void BtnAddProduct_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(_txtProductId.Text, out int productId))
            {
                MessageBox.Show("אנא הזן קוד מוצר תקין.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _order.IsPreferredCustomer = _chkPreferred.Checked;
            int quantity = (int)_nudQuantity.Value;

            try
            {
                _bl.Order.AddProductToOrder(_order, productId, quantity);
                RefreshOrderGrid();
                LoadProducts();
                _lblStatus.Text = "המוצר נוסף להזמנה.";
                _lblStatus.ForeColor = SuccessGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _lblStatus.Text = "הוספה נכשלה.";
                _lblStatus.ForeColor = ErrorRed;
            }
        }

        private void BtnDeleteProduct_Click(object? sender, EventArgs e)
        {
            if (_dgvOrder.SelectedRows.Count == 0)
            {
                MessageBox.Show("בחר מוצר מהרשימה להסרה.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = (int)_dgvOrder.SelectedRows[0].Cells["קוד"].Value;
            var item = _order.Items?.FirstOrDefault(i => i.ProductId == productId);
            if (item == null) return;

            try
            {
                var product = _bl.Product.Read(productId);
                if (product != null)
                    _bl.Product.Update(new Product
                    {
                        Id = product.Id,
                        Name = product.Name,
                        Category = product.Category,
                        Price = product.Price,
                        QuantityInStock = product.QuantityInStock + item.QuantityInOrder
                    });

                _order.Items!.Remove(item);
                _bl.Order.CalcTotalPrice(_order);
                RefreshOrderGrid();
                LoadProducts();
                _lblStatus.Text = "המוצר הוסר מההזמנה.";
                _lblStatus.ForeColor = Color.FromArgb(90, 100, 120);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _lblStatus.Text = "הסרה נכשלה.";
                _lblStatus.ForeColor = ErrorRed;
            }
        }

        private void BtnFinishOrder_Click(object? sender, EventArgs e)
        {
            if (_order.Items == null || !_order.Items.Any())
            {
                MessageBox.Show("אין מוצרים בהזמנה.", "אזהרה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _order.IsPreferredCustomer = _chkPreferred.Checked;

            try
            {
                _bl.Order.DoOrder(_order);
                MessageBox.Show(
                    $"ההזמנה הושלמה בהצלחה.\nסך לתשלום: {_order.TotalPrice:0.00} ₪",
                    "סיום הזמנה",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                ResetOrder();
                _chkPreferred.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
