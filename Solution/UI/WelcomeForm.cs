using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            var header = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.FromArgb(28, 58, 110) };
            var lblTitle = new Label
            {
                Text = "מערכת ניהול חנות",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold)
            };
            header.Controls.Add(lblTitle);

            var lblSub = new Label
            {
                Text = "בחר תפקיד להתחברות למערכת",
                Dock = DockStyle.Top,
                Height = 38,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(80, 80, 80),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(240, 243, 248)
            };

            var content = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };

            var btnCashier = MakeRoleButton("קופאי");
            btnCashier.Location = new Point(60, 42);
            btnCashier.Click += (_, _) => new CashierForm().ShowDialog();

            var btnManager = MakeRoleButton("מנהל");
            btnManager.Location = new Point(285, 42);
            btnManager.Click += (_, _) => new MamagerForm().ShowDialog();

            content.Controls.Add(btnCashier);
            content.Controls.Add(btnManager);

            Controls.Add(content);
            Controls.Add(lblSub);
            Controls.Add(header);
        }

        private static Button MakeRoleButton(string text)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(155, 75),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(42, 114, 191),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
