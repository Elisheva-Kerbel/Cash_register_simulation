using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BL.BlApi;
using BL.BO;

namespace UI
{
    public partial class MamagerForm : Form
    {
        private readonly IBl _bl = Factory.Get;

        private DataGridView _dgvCustomers = null!;
        private TextBox _txtCustomerFilter = null!;
        private Panel _customerListPanel = null!;

        private DataGridView _dgvProducts = null!;
        private TextBox _txtProductFilter = null!;
        private Panel _productListPanel = null!;

        private DataGridView _dgvSales = null!;
        private TextBox _txtSaleFilter = null!;
        private Panel _saleListPanel = null!;

        private ComboBox _cmbCustomerField = null!;
        private ComboBox _cmbProductField = null!;
        private ComboBox _cmbSaleField = null!;

        private static readonly Color PrimaryBlue = Color.FromArgb(28, 58, 110);
        private static readonly Color ButtonBlue = Color.FromArgb(42, 114, 191);
        private static readonly Color DangerRed = Color.FromArgb(175, 45, 45);
        private static readonly Color LightBg = Color.FromArgb(245, 247, 250);
        private static readonly Font UiFont = new Font("Segoe UI", 9.5F);

        public MamagerForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            var header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = PrimaryBlue };
            var lblTitle = new Label
            {
                Text = "לוח בקרה - מנהל",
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

            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F)
            };

            var tabCustomers = new TabPage { Text = "  לקוחות  ", BackColor = LightBg, Padding = new Padding(0) };
            var tabProducts = new TabPage { Text = "  מוצרים  ", BackColor = LightBg, Padding = new Padding(0) };
            var tabSales = new TabPage { Text = "  מבצעים  ", BackColor = LightBg, Padding = new Padding(0) };

            BuildCustomerTab(tabCustomers);
            BuildProductTab(tabProducts);
            BuildSaleTab(tabSales);

            tabs.TabPages.Add(tabCustomers);
            tabs.TabPages.Add(tabProducts);
            tabs.TabPages.Add(tabSales);

            Controls.Add(tabs);
            Controls.Add(header);
        }

        private void BuildCustomerTab(TabPage tab)
        {
            var btnPanel = BuildButtonPanel();
            var btnShow = MakeActionButton("הצגת לקוח", ButtonBlue);
            var btnList = MakeActionButton("רשימת לקוחות", ButtonBlue);
            var btnAdd = MakeActionButton("הוספת לקוח", ButtonBlue);
            var btnUpdate = MakeActionButton("עדכון לקוח", ButtonBlue);
            var btnDelete = MakeActionButton("מחיקת לקוח", DangerRed);
            LayoutButtonsVertically(btnPanel, btnShow, btnList, btnAdd, btnUpdate, btnDelete);

            var contentArea = new Panel { Dock = DockStyle.Fill };
            var placeholder = BuildPlaceholder("לחץ על \"רשימת לקוחות\" להצגת הרשימה");
            _customerListPanel = BuildListPanel(out _txtCustomerFilter, out _cmbCustomerField, out _dgvCustomers, () => RefreshCustomerGrid(), "הכל", "שם", "כתובת", "טלפון");
            _customerListPanel.Visible = false;

            contentArea.Controls.Add(placeholder);
            contentArea.Controls.Add(_customerListPanel);

            tab.Controls.Add(contentArea);
            tab.Controls.Add(btnPanel);

            btnList.Click += (_, _) => ToggleListPanel(_customerListPanel, placeholder, RefreshCustomerGrid);
            btnShow.Click += (_, _) => ShowCustomer();
            btnAdd.Click += (_, _) => AddCustomer();
            btnUpdate.Click += (_, _) => UpdateCustomer();
            btnDelete.Click += (_, _) => DeleteCustomer();
        }

        private void BuildProductTab(TabPage tab)
        {
            var btnPanel = BuildButtonPanel();
            var btnShow = MakeActionButton("הצגת מוצר", ButtonBlue);
            var btnList = MakeActionButton("רשימת מוצרים", ButtonBlue);
            var btnAdd = MakeActionButton("הוספת מוצר", ButtonBlue);
            var btnUpdate = MakeActionButton("עדכון מוצר", ButtonBlue);
            var btnDelete = MakeActionButton("מחיקת מוצר", DangerRed);
            LayoutButtonsVertically(btnPanel, btnShow, btnList, btnAdd, btnUpdate, btnDelete);

            var contentArea = new Panel { Dock = DockStyle.Fill };
            var placeholder = BuildPlaceholder("לחץ על \"רשימת מוצרים\" להצגת הרשימה");
            _productListPanel = BuildListPanel(out _txtProductFilter, out _cmbProductField, out _dgvProducts, () => RefreshProductGrid(), "הכל", "שם", "קטגוריה");
            _productListPanel.Visible = false;

            contentArea.Controls.Add(placeholder);
            contentArea.Controls.Add(_productListPanel);

            tab.Controls.Add(contentArea);
            tab.Controls.Add(btnPanel);

            btnList.Click += (_, _) => ToggleListPanel(_productListPanel, placeholder, RefreshProductGrid);
            btnShow.Click += (_, _) => ShowProduct();
            btnAdd.Click += (_, _) => AddProduct();
            btnUpdate.Click += (_, _) => UpdateProduct();
            btnDelete.Click += (_, _) => DeleteProduct();
        }

        private void BuildSaleTab(TabPage tab)
        {
            var btnPanel = BuildButtonPanel();
            var btnShow = MakeActionButton("הצגת מבצע", ButtonBlue);
            var btnList = MakeActionButton("רשימת מבצעים", ButtonBlue);
            var btnAdd = MakeActionButton("הוספת מבצע", ButtonBlue);
            var btnUpdate = MakeActionButton("עדכון מבצע", ButtonBlue);
            var btnDelete = MakeActionButton("מחיקת מבצע", DangerRed);
            LayoutButtonsVertically(btnPanel, btnShow, btnList, btnAdd, btnUpdate, btnDelete);

            var contentArea = new Panel { Dock = DockStyle.Fill };
            var placeholder = BuildPlaceholder("לחץ על \"רשימת מבצעים\" להצגת הרשימה");
            _saleListPanel = BuildListPanel(out _txtSaleFilter, out _cmbSaleField, out _dgvSales, () => RefreshSaleGrid(), "הכל", "קוד מוצר", "דורש מועדון");
            _saleListPanel.Visible = false;

            contentArea.Controls.Add(placeholder);
            contentArea.Controls.Add(_saleListPanel);

            tab.Controls.Add(contentArea);
            tab.Controls.Add(btnPanel);

            btnList.Click += (_, _) => ToggleListPanel(_saleListPanel, placeholder, RefreshSaleGrid);
            btnShow.Click += (_, _) => ShowSale();
            btnAdd.Click += (_, _) => AddSale();
            btnUpdate.Click += (_, _) => UpdateSale();
            btnDelete.Click += (_, _) => DeleteSale();
        }

        private static void ToggleListPanel(Panel listPanel, Label placeholder, Action refresh)
        {
            if (!listPanel.Visible)
            {
                placeholder.Visible = false;
                listPanel.Visible = true;
                refresh();
            }
            else
            {
                listPanel.Visible = false;
                placeholder.Visible = true;
            }
        }

        private static Panel BuildButtonPanel()
        {
            return new Panel
            {
                Dock = DockStyle.Right,
                Width = 218,
                BackColor = Color.FromArgb(235, 239, 247),
                Padding = new Padding(14)
            };
        }

        private static Label BuildPlaceholder(string text)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(155, 160, 170),
                Font = new Font("Segoe UI", 11F),
                BackColor = Color.FromArgb(245, 247, 250)
            };
        }

        private static Panel BuildListPanel(out TextBox filterBox, out ComboBox fieldBox, out DataGridView grid, Action refresh, params string[] fieldOptions)
        {
            var panel = new Panel { Dock = DockStyle.Fill };

            var filterStrip = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.FromArgb(232, 238, 250),
                Padding = new Padding(8, 9, 8, 5)
            };
            var lblField = new Label { Text = "שדה:", Location = new Point(8, 12), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            var cmbField = new ComboBox { Location = new Point(50, 9), Size = new Size(110, 23), Font = new Font("Segoe UI", 9.5F), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var f in fieldOptions) cmbField.Items.Add(f);
            if (cmbField.Items.Count > 0) cmbField.SelectedIndex = 0;

            var lblFilter = new Label { Text = "חיפוש:", Location = new Point(172, 12), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            var txtFilter = new TextBox { Location = new Point(228, 9), Size = new Size(140, 23), Font = new Font("Segoe UI", 9.5F) };
            var btnFilter = new Button
            {
                Text = "סנן",
                Location = new Point(378, 8),
                Size = new Size(58, 26),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(42, 114, 191),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand
            };
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.Click += (_, _) => refresh();
            txtFilter.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) refresh(); };

            filterStrip.Controls.Add(lblField);
            filterStrip.Controls.Add(cmbField);
            filterStrip.Controls.Add(lblFilter);
            filterStrip.Controls.Add(txtFilter);
            filterStrip.Controls.Add(btnFilter);

            var dgv = new DataGridView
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
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(42, 114, 191);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 253);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(175, 210, 248);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 20, 20);

            panel.Controls.Add(dgv);
            panel.Controls.Add(filterStrip);

            filterBox = txtFilter;
            fieldBox = cmbField;
            grid = dgv;
            return panel;
        }

        private static Button MakeActionButton(string text, Color backColor)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(185, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static void LayoutButtonsVertically(Panel parent, params Button[] buttons)
        {
            int y = 16;
            foreach (var btn in buttons)
            {
                btn.Location = new Point(14, y);
                parent.Controls.Add(btn);
                y += 54;
            }
        }

        // --- Data refresh ---

        private void RefreshCustomerGrid()
        {
            string filter = _txtCustomerFilter.Text.Trim();
            string field = _cmbCustomerField.SelectedItem?.ToString() ?? "הכל";
            _dgvCustomers.DataSource = _bl.Customer.ReadAll(c =>
            {
                if (string.IsNullOrWhiteSpace(filter)) return true;
                return field switch
                {
                    "שם"     => c.Name.Contains(filter, StringComparison.OrdinalIgnoreCase),
                    "כתובת"  => (c.Address ?? "").Contains(filter, StringComparison.OrdinalIgnoreCase),
                    "טלפון"  => c.Phone.Contains(filter),
                    _        => c.Name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                                (c.Address ?? "").Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                                c.Phone.Contains(filter)
                };
            }).ToList();
        }

        private void RefreshProductGrid()
        {
            string filter = _txtProductFilter.Text.Trim();
            string field = _cmbProductField.SelectedItem?.ToString() ?? "הכל";
            _dgvProducts.DataSource = _bl.Product.ReadAll(p =>
            {
                if (string.IsNullOrWhiteSpace(filter)) return true;
                return field switch
                {
                    "שם"       => p.Name.Contains(filter, StringComparison.OrdinalIgnoreCase),
                    "קטגוריה"  => p.Category.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase),
                    _          => p.Name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                                  p.Category.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase)
                };
            }).ToList();
        }

        private void RefreshSaleGrid()
        {
            string filter = _txtSaleFilter.Text.Trim();
            string field = _cmbSaleField.SelectedItem?.ToString() ?? "הכל";
            _dgvSales.DataSource = _bl.Sale.ReadAll(s =>
            {
                if (string.IsNullOrWhiteSpace(filter)) return true;
                return field switch
                {
                    "קוד מוצר"    => s.IdProduct.ToString().Contains(filter),
                    "דורש מועדון" => s.NeedClub == (filter == "כן" || filter == "true"),
                    _             => s.Id.ToString().Contains(filter) ||
                                     s.IdProduct.ToString().Contains(filter)
                };
            }).ToList();
        }

        // --- Customer operations ---

        private void ShowCustomer()
        {
            if (!TryPromptInt("הצגת לקוח", "מספר לקוח", out int id)) return;
            var c = _bl.Customer.Read(id);
            if (c == null) { Warn("לקוח לא נמצא."); return; }
            Info(c.ToString() ?? "", "פרטי לקוח");
        }

        private void AddCustomer()
        {
            var v = PromptFields("הוספת לקוח",
                ("Id", "מספר לקוח", ""),
                ("Name", "שם", ""),
                ("Address", "כתובת", ""),
                ("Phone", "טלפון", ""));
            if (v == null) return;
            if (!int.TryParse(v["Id"], out int id)) { Warn("מספר לקוח חייב להיות מספר."); return; }
            try
            {
                _bl.Customer.Create(new Customer
                {
                    Id = id,
                    Name = v["Name"],
                    Address = string.IsNullOrWhiteSpace(v["Address"]) ? null : v["Address"],
                    Phone = v["Phone"]
                });
                if (_customerListPanel.Visible) RefreshCustomerGrid();
            }
            catch (Exception ex) { Warn(ex.Message); }
        }

        private void UpdateCustomer()
        {
            if (!TryPromptInt("עדכון לקוח", "מספר לקוח", out int id)) return;
            var c = _bl.Customer.Read(id);
            if (c == null) { Warn("לקוח לא נמצא."); return; }
            var v = PromptFields("עדכון לקוח",
                ("Name", "שם", c.Name),
                ("Address", "כתובת", c.Address ?? ""),
                ("Phone", "טלפון", c.Phone));
            if (v == null) return;
            try
            {
                c.Name = v["Name"];
                c.Address = string.IsNullOrWhiteSpace(v["Address"]) ? null : v["Address"];
                c.Phone = v["Phone"];
                _bl.Customer.Update(c);
                if (_customerListPanel.Visible) RefreshCustomerGrid();
            }
            catch (Exception ex) { Warn(ex.Message); }
        }

        private void DeleteCustomer()
        {
            if (!TryPromptInt("מחיקת לקוח", "מספר לקוח", out int id)) return;
            if (!Confirm("האם למחוק לקוח זה?")) return;
            try
            {
                _bl.Customer.Delete(id);
                if (_customerListPanel.Visible) RefreshCustomerGrid();
            }
            catch (Exception ex) { Warn(ex.Message); }
        }

        // --- Product operations ---

        private void ShowProduct()
        {
            if (!TryPromptInt("הצגת מוצר", "קוד מוצר", out int id)) return;
            var p = _bl.Product.Read(id);
            if (p == null) { Warn("מוצר לא נמצא."); return; }
            Info(p.ToString() ?? "", "פרטי מוצר");
        }

        private void AddProduct()
        {
            var data = PromptProductData("הוספת מוצר");
            if (data == null) return;
            try
            {
                _bl.Product.Create(new Product
                {
                    Id = 0,
                    Name = data.Value.Name,
                    Category = data.Value.Category,
                    Price = data.Value.Price,
                    QuantityInStock = data.Value.Qty
                });
                if (_productListPanel.Visible) RefreshProductGrid();
            }
            catch (Exception ex) { Warn(ex.Message); }
        }

        private void UpdateProduct()
        {
            if (!TryPromptInt("עדכון מוצר", "קוד מוצר", out int id)) return;
            var p = _bl.Product.Read(id);
            if (p == null) { Warn("מוצר לא נמצא."); return; }
            var data = PromptProductData("עדכון מוצר", defName: p.Name, defCategory: p.Category, defPrice: p.Price, defQty: p.QuantityInStock);
            if (data == null) return;
            try
            {
                _bl.Product.Update(new Product
                {
                    Id = p.Id,
                    Name = data.Value.Name,
                    Category = data.Value.Category,
                    Price = data.Value.Price,
                    QuantityInStock = data.Value.Qty
                });
                if (_productListPanel.Visible) RefreshProductGrid();
            }
            catch (Exception ex) { Warn(ex.Message); }
        }

        private void DeleteProduct()
        {
            if (!TryPromptInt("מחיקת מוצר", "קוד מוצר", out int id)) return;
            if (!Confirm("האם למחוק מוצר זה?")) return;
            try
            {
                _bl.Product.Delete(id);
                if (_productListPanel.Visible) RefreshProductGrid();
            }
            catch (Exception ex) { Warn(ex.Message); }
        }

        // --- Sale operations ---

        private void ShowSale()
        {
            if (!TryPromptInt("הצגת מבצע", "קוד מבצע", out int id)) return;
            var s = _bl.Sale.Read(id);
            if (s == null) { Warn("מבצע לא נמצא."); return; }
            Info(s.ToString() ?? "", "פרטי מבצע");
        }

        private void AddSale()
        {
            var data = PromptSaleData("הוספת מבצע");
            if (data == null) return;
            try
            {
                _bl.Sale.Create(new Sale
                {
                    Id = 0,
                    IdProduct = data.Value.IdProduct,
                    CountForSale = data.Value.Count,
                    TotalPrice = data.Value.Price,
                    NeedClub = data.Value.NeedClub,
                    StartSale = data.Value.Start,
                    FinishSale = data.Value.End
                });
                if (_saleListPanel.Visible) RefreshSaleGrid();
            }
            catch (Exception ex) { Warn(ex.Message); }
        }

        private void UpdateSale()
        {
            if (!TryPromptInt("עדכון מבצע", "קוד מבצע", out int id)) return;
            var s = _bl.Sale.Read(id);
            if (s == null) { Warn("מבצע לא נמצא."); return; }
            var data = PromptSaleData("עדכון מבצע", s.IdProduct, s.CountForSale, s.TotalPrice, s.NeedClub, s.StartSale, s.FinishSale);
            if (data == null) return;
            try
            {
                _bl.Sale.Update(new Sale
                {
                    Id = s.Id,
                    IdProduct = data.Value.IdProduct,
                    CountForSale = data.Value.Count,
                    TotalPrice = data.Value.Price,
                    NeedClub = data.Value.NeedClub,
                    StartSale = data.Value.Start,
                    FinishSale = data.Value.End
                });
                if (_saleListPanel.Visible) RefreshSaleGrid();
            }
            catch (Exception ex) { Warn(ex.Message); }
        }

        private void DeleteSale()
        {
            if (!TryPromptInt("מחיקת מבצע", "קוד מבצע", out int id)) return;
            if (!Confirm("האם למחוק מבצע זה?")) return;
            try
            {
                _bl.Sale.Delete(id);
                if (_saleListPanel.Visible) RefreshSaleGrid();
            }
            catch (Exception ex) { Warn(ex.Message); }
        }

        // --- Dialog helpers ---

        private bool TryPromptInt(string title, string label, out int value)
        {
            value = 0;
            var v = PromptFields(title, ("Value", label, ""));
            return v != null && int.TryParse(v["Value"], out value);
        }

        private Dictionary<string, string>? PromptFields(string title, params (string key, string label, string def)[] fields)
        {
            using var dlg = new Form
            {
                Text = title,
                Size = new Size(460, 105 + fields.Length * 34),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var inputs = new Dictionary<string, TextBox>();
            int y = 16;
            foreach (var (key, label, def) in fields)
            {
                var lbl = new Label { Text = label + ":", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont };
                var txt = new TextBox { Location = new Point(195, y), Size = new Size(235, 23), Text = def, Font = UiFont };
                dlg.Controls.Add(lbl);
                dlg.Controls.Add(txt);
                inputs[key] = txt;
                y += 34;
            }

            var btnOk = new Button
            {
                Text = "אישור",
                DialogResult = DialogResult.OK,
                Location = new Point(240, y + 6),
                Size = new Size(85, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = ButtonBlue,
                ForeColor = Color.White,
                Font = UiFont
            };
            btnOk.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button
            {
                Text = "ביטול",
                DialogResult = DialogResult.Cancel,
                Location = new Point(335, y + 6),
                Size = new Size(85, 28),
                Font = UiFont
            };
            dlg.Controls.Add(btnOk);
            dlg.Controls.Add(btnCancel);
            dlg.AcceptButton = btnOk;
            dlg.CancelButton = btnCancel;

            return dlg.ShowDialog(this) == DialogResult.OK
                ? inputs.ToDictionary(p => p.Key, p => p.Value.Text)
                : null;
        }

        private (int IdProduct, int Count, double Price, bool NeedClub, DateTime Start, DateTime End)? PromptSaleData(
            string title, int defIdProduct = 0, int defCount = 1, double defPrice = 0,
            bool defNeedClub = false, DateTime? defStart = null, DateTime? defEnd = null)
        {
            var start = defStart ?? DateTime.Now;
            var end = defEnd ?? DateTime.Now.AddDays(30);

            using var dlg = new Form
            {
                Text = title,
                Size = new Size(460, 330),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, BackColor = Color.White
            };

            int y = 16;
            dlg.Controls.Add(new Label { Text = "קוד מוצר:", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont });
            var txtIdProd = new TextBox { Location = new Point(195, y), Size = new Size(235, 23), Text = defIdProduct == 0 ? "" : defIdProduct.ToString(), Font = UiFont };
            dlg.Controls.Add(txtIdProd); y += 34;

            dlg.Controls.Add(new Label { Text = "כמות מינימום:", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont });
            var txtCount = new TextBox { Location = new Point(195, y), Size = new Size(235, 23), Text = defCount.ToString(), Font = UiFont };
            dlg.Controls.Add(txtCount); y += 34;

            dlg.Controls.Add(new Label { Text = "מחיר מבצע:", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont });
            var txtPrice = new TextBox { Location = new Point(195, y), Size = new Size(235, 23), Text = defPrice.ToString(), Font = UiFont };
            dlg.Controls.Add(txtPrice); y += 34;

            dlg.Controls.Add(new Label { Text = "דורש מועדון:", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont });
            var cmbClub = new ComboBox { Location = new Point(195, y), Size = new Size(235, 23), Font = UiFont, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbClub.Items.AddRange(new[] { "לא", "כן" });
            cmbClub.SelectedIndex = defNeedClub ? 1 : 0;
            dlg.Controls.Add(cmbClub); y += 34;

            dlg.Controls.Add(new Label { Text = "תאריך התחלה:", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont });
            var txtStart = new TextBox { Location = new Point(195, y), Size = new Size(235, 23), Text = start.ToString("yyyy-MM-dd"), Font = UiFont };
            dlg.Controls.Add(txtStart); y += 34;

            dlg.Controls.Add(new Label { Text = "תאריך סיום:", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont });
            var txtEnd = new TextBox { Location = new Point(195, y), Size = new Size(235, 23), Text = end.ToString("yyyy-MM-dd"), Font = UiFont };
            dlg.Controls.Add(txtEnd); y += 34;

            var btnOk = new Button { Text = "אישור", DialogResult = DialogResult.OK, Location = new Point(240, y + 6), Size = new Size(85, 28), FlatStyle = FlatStyle.Flat, BackColor = ButtonBlue, ForeColor = Color.White, Font = UiFont };
            btnOk.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button { Text = "ביטול", DialogResult = DialogResult.Cancel, Location = new Point(335, y + 6), Size = new Size(85, 28), Font = UiFont };
            dlg.Controls.Add(btnOk);
            dlg.Controls.Add(btnCancel);
            dlg.AcceptButton = btnOk;
            dlg.CancelButton = btnCancel;

            if (dlg.ShowDialog(this) != DialogResult.OK) return null;

            if (!int.TryParse(txtIdProd.Text, out int idProd) ||
                !int.TryParse(txtCount.Text, out int count) ||
                !double.TryParse(txtPrice.Text, out double price) ||
                !DateTime.TryParse(txtStart.Text, out DateTime startDate) ||
                !DateTime.TryParse(txtEnd.Text, out DateTime endDate))
            {
                Warn("אחד או יותר מהשדות אינם תקינים.");
                return null;
            }

            return (idProd, count, price, cmbClub.SelectedIndex == 1, startDate, endDate);
        }

        private (int Id, string Name, Category Category, double Price, int Qty)? PromptProductData(
            string title, bool includeId = false, string defName = "",
            Category defCategory = Category.BirthDay, double defPrice = 0, int defQty = 0)
        {
            int extraRows = includeId ? 1 : 0;
            using var dlg = new Form
            {
                Text = title,
                Size = new Size(460, 220 + (extraRows + 4) * 34),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, BackColor = Color.White
            };

            int y = 16;
            TextBox? txtId = null;
            if (includeId)
            {
                dlg.Controls.Add(new Label { Text = "קוד מוצר:", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont });
                txtId = new TextBox { Location = new Point(195, y), Size = new Size(235, 23), Font = UiFont };
                dlg.Controls.Add(txtId);
                y += 34;
            }

            dlg.Controls.Add(new Label { Text = "שם מוצר:", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont });
            var txtName = new TextBox { Location = new Point(195, y), Size = new Size(235, 23), Text = defName, Font = UiFont };
            dlg.Controls.Add(txtName);
            y += 34;

            dlg.Controls.Add(new Label { Text = "קטגוריה:", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont });
            var cmb = new ComboBox { Location = new Point(195, y), Size = new Size(235, 23), Font = UiFont, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var name in Enum.GetNames(typeof(Category)))
                cmb.Items.Add(name);
            cmb.SelectedItem = defCategory.ToString();
            dlg.Controls.Add(cmb);
            y += 34;

            dlg.Controls.Add(new Label { Text = "מחיר:", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont });
            var txtPrice = new TextBox { Location = new Point(195, y), Size = new Size(235, 23), Text = defPrice.ToString(), Font = UiFont };
            dlg.Controls.Add(txtPrice);
            y += 34;

            dlg.Controls.Add(new Label { Text = "כמות במלאי:", Location = new Point(14, y + 4), AutoSize = true, Font = UiFont });
            var txtQty = new TextBox { Location = new Point(195, y), Size = new Size(235, 23), Text = defQty.ToString(), Font = UiFont };
            dlg.Controls.Add(txtQty);
            y += 34;

            var btnOk = new Button { Text = "אישור", DialogResult = DialogResult.OK, Location = new Point(240, y + 6), Size = new Size(85, 28), FlatStyle = FlatStyle.Flat, BackColor = ButtonBlue, ForeColor = Color.White, Font = UiFont };
            btnOk.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button { Text = "ביטול", DialogResult = DialogResult.Cancel, Location = new Point(335, y + 6), Size = new Size(85, 28), Font = UiFont };
            dlg.Controls.Add(btnOk);
            dlg.Controls.Add(btnCancel);
            dlg.AcceptButton = btnOk;
            dlg.CancelButton = btnCancel;

            if (dlg.ShowDialog(this) != DialogResult.OK) return null;

            if (includeId && !int.TryParse(txtId?.Text, out _)) { Warn("קוד מוצר חייב להיות מספר."); return null; }
            if (!double.TryParse(txtPrice.Text, out double price) || !int.TryParse(txtQty.Text, out int qty)) { Warn("מחיר וכמות חייבים להיות מספרים."); return null; }

            int.TryParse(txtId?.Text ?? "0", out int idVal);
            var cat = Enum.TryParse<Category>(cmb.SelectedItem?.ToString(), out var parsed) ? parsed : Category.Holiday;
            return (idVal, txtName.Text, cat, price, qty);
        }

        private static Category ParseCategory(string v)
            => Enum.TryParse<Category>(v, true, out var c) ? c : Category.Holiday;

        private void Warn(string msg) =>
            MessageBox.Show(msg, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private void Info(string msg, string title) =>
            MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        private bool Confirm(string msg) =>
            MessageBox.Show(msg, "אישור פעולה", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
