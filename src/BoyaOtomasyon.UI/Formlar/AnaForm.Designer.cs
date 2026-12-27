namespace BoyaOtomasyon.UI.Formlar;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblKarsilama = new DevExpress.XtraEditors.LabelControl();
        SuspendLayout();
        //
        // lblKarsilama
        //
        lblKarsilama.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        lblKarsilama.Appearance.Options.UseFont = true;
        lblKarsilama.Location = new System.Drawing.Point(24, 20);
        lblKarsilama.Name = "lblKarsilama";
        lblKarsilama.TabIndex = 0;
        lblKarsilama.Text = "Hoş geldiniz";
        //
        // AnaForm
        //
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new System.Drawing.Size(1000, 640);
        Controls.Add(lblKarsilama);
        Name = "AnaForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Boya Otomasyon Sistemi";
        ResumeLayout(false);
        PerformLayout();
    }

    private DevExpress.XtraEditors.LabelControl lblKarsilama;
}
