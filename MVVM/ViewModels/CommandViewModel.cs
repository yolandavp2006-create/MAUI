using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MVVM.ViewModels {
    internal class CommandViewModel {
        public ICommand ClickCommand { get; }
        public ICommand ClickCommand1 { get; }

        public CommandViewModel() {
            ClickCommand = new Command(() => {
                Application.Current.MainPage.DisplayAlertAsync("Title", "mensaje", "OK");
            });

            ClickCommand1 = new Command((s) => {
                Application.Current.MainPage.DisplayAlertAsync("Title", s.ToString(), "OK");
            });
        }
    }
}
