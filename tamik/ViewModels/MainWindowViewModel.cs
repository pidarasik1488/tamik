using CommunityToolkit.Mvvm.ComponentModel;

namespace tamik.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {

        private HomeViewModel _homeVm;
        public HomeViewModel HomeVm => _homeVm ??= new HomeViewModel(this);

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
        public void ToShop()
        {
            CurPage = new ShopViewModel(this, HomeVm);
        }
        public void ToCasic()
        {
            CurPage = new CasicViewModel(this, HomeVm);
        }
    }
}
