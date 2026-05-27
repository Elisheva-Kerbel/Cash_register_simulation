namespace UI
{
    partial class MamagerForm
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
            ClientSize = new System.Drawing.Size(980, 620);
            MinimumSize = new System.Drawing.Size(820, 520);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "לוח בקרה - מנהל";
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ResumeLayout(false);
        }
    }
}
