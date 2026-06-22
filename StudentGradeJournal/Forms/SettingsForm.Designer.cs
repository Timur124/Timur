namespace StudentGradeJournal.Forms;

partial class SettingsForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Label lblInfo;
    private Button btnBack;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblInfo = new Label();
        btnBack = new Button();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitle.Location = new Point(20, 20);
        lblTitle.Text = "Настройки";

        lblInfo.Location = new Point(20, 60);
        lblInfo.Size = new Size(340, 120);
        lblInfo.Text = "Раздел настроек находится в разработке.\r\n\r\nДанные журнала сохраняются автоматически в папку:\r\n%AppData%\\StudentGradeJournal\\grades.json";

        btnBack.Location = new Point(210, 200);
        btnBack.Size = new Size(150, 35);
        btnBack.Text = "Назад";
        btnBack.UseVisualStyleBackColor = true;
        btnBack.Click += btnBack_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(384, 251);
        Controls.Add(btnBack);
        Controls.Add(lblInfo);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "SettingsForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Настройки";
        ResumeLayout(false);
        PerformLayout();
    }
}
