using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Terminal3270
{
    public partial class Terminal3270Control : UserControl
    {
        // ==========================================
        // Properties
        // ==========================================

        [Browsable(false)]
        public bool IsConnected
        {
            get
            {
                return connection != null &&
                       connection.IsConnected;
            }
        }

        [Browsable(false)]
        public int Rows
        {
            get { return SCREEN_ROWS; }
        }

        [Browsable(false)]
        public int Columns
        {
            get { return SCREEN_COLS; }
        }


        [Category("Terminal3270")]
        [DefaultValue(true)]
        public bool AutoRefresh
        {
            get
            {
                return autoRefresh;
            }
            set
            {
                autoRefresh = value;

                if (refreshTimer == null)
                    return;

                if (autoRefresh && IsConnected)
                    refreshTimer.Start();
                else
                    refreshTimer.Stop();
            }
        }

        [Category("Terminal3270")]
        [DefaultValue(200)]
        public int RefreshInterval
        {
            get
            {
                return refreshInterval;
            }
            set
            {
                if (value < 50 || value > 60000)
                    throw new ArgumentOutOfRangeException("value");

                refreshInterval = value;

                if (refreshTimer != null)
                    refreshTimer.Interval = refreshInterval;
            }
        }

        [Category("Terminal3270")]
        [Description("Convert lowercase ASCII letters to uppercase.")]
        [DefaultValue(true)]
        public bool CapsOn
        {
            get
            {
                return capsOn;
            }
            set
            {
                capsOn = value;
            }
        }

        [Category("Terminal3270")]
        [DefaultValue(true)]
        public bool EnterKeyEnabled
        {
            get { return enterKeyEnabled; }
            set { enterKeyEnabled = value; }
        }

        [Category("Terminal3270")]
        [DefaultValue(true)]
        public bool RightCtrlEnterEnabled
        {
            get { return rightCtrlEnterEnabled; }
            set { rightCtrlEnterEnabled = value; }
        }
    }
}