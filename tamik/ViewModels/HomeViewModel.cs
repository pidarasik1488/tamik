using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace tamik.ViewModels
{
    
    
    public partial class HomeViewModel : ViewModelBase
    {
        private MainWindowViewModel mainVm;

        [ObservableProperty] private int cls; 
        [ObservableProperty] private int cy;

        

        public HomeViewModel(MainWindowViewModel mvm)
        {
            mainVm = mvm;
            Cls = int.Parse(System.IO.File.ReadAllText("qwerty1.txt"));
            Cy = int.Parse(System.IO.File.ReadAllText("qwerty2.txt"));
        }
        [RelayCommand]
        private void Homee()
        {
            mainVm.ToShop();
        }
        [RelayCommand]
        private void Cass()
        {
            mainVm.ToCasic();
        }
        [RelayCommand]
        private void Clik()
        {
            Cls += Cy;
            System.IO.File.WriteAllText("qwerty1.txt", $"{Cls}");
        }
    }
}
