using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace tamik.ViewModels
{
    public partial class LogViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string log1;
        [ObservableProperty]
        private string pass = "*";
        [ObservableProperty]
        private bool isCheck;


        private MainWindowViewModel mainVm;


        public LogViewModel(MainWindowViewModel mvm)
        {
            mainVm = mvm;
        }
        partial void OnIsCheckChanged(bool value)
        {
            if (value == true)
            {
                Pass = "";
            }
            else
            {
                Pass = "*";
            }
        }
        
        [RelayCommand]
        private void Enter()
        {
            if (!System.IO.File.Exists("logins.txt")) return;

            string[] savedPasswords = System.IO.File.ReadAllLines("logins.txt");
            foreach (var saved in savedPasswords)
            {
                if (saved == Log1)
                {
                    mainVm.ToHome();
                }
                    
            }
            
            
        }
        [RelayCommand]
        private void Regs()
        {
            mainVm.ToReg();
        }
    }
}
