using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Terminal3270
{
    [ToolboxItem(true)]
    public partial class Terminal3270Control : UserControl
    {
        // 3270 screen size
        private const int SCREEN_ROWS = 24;
        private const int SCREEN_COLS = 80;

        // Screen margins
        private const int MARGIN_X = 8;
        private const int MARGIN_Y = 8;

        // Connection
        private Terminal3270Connection connection;

        // Screen buffer
        private char[,] screenBuffer;

        // Font
        private Font terminalFont;

        // Cell size
        private float cellWidth;
        private float cellHeight;

        // Drawing position
        private float offsetX;
        private float offsetY;

        // Character format
        private StringFormat charFormat;

        // Cursor position
        private int cursorX = 0;
        private int cursorY = 0;

        // Cursor display
        private bool cursorVisible = false;

        // Automatic screen refresh
        private System.Windows.Forms.Timer refreshTimer;

        private bool autoRefresh = true;
        private int refreshInterval = 200;

        // CAPS-ON mode
        private bool capsOn = true;

        // Keyboard mapping
        private bool enterKeyEnabled = true;
        private bool rightCtrlEnterEnabled = true;

        public Terminal3270Control()
        {
            connection = new Terminal3270Connection();

            screenBuffer = new char[
                SCREEN_ROWS,
                SCREEN_COLS];

            BackColor = Color.Black;
            ForeColor = Color.Lime;

            Size = new Size(800, 400);
            MinimumSize = new Size(320, 160);

            TabStop = true;

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable,
                true);

            charFormat = new StringFormat(
                StringFormat.GenericTypographic);

            charFormat.FormatFlags =
                StringFormatFlags.NoWrap |
                StringFormatFlags.MeasureTrailingSpaces;

            charFormat.Trimming = StringTrimming.None;

            ClearScreen();

            CalculateCellSize();

            // Initialize refresh timer
            refreshTimer = new System.Windows.Forms.Timer();

            refreshTimer.Interval = refreshInterval;

            refreshTimer.Tick += RefreshTimer_Tick;
        }

        // ==========================================
        // Connection
        // ==========================================

        public void Connect(string host, int port)
        {
            refreshTimer.Stop();

            connection.Connect(host, port);

            UpdateScreen();

            if (autoRefresh)
                refreshTimer.Start();
        }

        public void Disconnect()
        {
            refreshTimer.Stop();

            connection.Disconnect();

            cursorVisible = false;

            ClearScreen();

            Invalidate();
        }

        // ==========================================
        // Screen buffer
        // ==========================================

        private void ClearScreen()
        {
            for (int row = 0; row < SCREEN_ROWS; row++)
            {
                for (int col = 0; col < SCREEN_COLS; col++)
                {
                    screenBuffer[row, col] = ' ';
                }
            }
        }

        private void SetScreenText(string text)
        {
            ClearScreen();

            if (string.IsNullOrEmpty(text))
            {
                Invalidate();
                return;
            }

            // Normalize line endings
            text = text.Replace("\r\n", "\n");
            text = text.Replace('\r', '\n');

            string[] lines = text.Split('\n');

            int rows = Math.Min(
                lines.Length,
                SCREEN_ROWS);

            for (int row = 0; row < rows; row++)
            {
                string line = lines[row];

                int cols = Math.Min(
                    line.Length,
                    SCREEN_COLS);

                for (int col = 0; col < cols; col++)
                {
                    screenBuffer[row, col] = line[col];
                }
            }

            Invalidate();
        }

        public void UpdateScreen()
        {
            string text = connection.GetScreenText();

            SetScreenText(text);

            if (connection.IsConnected)
            {
                cursorX = connection.CursorX;
                cursorY = connection.CursorY;
                cursorVisible = true;
            }
            else
            {
                cursorVisible = false;
            }

            Invalidate();
        }

        public string GetScreenText()
        {
            System.Text.StringBuilder sb =
                new System.Text.StringBuilder();

            for (int row = 0; row < SCREEN_ROWS; row++)
            {
                for (int col = 0; col < SCREEN_COLS; col++)
                {
                    sb.Append(screenBuffer[row, col]);
                }

                if (row < SCREEN_ROWS - 1)
                    sb.Append("\r\n");
            }

            return sb.ToString();
        }

        // ==========================================
        // Keyboard commands
        // ==========================================

        public void SendEnter()
        {
            connection.SendEnter();

            UpdateScreen();
        }

        public void SendPF(int number)
        {
            connection.SendPF(number);

            UpdateScreen();
        }

        public void RefreshScreen()
        {
            connection.RefreshScreen();

            UpdateScreen();
        }

        // ==========================================
        // Cell calculation
        // ==========================================

        private void CalculateCellSize()
        {
            if (terminalFont != null)
            {
                terminalFont.Dispose();
                terminalFont = null;
            }

            float availableWidth =
                Math.Max(1, ClientSize.Width - MARGIN_X * 2);

            float availableHeight =
                Math.Max(1, ClientSize.Height - MARGIN_Y * 2);

            // Available size per cell
            float maxCellWidth =
                availableWidth / SCREEN_COLS;

            float maxCellHeight =
                availableHeight / SCREEN_ROWS;

            // Measure reference font
            using (Font referenceFont = new Font(
                "Consolas",
                100.0f,
                FontStyle.Regular,
                GraphicsUnit.Pixel))
            {
                using (Bitmap bitmap = new Bitmap(1, 1))
                {
                    using (Graphics g =
                        Graphics.FromImage(bitmap))
                    {
                        SizeF charSize = g.MeasureString(
                            "W",
                            referenceFont,
                            PointF.Empty,
                            charFormat);

                        float lineHeight =
                            referenceFont.GetHeight(g);

                        float scaleX =
                            maxCellWidth / Math.Max(1, charSize.Width);

                        float scaleY =
                            maxCellHeight / Math.Max(1, lineHeight);

                        float scale = Math.Min(scaleX, scaleY);

                        float fontSize = 100.0f * scale;

                        fontSize = Math.Max(1.0f, fontSize);

                        terminalFont = new Font(
                            "Consolas",
                            fontSize,
                            FontStyle.Regular,
                            GraphicsUnit.Pixel);
                    }
                }
            }

            // Final cell dimensions
            using (Bitmap bitmap = new Bitmap(1, 1))
            {
                using (Graphics g =
                    Graphics.FromImage(bitmap))
                {
                    SizeF size = g.MeasureString(
                        "W",
                        terminalFont,
                        PointF.Empty,
                        charFormat);

                    cellWidth = size.Width;
                    cellHeight = terminalFont.GetHeight(g);
                }
            }

            // Center screen
            offsetX =
                (ClientSize.Width -
                cellWidth * SCREEN_COLS) / 2.0f;

            offsetY =
                (ClientSize.Height -
                cellHeight * SCREEN_ROWS) / 2.0f;
        }

        // ==========================================
        // Resize
        // ==========================================

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (charFormat == null)
                return;

            CalculateCellSize();

            Invalidate();
        }

        // ==========================================
        // Screen drawing
        // ==========================================

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.Clear(BackColor);

            if (terminalFont == null)
                return;

            e.Graphics.SmoothingMode =
                SmoothingMode.None;

            e.Graphics.TextRenderingHint =
                System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (Brush brush = new SolidBrush(ForeColor))
            {
                for (int row = 0; row < SCREEN_ROWS; row++)
                {
                    float y =
                        offsetY + row * cellHeight;

                    for (int col = 0; col < SCREEN_COLS; col++)
                    {
                        char ch = screenBuffer[row, col];

                        if (ch == ' ')
                            continue;

                        float x =
                            offsetX + col * cellWidth;

                        e.Graphics.DrawString(
                            ch.ToString(),
                            terminalFont,
                            brush,
                            new PointF(x, y),
                            charFormat);
                    }
                }
            }

            // Draw cursor
            if (cursorVisible &&
                cursorX >= 0 && cursorX < SCREEN_COLS &&
                cursorY >= 0 && cursorY < SCREEN_ROWS)
            {
                float x = offsetX + cursorX * cellWidth;
                float y = offsetY + cursorY * cellHeight;

                using (Brush cursorBrush = new SolidBrush(ForeColor))
                {
                    e.Graphics.FillRectangle(
                        cursorBrush,
                        x,
                        y + cellHeight - 2,
                        cellWidth,
                        2);
                }
            }
        }

        // ==========================================
        // Keyboard handling
        // ==========================================

        protected override bool IsInputKey(Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;

            if (key == Keys.Enter ||
                key == Keys.Tab ||
                key == Keys.Back ||
                key == Keys.Delete ||
                key == Keys.Insert ||
                key == Keys.Escape ||
                key == Keys.Home ||
                key == Keys.Left ||
                key == Keys.Right ||
                key == Keys.Up ||
                key == Keys.Down)
            {
                return true;
            }

            if (key >= Keys.F1 && key <= Keys.F12)
                return true;

            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (!IsConnected)
                return;

            if (e.KeyCode == Keys.Enter)
            {
                if (enterKeyEnabled)
                {
                    // 3270 Enter
                    SendEnter();
                }
                else
                {
                    // 3270 New Line
                    connection.SendNewLine();
                    UpdateScreen();
                }
            }
            else if (e.KeyCode == Keys.Back)
            {
                connection.SendBackspace();
                UpdateScreen();
            }
            else if (e.KeyCode == Keys.Delete)
            {
                connection.SendDelete();
                UpdateScreen();
            }
            else if (e.KeyCode == Keys.Insert)
            {
                connection.ToggleInsert();
                UpdateScreen();
            }
            else if (e.KeyCode == Keys.Tab)
            {
                connection.SendTab();
                UpdateScreen();
            }
            else if (e.KeyCode == Keys.Home)
            {
                connection.MoveCursorHome();
                UpdateScreen();
            }
            else if (e.KeyCode == Keys.Left)
            {
                connection.MoveCursorLeft();
                UpdateScreen();
            }
            else if (e.KeyCode == Keys.Right)
            {
                connection.MoveCursorRight();
                UpdateScreen();
            }
            else if (e.KeyCode == Keys.Up)
            {
                connection.MoveCursorUp();
                UpdateScreen();
            }
            else if (e.KeyCode == Keys.Down)
            {
                connection.MoveCursorDown();
                UpdateScreen();
            }
            else if (e.KeyCode >= Keys.F1 &&
                    e.KeyCode <= Keys.F12)
            {
                int number =
                    (int)e.KeyCode -
                    (int)Keys.F1 + 1;

                SendPF(number);
            }
            else
            {
                return;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        // ==========================================
        // Dispose
        // ==========================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (connection != null)
                {
                    connection.Dispose();
                    connection = null;
                }

                if (terminalFont != null)
                {
                    terminalFont.Dispose();
                    terminalFont = null;
                }

                if (charFormat != null)
                {
                    charFormat.Dispose();
                    charFormat = null;
                }

                if (refreshTimer != null)
                {
                    refreshTimer.Stop();

                    refreshTimer.Tick -= RefreshTimer_Tick;

                    refreshTimer.Dispose();

                    refreshTimer = null;
                }
            }

            base.Dispose(disposing);
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);

            if (!IsConnected)
                return;

            if (char.IsControl(e.KeyChar))
                return;

            char ch = e.KeyChar;

            // CAPS-ON: a-z -> A-Z
            if (capsOn)
            {
                if (ch >= 'a' && ch <= 'z')
                {
                    ch = (char)(ch - 'a' + 'A');
                }
            }

            // Send converted character
            connection.SendText(ch.ToString());

            UpdateScreen();

            e.Handled = true;
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            if (!IsConnected)
            {
                refreshTimer.Stop();
                return;
            }

            // Prevent another Tick during refresh
            refreshTimer.Stop();

            try
            {
                // Invalidate Open3270 screen cache
                connection.RefreshScreenCache();

                // Get latest screen
                string text = connection.GetScreenText();

                // Compare current screen
                string currentText = GetScreenText();

                bool screenChanged =
                    !string.Equals(
                        text,
                        currentText,
                        StringComparison.Ordinal);

                // Update cursor position
                int newCursorX = connection.CursorX;
                int newCursorY = connection.CursorY;

                bool cursorChanged =
                    !cursorVisible ||
                    cursorX != newCursorX ||
                    cursorY != newCursorY;

                if (screenChanged)
                {
                    SetScreenText(text);
                }

                if (cursorChanged)
                {
                    cursorX = newCursorX;
                    cursorY = newCursorY;
                    cursorVisible = true;

                    Invalidate();
                }
            }
            catch (Exception)
            {
                // Stop automatic refresh on communication error
                refreshTimer.Stop();
                return;
            }

            if (autoRefresh && IsConnected)
                refreshTimer.Start();
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_KEYDOWN = 0x0100;
            const int VK_CONTROL = 0x11;

            if (m.Msg == WM_KEYDOWN &&
                m.WParam.ToInt32() == VK_CONTROL)
            {
                long keyData = m.LParam.ToInt64();

                // Bit 24: extended key flag
                bool isRightCtrl =
                    (keyData & 0x01000000L) != 0;

                // Bit 30: previous key state
                bool isRepeat =
                    (keyData & 0x40000000L) != 0;

                if (isRightCtrl &&
                    rightCtrlEnterEnabled &&
                    IsConnected)
                {
                    if (!isRepeat)
                    {
                        SendEnter();
                    }

                    m.Result = IntPtr.Zero;
                    return;
                }
            }

            base.WndProc(ref m);
        }
    }
}