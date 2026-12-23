using System;
using System.Drawing;
using System.Windows.Forms;

public class CertificateForm : Form {
    TextBox txtName = new TextBox { Left = 130, Top = 24, Width = 220 };
    TextBox txtMarks = new TextBox { Left = 130, Top = 60, Width = 220 };
    Label lblOut = new Label { Left = 20, Top = 145, Width = 330, Height = 55, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

    public CertificateForm() {
        Text = "NextSem Student Certificate Generator";
        Width = 390; Height = 250; StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(new Label { Text = "Student Name:", Left = 20, Top = 27, Width = 105 });
        Controls.Add(txtName);
        Controls.Add(new Label { Text = "Marks (0-100):", Left = 20, Top = 63, Width = 105 });
        Controls.Add(txtMarks);
        var btn = new Button { Text = "Generate Certificate", Left = 130, Top = 100, Width = 220, Height = 32 };
        btn.Click += (s, e) => {
            int m = 0; int.TryParse(txtMarks.Text, out m);
            string grade = m >= 75 ? "DISTINCTION" : (m >= 40 ? "PASS" : "NEEDS PRACTICE");
            lblOut.Text = "CERTIFIED: " + txtName.Text + " (" + grade + " - " + m + "%)";
        };
        Controls.Add(btn);
        Controls.Add(lblOut);
    }
    [STAThread] static void Main() { Application.EnableVisualStyles(); Application.Run(new CertificateForm()); }
}
// Build trigger: 2026-12-23T15:27:17.109Z
