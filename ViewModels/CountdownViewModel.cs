using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace HibernateNow.ViewModels
{
    public partial class CountdownViewModel : ViewModelBase
    {
        [ObservableProperty]
        private int _remainingSeconds;

        public event EventHandler? CancelRequested;

        [RelayCommand]
        private void Cancel()
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
