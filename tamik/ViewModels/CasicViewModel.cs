using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace tamik.ViewModels
{
    public partial class CasicViewModel : ViewModelBase
    {
        private MainWindowViewModel mainVm;
        private HomeViewModel hm;

 

        [ObservableProperty] private int x1 = 0;
        [ObservableProperty] private int x2 = 0;
        [ObservableProperty] private int x3 = 0;
        [ObservableProperty] private string mon = "";
        [ObservableProperty] private string wl = "";
        [ObservableProperty] private bool visible = false;
        int value = Convert.ToInt32(System.IO.File.ReadAllText("qwerty1.txt"));
        bool pr = false;
        public CasicViewModel(MainWindowViewModel mvm, HomeViewModel homeVm)
        {
            mainVm = mvm;
            hm = homeVm;
            
        }
        [RelayCommand]
        private void Back()
        {
            mainVm.ToHome();
        }
        [RelayCommand]
        private void Close()
        {
            Visible = false;
        }
        [RelayCommand]
        private async Task Cpin()
        {
            Random rnd = new Random();
            await Task.Delay(100);
            await prov();
            int x = Convert.ToInt32(Mon);
            int y = x;
            if (pr == true)
            {
                if (value > y)
                {
                    value -= y;
                    hm.Cls = value;
                    await System.IO.File.WriteAllTextAsync("qwerty1.txt", $"{hm.Cls}");
                    value = Convert.ToInt32(System.IO.File.ReadAllText("qwerty1.txt"));
                    await r1();
                    await r2();
                    await r3();

                    if (X1 == X2 && X2 == X3)
                    {
                        y *= rnd.Next(1 ,13);
                        value += y;
                        hm.Cls = value;
                        await System.IO.File.WriteAllTextAsync("qwerty1.txt", $"{hm.Cls}");
                        value = Convert.ToInt32(System.IO.File.ReadAllText("qwerty1.txt"));
                        Wl = "YOU WIN!!!";
                        Visible = true;

                    }
                    else if(X1 == X2 || X2 == X3)
                    {
                        y *= rnd.Next(1, 4);
                        value += y;
                        hm.Cls = value;
                        await System.IO.File.WriteAllTextAsync("qwerty1.txt", $"{hm.Cls}");
                        value = Convert.ToInt32(System.IO.File.ReadAllText("qwerty1.txt"));
                        Wl = "YOU NORM!!!";
                        Visible = true;
                    }
                    else
                    {


                        value = Convert.ToInt32(System.IO.File.ReadAllText("qwerty1.txt"));
                        Wl = "YOU LOSE!!!";
                        Visible = true;
                    }
                }
                
            }

        }
        public async Task prov()
        {
            
            try
            {
                int x = Convert.ToInt32(Mon);

                pr = true;
            }
            catch
            {
                pr = false;
                return;
            }
        }
        public async Task r1()
        {
            Random rnd = new Random();
            for (int i = 0; i < 21; i++)
            {
                X1 = rnd.Next(1, 11);
                await Task.Delay(50);
            }
        }
        public async Task r2()
        {
            Random rnd = new Random();
            for (int i = 0; i < 21; i++)
            {
                X2 = rnd.Next(1, 11);
                await Task.Delay(50);
            }
        }
        public async Task r3()
        {
            Random rnd = new Random();
            for (int i = 0; i < 21; i++)
            {
                X3 = rnd.Next(1, 11);
                await Task.Delay(50);
            }
        }
    }
}
