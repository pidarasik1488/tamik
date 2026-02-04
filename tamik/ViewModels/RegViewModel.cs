using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;

namespace tamik.ViewModels
{
    public partial class RegViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string log1;
        [ObservableProperty]
        private string pass = "*";
        [ObservableProperty]
        private bool isCheck;



        private MainWindowViewModel mainVm;

        

        public RegViewModel(MainWindowViewModel mvm)
        {
            mainVm = mvm;
            
            
        }
        partial void OnIsCheckChanged(bool value)
        {
            Pass = value ? "" : "*";
        }

        [RelayCommand]
        private void Enter()
        {
            if (string.IsNullOrWhiteSpace(Log1))
                return;
            if (System.IO.File.Exists("logins.txt"))
            {
                var existingPasswords = System.IO.File.ReadAllLines("logins.txt");
                if (existingPasswords.Contains(Log1))
                {
                    
                    return;
                }
            }
            System.IO.File.AppendAllLines("logins.txt", new[] { Log1 });
            mainVm.ToLog();
        }
        [RelayCommand]
        private void Regs()
        {
            mainVm.ToLog();
        }
    }
}
