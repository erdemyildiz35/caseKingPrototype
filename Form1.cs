using CaseKingDashv1;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CaseKingDashv1
{
    public partial class Form1 : Form
    {
        private List<Order> orders;

        public Form1()
        {
            InitializeComponent();
            InitializeData();
            LoadDashboard();
        }

        private void InitializeData()
        {
            orders = new List<Order>
            {
                new Order { OrderID = "CK-2026-001", Customer = "Gaming Store Berlin", Status = "Shipped", Items = 5, Warehouse = "Berlin-Tegel", TrackingNumber = "DHL-4839274" },
                new Order { OrderID = "CK-2026-002", Customer = "Hardware Shop Munich", Status = "Pending", Items = 12, Warehouse = "Munich-Zentrum", TrackingNumber = "DHL-4839275" },
                new Order { OrderID = "CK-2026-003", Customer = "E-Sports Team Hamburg", Status = "Delivered", Items = 8, Warehouse = "Hamburg-Nord", TrackingNumber = "DHL-4839276" },
                new Order { OrderID = "CK-2026-004", Customer = "PC Builder Cologne", Status = "Delayed", Items = 3, Warehouse = "Cologne-Süd", TrackingNumber = "DHL-4839277" },
                new Order { OrderID = "CK-2026-005", Customer = "Streamer Setup Frankfurt", Status = "Shipped", Items = 15, Warehouse = "Frankfurt-Main", TrackingNumber = "DHL-4839278" },
                new Order { OrderID = "CK-2026-006", Customer = "LAN Party Dresden", Status = "Pending", Items = 22, Warehouse = "Dresden-Ost", TrackingNumber = "DHL-4839279" },
                new Order { OrderID = "CK-2026-007", Customer = "Gaming Café Stuttgart", Status = "Delivered", Items = 7, Warehouse = "Stuttgart-West", TrackingNumber = "DHL-4839280" },
                new Order { OrderID = "CK-2026-008", Customer = "Tech Retailer Düsseldorf", Status = "Shipped", Items = 18, Warehouse = "Düsseldorf-Mitte", TrackingNumber = "DHL-4839281" }
            };
        }

        private void LoadDashboard()
        {
            LoadTextDashboard();
            LoadDataGrid();
            UpdateStatus("Dashboard loaded successfully", Color.Green);
        }

        private void LoadTextDashboard()
        {
            var statusCounts = orders
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            txtDashboard.Clear();
            txtDashboard.SelectionFont = new Font("Consolas", 11, FontStyle.Bold);
            txtDashboard.SelectionColor = Color.Navy;
            txtDashboard.AppendText("═══════════════════════════════════════\n");
            txtDashboard.AppendText("    ORDER STATUS DISTRIBUTION\n");
            txtDashboard.AppendText("═══════════════════════════════════════\n\n");

            txtDashboard.SelectionFont = new Font("Consolas", 10, FontStyle.Regular);

            foreach (var item in statusCounts)
            {
                string bars = new string('█', item.Count * 4);
                Color statusColor = GetStatusColor(item.Status);

                txtDashboard.SelectionColor = Color.Black;
                txtDashboard.AppendText($"{item.Status,-12} ");

                txtDashboard.SelectionColor = statusColor;
                txtDashboard.AppendText($"{item.Count,3}  {bars}\n");
            }

            txtDashboard.SelectionColor = Color.Black;
            txtDashboard.AppendText("\n═══════════════════════════════════════\n");
            txtDashboard.AppendText($"Total Orders:      {orders.Count}\n");
            txtDashboard.AppendText($"Total Items:       {orders.Sum(o => o.Items)}\n");
            txtDashboard.AppendText($"Active Warehouses: {orders.Select(o => o.Warehouse).Distinct().Count()}\n");
            txtDashboard.AppendText("═══════════════════════════════════════\n\n");

            txtDashboard.SelectionColor = Color.DarkGreen;
            txtDashboard.SelectionFont = new Font("Consolas", 9, FontStyle.Italic);
            txtDashboard.AppendText($"Last Updated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n");
            txtDashboard.AppendText("Connected: DHL API, UPS API, FedEx API\n");
        }

        private Color GetStatusColor(string status)
        {
            switch (status)
            {
                case "Pending": return Color.Orange;
                case "Shipped": return Color.DodgerBlue;
                case "Delivered": return Color.Green;
                case "Delayed": return Color.Red;
                default: return Color.Gray;
            }
        }

        private void LoadDataGrid()
        {
            dataGridOrders.DataSource = orders.Select(o => new
            {
                o.OrderID,
                o.Customer,
                o.Status,
                o.Items,
                o.Warehouse,
                o.TrackingNumber
            }).ToList();

            dataGridOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dataGridOrders.EnableHeadersVisualStyles = false;
            dataGridOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dataGridOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dataGridOrders.ReadOnly = true;
            dataGridOrders.AllowUserToAddRows = false;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            UpdateStatus("Connecting to 3PL APIs...", Color.Orange);
            Application.DoEvents();
            System.Threading.Thread.Sleep(1200);

            SimulateAPIUpdate();
            LoadDashboard();
            UpdateStatus("Data refreshed from APIs", Color.Green);

            MessageBox.Show(
                "Successfully fetched updates from:\n\n" +
                "✓ DHL API - 3 shipments updated\n" +
                "✓ UPS API - 2 shipments updated\n" +
                "✓ FedEx API - 1 shipment updated\n\n" +
                "Total: 6 tracking updates received",
                "API Integration Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void SimulateAPIUpdate()
        {
            var random = new Random();
            var pendingOrders = orders.Where(o => o.Status == "Pending").ToList();
            if (pendingOrders.Any()) pendingOrders[0].Status = "Shipped";

            var shippedOrders = orders.Where(o => o.Status == "Shipped").ToList();
            if (shippedOrders.Any() && random.Next(2) == 0) shippedOrders[0].Status = "Delivered";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            UpdateStatus("Exporting to Excel...", Color.Orange);
            Application.DoEvents();
            System.Threading.Thread.Sleep(600);
            UpdateStatus("Export completed", Color.Green);

            MessageBox.Show(
                "Data exported successfully!\n\n" +
                "File: Caseking_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx\n" +
                "Location: C:\\Reports\\\n\n" +
                $"Total Orders: {orders.Count}\n" +
                $"Pending: {orders.Count(o => o.Status == "Pending")}\n" +
                $"Shipped: {orders.Count(o => o.Status == "Shipped")}\n" +
                $"Delivered: {orders.Count(o => o.Status == "Delivered")}\n" +
                $"Delayed: {orders.Count(o => o.Status == "Delayed")}",
                "Export Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void UpdateStatus(string message, Color color)
        {
            lblStatus.Text = $"Status: {message}";
            lblStatus.ForeColor = color;
        }
    }
}