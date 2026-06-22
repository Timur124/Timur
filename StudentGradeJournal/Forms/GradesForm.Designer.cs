namespace StudentGradeJournal.Forms;

partial class GradesForm
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView dgvGrades;
    private Label lblSubject;
    private TextBox txtSubject;
    private Label lblValue;
    private TextBox txtValue;
    private Label lblDate;
    private DateTimePicker dtpDate;
    private Label lblComment;
    private TextBox txtComment;
    private Button btnAdd;
    private Button btnDelete;
    private Button btnSave;
    private Button btnBack;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dgvGrades = new DataGridView();
        lblSubject = new Label();
        txtSubject = new TextBox();
        lblValue = new Label();
        txtValue = new TextBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        lblComment = new Label();
        txtComment = new TextBox();
        btnAdd = new Button();
        btnDelete = new Button();
        btnSave = new Button();
        btnBack = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvGrades).BeginInit();
        SuspendLayout();

        dgvGrades.AllowUserToAddRows = false;
        dgvGrades.AllowUserToDeleteRows = false;
        dgvGrades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvGrades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvGrades.Location = new Point(12, 12);
        dgvGrades.MultiSelect = false;
        dgvGrades.Name = "dgvGrades";
        dgvGrades.ReadOnly = true;
        dgvGrades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvGrades.Size = new Size(660, 250);
        dgvGrades.TabIndex = 0;
        dgvGrades.SelectionChanged += dgvGrades_SelectionChanged;

        lblSubject.AutoSize = true;
        lblSubject.Location = new Point(12, 278);
        lblSubject.Text = "Предмет:";

        txtSubject.Location = new Point(12, 296);
        txtSubject.MaxLength = Helpers.ValidationHelper.MaxSubjectLength;
        txtSubject.Size = new Size(200, 23);

        lblValue.AutoSize = true;
        lblValue.Location = new Point(230, 278);
        lblValue.Text = "Оценка (2-5):";

        txtValue.Location = new Point(230, 296);
        txtValue.MaxLength = 1;
        txtValue.Size = new Size(80, 23);

        lblDate.AutoSize = true;
        lblDate.Location = new Point(330, 278);
        lblDate.Text = "Дата:";

        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(330, 296);
        dtpDate.Size = new Size(120, 23);
        dtpDate.Value = DateTime.Today;

        lblComment.AutoSize = true;
        lblComment.Location = new Point(470, 278);
        lblComment.Text = "Комментарий:";

        txtComment.Location = new Point(470, 296);
        txtComment.MaxLength = Helpers.ValidationHelper.MaxCommentLength;
        txtComment.Size = new Size(202, 23);

        btnAdd.Location = new Point(12, 335);
        btnAdd.Size = new Size(150, 35);
        btnAdd.Text = "Добавить оценку";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;

        btnDelete.Enabled = false;
        btnDelete.Location = new Point(180, 335);
        btnDelete.Size = new Size(150, 35);
        btnDelete.Text = "Удалить оценку";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;

        btnSave.Location = new Point(348, 335);
        btnSave.Size = new Size(150, 35);
        btnSave.Text = "Сохранить журнал";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;

        btnBack.Location = new Point(516, 335);
        btnBack.Size = new Size(156, 35);
        btnBack.Text = "Назад";
        btnBack.UseVisualStyleBackColor = true;
        btnBack.Click += btnBack_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(684, 385);
        Controls.Add(btnBack);
        Controls.Add(btnSave);
        Controls.Add(btnDelete);
        Controls.Add(btnAdd);
        Controls.Add(txtComment);
        Controls.Add(lblComment);
        Controls.Add(dtpDate);
        Controls.Add(lblDate);
        Controls.Add(txtValue);
        Controls.Add(lblValue);
        Controls.Add(txtSubject);
        Controls.Add(lblSubject);
        Controls.Add(dgvGrades);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "GradesForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Управление оценками";
        ((System.ComponentModel.ISupportInitialize)dgvGrades).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
