namespace SariSariStoreWinForms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            dgvProducts = new DataGridView();
            txtName = new TextBox();
            nudPrice = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            txtUnit = new TextBox();
            label3 = new Label();
            nudStock = new NumericUpDown();
            nudReorder = new NumericUpDown();
            nudQuantity = new NumericUpDown();
            label4 = new Label();
            label5 = new Label();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label6 = new Label();
            btnRestock = new Button();
            btnSell = new Button();
            btnLowStock = new Button();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudReorder).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(2, 73);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(573, 328);
            dgvProducts.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtName.ForeColor = SystemColors.InactiveCaptionText;
            txtName.Location = new Point(592, 95);
            txtName.Name = "txtName";
            txtName.Size = new Size(282, 27);
            txtName.TabIndex = 1;
            // 
            // nudPrice
            // 
            nudPrice.DecimalPlaces = 2;
            nudPrice.Location = new Point(592, 148);
            nudPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(282, 23);
            nudPrice.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(591, 69);
            label1.Name = "label1";
            label1.Size = new Size(81, 23);
            label1.TabIndex = 3;
            label1.Text = "Pangalan";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(590, 122);
            label2.Name = "label2";
            label2.Size = new Size(91, 23);
            label2.TabIndex = 4;
            label2.Text = "Presyo (₱)";
            // 
            // txtUnit
            // 
            txtUnit.Location = new Point(592, 197);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(282, 23);
            txtUnit.TabIndex = 5;
            txtUnit.Text = "pcs";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(591, 174);
            label3.Name = "label3";
            label3.Size = new Size(51, 23);
            label3.TabIndex = 6;
            label3.Text = "Yunit";
            // 
            // nudStock
            // 
            nudStock.Location = new Point(592, 247);
            nudStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(136, 23);
            nudStock.TabIndex = 7;
            // 
            // nudReorder
            // 
            nudReorder.Location = new Point(733, 247);
            nudReorder.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudReorder.Name = "nudReorder";
            nudReorder.Size = new Size(139, 23);
            nudReorder.TabIndex = 8;
            nudReorder.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(592, 369);
            nudQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(280, 23);
            nudQuantity.TabIndex = 9;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(592, 221);
            label4.Name = "label4";
            label4.Size = new Size(53, 23);
            label4.TabIndex = 10;
            label4.Text = "Stock";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(733, 222);
            label5.Name = "label5";
            label5.Size = new Size(118, 23);
            label5.TabIndex = 11;
            label5.Text = "Reorder level";
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.Green;
            btnAdd.Location = new Point(592, 271);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(136, 34);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Idagdag";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = SystemColors.Highlight;
            btnUpdate.Location = new Point(734, 271);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(138, 34);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "I-update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.ButtonHighlight;
            btnDelete.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.Red;
            btnDelete.Location = new Point(592, 307);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(280, 36);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Burahin";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(592, 344);
            label6.Name = "label6";
            label6.Size = new Size(240, 23);
            label6.TabIndex = 15;
            label6.Text = "Dami (para sa restock/benta)";
            // 
            // btnRestock
            // 
            btnRestock.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRestock.ForeColor = Color.Gray;
            btnRestock.Location = new Point(592, 394);
            btnRestock.Name = "btnRestock";
            btnRestock.Size = new Size(136, 37);
            btnRestock.TabIndex = 16;
            btnRestock.Text = "Restock";
            btnRestock.UseVisualStyleBackColor = true;
            // 
            // btnSell
            // 
            btnSell.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSell.ForeColor = Color.Gold;
            btnSell.Location = new Point(734, 395);
            btnSell.Name = "btnSell";
            btnSell.Size = new Size(138, 36);
            btnSell.TabIndex = 17;
            btnSell.Text = "Benta";
            btnSell.UseVisualStyleBackColor = true;
            // 
            // btnLowStock
            // 
            btnLowStock.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLowStock.Location = new Point(2, 428);
            btnLowStock.Name = "btnLowStock";
            btnLowStock.Size = new Size(158, 30);
            btnLowStock.TabIndex = 18;
            btnLowStock.Text = "Ipakita ang paubos na ";
            btnLowStock.UseVisualStyleBackColor = true;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = SystemColors.ButtonHighlight;
            lblTotal.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = SystemColors.ActiveBorder;
            lblTotal.Location = new Point(719, 434);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(153, 18);
            lblTotal.TabIndex = 19;
            lblTotal.Text = "Kabuuang halaga: ₱0.00";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(884, 461);
            Controls.Add(lblTotal);
            Controls.Add(btnLowStock);
            Controls.Add(btnSell);
            Controls.Add(btnRestock);
            Controls.Add(label6);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(nudQuantity);
            Controls.Add(nudReorder);
            Controls.Add(nudStock);
            Controls.Add(label3);
            Controls.Add(txtUnit);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(nudPrice);
            Controls.Add(txtName);
            Controls.Add(dgvProducts);
            Name = "MainForm";
            Text = "Sari-Sari Store Inventory";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudReorder).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProducts;
        private TextBox txtName;
        private NumericUpDown nudPrice;
        private Label label1;
        private Label label2;
        private TextBox txtUnit;
        private Label label3;
        private NumericUpDown nudStock;
        private NumericUpDown nudReorder;
        private NumericUpDown nudQuantity;
        private Label label4;
        private Label label5;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label6;
        private Button btnRestock;
        private Button btnSell;
        private Button btnLowStock;
        private Label lblTotal;
    }
}
