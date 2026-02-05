using Avalonia.Controls;
using SukiUI.Controls;
using System;
namespace tamik.Views
{
    public partial class MainWindow : SukiWindow
    {
        public void proverka()
        {
            try
            {
                int ttt;
                ttt = Convert.ToInt32(System.IO.File.ReadAllText("qwerty1.txt"));
            }
            catch 
            {
                System.IO.File.WriteAllText("qwerty1.txt", "0");
            }
            try
            {
                int ttt;
                ttt = Convert.ToInt32(System.IO.File.ReadAllText("qwerty2.txt"));
            }
            catch 
            {
                System.IO.File.WriteAllText("qwerty2.txt", "1");
            }
            try
            {
                int ttt;
                ttt = Convert.ToInt32(System.IO.File.ReadAllText("price2x.txt"));
            }
            catch 
            {
                System.IO.File.WriteAllText("price2x.txt", "1500");
            }
            try
            {
                int ttt;
                ttt = Convert.ToInt32(System.IO.File.ReadAllText("one.txt"));
            }
            catch 
            {
                System.IO.File.WriteAllText("one.txt", "0");
            }
        }
        
        public MainWindow()
        {
            InitializeComponent();
            proverka();
        }
    }
}