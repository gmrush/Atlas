namespace Atlas.Core.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private bool _rememberServer;

        public bool RememberServerCheckbox
        {
            get => _rememberServer;
            set
            {
                if (_rememberServer != value)
                {
                    _rememberServer = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
