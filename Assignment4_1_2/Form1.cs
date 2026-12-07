using System;
using System.Windows.Forms;

namespace Assignment4_1_2;

public partial class Form1 : Form
{
    // Program against the ICalculator interface implemented by Assignment4_1_2.Math
    private readonly ICalculator _calculator = new Assignment4_1_2.Math();

    public Form1()
    {
        InitializeComponent();
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        ExecuteOperation("+", _calculator.Add);
    }

    private void btnSubtract_Click(object? sender, EventArgs e)
    {
        ExecuteOperation("-", _calculator.Subtract);
    }

    private void btnMultiply_Click(object? sender, EventArgs e)
    {
        ExecuteOperation("*", _calculator.Multiply);
    }

    private void btnDivide_Click(object? sender, EventArgs e)
    {
        ExecuteOperation("/", _calculator.Divide);
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        txtNum1.Clear();
        txtNum2.Clear();
        txtResult.Clear();
        lstHistory.Items.Clear();
        statusLabel.Text = "Cleared inputs and history.";
        txtNum1.Focus();
    }

    private void ExecuteOperation(string symbol, Func<double, double, double> operation)
    {
        if (!double.TryParse(txtNum1.Text.Trim(), out double a))
        {
            MessageBox.Show("Please enter a valid number for First Number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtNum1.Focus();
            txtNum1.SelectAll();
            return;
        }

        if (!double.TryParse(txtNum2.Text.Trim(), out double b))
        {
            MessageBox.Show("Please enter a valid number for Second Number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtNum2.Focus();
            txtNum2.SelectAll();
            return;
        }

        try
        {
            double result = operation(a, b);
            txtResult.Text = result.ToString("G10");
            string entry = $"{a} {symbol} {b} = {result:G10}";
            lstHistory.Items.Insert(0, entry);
            statusLabel.Text = $"Calculated: {entry}";
        }
        catch (DivideByZeroException ex)
        {
            txtResult.Text = "Error";
            statusLabel.Text = ex.Message;
            MessageBox.Show(ex.Message, "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtNum2.Focus();
            txtNum2.SelectAll();
        }
    }
}
