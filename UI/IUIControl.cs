using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemPerformanceChecker.Models;

namespace SystemPerformanceChecker.UI
{
    public interface IUIControl
    {
        MenuState MainMenuView();
        MenuState SettingsMenuView();
        MenuState DisksMenuView(string categoryType);

        TargetChecker CurrentChecker { get; }

    }
}
