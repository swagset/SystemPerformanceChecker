using System;
using System.Diagnostics;
using System.Threading;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Runtime.Versioning;
using SystemPerformanceChecker.UI;
using SystemPerformanceChecker.Core.Abstractions;
using SystemPerformanceChecker.Models;
using SystemPerformanceChecker.UI.Controls;
using SystemPerformanceChecker.Core.Readers;
using SystemPerformanceChecker.Core;
using SystemPerformanceChecker.Core.Writers;
using SystemPerformanceChecker.Core.Catalogs;

namespace SystemPerformanceChecker
{
    internal class Program
    {
        async static Task Main(string[] args)
        {

            try
            {
                IUIControl ui = new WindowsUIControl(new WindowsSystemCategory());

                MenuState currentMenuState = MenuState.MainMenu;

                while (currentMenuState != MenuState.Exit)
                {
                    Console.Clear();
                    currentMenuState = currentMenuState switch
                    {
                        MenuState.MainMenu => ui.MainMenuView(),
                        MenuState.SettingsMenu => ui.SettingsMenuView(),
                        MenuState.PhysicalDisksMenu => ui.DisksMenuView("PhysicalDisk"),
                        MenuState.LogicalDisksMenu => ui.DisksMenuView("LogicalDisk"),
                        MenuState.StartMonitoring => await RunMonitoring(ui.CurrentChecker),
                        _ => ui.MainMenuView(),



                    };

                }

                async Task<MenuState> RunMonitoring(TargetChecker targetChecker)
                {
                    using CancellationTokenSource cts = new CancellationTokenSource();
                    CancellationToken ct = cts.Token;

                    ConsoleCancelEventHandler cancelHandler = (_, e) =>
                    {
                        e.Cancel = true;
                        cts.Cancel();

                    };
                    Console.CancelKeyPress += cancelHandler;

                    try
                    {
                        Console.WriteLine("""
                            Starting monitoring...
                            Press Q to exit

                            """);

                        using IPerformanceReader performanceReader = new WindowsPerformanceReader(targetChecker.CategoryName, targetChecker.CounterName, targetChecker.InstanceName, targetChecker.ProcessCounterName);
                        IReaderManager readerManager = new ReaderManager(performanceReader, targetChecker, targetChecker.Interval);

                        ConsoleWriter consoleWriter = new ConsoleWriter();
                        using FileWriter fileWriter = new FileWriter($"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}", 5);

                        readerManager.MetricReceived += consoleWriter.WriteToConsole;
                        readerManager.MetricReceived += fileWriter.WriteToFile;

                        Task monitoring = readerManager.StartMonitoringAsync(ct);

                        while(!ct.IsCancellationRequested && !monitoring.IsCompleted)
                        {
                            if (Console.KeyAvailable)
                            {
                                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                                if(keyInfo.Key == ConsoleKey.Q)
                                {
                                    cts.Cancel();
                                    break;

                                }

                            }

                            await Task.Delay(50);

                        }

                        await monitoring;

                        return MenuState.MainMenu;

                    }

                    catch(OperationCanceledException) when (ct.IsCancellationRequested)
                    {
                        return MenuState.MainMenu;

                    }

                    finally
                    {
                        Console.CancelKeyPress -= cancelHandler;

                    }


                }

            }

            catch (Exception err)
            {
                Console.WriteLine($"Error: {err.Message}");

            }

        }


    }

}
