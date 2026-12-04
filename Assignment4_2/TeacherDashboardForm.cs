using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Assignment4_2;

public partial class TeacherDashboardForm : Form
{
    private readonly List<Student> _students = new List<Student>();
    private readonly BindingSource _bindingSource = new BindingSource();
    private readonly string _teacherUserId;

    public bool IsLoggedOut { get; private set; }

    public TeacherDashboardForm(string teacherUserId = "Teacher")
    {
        _teacherUserId = teacherUserId;
        InitializeComponent();
    }

    private void TeacherDashboardForm_Load(object? sender, EventArgs e)
    {
        ConfigureDataGridView();

        _bindingSource.DataSource = _students;
        dgvStudents.DataSource = _bindingSource;

        SeedSampleStudents();
        RefreshGrid();
        ClearInputFields();

        statusLabel.Text = $"Signed in as '{_teacherUserId}'. Add students, delete records, or export the highest GPA student.";
    }

    private void ConfigureDataGridView()
    {
        dgvStudents.AutoGenerateColumns = false;
        dgvStudents.Columns.Clear();

        dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Student.StudentId),
            HeaderText = "Student ID",
            Name = "colStudentId",
            FillWeight = 65,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Student.StudentName),
            HeaderText = "Student Name",
            Name = "colStudentName",
            FillWeight = 130
        });

        dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Student.Gpa),
            HeaderText = "GPA",
            Name = "colGpa",
            FillWeight = 55,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "F2",
                Alignment = DataGridViewContentAlignment.MiddleCenter
            }
        });

        dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Student.Course),
            HeaderText = "Course",
            Name = "colCourse",
            FillWeight = 85
        });

        dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Student.HonorsStatus),
            HeaderText = "Standing",
            Name = "colStanding",
            FillWeight = 95
        });
    }

    private void SeedSampleStudents()
    {
        _students.Add(new Student(101, "Fabian Rollins", 3.92, "MSSA CCAD"));
        _students.Add(new Student(102, "James Miller", 3.45, "MSSA CCAD"));
        _students.Add(new Student(103, "Sarah Connor", 3.88, "Cloud App Dev"));
        _students.Add(new Student(104, "Elena Reyes", 3.67, "MSSA CCAD"));
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtStudentId.Text.Trim(), out int studentId) || studentId <= 0)
        {
            MessageBox.Show("Please enter a valid positive integer for Student ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtStudentId.Focus();
            txtStudentId.SelectAll();
            return;
        }

        if (_students.Any(s => s.StudentId == studentId))
        {
            MessageBox.Show($"A student with ID {studentId} already exists.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtStudentId.Focus();
            txtStudentId.SelectAll();
            return;
        }

        string studentName = txtStudentName.Text.Trim();
        if (string.IsNullOrWhiteSpace(studentName))
        {
            MessageBox.Show("Please enter the Student Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtStudentName.Focus();
            return;
        }

        if (!double.TryParse(txtGpa.Text.Trim(), out double gpa) || gpa < 0.0 || gpa > 4.0)
        {
            MessageBox.Show("Please enter a valid GPA between 0.00 and 4.00.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtGpa.Focus();
            txtGpa.SelectAll();
            return;
        }

        string course = string.IsNullOrWhiteSpace(txtCourse.Text) ? "MSSA CCAD" : txtCourse.Text.Trim();

        Student newStudent = new Student(studentId, studentName, gpa, course);
        _students.Add(newStudent);

        RefreshGrid();
        int idx = _students.Count - 1;
        if (idx >= 0 && idx < dgvStudents.Rows.Count)
        {
            dgvStudents.ClearSelection();
            dgvStudents.Rows[idx].Selected = true;
        }

        statusLabel.Text = $"Added student: {newStudent}";
        ClearInputFields();
        txtStudentId.Focus();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvStudents.CurrentRow?.DataBoundItem is not Student selected)
        {
            MessageBox.Show("Please select a student from the grid to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"Are you sure you want to delete this student?\n\n{selected.FormatTextReport()}",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirm == DialogResult.Yes)
        {
            _students.Remove(selected);
            RefreshGrid();
            statusLabel.Text = $"Deleted student '{selected.StudentName}' (ID: {selected.StudentId}).";
        }
    }

    private void btnSaveTopGpa_Click(object? sender, EventArgs e)
    {
        if (_students.Count == 0)
        {
            MessageBox.Show("There are no students in the list to export.", "Empty List", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HighestGpaStudent.txt");
        WriteHighestGpaReport(defaultPath);
    }

    private void btnSaveAsTopGpa_Click(object? sender, EventArgs e)
    {
        if (_students.Count == 0)
        {
            MessageBox.Show("There are no students in the list to export.", "Empty List", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog sfd = new SaveFileDialog
        {
            Title = "Save Highest GPA Student Details",
            Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
            FileName = "HighestGpaStudent.txt",
            InitialDirectory = AppDomain.CurrentDomain.BaseDirectory
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            WriteHighestGpaReport(sfd.FileName);
        }
    }

    private void WriteHighestGpaReport(string filePath)
    {
        Student topStudent = _students.OrderByDescending(s => s.Gpa).ThenBy(s => s.StudentId).First();
        List<Student> tiedTop = _students.Where(s => Math.Abs(s.Gpa - topStudent.Gpa) < 0.0001).ToList();

        try
        {
            using (StreamWriter writer = new StreamWriter(filePath, append: false))
            {
                writer.WriteLine("======================================================");
                writer.WriteLine("   MINI LMS - HIGHEST GPA STUDENT REPORT              ");
                writer.WriteLine($"   Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}                  ");
                writer.WriteLine("======================================================");
                writer.WriteLine();

                if (tiedTop.Count == 1)
                {
                    writer.WriteLine(topStudent.FormatTextReport());
                }
                else
                {
                    writer.WriteLine($"Multiple students tied for highest GPA ({topStudent.Gpa:F2}):");
                    writer.WriteLine();
                    foreach (Student s in tiedTop)
                    {
                        writer.WriteLine(s.FormatTextReport());
                        writer.WriteLine("------------------------------------------------------");
                    }
                }
            }

            statusLabel.Text = $"Saved highest GPA student ({topStudent.StudentName}, GPA {topStudent.Gpa:F2}) to '{filePath}'.";
            MessageBox.Show(
                $"Highest GPA student saved successfully!\n\nFile:\n{filePath}\n\nDetails:\n{topStudent.FormatTextReport()}",
                "File Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving text file:\n{ex.Message}", "File I/O Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearInputFields();
        statusLabel.Text = "Input fields cleared.";
        txtStudentId.Focus();
    }

    private void btnSeed_Click(object? sender, EventArgs e)
    {
        int nextId = _students.Count > 0 ? _students.Max(s => s.StudentId) + 1 : 101;
        _students.Add(new Student(nextId, "Marcus Vance", 3.96, "MSSA CCAD"));
        _students.Add(new Student(nextId + 1, "Chloe Bennett", 3.74, "Cloud App Dev"));

        RefreshGrid();
        statusLabel.Text = $"Added 2 sample students (IDs {nextId}, {nextId + 1}).";
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        IsLoggedOut = true;
        Close();
    }

    private void dgvStudents_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvStudents.CurrentRow?.DataBoundItem is Student selected)
        {
            btnDelete.Enabled = true;
            statusLabel.Text = $"Selected: {selected}";
        }
        else
        {
            btnDelete.Enabled = false;
        }
    }

    private void RefreshGrid()
    {
        _bindingSource.ResetBindings(false);
        UpdateSummary();
    }

    private void UpdateSummary()
    {
        lblCount.Text = $"Total Students: {_students.Count} {(_students.Count == 1 ? "student" : "students")}";

        if (_students.Count == 0)
        {
            lblTopStudent.Text = "No students enrolled yet.";
            btnSaveTopGpa.Enabled = false;
            btnSaveAsTopGpa.Enabled = false;
            return;
        }

        btnSaveTopGpa.Enabled = true;
        btnSaveAsTopGpa.Enabled = true;

        Student top = _students.OrderByDescending(s => s.Gpa).ThenBy(s => s.StudentId).First();
        int tieCount = _students.Count(s => Math.Abs(s.Gpa - top.Gpa) < 0.0001);

        lblTopStudent.Text = tieCount == 1
            ? $"Top Student: {top.StudentName} (ID: {top.StudentId})\r\nGPA: {top.Gpa:F2} — {top.HonorsStatus}"
            : $"Top GPA Tied ({tieCount} students) at {top.Gpa:F2} — e.g. {top.StudentName} (ID: {top.StudentId})";
    }

    private void ClearInputFields()
    {
        txtStudentId.Clear();
        txtStudentName.Clear();
        txtGpa.Clear();
        txtCourse.Text = "MSSA CCAD";
    }
}
