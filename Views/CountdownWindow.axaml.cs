using Avalonia.Controls;
using Avalonia.Input;
using HibernateNow.ViewModels;

namespace HibernateNow.Views
{
    public partial class CountdownWindow : Window
    {
        public CountdownWindow()
        {
            InitializeComponent();
            
            // Close window only on Esc or Space key press
            KeyDown += (s, e) =>
            {
                if (e.Key == Key.Escape || e.Key == Key.Space)
                {
                    if (DataContext is CountdownViewModel vm)
                    {
                        vm.CancelCommand.Execute(null);
                    }
                    e.Handled = true;
                }
            };
            
            // Ensure window gets focus
            Activated += (s, e) =>
            {
                Focus();
            };
        }
    }
}
