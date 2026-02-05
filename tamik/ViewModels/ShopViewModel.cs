using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace tamik.ViewModels
{
    public partial class ShopViewModel : ViewModelBase
    {
        
        private MainWindowViewModel mainVm;
        private HomeViewModel hm;
        public int one = int.Parse(System.IO.File.ReadAllText("one.txt"));
        [ObservableProperty] private int price2x = int.Parse(System.IO.File.ReadAllText("price2x.txt"));
        [ObservableProperty] private string x2price = $"2x - {System.IO.File.ReadAllText("price2x.txt")}";
        [ObservableProperty] private string onep = "click + 1 - 500";

        public ShopViewModel(MainWindowViewModel mvm, HomeViewModel homeVm)
        {
            mainVm = mvm;
            hm = homeVm;
            
            if (one >= 1)
            {
                Onep = "Buyed!";
            }
        }

        [RelayCommand]
        private void Onebuy()
        {
            if (one == 1)
            {
                return;
            }
            else if (hm.Cls >= 500)
            {
                hm.Cls -= 500;
                hm.Cy += 1;
                one = 1;
                System.IO.File.WriteAllText("qwerty1.txt", hm.Cls.ToString());
                System.IO.File.WriteAllText("qwerty2.txt", hm.Cy.ToString());
                System.IO.File.WriteAllText("one.txt", one.ToString());
                Onep = "Buyed!";
            }
        }
        [RelayCommand]
        private void Back()
        {
            mainVm.ToHome();
        }
        [RelayCommand]
        private void X2Buy()
        {
            if (System.IO.File.Exists("price2x.txt"))
            {
                Price2x = int.Parse(System.IO.File.ReadAllText("price2x.txt"));
            }
            if (hm.Cls >= Price2x)
            {
                hm.Cls -= Price2x; 
                hm.Cy *= 2;        

                Price2x *= 2;      

               
                X2price = $"2x - {Price2x}";

               
                System.IO.File.WriteAllText("price2x.txt", Price2x.ToString());
                System.IO.File.WriteAllText("qwerty1.txt", hm.Cls.ToString()); 
                System.IO.File.WriteAllText("qwerty2.txt", hm.Cy.ToString()); 
            }
        }
    }
}
