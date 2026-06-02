using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using fitness12.Engine;
using fitness12.Models;

namespace fitness12
{
    public class MainForm : Form
    {
        private readonly GameEngine _engine = new();

        private Label _lblTitle;
        private FlowLayoutPanel _pnlHud;
        private RichTextBox _rtbText;
        private FlowLayoutPanel _pnlDecisions;

        public MainForm()
        {
            // ── Window setup ──────────────────────────────────────────────
            Text = "fitness12";
            Size = new Size(860, 720);
            MinimumSize = new Size(680, 560);
            BackColor = Color.FromArgb(15, 15, 25);
            Font = new Font("Segoe UI", 10f);
            StartPosition = FormStartPosition.CenterScreen;

            // ── Controls ─────────────────────────────────────────────────
            _lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 50,
                Text = "fitness12",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 17f, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 210, 0),
                BackColor = Color.FromArgb(20, 20, 35)
            };

            _pnlHud = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(28, 28, 45),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(8, 6, 8, 6)
            };

            _rtbText = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(20, 20, 36),
                ForeColor = Color.FromArgb(215, 215, 235),
                Font = new Font("Segoe UI", 11f),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(14),
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            _pnlDecisions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 56,          // will resize dynamically
                BackColor = Color.FromArgb(15, 15, 25),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(10, 6, 10, 6)
            };

            // Add in reverse order (DockStyle stacks from bottom/top)
            Controls.Add(_rtbText);
            Controls.Add(_pnlHud);
            Controls.Add(_lblTitle);
            Controls.Add(_pnlDecisions);

            // ── Menu ─────────────────────────────────────────────────────
            var menu = new MenuStrip { BackColor = Color.FromArgb(20, 20, 35) };
            var mFile = new ToolStripMenuItem("Fisier") { ForeColor = Color.White };
            mFile.DropDownItems.Add("Deschide poveste...", null, OnOpen);
            mFile.DropDownItems.Add("Restart", null, (_, _) => Restart());
            mFile.DropDownItems.Add(new ToolStripSeparator());
            mFile.DropDownItems.Add("Iesire", null, (_, _) => Application.Exit());
            menu.Items.Add(mFile);
            Controls.Add(menu);
            MainMenuStrip = menu;

            // ── Auto-load bundled story ───────────────────────────────────
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "fitness_story.json");
            if (File.Exists(path))
                LoadFile(path);
        }

        // ── Loading ───────────────────────────────────────────────────────
        private void OnOpen(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Deschide poveste JSON",
                Filter = "JSON (*.json)|*.json|Toate (*.*)|*.*"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
                LoadFile(dlg.FileName);
        }

        private void LoadFile(string path)
        {
            try
            {
                string json = File.ReadAllText(path);
                var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var story = JsonSerializer.Deserialize<StoryDefinition>(json, opts)
                    ?? throw new Exception("JSON invalid.");
                _engine.LoadStory(story);
                _lblTitle.Text = story.Title;
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la incarcare:\n" + ex.Message, "Eroare",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Restart()
        {
            _engine.Restart();
            Refresh();
        }

        // ── UI refresh ────────────────────────────────────────────────────
        private new void Refresh()   // hides Form.Refresh intentionally
        {
            RefreshHud();
            RefreshText();
            RefreshDecisions();
        }

        private void RefreshHud()
        {
            _pnlHud.Controls.Clear();
            var state = _engine.GetState();
            foreach (var p in _engine.GetHudProperties())
            {
                state.TryGetValue(p.Key, out double v);
                double pct = (p.Max - p.Min) == 0 ? 1 : (v - p.Min) / (p.Max - p.Min);

                Color fg = p.Key == "bodyFat"
                    ? (pct < 0.35 ? Color.LightGreen : pct < 0.6 ? Color.Yellow : Color.Tomato)
                    : (pct < 0.3  ? Color.Tomato     : pct < 0.6 ? Color.Yellow : Color.LightGreen);

                var lbl = new Label
                {
                    AutoSize = false,
                    Width = 148,
                    Height = 38,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = fg,
                    BackColor = Color.FromArgb(38, 38, 62),
                    Margin = new Padding(4, 2, 4, 2),
                    Text = $"{p.HudLabel}: {v:0.#}"
                };
                _pnlHud.Controls.Add(lbl);
            }
        }

        private void RefreshText()
        {
            if (_engine.CurrentBlock == null) return;
            _rtbText.Clear();
            _rtbText.SelectionFont  = new Font("Segoe UI", 11f);
            _rtbText.SelectionColor = Color.FromArgb(215, 215, 235);
            _rtbText.AppendText("\n  " + _engine.CurrentBlock.Text + "\n");

            if (_engine.IsGameOver)
            {
                _rtbText.AppendText("\n");
                _rtbText.SelectionFont  = new Font("Segoe UI", 9.5f, FontStyle.Italic);
                _rtbText.SelectionColor = Color.FromArgb(160, 160, 190);
                _rtbText.AppendText("  — Povestea s-a terminat. Fisier > Restart pentru a juca din nou.\n");
            }
        }

        private void RefreshDecisions()
        {
            _pnlDecisions.Controls.Clear();

            if (_engine.IsGameOver)
            {
                _pnlDecisions.Height = 0;
                return;
            }

            var decisions = _engine.GetAvailableDecisions();

            if (decisions.Count == 0)
            {
                _pnlDecisions.Height = 44;
                _pnlDecisions.Controls.Add(new Label
                {
                    AutoSize = true,
                    ForeColor = Color.Gray,
                    Text = "  Nicio decizie disponibila.",
                    Padding = new Padding(8)
                });
                return;
            }

            foreach (var d in decisions)
            {
                var btn = new Button
                {
                    Text = d.Text,
                    AutoSize = false,
                    Width = ClientSize.Width - 36,
                    Height = 42,
                    Margin = new Padding(4, 3, 4, 3),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(42, 42, 70),
                    ForeColor = Color.FromArgb(215, 215, 255),
                    Font = new Font("Segoe UI", 10f),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(75, 75, 115);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 100);

                var captured = d;
                btn.Click += (_, _) => { _engine.ApplyDecision(captured); Refresh(); };
                _pnlDecisions.Controls.Add(btn);
            }

            _pnlDecisions.Height = Math.Min(270, decisions.Count * 48 + 18);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_pnlDecisions == null) return;
            foreach (Control c in _pnlDecisions.Controls)
                if (c is Button b)
                    b.Width = ClientSize.Width - 36;
        }
    }
}
