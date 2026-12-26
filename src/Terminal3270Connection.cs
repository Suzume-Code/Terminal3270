using System;
using Open3270;

namespace Terminal3270
{
    public class Terminal3270Connection : IDisposable
    {
        private TNEmulator emulator;

        public bool IsConnected
        {
            get { return emulator != null; }
        }

        public void Connect(string host, int port)
        {
            if (string.IsNullOrEmpty(host))
                throw new ArgumentException("Host is required.", "host");

            if (port < 1 || port > 65535)
                throw new ArgumentOutOfRangeException("port");

            Disconnect();

            TNEmulator instance = new TNEmulator();

            try
            {
                instance.Config.TermType = "IBM-3278-2-E";
                instance.Connect(host, port, null);

                emulator = instance;
            }
            catch
            {
                instance.Dispose();
                throw;
            }
        }

        public void Disconnect()
        {
            if (emulator == null)
                return;

            TNEmulator instance = emulator;
            emulator = null;

            instance.Dispose();
        }

        public string GetScreenText()
        {
            if (emulator == null)
                return string.Empty;

            if (emulator.CurrentScreenXML == null)
                return string.Empty;

            System.Text.StringBuilder sb =
                new System.Text.StringBuilder();

            for (int row = 0; row < 24; row++)
            {
                string line = emulator.GetText(0, row, 80);

                if (line == null)
                    line = string.Empty;

                sb.Append(line.PadRight(80).Substring(0, 80));

                if (row < 23)
                    sb.Append("\r\n");
            }

            return sb.ToString();
        }

        public void SendEnter()
        {
            CheckConnection();

            emulator.SendKey(false, TnKey.Enter, 0);
        }

        public void SendPF(int number)
        {
            CheckConnection();

            if (number < 1 || number > 12)
                throw new ArgumentOutOfRangeException("number");

            TnKey[] pfKeys = new TnKey[]
            {
                TnKey.F1,
                TnKey.F2,
                TnKey.F3,
                TnKey.F4,
                TnKey.F5,
                TnKey.F6,
                TnKey.F7,
                TnKey.F8,
                TnKey.F9,
                TnKey.F10,
                TnKey.F11,
                TnKey.F12
            };

            emulator.SendKey(false, pfKeys[number - 1], 0);
        }

        public void RefreshScreen()
        {
            CheckConnection();

            emulator.Refresh(false, 0);
        }

        private void CheckConnection()
        {
            if (emulator == null)
                throw new InvalidOperationException(
                    "3270 session is not initialized.");
        }

        public void Dispose()
        {
            Disconnect();
        }

        // Cursor column (0-79)
        public int CursorX
        {
            get
            {
                if (emulator == null)
                    return 0;

                return emulator.CursorX;
            }
        }

        // Cursor row (0-23)
        public int CursorY
        {
            get
            {
                if (emulator == null)
                    return 0;

                return emulator.CursorY;
            }
        }

        // Send text to current cursor position
        public void SendText(string text)
        {
            CheckConnection();

            if (string.IsNullOrEmpty(text))
                return;

            emulator.SetText(text);
        }

        // Send Backspace
        public void SendBackspace()
        {
            CheckConnection();

            // Move cursor one position left
            emulator.SendKey(false, TnKey.Backspace, 0);

            // Delete character at cursor position
            emulator.SendKey(false, TnKey.Delete, 0);
        }

        // Send Tab
        public void SendTab()
        {
            CheckConnection();

            emulator.SendKey(false, TnKey.Tab, 0);
        }

        // Refresh cached screen information
        public void RefreshScreenCache()
        {
            if (emulator == null)
                return;

            emulator.Refresh();
        }

        public void MoveCursorLeft()
        {
            CheckConnection();
            emulator.SendKey(false, TnKey.Left, 0);
        }

        public void MoveCursorRight()
        {
            CheckConnection();
            emulator.SendKey(false, TnKey.Right, 0);
        }

        public void MoveCursorUp()
        {
            CheckConnection();
            emulator.SendKey(false, TnKey.Up, 0);
        }

        public void MoveCursorDown()
        {
            CheckConnection();
            emulator.SendKey(false, TnKey.Down, 0);
        }

        public void MoveCursorHome()
        {
            CheckConnection();

            emulator.SendKey(false, TnKey.Home, 0);
        }

        public void SendNewLine()
        {
            CheckConnection();

            emulator.SendKey(false, TnKey.Newline, 0);
        }

        public void SendDelete()
        {
            CheckConnection();

            emulator.SendKey(false, TnKey.Delete, 0);
        }

        public void ToggleInsert()
        {
            CheckConnection();

            emulator.SendKey(false, TnKey.ToggleInsert, 0);
        }

        public void SendReset()
        {
            CheckConnection();

            emulator.SendKey(false, TnKey.Reset, 0);
        }
    }
}