
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SmartInspect.Models;
using SmartInspect.Services;

namespace SmartInspect
{
    public partial class Form1 : Form
    {
        private readonly MachineService machineService = new();
        private readonly InspectionService inspectionService = new();
        private readonly BindingList<Machine> machines;
        private readonly System.Windows.Forms.Timer simulationTimer = new() { Interval = 5000 };
        private readonly TableLayoutPanel dashboardCards = new();
        private readonly Label[] cardValues = new Label[4];
        private readonly DataGridView machineGrid = new();
        private readonly DataGridView historyGrid = new();
        private readonly ListBox alertsList = new();
        private readonly Button simulationButton = new();
        private bool simulationRunning = true;

        public Form1()
        {
            InitializeComponent();

            machines = new BindingList<Machine>(machineService.GetMachines());
            BuildDashboard();
            RefreshDashboard();

            simulationTimer.Tick += (_, _) => RunInspectionCycle();
            simulationTimer.Start();
            FormClosed += (_, _) => simulationTimer.Dispose();
        }

        private void BuildDashboard()
        {
            Text = "SmartInspect - Industrial Inspection System";
            MinimumSize = new Size(980, 650);
            Size = new Size(1280, 820);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22),
                ColumnCount = 1,
                RowCount = 4,
                BackColor = BackColor
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            Controls.Add(layout);

