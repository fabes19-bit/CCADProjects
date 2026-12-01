using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Assignment4_1;

public partial class Form1 : Form
{
    // Dictionary<string, Person> using person's full name as case-insensitive key
    private readonly Dictionary<string, Person> _contacts = new Dictionary<string, Person>(StringComparer.OrdinalIgnoreCase);
    private readonly BindingSource _bindingSource = new BindingSource();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        ConfigureDataGridView();
        dgvContacts.DataSource = _bindingSource;

        SeedSampleContacts();
        RefreshGrid();
        ClearInputFields();

        statusLabel.Text = "Phone & Address Book ready. Add contacts, delete with confirmation, or search by name.";
    }

    private void ConfigureDataGridView()
    {
        dgvContacts.AutoGenerateColumns = false;
        dgvContacts.Columns.Clear();

        dgvContacts.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Person.FirstName),
            HeaderText = "First Name",
            Name = "colFirstName",
            FillWeight = 85
        });

        dgvContacts.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Person.LastName),
            HeaderText = "Last Name",
            Name = "colLastName",
            FillWeight = 85
        });

        dgvContacts.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Person.MobilePhone),
            HeaderText = "Mobile Phone",
            Name = "colMobilePhone",
            FillWeight = 100
        });

        dgvContacts.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Person.WorkPhone),
            HeaderText = "Work Phone",
            Name = "colWorkPhone",
            FillWeight = 100
        });

        dgvContacts.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Person.Address),
            HeaderText = "Address",
            Name = "colAddress",
            FillWeight = 160
        });
    }

    private void SeedSampleContacts()
    {
        AddContactInternal(new Person("Fabian", "Rollins", "(512) 555-0142", "(512) 555-0199", "742 Evergreen Terrace, Austin, TX"));
        AddContactInternal(new Person("James", "Miller", "(214) 555-0181", "(214) 555-0120", "100 Main Street, Dallas, TX"));
        AddContactInternal(new Person("Sarah", "Connor", "(713) 555-0115", "(713) 555-0164", "456 Tech Parkway, Houston, TX"));
        AddContactInternal(new Person("Elena", "Reyes", "(210) 555-0177", "(210) 555-0133", "88 Riverwalk Way, San Antonio, TX"));
    }

    private void AddContactInternal(Person person)
    {
        if (!_contacts.ContainsKey(person.FullName))
        {
            _contacts.Add(person.FullName, person);
        }
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        string firstName = txtFirstName.Text.Trim();
        string lastName = txtLastName.Text.Trim();
        string mobile = txtMobilePhone.Text.Trim();
        string work = txtWorkPhone.Text.Trim();
        string address = txtAddress.Text.Trim();

        if (string.IsNullOrWhiteSpace(firstName))
        {
            MessageBox.Show("Please enter the person's First Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFirstName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            MessageBox.Show("Please enter the person's Last Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtLastName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(mobile) && string.IsNullOrWhiteSpace(work))
        {
            MessageBox.Show("Please enter at least one phone number (Mobile or Work Phone).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMobilePhone.Focus();
            return;
        }

        Person newPerson = new Person(
            firstName,
            lastName,
            string.IsNullOrWhiteSpace(mobile) ? "N/A" : mobile,
            string.IsNullOrWhiteSpace(work) ? "N/A" : work,
            string.IsNullOrWhiteSpace(address) ? "N/A" : address);

        if (_contacts.ContainsKey(newPerson.FullName))
        {
            MessageBox.Show(
                $"A contact named '{newPerson.FullName}' already exists in the address book.\nDictionary keys (Full Name) must be unique.",
                "Duplicate Contact Key",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtFirstName.Focus();
            return;
        }

        _contacts.Add(newPerson.FullName, newPerson);
        RefreshGrid();
        SelectPersonInGrid(newPerson.FullName);

        txtSearchDetails.Text = newPerson.FormatDetails();
        statusLabel.Text = $"Added '{newPerson.FullName}' to address book.";

        ClearInputFields();
        txtFirstName.Focus();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvContacts.CurrentRow?.DataBoundItem is not Person selectedPerson)
        {
            MessageBox.Show("Please select a contact from the grid to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"Are you sure you want to delete this contact?\n\n{selectedPerson.FormatDetails()}",
            "Confirm Deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirm == DialogResult.Yes)
        {
            string key = selectedPerson.FullName;
            _contacts.Remove(key);
            RefreshGrid();

            txtSearchDetails.Text = "Search results will display person details here...";
            statusLabel.Text = $"Deleted '{key}' from address book.";
        }
    }

    private void btnSearch_Click(object? sender, EventArgs e)
    {
        PerformSearch();
    }

    private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            PerformSearch();
        }
    }

    private void PerformSearch()
    {
        string query = txtSearch.Text.Trim();
        if (string.IsNullOrWhiteSpace(query))
        {
            RefreshGrid();
            txtSearchDetails.Text = "Enter a name above and click Search.";
            statusLabel.Text = "Showing all contacts.";
            return;
        }

        // 1. O(1) exact Dictionary key lookup first (Full Name)
        if (_contacts.TryGetValue(query, out Person? exactMatch))
        {
            _bindingSource.DataSource = new List<Person> { exactMatch };
            _bindingSource.ResetBindings(false);
            txtSearchDetails.Text = exactMatch.FormatDetails();
            lblCount.Text = $"Search Match: 1 of {_contacts.Count} contacts";
            statusLabel.Text = $"Exact key match found for '{exactMatch.FullName}'.";
            return;
        }

        // 2. Partial name fallback across Dictionary keys
        List<Person> matches = _contacts
            .Where(kvp => kvp.Key.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Select(kvp => kvp.Value)
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .ToList();

        if (matches.Count > 0)
        {
            _bindingSource.DataSource = matches;
            _bindingSource.ResetBindings(false);
            txtSearchDetails.Text = matches[0].FormatDetails();
            lblCount.Text = $"Search Matches: {matches.Count} of {_contacts.Count} contacts";
            statusLabel.Text = $"Found {matches.Count} matching contact(s) for '{query}'.";
        }
        else
        {
            txtSearchDetails.Text = $"No contact found matching \"{query}\".";
            statusLabel.Text = $"No matches for '{query}'.";
            MessageBox.Show($"No contact named \"{query}\" was found in the address book.", "Contact Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void btnShowAll_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        RefreshGrid();
        txtSearchDetails.Text = "Search results will display person details here...";
        statusLabel.Text = $"Displaying all {_contacts.Count} contact(s).";
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearInputFields();
        statusLabel.Text = "Input fields cleared.";
        txtFirstName.Focus();
    }

    private void btnSeed_Click(object? sender, EventArgs e)
    {
        int before = _contacts.Count;
        AddContactInternal(new Person("Marcus", "Vance", "(512) 555-0244", "(512) 555-0288", "321 Congress Ave, Austin, TX"));
        AddContactInternal(new Person("Chloe", "Bennett", "(469) 555-0311", "(469) 555-0390", "55 Innovation Way, Plano, TX"));

        RefreshGrid();
        int added = _contacts.Count - before;
        statusLabel.Text = added > 0
            ? $"Added {added} sample contact(s)."
            : "Sample contacts are already present in the dictionary.";
    }

    private void dgvContacts_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvContacts.CurrentRow?.DataBoundItem is Person selected)
        {
            btnDelete.Enabled = true;
            txtSearchDetails.Text = selected.FormatDetails();
            statusLabel.Text = $"Selected: {selected.FullName} | Mobile: {selected.MobilePhone} | Work: {selected.WorkPhone}";
        }
        else
        {
            btnDelete.Enabled = false;
        }
    }

    private void RefreshGrid()
    {
        List<Person> ordered = _contacts.Values
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .ToList();

        _bindingSource.DataSource = ordered;
        _bindingSource.ResetBindings(false);
        lblCount.Text = $"Total Contacts: {_contacts.Count} {(_contacts.Count == 1 ? "person" : "people")}";
    }

    private void SelectPersonInGrid(string fullName)
    {
        for (int i = 0; i < dgvContacts.Rows.Count; i++)
        {
            if (dgvContacts.Rows[i].DataBoundItem is Person p &&
                string.Equals(p.FullName, fullName, StringComparison.OrdinalIgnoreCase))
            {
                dgvContacts.ClearSelection();
                dgvContacts.Rows[i].Selected = true;
                dgvContacts.CurrentCell = dgvContacts.Rows[i].Cells[0];
                break;
            }
        }
    }

    private void ClearInputFields()
    {
        txtFirstName.Clear();
        txtLastName.Clear();
        txtMobilePhone.Clear();
        txtWorkPhone.Clear();
        txtAddress.Clear();
    }
}
