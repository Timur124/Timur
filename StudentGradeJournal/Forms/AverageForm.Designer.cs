namespace StudentGradeJournal.Forms;

partial class AverageForm
{
    private DataGridView dgvAverage;
    private Label lblInfo;
    private Button btnBack;

    private void InitializeComponent()
    {
        dgvAverage = new DataGridView();
        lblInfo = new Label();
        btnBack = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvAverage).BeginInit();
        SuspendLayout();

        DataGridViewHelper.ApplyReadOnlyStyle(dgvAverage);
        dgvAverage.Location = new Point(12, 12);
        dgvAverage.Name = "dgvAverage";
        dgvAverage.Size = new Size(460, 280);
        dgvAverage.TabIndex = 0;

        dgvAverage.Columns.Add("Subject", "Предмет");
        dgvAverage.Columns.Add("Average", "Средний балл");

        lblInfo.AutoSize = true;
        lblInfo.Location = new Point(12, 300);
        lblInfo.Size = new Size(300, 15);
        lblInfo.Text = "";

        btnBack.Location = new Point(322, 325);
        btnBack.Size = new Size(150, 35);
        btnBack.Text = "Назад";
        btnBack.UseVisualStyleBackColor = true;
        btnBack.Click += NavigateBack;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(484, 375);
        Controls.Add(btnBack);
        Controls.Add(lblInfo);
        Controls.Add(dgvAverage);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "AverageForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Средний балл по предметам";
        ((System.ComponentModel.ISupportInitialize)dgvAverage).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
