using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace tamik.ViewModels
{
    public partial class HomeViewModel : ViewModelBase
    {
        private MainWindowViewModel mainVm;

        public HomeViewModel(MainWindowViewModel mvm)
        {
            mainVm = mvm;
        }
        [RelayCommand]
        private void Homee()
        {
            mainVm.ToLog();
        }
    }
}
