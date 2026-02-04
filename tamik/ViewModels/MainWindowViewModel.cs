using CommunityToolkit.Mvvm.ComponentModel;

namespace tamik.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ViewModelBase curPage;
        public MainWindowViewModel()
        {
            CurPage = new LogViewModel(this);
        }

        public void ToHome()
        {
            CurPage = new HomeViewModel(this);
        }

        public void ToLog()
        {
            CurPage = new LogViewModel(this);
        }
        public void ToReg()
        {
            CurPage = new RegViewModel(this);
        }
    }
}
