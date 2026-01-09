using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HouseAutomationDFA
{
    public class DfaVisualizer : Panel
    {
        private readonly HouseDFA _dfa;

        private readonly Font nodeFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        private readonly Font arrowFont = new Font("Segoe UI", 8f);

        private float r = 34f; // node radius

        // Node positions
        private PointF pIdle, pTimerSet, pTimerRunning, pLightsOn;
        private PointF pTempAdjust, pTimerExpired, pLightsOff;

        public DfaVisualizer(HouseDFA dfa)
        {
            _dfa = dfa;
            DoubleBuffered = true;

            _dfa.StateChanged += () => Invalidate();
            Resize += (s, e) => Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            ComputeLayout();
            DrawArrows(e.Graphics);
            DrawNodes(e.Graphics);
        }

        // =========================
        // LAYOUT
        // =========================
        private void ComputeLayout()
        {
            float h = Math.Max(ClientSize.Height, 200);

            float topY = h * 0.28f;
            float bottomY = h * 0.70f;

            float left = 40f;
            float step = 110f;

            pIdle = new PointF(left + step * 0, topY);
            pTimerSet = new PointF(left + step * 1, topY);
            pTimerRunning = new PointF(left + step * 2, topY);
            pLightsOn = new PointF(left + step * 3, topY);

            pTempAdjust = new PointF(pIdle.X, bottomY);
            pTimerExpired = new PointF(pTimerRunning.X, bottomY);
            pLightsOff = new PointF(pLightsOn.X, bottomY);
        }

        // =========================
        // NODES
        // =========================
        private void DrawNodes(Graphics g)
        {
            DrawNode(g, pIdle, "IDLE", _dfa.CurrentState == DFAState.Idle);
            DrawNode(g, pTimerSet, "TIMER\nSET", _dfa.CurrentState == DFAState.TimerSet);
            DrawNode(g, pTimerRunning, "TIMER\nRUNNING", _dfa.CurrentState == DFAState.TimerRunning);
            DrawNode(g, pLightsOn, "LIGHTS\nON", _dfa.LightOn);

            DrawNode(g, pTempAdjust, "TEMP\nADJUST", _dfa.CurrentState == DFAState.TempAdjust);
            DrawNode(g, pTimerExpired, "TIMER\nEXPIRED", _dfa.CurrentState == DFAState.TimerExpired);
            DrawNode(g, pLightsOff, "LIGHTS\nOFF", !_dfa.LightOn);
        }

        private void DrawNode(Graphics g, PointF center, string text, bool active)
        {
            RectangleF rect = new RectangleF(
                center.X - r,
                center.Y - r,
                r * 2,
                r * 2
            );

            Color fill = active ? Color.DodgerBlue : Color.FromArgb(45, 45, 45);

            using (Brush b = new SolidBrush(fill))
            using (Pen p = new Pen(Color.White, active ? 2.5f : 1.5f))
            {
                g.FillEllipse(b, rect);
                g.DrawEllipse(p, rect);
            }

            StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            g.DrawString(text, nodeFont, Brushes.White, rect, sf);
        }

        // =========================
        // ARROWS
        // =========================
        private void DrawArrows(Graphics g)
        {
            Arrow(g, pIdle, pTimerSet, "set time");
            Arrow(g, pTimerSet, pTimerRunning, "confirm");
            Arrow(g, pTimerRunning, pLightsOn, "toggle");

            Arrow(g, pIdle, pTempAdjust, "temp");
            Arrow(g, pTimerRunning, pTimerExpired, "timeout");
            Arrow(g, pTimerExpired, pLightsOff, "toggle");

            Arrow(g, pLightsOn, pLightsOff, "user toggle");
            Arrow(g, pLightsOff, pLightsOn, "user toggle");

            Arrow(g, pTimerExpired, pIdle, "reset");
        }

        // =========================
        // SMART ARROW + LABEL
        // =========================
        private void Arrow(Graphics g, PointF from, PointF to, string label)
        {
            float dx = to.X - from.X;
            float dy = to.Y - from.Y;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            if (dist < 1f) return;

            float ux = dx / dist;
            float uy = dy / dist;

            PointF start = new PointF(from.X + ux * r, from.Y + uy * r);
            PointF end = new PointF(to.X - ux * r, to.Y - uy * r);

            using (Pen pen = new Pen(Color.LightGray, 2f))
            {
                pen.CustomEndCap = new AdjustableArrowCap(7, 7, true);
                pen.LineJoin = LineJoin.Round;
                g.DrawLine(pen, start, end);
            }

            // Perpendicular offset for label
            float px = -uy;
            float py = ux;

            PointF labelPos = new PointF(
                (start.X + end.X) / 2f + px * 14,
                (start.Y + end.Y) / 2f + py * 14
            );

            DrawArrowLabel(g, label, labelPos);
        }

        // =========================
        // LABEL WITH BACKGROUND
        // =========================
        private void DrawArrowLabel(Graphics g, string text, PointF pos)
        {
            SizeF size = g.MeasureString(text, arrowFont);

            RectangleF bg = new RectangleF(
                pos.X - size.Width / 2f - 3,
                pos.Y - size.Height / 2f - 2,
                size.Width + 6,
                size.Height + 4
            );

            using (Brush bgBrush = new SolidBrush(Color.FromArgb(160, 15, 15, 15)))
            {
                g.FillRectangle(bgBrush, bg);
            }

            StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            g.DrawString(text, arrowFont, Brushes.WhiteSmoke, bg, sf);
        }
    }
}
