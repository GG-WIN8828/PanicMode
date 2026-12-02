using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PanicMode
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new PanicForm());
        }
    }

    public class PanicForm : Form
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        private readonly System.Windows.Forms.Timer _keyTimer;
        private bool _isBlackout = false;
        private bool _wasPressed = false;
        private bool _cursorHidden = false;

        public PanicForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.Black;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.Manual;

            // Изначально делаем окно полностью прозрачным и убираем за экран
            this.Opacity = 0;
            this.Location = new Point(-32000, -32000);
            this.Size = new Size(1, 1);

            // Аварийное закрытие чёрного экрана двойным кликом мыши
            this.DoubleClick += (s, e) => ToggleBlackout(false);

            _keyTimer = new System.Windows.Forms.Timer { Interval = 30 };
            _keyTimer.Tick += CheckKeys;
            _keyTimer.Start();
        }

        private void CheckKeys(object? sender, EventArgs e)
        {
            // Коды клавиш: Home (0x24), End (0x23)
            bool homeDown = (GetAsyncKeyState(0x24) & 0x8000) != 0;
            bool endDown = (GetAsyncKeyState(0x23) & 0x8000) != 0;

            bool comboPressed = homeDown && endDown;

            if (comboPressed && !_wasPressed)
            {
                ToggleBlackout(!_isBlackout);
            }

            _wasPressed = comboPressed;
        }

        private void ToggleBlackout(bool enable)
        {
            _isBlackout = enable;

            if (_isBlackout)
            {
                this.Bounds = SystemInformation.VirtualScreen;
                this.Opacity = 1;
                this.TopMost = true;
                this.Activate();
                if (!_cursorHidden)
                {
                    Cursor.Hide();
                    _cursorHidden = true;
                }
            }
            else
            {
                if (_cursorHidden)
                {
                    Cursor.Show();
                    _cursorHidden = false;
                }
                this.Opacity = 0;
                this.Location = new Point(-32000, -32000);
                this.Size = new Size(1, 1);
            }
        }
    }
}
