using MemoryGame.View;
using System.Windows;

namespace MemoryGame.Services
{
    public class WindowService
    {
        public void OpenCentered(Window owner, Window child)
        {
            if (owner == null || child == null)
                return;

            child.Owner = owner;
            child.WindowStartupLocation = WindowStartupLocation.Manual;

            CenterWindow(owner, child);

            owner.LocationChanged += (s, e) => CenterWindow(owner, child);

            child.Show();
        }

        public void OpenCenteredDialog(Window owner, Window dialog)
        {
            if (owner == null || dialog == null)
                return;

            dialog.Owner = owner;
            dialog.WindowStartupLocation = WindowStartupLocation.Manual;

            CenterWindow(owner, dialog);

            dialog.ShowDialog();
        }

        private void CenterWindow(Window owner, Window child)
        {
            child.Left = owner.Left + (owner.Width - child.Width) / 2;
            child.Top = owner.Top + (owner.Height - child.Height) / 2;
        }
    }
}
