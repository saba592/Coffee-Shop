using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp14;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace WindowsFormsApp14
{
public partial class Form1 : Form
    {
        private CoffeeShopService shop =
            new CoffeeShopService();

        private ComboBox cmbCoffee;
        private ComboBox cmbSize;
        private NumericUpDown numQuantity;

        private TextBox txtCustomer;
        private DataGridView dgvOrder;

        private Label lblSubtotal;
        private Label lblTax;
        private Label lblTotal;

        private Button btnAdd;
        private Button btnRemove;
        private Button btnCheckout;
        private Button btnClear;

        public Form1()
        {
            InitializeForm();
            LoadMenu();
            CreateOrderTable();
        }

        // Create GUI
        private void InitializeForm()
        {
            this.Text = "Brew & Bean Coffee Shop";
            this.Size = new Size(850, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 235, 221);
            this.Font = new Font("Segoe UI", 10);
          
            this.ForeColor = Color.FromArgb(74, 44, 34);

            Label heading = new Label();
            heading.Text = "BREW & BEAN COFFEE SHOP";
            heading.ForeColor = Color.FromArgb(74, 44, 34);
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.TextAlign = ContentAlignment.MiddleCenter;
            heading.Size = new Size(600, 50);
            heading.Location = new Point(120, 15);

            this.Controls.Add(heading);

            // Customer name
            AddLabel("Customer Name:", 40, 90);

            txtCustomer = new TextBox();
            txtCustomer.Location = new Point(180, 90);
            txtCustomer.Size = new Size(200, 25);
            txtCustomer.Font = new Font("Segoe UI", 10);
            txtCustomer.BackColor = Color.White;
            txtCustomer.ForeColor = Color.FromArgb(74, 44, 34);
            this.Controls.Add(txtCustomer);

            // Coffee selection
            AddLabel("Select Coffee:", 40, 140);

            cmbCoffee = new ComboBox();
            cmbCoffee.Location = new Point(180, 140);
            cmbCoffee.Size = new Size(200, 25);
            cmbCoffee.Font = new Font("Segoe UI", 10);
            cmbCoffee.BackColor = Color.White;
            cmbCoffee.ForeColor = Color.FromArgb(74, 44, 34);
            cmbCoffee.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.Controls.Add(cmbCoffee);

            AddLabel("Select Size:", 420, 140);

            cmbSize = new ComboBox();

            cmbSize.Location = new Point(550, 140);
            cmbSize.Size = new Size(180, 30);
            cmbSize.Font = new Font("Segoe UI", 10);
            cmbSize.BackColor = Color.White;
            cmbSize.ForeColor = Color.FromArgb(74, 44, 34);

            cmbSize.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbSize.Items.AddRange(new object[]
            {
    "Small",
    "Medium",
    "Large"
            });

            cmbSize.SelectedIndex = 0;

            cmbSize.IntegralHeight = false;
            cmbSize.DropDownHeight = 100;

            this.Controls.Add(cmbSize);
            // Quantity
            AddLabel("Quantity:", 40, 190);

            numQuantity = new NumericUpDown();
            numQuantity.Font = new Font("Segoe UI", 10);
            numQuantity.BackColor = Color.White;
            numQuantity.ForeColor = Color.FromArgb(74, 44, 34);
            numQuantity.Location = new Point(180, 190);
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 50;
            numQuantity.Value = 1;

            this.Controls.Add(numQuantity);

            // Add button
            btnAdd = CreateButton("Add to Cart", 420, 185);
            btnAdd.Click += BtnAdd_Click;

            // Order heading
            Label orderHeading = new Label();
            orderHeading.ForeColor = Color.FromArgb(74, 44, 34);
            orderHeading.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            orderHeading.Text = "YOUR ORDER 🛒";

            orderHeading.Location = new Point(40, 245);
            orderHeading.Size = new Size(200, 30);

            this.Controls.Add(orderHeading);

            // Order table
            dgvOrder = new DataGridView();

            dgvOrder.Location = new Point(40, 285);
            dgvOrder.Size = new Size(740, 180);

            dgvOrder.ReadOnly = true;
            dgvOrder.AllowUserToAddRows = false;
            dgvOrder.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrder.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.Controls.Add(dgvOrder);

            // Remove button
            btnRemove = CreateButton("Remove Last Item", 40, 485);
            btnRemove.Width = 160;
            btnRemove.Click += BtnRemove_Click;

            // Clear button
            btnClear = CreateButton("Clear Cart", 220, 485);
            btnClear.Click += BtnClear_Click;

            // Bill details
            lblSubtotal = CreateBillLabel("Subtotal: Rs. 0", 500, 480);
            lblTax = CreateBillLabel("Tax (8%): Rs. 0", 500, 510);
            lblTotal = CreateBillLabel("Total: Rs. 0", 500, 540);
            lblSubtotal.Font = new Font("Segoe UI", 10);
            lblTax.Font = new Font("Segoe UI", 10);

            lblTotal.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            lblSubtotal.ForeColor = Color.FromArgb(74, 44, 34);
            lblTax.ForeColor = Color.FromArgb(74, 44, 34);

            lblTotal.ForeColor = Color.FromArgb(184, 121, 69);
            

            // Checkout
            btnCheckout = CreateButton("CHECKOUT", 40, 540);
            btnCheckout.BackColor = Color.FromArgb(184, 121, 69);
            btnCheckout.ForeColor = Color.White;

            btnCheckout.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.FlatAppearance.BorderSize = 0;

            btnCheckout.Cursor = Cursors.Hand;

            btnCheckout.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(74, 44, 34);
            btnCheckout.Width = 180;
            btnCheckout.Height = 40;

            btnCheckout.Click += BtnCheckout_Click;
        }

        // Reusable label method
        private void AddLabel(string text, int x, int y)
        {
            Label lbl = new Label();

            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(130, 25);

            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            lbl.ForeColor = Color.FromArgb(74, 44, 34);

            this.Controls.Add(lbl);
        }
        // Reusable button method
        private Button CreateButton(string text, int x, int y)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(130, 38);

            btn.BackColor = Color.FromArgb(74, 44, 34);
            btn.ForeColor = Color.White;

            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Cursor = Cursors.Hand;

            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(184, 121, 69);

            this.Controls.Add(btn);

            return btn;
        }

        // Reusable bill label
        private Label CreateBillLabel(
            string text, int x, int y)
        {
            Label lbl = new Label();

            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(260, 25);

            this.Controls.Add(lbl);

            return lbl;
        }

        // Load coffee menu
        private void LoadMenu()
        {
            cmbCoffee.DataSource = shop.GetMenu();
            cmbCoffee.DisplayMember = "Name";
        }

        // Create table columns
        private void CreateOrderTable()
        {
            dgvOrder.Columns.Add("Coffee", "Coffee");
            dgvOrder.Columns.Add("Size", "Size");
            dgvOrder.Columns.Add("Quantity", "Quantity");
            dgvOrder.Columns.Add("Price", "Unit Price");
            dgvOrder.Columns.Add("Total", "Total");

            dgvOrder.BackgroundColor = Color.White;

            dgvOrder.BorderStyle = BorderStyle.None;

            dgvOrder.EnableHeadersVisualStyles = false;

            dgvOrder.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(74, 44, 34);

            dgvOrder.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvOrder.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvOrder.DefaultCellStyle.BackColor =
                Color.FromArgb(255, 250, 243);

            dgvOrder.DefaultCellStyle.ForeColor =
                Color.FromArgb(74, 44, 34);

            dgvOrder.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(232, 216, 197);

            dgvOrder.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(74, 44, 34);

            dgvOrder.RowTemplate.Height = 30;

            dgvOrder.ColumnHeadersHeight = 35;

            dgvOrder.GridColor = Color.FromArgb(232, 216, 197);
        }

        // Add coffee to cart
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomer.Text))
            {
                MessageBox.Show("Please enter customer name.");
                return;
            }

            Product selectedProduct =
                cmbCoffee.SelectedItem as Product;

            if (selectedProduct == null)
                return;

            string size = cmbSize.Text;
            int quantity = (int)numQuantity.Value;

            shop.AddToCart(selectedProduct, size, quantity);

            RefreshOrder();

            MessageBox.Show("Coffee added successfully!");
        }

        // Display order
        private void RefreshOrder()
        {
            dgvOrder.Rows.Clear();

            foreach (CartItem item in shop.GetCart())
            {
                dgvOrder.Rows.Add(
                    item.CoffeeName,
                    item.Size,
                    item.Quantity,
                    item.Price.ToString("0.00"),
                    item.Total.ToString("0.00")
                );
            }

            UpdateBill();
        }

        // Update bill calculations
        private void UpdateBill()
        {
            lblSubtotal.Text =
                "Subtotal: Rs. " +
                shop.CalculateSubtotal().ToString("0.00");

            lblTax.Text =
                "Tax (8%): Rs. " +
                shop.CalculateTax().ToString("0.00");

            lblTotal.Text =
                "Total: Rs. " +
                shop.CalculateGrandTotal().ToString("0.00");
        }

        // Remove last item
        private void BtnRemove_Click(object sender, EventArgs e)
        {
            shop.RemoveLastItem();
            RefreshOrder();
        }

        // Clear cart
        private void BtnClear_Click(object sender, EventArgs e)
        {
            shop.ClearCart();
            RefreshOrder();
        }

        // Checkout
        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (shop.GetCart().Count == 0)
            {
                MessageBox.Show("Your cart is empty!");
                return;
            }

            string receipt =
                "BREW & BEAN COFFEE SHOP\n\n" +
                "Customer: " + txtCustomer.Text + "\n\n" +
                "Subtotal: Rs. " +
                shop.CalculateSubtotal().ToString("0.00") +
                "\nTax (8%): Rs. " +
                shop.CalculateTax().ToString("0.00") +
                "\n--------------------------\n" +
                "Grand Total: Rs. " +
                shop.CalculateGrandTotal().ToString("0.00") +
                "\n\nThank you for visiting!";

            MessageBox.Show(
                receipt,
                "Payment Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            shop.ClearCart();
            RefreshOrder();

            txtCustomer.Clear();
        }
    }
}