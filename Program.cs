
using System.Net.Sockets;

namespace M57ProDiagnostic;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

public sealed class MainForm : Form
{
    readonly Color bg = Color.FromArgb(15, 19, 26);
    readonly Color panel = Color.FromArgb(24, 30, 40);
    readonly Color panel2 = Color.FromArgb(31, 39, 51);
    readonly Color accent = Color.FromArgb(0, 153, 204);
    readonly Color muted = Color.FromArgb(150, 163, 180);
    readonly Panel content = new();
    readonly Label connectionStatus = new();
    readonly Label pageTitle = new();
    readonly Button connectButton = new();
    string currentPage = "Übersicht";

    public MainForm()
    {
        Text = "M57 PRO DIAGNOSTIC";
        MinimumSize = new Size(1100, 720);
        Size = new Size(1440, 900);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = bg;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = bg };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 245));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var sidebar = BuildSidebar();
        root.Controls.Add(sidebar, 0, 0);

        var main = new Panel { Dock = DockStyle.Fill, BackColor = bg, Padding = new Padding(26, 22, 26, 20) };
        root.Controls.Add(main, 1, 0);

        var header = new Panel { Dock = DockStyle.Top, Height = 88, BackColor = bg };
        pageTitle.Text = "ÜBERSICHT";
        pageTitle.Font = new Font("Segoe UI Semibold", 21, FontStyle.Bold);
        pageTitle.ForeColor = Color.White;
        pageTitle.AutoSize = true;
        pageTitle.Location = new Point(0, 2);
        header.Controls.Add(pageTitle);

        var vehicle = new Label { Text = "BMW E61 535d LCI  •  M57N2  •  6HP28", ForeColor = muted, AutoSize = true, Location = new Point(2, 43) };
        header.Controls.Add(vehicle);

        connectionStatus.Text = "●  NICHT VERBUNDEN";
        connectionStatus.ForeColor = Color.Orange;
        connectionStatus.AutoSize = true;
        connectionStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        connectionStatus.Location = new Point(610, 12);
        header.Controls.Add(connectionStatus);

        connectButton.Text = "THOR VERBINDEN";
        StyleButton(connectButton, accent);
        connectButton.Size = new Size(180, 42);
        connectButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        connectButton.Location = new Point(780, 0);
        connectButton.Click += async (_, _) => await ConnectThor();
        header.Controls.Add(connectButton);

        main.Controls.Add(header);
        content.Dock = DockStyle.Fill;
        content.BackColor = bg;
        main.Controls.Add(content);
        ShowDashboard();
    }

    Panel BuildSidebar()
    {
        var side = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(19, 24, 32), Padding = new Padding(16) };
        var brand = new Label { Text = "M57 PRO", Font = new Font("Segoe UI Black", 22, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(18, 22) };
        side.Controls.Add(brand);
        var sub = new Label { Text = "DIAGNOSTIC  /  BMW", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = accent, AutoSize = true, Location = new Point(20, 57) };
        side.Controls.Add(sub);
        var line = new Panel { BackColor = panel2, Height = 1, Location = new Point(18, 92), Width = 205 };
        side.Controls.Add(line);

        string[] nav = { "Übersicht", "Fehlerspeicher", "Live-Daten", "DDE · Motor", "EGS · Getriebe", "DSC · ABS", "CAS · Karosserie", "Steuergeräte", "Diagnosebericht", "Einstellungen" };
        int y = 116;
        foreach (var item in nav)
        {
            var b = new Button { Text = "   " + item, Tag = item, TextAlign = ContentAlignment.MiddleLeft, FlatStyle = FlatStyle.Flat,
                BackColor = item == "Übersicht" ? panel2 : Color.Transparent, ForeColor = item == "Übersicht" ? Color.White : muted,
                Font = new Font("Segoe UI Semibold", 10), Size = new Size(210, 43), Location = new Point(8, y), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (_, _) => Navigate((string)b.Tag!);
            side.Controls.Add(b);
            y += 47;
        }
        var footer = new Label { Text = "READ-ONLY DIAGNOSTIC UI\nECU access not yet enabled", ForeColor = muted, Font = new Font("Segoe UI", 8), AutoSize = true, Location = new Point(18, 700) };
        footer.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        side.Controls.Add(footer);
        return side;
    }

    void Navigate(string page)
    {
        currentPage = page;
        pageTitle.Text = page.ToUpperInvariant();
        content.Controls.Clear();
        switch (page)
        {
            case "Übersicht": ShowDashboard(); break;
            case "Fehlerspeicher": ShowModule("Fehlerspeicher", "Hier werden später echte Fehler aus den Steuergeräten angezeigt.", "Noch keine ECU-Daten gelesen."); break;
            case "Live-Daten": ShowModule("Live-Daten", "Live-Messwerte erscheinen erst nach erfolgreicher ECU-Kommunikation.", "Keine Live-Daten verfügbar."); break;
            case "DDE · Motor": ShowModule("DDE · Motorsteuergerät", "M57N2 – Motorsteuergerät", "DDE-Kommunikation noch nicht implementiert."); break;
            case "EGS · Getriebe": ShowModule("EGS · 6HP28", "Getriebesteuergerät", "EGS-Kommunikation noch nicht implementiert."); break;
            case "DSC · ABS": ShowModule("DSC · ABS/ESP", "Fahrdynamikregelung", "DSC-Kommunikation noch nicht implementiert."); break;
            case "CAS · Karosserie": ShowModule("CAS · Karosserie", "Car Access System und Karosserieelektronik", "CAS-Kommunikation noch nicht implementiert."); break;
            case "Steuergeräte": ShowModule("Steuergeräteübersicht", "Erkennung erreichbarer Steuergeräte", "Noch keine Steuergeräte abgefragt."); break;
            case "Diagnosebericht": ShowModule("Diagnosebericht", "Zusammenfassung und Export", "Ein Bericht kann erstellt werden, sobald echte Diagnosedaten vorliegen."); break;
            default: ShowModule("Einstellungen", "Adapter und Fahrzeugprofil", "THOR: 192.168.4.1 : 23"); break;
        }
    }

    void ShowDashboard()
    {
        content.Controls.Clear();
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, WrapContents = true, BackColor = bg, Padding = new Padding(0, 6, 0, 0) };
        content.Controls.Add(flow);

        flow.Controls.Add(MetricCard("FAHRZEUG", "E61 535d LCI", "M57N2 · Baujahr 2008", 310));
        flow.Controls.Add(MetricCard("GETRIEBE", "6HP28", "Automatik · Heckantrieb", 310));
        flow.Controls.Add(MetricCard("ADAPTER", "THOR WLAN", "192.168.4.1 : 23", 310));

        var status = Card(950, 190);
        status.Controls.Add(SectionTitle("SYSTEMSTATUS"));
        var info = new Label { Text = "Die Benutzeroberfläche ist bereit.\n\nEs wurden noch keine Steuergeräte abgefragt. Es werden keine Messwerte oder Fehlercodes simuliert.\n\nVerbinde den THOR-Adapter und starte anschließend eine Diagnose, sobald die ECU-Kommunikation in einer späteren Version ergänzt wurde.",
            ForeColor = muted, Font = new Font("Segoe UI", 11), Location = new Point(22, 58), Size = new Size(890, 100) };
        status.Controls.Add(info);
        flow.Controls.Add(status);

        foreach (var name in new[] { "DDE · Motor", "EGS · Getriebe", "DSC · ABS", "CAS · Karosserie" })
        {
            var c = Card(455, 125);
            c.Controls.Add(SectionTitle(name));
            c.Controls.Add(new Label { Text = "Status: Noch nicht abgefragt", ForeColor = muted, AutoSize = true, Location = new Point(22, 62) });
            flow.Controls.Add(c);
        }
    }

    Panel MetricCard(string title, string value, string detail, int width)
    {
        var p = Card(width, 130);
        p.Controls.Add(new Label { Text = title, ForeColor = muted, Font = new Font("Segoe UI Semibold", 9), AutoSize = true, Location = new Point(18, 16) });
        p.Controls.Add(new Label { Text = value, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 18, FontStyle.Bold), AutoSize = true, Location = new Point(18, 43) });
        p.Controls.Add(new Label { Text = detail, ForeColor = accent, Font = new Font("Segoe UI", 9), AutoSize = true, Location = new Point(18, 87) });
        return p;
    }

    void ShowModule(string title, string description, string statusText)
    {
        content.Controls.Clear();
        var p = Card(950, 260);
        p.Location = new Point(0, 8);
        p.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        p.Controls.Add(SectionTitle(title));
        p.Controls.Add(new Label { Text = description, ForeColor = muted, AutoSize = true, Location = new Point(22, 62) });
        p.Controls.Add(new Label { Text = statusText, ForeColor = Color.Orange, Font = new Font("Segoe UI Semibold", 11), AutoSize = true, Location = new Point(22, 112) });
        var note = new Label { Text = "Hinweis: Diese Version enthält die vollständige Navigations- und Bedienoberfläche. Die eigentliche BMW-Protokollkommunikation (Steuergeräteidentifikation, Fehler lesen/löschen und Live-Daten) ist noch nicht implementiert und wird nicht vorgetäuscht.",
            ForeColor = muted, MaximumSize = new Size(870, 0), AutoSize = true, Location = new Point(22, 165) };
        p.Controls.Add(note);
        content.Controls.Add(p);
    }

    async Task ConnectThor()
    {
        connectButton.Enabled = false;
        connectionStatus.Text = "●  VERBINDUNG WIRD GEPRÜFT";
        connectionStatus.ForeColor = Color.Gold;
        try
        {
            using var client = new TcpClient();
            var task = client.ConnectAsync("192.168.4.1", 23);
            if (await Task.WhenAny(task, Task.Delay(5000)) != task) throw new TimeoutException("Zeitüberschreitung");
            await task;
            connectionStatus.Text = "●  THOR TCP ERREICHBAR";
            connectionStatus.ForeColor = Color.LightGreen;
            MessageBox.Show("TCP-Verbindung zum THOR erfolgreich.\n\nDas bestätigt nur die Adapter-Netzwerkverbindung, nicht die Kommunikation mit BMW-Steuergeräten.",
                "M57 PRO DIAGNOSTIC", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            connectionStatus.Text = "●  NICHT VERBUNDEN";
            connectionStatus.ForeColor = Color.Orange;
            MessageBox.Show("THOR-Verbindung fehlgeschlagen:\n" + ex.Message, "Verbindungsstatus", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally { connectButton.Enabled = true; }
    }

    Panel Card(int w, int h) => new() { Width = w, Height = h, BackColor = panel, Margin = new Padding(0, 0, 18, 18), Padding = new Padding(18) };
    Label SectionTitle(string text) => new() { Text = text, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold), AutoSize = true, Location = new Point(22, 20) };
    void StyleButton(Button b, Color color) { b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0; b.BackColor = color; b.ForeColor = Color.White; b.Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold); b.Cursor = Cursors.Hand; }
}
