namespace StudentGradeJournal.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Button btnGrades;
    private Button btnAverage;
    private Button btnSettings;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        btnGrades = new Button();
        btnAverage = new Button();
        btnSettings = new Button();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.Location = new Point(60, 30);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(280, 30);
        lblTitle.Text = "Журнал оценок ученика";

        btnGrades.Font = new Font("Segoe UI", 11F);
        btnGrades.Location = new Point(80, 90);
        btnGrades.Name = "btnGrades";
        btnGrades.Size = new Size(240, 45);
        btnGrades.TabIndex = 0;
        btnGrades.Text = "Управление оценками";
        btnGrades.UseVisualStyleBackColor = true;
        btnGrades.Click += btnGrades_Click;

        btnAverage.Font = new Font("Segoe UI", 11F);
        btnAverage.Location = new Point(80, 150);
        btnAverage.Name = "btnAverage";
        btnAverage.Size = new Size(240, 45);
        btnAverage.TabIndex = 1;
        btnAverage.Text = "Средний балл";
        btnAverage.UseVisualStyleBackColor = true;
        btnAverage.Click += btnAverage_Click;

        btnSettings.Font = new Font("Segoe UI", 11F);
        btnSettings.Location = new Point(80, 210);
        btnSettings.Name = "btnSettings";
        btnSettings.Size = new Size(240, 45);
        btnSettings.TabIndex = 2;
        btnSettings.Text = "Настройки";
        btnSettings.UseVisualStyleBackColor = true;
        btnSettings.Click += btnSettings_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 300);
        Controls.Add(btnSettings);
        Controls.Add(btnAverage);
        Controls.Add(btnGrades);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Журнал оценок ученика";
        ResumeLayout(false);
        PerformLayout();
    }
}
