using System.Drawing;
using System.Windows.Forms;

namespace BloodBankMS;

public partial class MainForm : Form
{
    public bool LoggedOut;

    sealed record NavItem(NavButton Button, Func<Control> Factory, string Subtitle);

    readonly List<NavItem> _items = new();
    readonly ToolTip _tip = new();
    readonly System.Windows.Forms.Timer _clockTimer = new() { Interval = 1000 };
    NavItem _active;
    NavItem _requestsItem;

    public MainForm()
    {
        InitializeComponent();
        Icon = AppIcon.Value;

        // keep the window inside the usable screen area
        var wa = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1400, 900);
        int w = Math.Min(UI.Px(1320), wa.Width - UI.Px(30));
        int h = Math.Min(UI.Px(800), wa.Height - UI.Px(60));
        ClientSize = new Size(Math.Max(UI.Px(1000), w), Math.Max(UI.Px(640), h));
        MinimumSize = new Size(UI.Px(1040), UI.Px(660));

        lblUserName.Text = string.IsNullOrEmpty(Db.CurrentUser) ? "admin" : Db.CurrentUser;
        lblUserRole.Text = Db.CurrentRole;
        avatar.Letter = UI.Initials(Db.CurrentUser);

        BuildNavigation();
        WireEvents();
        _clockTimer.Tick += (s, e) => UpdateHeaderClock();
        Activated += (s, e) => UpdateHeaderClock();
        _clockTimer.Start();
        RefreshBadges();
        NavigateTo("Dashboard");
    }

    void BuildNavigation()
    {
        AddNav("Dashboard", "Overview of your blood bank", () => new DashboardPanel());
        AddNav("Donors", "Register eligible donors and manage records", () => new DonorsPanel());
        AddNav("Receivers", "Patients who need blood", () => new ReceiversPanel());
        AddNav("Donations", "Record collections and check eligibility", () => new DonationsPanel());
        AddNav("Inventory", "Batch-wise stock and expiry monitoring", () => new InventoryPanel());
        _requestsItem = AddNav("Blood Requests", "Approve, issue and track requests", () => new RequestsPanel());
        AddNav("Reports", "Charts, filters and downloadable reports", () => new ReportsPanel());
        AddNav("Settings", "Your account and shared workspace", () => new SettingsPanel());
    }

    NavItem AddNav(string text, string subtitle, Func<Control> factory)
    {
        var b = new NavButton
        {
            Text = text,
            Width = UI.Px(246),
            Height = UI.Px(46),
            Margin = Padding.Empty
        };

        var item = new NavItem(b, factory, subtitle);
        b.Click += (s, e) => NavigateTo(item);
        _items.Add(item);
        navPanel.Controls.Add(b);
        return item;
    }

    void WireEvents()
    {
        notif.Click += (s, e) => OpenRequests();
        btnSignOut.Click += (s, e) =>
        {
            if (UI.Ask("Sign out of the blood bank?")) ForceSignOut();
        };

        Db.DataChanged += OnDataChanged;
        FormClosed += (s, e) =>
        {
            Db.DataChanged -= OnDataChanged;
            _clockTimer.Stop();
            _clockTimer.Dispose();
        };

        Shown += (s, e) => RefreshBadges();
    }

    void OnDataChanged()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(new Action(RefreshBadges)); return; }
        RefreshBadges();
    }

    void RefreshBadges()
    {
        if (IsDisposed) return;
        int pending = Db.PendingCount;
        int urgent = Db.UrgentPendingCount;

        notif.SetCounts(pending, urgent);
        if (_requestsItem != null)
        {
            _requestsItem.Button.Badge = pending;
            _requestsItem.Button.Invalidate();
        }

        _tip.SetToolTip(notif, urgent > 0
            ? $"{urgent} urgent request(s) waiting — click to review"
            : pending > 0
                ? $"{pending} pending request(s) — click to review"
                : "No pending requests");
    }

    public void NavigateTo(string title)
    {
        var item = _items.FirstOrDefault(i => i.Button.Text == title);
        if (item != null) NavigateTo(item);
    }

    void NavigateTo(NavItem item)
    {
        foreach (var i in _items)
        {
            bool active = i == item;
            if (i.Button.Active != active)
            {
                i.Button.Active = active;
                i.Button.Invalidate();
            }
        }

        _active = item;
        lblPageTitle.Text = item.Button.Text;
        UpdateHeaderClock();

        contentHost.SuspendLayout();
        foreach (Control c in contentHost.Controls.Cast<Control>().ToList())
        {
            contentHost.Controls.Remove(c);
            c.Dispose();
        }

        Control view;
        try { view = item.Factory(); }
        catch (Exception ex)
        {
            UI.Error("This screen could not be opened:\n\n" + ex.Message);
            view = new Panel { BackColor = Theme.Bg };
        }
        view.Dock = DockStyle.Fill;
        contentHost.Controls.Add(view);
        contentHost.ResumeLayout();

        RefreshBadges();
    }

    void UpdateHeaderClock()
    {
        if (IsDisposed || _active == null) return;
        // Uses the Windows laptop's local system date and time.
        lblPageSub.Text = _active.Subtitle + "   ·   " +
            DateTime.Now.ToString("dddd, dd MMMM yyyy   hh:mm:ss tt");
    }

    void OpenRequests()
    {
        NavigateTo("Blood Requests");
        if (contentHost.Controls.Count > 0 && contentHost.Controls[0] is RequestsPanel rp)
            rp.FocusPending();
    }

    public void ForceSignOut()
    {
        LoggedOut = true;
        Close();
    }
}
