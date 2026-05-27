namespace UI
{
    partial class CashierForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(940, 650);
            MinimumSize = new System.Drawing.Size(780, 560);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "ממשק קופאי";
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ResumeLayout(false);
        }
    }
}
