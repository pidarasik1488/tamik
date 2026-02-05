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
        [ObservableProperty] private int price2x;
        [ObservableProperty] private string x2price;


        public ShopViewModel(MainWindowViewModel mvm, HomeViewModel homeVm)
        {
            mainVm = mvm;
            hm = homeVm;
            Price2x = int.Parse(System.IO.File.ReadAllText("price2x.txt"));
            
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
