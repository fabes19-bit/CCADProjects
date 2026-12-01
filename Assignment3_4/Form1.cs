using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Assignment3_4;

public partial class Form1 : Form
{
    // List<Coffee> required by Assignment 3.4, synchronized to the DataGridView via BindingSource
    private readonly List<Coffee> _coffees = new List<Coffee>();
    private readonly BindingSource _bindingSource = new BindingSource();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        SetupComboBoxes();
        ConfigureDataGridView();

        _bindingSource.DataSource = _coffees;
        dgvCoffees.DataSource = _bindingSource;

        SeedSampleCoffees();
        RefreshGrid();
        ClearInputFields();

        statusLabel.Text = "Ready. Enter coffee details to add a drink, or select a row to delete.";
    }

    private void SetupComboBoxes()
    {
        cmbSize.Items.Clear();
        foreach (BeverageSize size in Enum.GetValues<BeverageSize>())
        {
            cmbSize.Items.Add(size);
        }
        if (cmbSize.Items.Count > 1) cmbSize.SelectedIndex = 1; // Medium

        cmbRoast.Items.Clear();
        foreach (RoastLevel roast in Enum.GetValues<RoastLevel>())
        {
            cmbRoast.Items.Add(roast);
        }
        if (cmbRoast.Items.Count > 1) cmbRoast.SelectedIndex = 1; // Medium

        cmbMilkType.Items.Clear();
        cmbMilkType.Items.AddRange(new object[] { "None", "Whole", "Skim", "Oat", "Almond", "Soy", "Half & Half" });
        cmbMilkType.SelectedIndex = 0;
    }

    private void ConfigureDataGridView()
    {
        dgvCoffees.AutoGenerateColumns = false;
        dgvCoffees.Columns.Clear();

        // Inherited Beverage properties
        dgvCoffees.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Coffee.BeverageId),
            HeaderText = "ID",
            Name = "colId",
            FillWeight = 45,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        dgvCoffees.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Coffee.Name),
            HeaderText = "Coffee Name",
            Name = "colName",
            FillWeight = 135
        });

        dgvCoffees.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Coffee.Size),
            HeaderText = "Size",
            Name = "colSize",
            FillWeight = 65,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        dgvCoffees.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Coffee.ServingStyle),
            HeaderText = "Style",
            Name = "colStyle",
            FillWeight = 55,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        dgvCoffees.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Coffee.Price),
            HeaderText = "Price",
            Name = "colPrice",
            FillWeight = 65,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "C2",
                Alignment = DataGridViewContentAlignment.MiddleRight
            }
        });

        // Coffee-specific properties
        dgvCoffees.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Coffee.Roast),
            HeaderText = "Roast",
            Name = "colRoast",
            FillWeight = 70,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        dgvCoffees.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Coffee.Origin),
            HeaderText = "Origin",
            Name = "colOrigin",
            FillWeight = 95
        });

        dgvCoffees.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Coffee.MilkType),
            HeaderText = "Milk",
            Name = "colMilk",
            FillWeight = 75
        });

        dgvCoffees.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Coffee.EspressoShots),
            HeaderText = "Shots",
            Name = "colShots",
            FillWeight = 50,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        dgvCoffees.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = nameof(Coffee.IsDecaf),
            HeaderText = "Decaf",
            Name = "colDecaf",
            FillWeight = 50
        });
    }

    private void SeedSampleCoffees()
    {
        _coffees.Add(new Coffee(101, "House Pike Brew", BeverageSize.Medium, 3.45m, true, RoastLevel.Medium, "Colombia", "None", 0, false));
        _coffees.Add(new Coffee(102, "Caramel Macchiato", BeverageSize.Large, 5.75m, true, RoastLevel.Espresso, "Guatemala", "Whole", 2, false));
        _coffees.Add(new Coffee(103, "Iced Vanilla Oat Latte", BeverageSize.Large, 6.10m, false, RoastLevel.Light, "Ethiopia", "Oat", 2, false));
        _coffees.Add(new Coffee(104, "Decaf Americano", BeverageSize.Small, 3.85m, true, RoastLevel.Dark, "Sumatra", "None", 2, true));
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtBeverageId.Text.Trim(), out int beverageId) || beverageId <= 0)
        {
            MessageBox.Show("Please enter a valid positive integer for Beverage ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBeverageId.Focus();
            txtBeverageId.SelectAll();
            return;
        }

        if (_coffees.Any(c => c.BeverageId == beverageId))
        {
            MessageBox.Show($"A coffee with ID {beverageId} already exists.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBeverageId.Focus();
            txtBeverageId.SelectAll();
            return;
        }

        string name = txtName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Please enter the coffee name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtName.Focus();
            return;
        }

        if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price <= 0)
        {
            MessageBox.Show("Please enter a valid positive decimal price (e.g., 4.95).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPrice.Focus();
            txtPrice.SelectAll();
            return;
        }

        BeverageSize size = cmbSize.SelectedItem is BeverageSize s ? s : BeverageSize.Medium;
        RoastLevel roast = cmbRoast.SelectedItem is RoastLevel r ? r : RoastLevel.Medium;
        string origin = string.IsNullOrWhiteSpace(txtOrigin.Text) ? "House Blend" : txtOrigin.Text.Trim();
        string milkType = cmbMilkType.SelectedItem?.ToString() ?? "None";
        int shots = (int)numShots.Value;
        bool isHot = chkIsHot.Checked;
        bool isDecaf = chkIsDecaf.Checked;

        Coffee newCoffee = new Coffee(beverageId, name, size, price, isHot, roast, origin, milkType, shots, isDecaf);
        _coffees.Add(newCoffee);

        RefreshGrid();

        int newIndex = _coffees.Count - 1;
        if (newIndex >= 0 && newIndex < dgvCoffees.Rows.Count)
        {
            dgvCoffees.ClearSelection();
            dgvCoffees.Rows[newIndex].Selected = true;
        }

        statusLabel.Text = $"Added: {newCoffee.GetDescription()}";
        ClearInputFields();
        txtBeverageId.Focus();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvCoffees.CurrentRow == null || dgvCoffees.CurrentRow.DataBoundItem is not Coffee selectedCoffee)
        {
            MessageBox.Show("Please select a coffee from the grid to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"Delete this coffee from the menu?\n\n{selectedCoffee.GetDescription()}",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirm == DialogResult.Yes)
        {
            string deletedName = selectedCoffee.Name;
            int deletedId = selectedCoffee.BeverageId;

            _coffees.Remove(selectedCoffee);
            RefreshGrid();

            statusLabel.Text = $"Deleted coffee '{deletedName}' (ID: {deletedId}).";
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearInputFields();
        statusLabel.Text = "Input fields cleared.";
        txtBeverageId.Focus();
    }

    private void btnSeed_Click(object? sender, EventArgs e)
    {
        int nextId = _coffees.Count > 0 ? _coffees.Max(c => c.BeverageId) + 1 : 101;
        _coffees.Add(new Coffee(nextId, "Mocha Cold Brew", BeverageSize.Medium, 5.25m, false, RoastLevel.Dark, "Brazil", "Almond", 1, false));
        _coffees.Add(new Coffee(nextId + 1, "Flat White", BeverageSize.Small, 4.65m, true, RoastLevel.Espresso, "Kenya", "Whole", 2, false));

        RefreshGrid();
        statusLabel.Text = $"Loaded 2 sample coffees (IDs {nextId}, {nextId + 1}).";
    }

    private void dgvCoffees_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvCoffees.CurrentRow?.DataBoundItem is Coffee selected)
        {
            btnDelete.Enabled = true;
            statusLabel.Text = selected.GetDescription();
        }
        else
        {
            btnDelete.Enabled = false;
        }
    }

    private void RefreshGrid()
    {
        // Notify BindingSource that the underlying List<Coffee> items changed
        _bindingSource.ResetBindings(false);
        UpdateSummary();
    }

    private void UpdateSummary()
    {
        if (_coffees.Count == 0)
        {
            lblSummary.Text = "Total Coffees: 0 items";
            return;
        }

        decimal avgPrice = _coffees.Average(c => c.Price);
        lblSummary.Text = $"Total Coffees: {_coffees.Count} {(_coffees.Count == 1 ? "item" : "items")}  |  Avg Price: {avgPrice:C2}";
    }

    private void ClearInputFields()
    {
        txtBeverageId.Clear();
        txtName.Clear();
        txtPrice.Clear();
        txtOrigin.Clear();
        if (cmbSize.Items.Count > 1) cmbSize.SelectedIndex = 1;
        if (cmbRoast.Items.Count > 1) cmbRoast.SelectedIndex = 1;
        if (cmbMilkType.Items.Count > 0) cmbMilkType.SelectedIndex = 0;
        numShots.Value = 2;
        chkIsHot.Checked = true;
        chkIsDecaf.Checked = false;
    }
}
