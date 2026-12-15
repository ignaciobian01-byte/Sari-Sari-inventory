using SariSariBusinessLogic;
using SariSariBusinessLogic.Exceptions;
using SariSariStoreDataLogic;

namespace SariSariStoreWinForms;

public partial class MainForm : Form
{
    private readonly IInventoryService _service;
    private bool _showLowOnly;

    public MainForm(IInventoryService service)
    {
        InitializeComponent();
        _service = service;

        btnAdd.Click += (s, e) => Run(AddProduct);
        btnUpdate.Click += (s, e) => Run(UpdateProduct);
        btnDelete.Click += (s, e) => Run(DeleteProduct);
        btnRestock.Click += (s, e) => Run(Restock);
        btnSell.Click += (s, e) => Run(Sell);
        btnLowStock.Click += (s, e) =>
        {
            _showLowOnly = !_showLowOnly;
            btnLowStock.Text = _showLowOnly ? "Ipakita lahat" : "Ipakita ang paubos na";
            RefreshGrid();
        };
        dgvProducts.SelectionChanged += (s, e) => FillInputsFromSelection();

        RefreshGrid();
    }

    // Lahat ng action dumadaan dito para may maayos na error message.
    private void Run(Action action)
    {
        try
        {
            action();
        }
        catch (InventoryException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            MessageBox.Show("Hindi ma-save ang file: " + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshGrid()
    {
        var list = _showLowOnly ? _service.GetLowStockProducts() : _service.GetAllProducts();
        dgvProducts.DataSource = null;
        dgvProducts.DataSource = list;

        decimal total = _service.GetAllProducts().Sum(p => p.Price * p.StockQuantity);
        lblTotal.Text = $"Kabuuang halaga: ₱{total:0.00}";
    }

    private Product GetSelected()
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is Product p) return p;
        throw new InventoryException("Pumili muna ng produkto sa listahan.");
    }

    private void FillInputsFromSelection()
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is not Product p) return;
        txtName.Text = p.Name;
        nudPrice.Value = p.Price;
        txtUnit.Text = p.Unit;
    }

    private void AddProduct()
    {
        var p = _service.AddProduct(txtName.Text, nudPrice.Value,
            (int)nudStock.Value, txtUnit.Text, (int)nudReorder.Value);
        RefreshGrid();
        MessageBox.Show($"Naidagdag ang '{p.Name}' (numero {p.Id}).");
    }

    private void UpdateProduct()
    {
        var selected = GetSelected();
        _service.UpdateProduct(selected.Id, txtName.Text, nudPrice.Value);
        RefreshGrid();
    }

    private void DeleteProduct()
    {
        var selected = GetSelected();
        var answer = MessageBox.Show(
            $"Burahin ang '{selected.Name}' (stock: {selected.StockQuantity})? Hindi na ito mababawi.",
            "Kumpirmasyon", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        _service.DeleteProduct(selected.Id);
        RefreshGrid();
    }

    private void Restock()
    {
        var selected = GetSelected();
        var updated = _service.StockIn(selected.Id, (int)nudQuantity.Value);
        RefreshGrid();
        MessageBox.Show($"'{updated.Name}' ay may {updated.StockQuantity} {updated.Unit} na ngayon.");
    }

    private void Sell()
    {
        var selected = GetSelected();
        int qty = (int)nudQuantity.Value;
        var updated = _service.StockOut(selected.Id, qty);
        RefreshGrid();

        string msg = $"Nabenta! Total: ₱{selected.Price * qty:0.00} ({qty} x ₱{selected.Price:0.00})\n" +
                     $"'{updated.Name}' ay may {updated.StockQuantity} {updated.Unit} na lang.";
        if (updated.StockQuantity <= updated.ReorderLevel)
            msg += "\n\nPaubos na! Oras na para mag-restock.";
        MessageBox.Show(msg);
    }
}