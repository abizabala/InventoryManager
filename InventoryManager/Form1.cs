using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace InventoryManager
{
    public partial class Form1 : Form
    {
        private readonly List<Product> _catalog = new();
        private bool _suppressSelection = false;

        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.AddRange(new string[] { "Electronics", "Clothing", "Food", "Books" });
            comboBox2.Items.AddRange(new string[] { "All", "Electronics", "Clothing", "Food", "Books" });
            comboBox2.SelectedIndex = 0;

            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            textBox3.TextChanged += Search_TextChanged;

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;

            ValidateInputs();
            RefreshInventory();
        }

       
        private void RefreshInventory(List<Product> source = null)
        {
            var listToShow = source ?? _catalog;

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = listToShow
                .Select(p => new { p.SKU, p.Name, p.Category, p.Quantity })
                .ToList();

            dataGridView1.ClearSelection();
        }

        
        private void ValidateInputs()
        {
            Add.Enabled =
                !string.IsNullOrEmpty(textBox1.Text.Trim()) &&
                !string.IsNullOrEmpty(textBox2.Text.Trim()) &&
                comboBox1.SelectedIndex >= 0 &&
                numericUpDown1.Value >= 0;

            Update.Enabled = !string.IsNullOrEmpty(textBox1.Text.Trim());
        }

        private void textBox1_TextChanged(object sender, EventArgs e) => ValidateInputs();
        private void textBox2_TextChanged(object sender, EventArgs e) => ValidateInputs();
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) => ValidateInputs();
        private void numericUpDown1_ValueChanged(object sender, EventArgs e) => ValidateInputs();

        
        private void Add_Click(object sender, EventArgs e)
        {
            _suppressSelection = true;

            string sku = textBox1.Text.Trim();
            string name = textBox2.Text.Trim();
            string category = comboBox1.SelectedItem?.ToString();
            int quantity = (int)numericUpDown1.Value;

            if (string.IsNullOrEmpty(sku) || string.IsNullOrEmpty(name) || category == null)
            {
                label2.Text = "Please fill all fields and select a category.";
                _suppressSelection = false;
                return;
            }

            if (_catalog.Any(p => p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase)))
            {
                label2.Text = $"Duplicate SKU {sku} not allowed.";
                MessageBox.Show("SKU already exists. Use Update instead.");
                _suppressSelection = false;
                return;
            }

            _catalog.Add(new Product
            {
                SKU = sku,
                Name = name,
                Category = category,
                Quantity = quantity
            });

            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            numericUpDown1.Value = 0;

            RefreshInventory();
            label2.Text = $"Added {sku} | {name}";

            _suppressSelection = false;
        }

        
        private void Update_Click(object sender, EventArgs e)
        {
            string sku = textBox1.Text.Trim();
            var product = _catalog.FirstOrDefault(p => p.SKU == sku);

            if (product == null)
            {
                label2.Text = "Product not found.";
                return;
            }

            product.Quantity = (int)numericUpDown1.Value;

            RefreshInventory();
            label2.Text = $"Updated {product.SKU} | Qty: {product.Quantity}";
        }

       
        private void Remove_Click(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                label2.Text = "Enable confirmation to delete.";
                return;
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                label2.Text = "No selection.";
                return;
            }

            if (MessageBox.Show("Remove selected?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                label2.Text = "Deletion cancelled.";
                return;
            }

            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                string sku = row.Cells[0].Value?.ToString(); // column index 0 = SKU
                var product = _catalog.FirstOrDefault(p => p.SKU == sku);
                if (product != null) _catalog.Remove(product);
            }

            RefreshInventory();
            label2.Text = "Items removed.";
        }

        
        private void ClearAll_Click(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                label2.Text = "Enable confirmation to clear.";
                return;
            }

            if (_catalog.Count == 0)
            {
                label2.Text = "No items.";
                return;
            }

            if (MessageBox.Show("Clear all items?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                label2.Text = "Clear cancelled.";
                return;
            }

            _catalog.Clear();
            RefreshInventory();

            label2.Text = "All items cleared.";
        }

        
        private void ApplyFilter_Click(object sender, EventArgs e)
        {
            string category = comboBox2.SelectedItem?.ToString() ?? "All";
            string search = textBox3.Text.Trim().ToLower();

            var filtered = _catalog.Where(p =>
                (category == "All" || p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(search) ||
                 p.SKU.ToLower().Contains(search) ||
                 p.Name.ToLower().Contains(search))
            ).ToList();

            RefreshInventory(filtered);
            label2.Text = "Filter applied.";
        }

        private void ResetFilter_Click(object sender, EventArgs e)
        {
            comboBox2.SelectedIndex = 0;
            textBox3.Clear();

            RefreshInventory();
            label2.Text = "Filter reset.";
        }

        
        private void Search_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter_Click(sender, e);
        }

        
        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppressSelection) return;

            if (dataGridView1.SelectedRows.Count == 0)
                return;

            var row = dataGridView1.SelectedRows[0];

            if (row.Cells[0].Value == null) return;

            label1.Text =
                $"{row.Cells[0].Value} | {row.Cells[1].Value} | " +
                $"{row.Cells[2].Value} | Qty: {row.Cells[3].Value}";

            textBox1.Text = row.Cells[0].Value?.ToString();
            textBox2.Text = row.Cells[1].Value?.ToString();
            comboBox1.SelectedItem = row.Cells[2].Value?.ToString();

            if (int.TryParse(row.Cells[3].Value?.ToString(), out int qty))
                numericUpDown1.Value = qty;
        }

        
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { }
    }
}
