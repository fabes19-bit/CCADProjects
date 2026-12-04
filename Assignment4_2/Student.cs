using System;

namespace Assignment4_2;

/// <summary>
/// Represents a student in the Mini Learning Management System.
/// Required fields: StudentId, StudentName, GPA (plus optional Course &amp; HonorsStatus).
/// </summary>
public class Student
{
    /// <summary>
    /// Unique student identifier.
    /// </summary>
    public int StudentId { get; set; }

    /// <summary>
    /// Full name of the student.
    /// </summary>
    public string StudentName { get; set; } = string.Empty;

    /// <summary>
    /// Grade Point Average (0.00 - 4.00).
    /// </summary>
    public double Gpa { get; set; }

    /// <summary>
    /// Optional enrolled course or program track.
    /// </summary>
    public string Course { get; set; } = "MSSA CCAD";

    /// <summary>
    /// Computed academic standing derived from GPA.
    /// </summary>
    public string HonorsStatus =>
        Gpa >= 3.80 ? "Summa Cum Laude" :
        Gpa >= 3.50 ? "Dean's List" :
        Gpa >= 2.00 ? "Good Standing" :
        "Academic Probation";

    public Student() { }

    public Student(int studentId, string studentName, double gpa, string course = "MSSA CCAD")
    {
        StudentId = studentId;
        StudentName = studentName.Trim();
        Gpa = Math.Round(gpa, 2);
        Course = string.IsNullOrWhiteSpace(course) ? "MSSA CCAD" : course.Trim();
    }

    public string FormatTextReport()
    {
        return $"Student ID:    {StudentId}\r\n" +
               $"Student Name:  {StudentName}\r\n" +
               $"GPA:           {Gpa:F2}\r\n" +
               $"Course:        {Course}\r\n" +
               $"Standing:      {HonorsStatus}";
    }

    public override string ToString() => $"[{StudentId}] {StudentName} - GPA: {Gpa:F2}";
}