            var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            var titlePanel = new Panel { Dock = DockStyle.Fill };
            titlePanel.Controls.Add(new Label
            {
                Text = "SMARTINSPECT",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 45, 75),
                Location = new Point(0, 0),
                AutoSize = true
            });
            titlePanel.Controls.Add(new Label
            {
                Text = "Industrial machine inspection dashboard",
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(3, 43),
                AutoSize = true
            });
            header.Controls.Add(titlePanel, 0, 0);

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 13, 0, 0)
            };
            simulationButton.Text = "Pause simulation";
            simulationButton.Width = 145;
            simulationButton.Height = 36;
            simulationButton.FlatStyle = FlatStyle.Flat;
            simulationButton.BackColor = Color.FromArgb(37, 99, 235);
            simulationButton.ForeColor = Color.White;
            simulationButton.Click += (_, _) => ToggleSimulation();
            var inspectButton = new Button
            {
                Text = "Inspect now",
                Width = 120,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Margin = new Padding(0, 0, 10, 0)
            };
            inspectButton.Click += (_, _) => RunInspectionCycle();
            actions.Controls.Add(simulationButton);
            actions.Controls.Add(inspectButton);
            header.Controls.Add(actions, 1, 0);
            layout.Controls.Add(header, 0, 0);

            dashboardCards.Dock = DockStyle.Fill;
            dashboardCards.ColumnCount = 4;
            dashboardCards.RowCount = 1;
            dashboardCards.Padding = new Padding(0, 5, 0, 10);
            for (int i = 0; i < 4; i++)
            {
                dashboardCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                dashboardCards.Controls.Add(CreateCard(i), i, 0);
            }
            layout.Controls.Add(dashboardCards, 0, 1);

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 4, 0, 0)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            var machinePanel = CreateSection("Machine monitoring");
            ConfigureMachineGrid();
            machinePanel.Controls.Add(machineGrid, 0, 1);
            content.Controls.Add(machinePanel, 0, 0);

            var sideTabs = new TabControl { Dock = DockStyle.Fill, Font = Font };
            var alertsTab = new TabPage("Alerts");
            alertsList.Dock = DockStyle.Fill;
            alertsList.BorderStyle = BorderStyle.None;
            alertsList.BackColor = Color.White;
            alertsList.Font = new Font("Segoe UI", 9);
            alertsList.HorizontalScrollbar = true;
            alertsTab.Controls.Add(alertsList);
            var historyTab = new TabPage("Inspection history");
            ConfigureHistoryGrid();
            historyTab.Controls.Add(historyGrid);
            sideTabs.TabPages.Add(alertsTab);
            sideTabs.TabPages.Add(historyTab);
            content.Controls.Add(sideTabs, 1, 0);
            layout.Controls.Add(content, 0, 2);

            var footer = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Simulation updates every 5 seconds  •  Inspection history keeps the latest 200 readings",
                ForeColor = Color.FromArgb(100, 116, 139),
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(footer, 0, 3);
        }

        private Control CreateCard(int index)
        {
            string[] titles = { "TOTAL MACHINES", "HEALTHY", "WARNING", "CRITICAL" };
            Color[] accents =
            {
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(22, 163, 74),
                Color.FromArgb(217, 119, 6),
                Color.FromArgb(220, 38, 38)
            };
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(15),
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(new Label
            {
                Text = titles[index],
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Top,
                Height = 25
            });
            cardValues[index] = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = accents[index],
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(cardValues[index]);
            return card;
        }

        private static TableLayoutPanel CreateSection(string title)
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 14, 0)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.Controls.Add(new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(12, 10, 0, 0)
            }, 0, 0);
            return panel;
        }

        private void ConfigureMachineGrid()
        {
            machineGrid.Dock = DockStyle.Fill;
            machineGrid.AutoGenerateColumns = false;
            machineGrid.AllowUserToAddRows = false;
            machineGrid.AllowUserToDeleteRows = false;
            machineGrid.ReadOnly = true;
            machineGrid.RowHeadersVisible = false;
            machineGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            machineGrid.MultiSelect = false;
            machineGrid.BackgroundColor = Color.White;
            machineGrid.BorderStyle = BorderStyle.None;
            machineGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            machineGrid.EnableHeadersVisualStyles = false;
            machineGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            machineGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            machineGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            machineGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            machineGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            machineGrid.RowTemplate.Height = 32;
            AddMachineColumn("MachineName", "Machine", 2);
            AddMachineColumn("Temperature", "Temp (°C)", 1, "0.0' °C'");
            AddMachineColumn("Vibration", "Vib (mm/s)", 1, "0.0' mm/s'");
            AddMachineColumn("Pressure", "Pressure (PSI)", 1, "0.0' PSI'");
            AddMachineColumn("Status", "Status", 1);
            machineGrid.DataSource = machines;
            machineGrid.CellFormatting += (_, e) =>
            {
                if (machineGrid.Columns[e.ColumnIndex].DataPropertyName != "Status" || e.Value is not string status)
                {
                    return;
                }

                e.CellStyle.ForeColor = status switch
                {
                    "Critical" => Color.FromArgb(185, 28, 28),
                    "Warning" => Color.FromArgb(180, 83, 9),
                    _ => Color.FromArgb(21, 128, 61)
                };
                e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            };
        }

        private void AddMachineColumn(string property, string title, float fillWeight, string? format = null)
        {
            machineGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = title,
                FillWeight = fillWeight,
                DefaultCellStyle = { Format = format ?? string.Empty }
            });
        }

        private void ConfigureHistoryGrid()
        {
            historyGrid.Dock = DockStyle.Fill;
            historyGrid.AllowUserToAddRows = false;
            historyGrid.AllowUserToDeleteRows = false;
            historyGrid.ReadOnly = true;
            historyGrid.RowHeadersVisible = false;
            historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            historyGrid.BackgroundColor = Color.White;
            historyGrid.BorderStyle = BorderStyle.None;
            historyGrid.EnableHeadersVisualStyles = false;
            historyGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            historyGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            historyGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            historyGrid.RowTemplate.Height = 27;
            historyGrid.Columns.Add("Time", "Time");
            historyGrid.Columns.Add("Machine", "Machine");
            historyGrid.Columns.Add("Result", "Inspection result");
            historyGrid.Columns.Add("Readings", "Measurements");
            historyGrid.Columns["Time"]!.FillWeight = 33;
            historyGrid.Columns["Machine"]!.FillWeight = 28;
            historyGrid.Columns["Result"]!.FillWeight = 25;
            historyGrid.Columns["Readings"]!.FillWeight = 55;
            historyGrid.CellFormatting += (_, e) =>
            {
                if (historyGrid.Columns[e.ColumnIndex].Name != "Result" || e.Value is not string result)
                {
                    return;
                }

                e.CellStyle.ForeColor = result switch
                {
                    "Critical" => Color.FromArgb(185, 28, 28),
                    "Warning" => Color.FromArgb(180, 83, 9),
                    _ => Color.FromArgb(21, 128, 61)
                };
                e.CellStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            };
        }

        private void RefreshDashboard()
        {
            foreach (Machine machine in machines)
            {
                machine.Status = inspectionService.CheckMachine(machine);
                AddHistoryEntry(machine);
            }

            cardValues[0].Text = machines.Count.ToString();
            cardValues[1].Text = machines.Count(machine => machine.Status == "Healthy").ToString();
            cardValues[2].Text = machines.Count(machine => machine.Status == "Warning").ToString();
            cardValues[3].Text = machines.Count(machine => machine.Status == "Critical").ToString();

            alertsList.BeginUpdate();
            alertsList.Items.Clear();
            Machine[] alertMachines = machines
                .Where(machine => machine.Status != "Healthy")
                .OrderByDescending(machine => machine.Status == "Critical")
                .ThenBy(machine => machine.MachineName)
                .ToArray();
            if (alertMachines.Length == 0)
            {
                alertsList.Items.Add("No warning or critical alerts. All machines are healthy.");
            }
            else
            {
                foreach (Machine machine in alertMachines)
                {
                    alertsList.Items.Add($"{machine.Status.ToUpperInvariant()} | {machine.MachineName}: T {machine.Temperature:0.0} °C, V {machine.Vibration:0.0} mm/s, P {machine.Pressure:0.0} PSI");
                }
            }
            alertsList.EndUpdate();
        }

        private void AddHistoryEntry(Machine machine)
        {
            historyGrid.Rows.Insert(0,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                machine.MachineName,
                machine.Status,
                $"Temp {machine.Temperature:0.0} °C; Vibration {machine.Vibration:0.0} mm/s; Pressure {machine.Pressure:0.0} PSI");

            while (historyGrid.Rows.Count > 200)
            {
                historyGrid.Rows.RemoveAt(historyGrid.Rows.Count - 1);
            }
        }

        private void RunInspectionCycle()
        {
            machineService.SimulateReadings();
            RefreshDashboard();
        }

        private void ToggleSimulation()
        {
            simulationRunning = !simulationRunning;
            if (simulationRunning)
            {
                simulationTimer.Start();
                simulationButton.Text = "Pause simulation";
            }
            else
            {
                simulationTimer.Stop();
                simulationButton.Text = "Resume simulation";
            }
        }
    }
}
