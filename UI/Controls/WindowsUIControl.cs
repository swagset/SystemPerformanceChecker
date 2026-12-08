using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemPerformanceChecker.Core.Abstractions;
using SystemPerformanceChecker.Models;

namespace SystemPerformanceChecker.UI.Controls
{
    public sealed class WindowsUIControl : IUIControl
    {
        private TargetChecker _targetChecker;
        public TargetChecker CurrentChecker => _targetChecker;

        private ISystemCategory _systemCategory;

        public WindowsUIControl(ISystemCategory systemCategory)
        {
            _targetChecker = new TargetChecker("PhysicalDisk", "% Disk Time", "_Total", "IO Data Bytes/sec",  1000, "All disks");

            _systemCategory = systemCategory;

        }

        private char ButtonWaiter(ReadOnlySpan<char> targetKeys, bool interceptValue = true)
        {
            while (true)
            {
                char currentKeyChar = char.ToLowerInvariant(Console.ReadKey(interceptValue).KeyChar);

                if (targetKeys.Contains(currentKeyChar))
                {
                    return currentKeyChar;

                }

            }

        }

        public MenuState MainMenuView()
        {
            Console.WriteLine($"""
                Windows Performance Monitor - Main

                Current monitoring: {_targetChecker.DisplayName}
                Current interval: {_targetChecker.Interval / 1000f}s

                Press 1 to start monitoring
                Press 2 to change monitoring settings
                Press Q to exit

                """);

            return ButtonWaiter("12q") switch
            {
                '1' => MenuState.StartMonitoring,
                '2' => MenuState.SettingsMenu,
                'q' => MenuState.Exit,
                var x => throw new InvalidOperationException($"Invalid return from {nameof(ButtonWaiter)}. Value: {x}")

            };


        }

        public MenuState SettingsMenuView()
        {
            static MenuState ChangeToAllDisks(ref TargetChecker targetChecker)
            {
                if (!targetChecker.DisplayName.Equals("All disks"))
                {
                    targetChecker = new TargetChecker("PhysicalDisk", "% Disk Time", "_Total", "IO Data Bytes/sec", targetChecker.Interval, "All disks");

                }

                return MenuState.SettingsMenu;

            }

            static MenuState ChangeToRAM(ref TargetChecker targetChecker)
            {
                if (!targetChecker.DisplayName.Equals("RAM"))
                {
                    targetChecker = new TargetChecker("Memory", "Available MBytes", "", "Working Set - Private", targetChecker.Interval, "RAM");

                }

                return MenuState.SettingsMenu;


            }

            static MenuState ChangeInterval(ref TargetChecker targetChecker)
            {
                int newInterval;
                Console.Write($"Enter new monitoring interval in ms (1000 = 1s, min 100): ");

                while (!int.TryParse(Console.ReadLine(), out newInterval) || newInterval < 100) Console.Write("\nInvalid value. Enter a number >= 100: ");

                targetChecker = targetChecker with { Interval = newInterval };
                return MenuState.SettingsMenu;

            }

            Console.WriteLine($"""
                Windows Performance Monitor - Settings
                
                Current monitoring: {_targetChecker.DisplayName}
                Current interval: {_targetChecker.Interval / 1000f}s

                Press 1 to monitor all disks
                Press 2 to select a physical disk...
                Press 3 to select a local drive...
                Press 4 to monitor RAM
                Press 5 to change interval
                Press Q to return


                """);

            return ButtonWaiter("12345q") switch
            {
                '1' => ChangeToAllDisks(ref _targetChecker),
                '2' => MenuState.PhysicalDisksMenu,
                '3' => MenuState.LogicalDisksMenu,
                '4' => ChangeToRAM(ref _targetChecker),
                '5' => ChangeInterval(ref _targetChecker),
                'q' => MenuState.MainMenu,
                var x => throw new InvalidOperationException($"Invalid return from {nameof(ButtonWaiter)}. Value: {x}")

            };


        }


        public MenuState DisksMenuView(string categoryName)
        {
            Console.WriteLine("Loading...");
            string[] instanceNames = _systemCategory.GetInstanceNames(categoryName);
            Dictionary<char, string> keyList = [];
            string displayName = categoryName.Replace("Disk", string.Empty);

            for (int i = 1; i <= instanceNames.Length && i < 10; i++) keyList.Add((char)('0'+i), instanceNames[i - 1]);

            Console.Clear();
            Console.WriteLine($"""
                Windows Performance Monitor - {displayName} Disks Menu

                Available Disks: {string.Join(", ", instanceNames)}
                
                """);

            foreach (var (key, disk) in keyList) Console.WriteLine($"Press {key} to select Disk {disk}");
            Console.WriteLine($"Press Q to return");
            keyList.Add('q', "Return");

            char pressedKey = ButtonWaiter(keyList.Keys.ToArray());

            if (pressedKey == 'q') return MenuState.SettingsMenu;

            _targetChecker = new TargetChecker(categoryName, "% Disk Time", keyList[pressedKey], "IO Data Bytes/sec", _targetChecker.Interval, $"Custom {displayName} disk: {keyList[pressedKey]}");

            return MenuState.SettingsMenu;

        }

    }
}
