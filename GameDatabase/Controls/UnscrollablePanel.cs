using System.Drawing;
using System.Windows.Forms;

namespace GameDatabase
{
    class UnscrollablePanel : Panel
    {
        protected override Point ScrollToControl(Control activeControl)
        {
            return AutoScrollPosition;
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // UnscrollablePanel
            // 
            BackColor = MainWindow.BackgroundColor;
            Font = new System.Drawing.Font(MainWindow.FontInstance, 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            ForeColor = MainWindow.FontColor;
            ResumeLayout(false);
        }
    }
}