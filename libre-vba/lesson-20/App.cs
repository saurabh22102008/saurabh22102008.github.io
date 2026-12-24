using System;
using System.Drawing;
using System.Windows.Forms;

public class InvoiceForm : Form {
    TextBox txtItem = new TextBox { Left = 130, Top = 24, Width = 220, Text = "Course Fee" };
    TextBox txtAmt = new TextBox { Left = 130, Top = 60, Width = 220, Text = "1000" };
    Label lblOut = new Label { Left = 20, Top = 145, Width = 340, Height = 60, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

    public InvoiceForm() {
        Text = "NextSem GST Invoice & Receipt App";
        Width = 400; Height = 260; StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(new Label { Text = "Item / Fee:", Left = 20, Top = 27, Width = 105 });
        Controls.Add(txtItem);
        Controls.Add(new Label { Text = "Base Amount (Rs):", Left = 20, Top = 63, Width = 105 });
        Controls.Add(txtAmt);
        var btn = new Button { Text = "Generate GST Receipt (18%)", Left = 130, Top = 100, Width = 220, Height = 32 };
        btn.Click += (s, e) => {
            double amt = 0; double.TryParse(txtAmt.Text, out amt);
            double total = amt * 1.18;
            lblOut.Text = txtItem.Text + " | Date: " + DateTime.Now.ToShortDateString() + "\nTotal incl. 18% GST: Rs. " + total.ToString("0.00");
        };
        Controls.Add(btn);
        Controls.Add(lblOut);
    }
    [STAThread] static void Main() { Application.EnableVisualStyles(); Application.Run(new InvoiceForm()); }
}
// Build trigger: 2026-12-24T16:25:42.288Z
