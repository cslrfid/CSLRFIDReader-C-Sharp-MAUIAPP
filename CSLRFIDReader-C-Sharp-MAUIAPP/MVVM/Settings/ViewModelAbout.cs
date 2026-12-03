using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CSLHandheldReader_C_Sharp_MAUIAPP.Services;
using Microsoft.Maui.ApplicationModel;

namespace CSLHandheldReader_C_Sharp_MAUIAPP.Maui.ViewModels
{
    public partial class ViewModelAbout : SettingsViewModelBase
    {
        private const string PrivacyPolicyUrl = "https://www.convergence.com.hk/apps-privacy-policy/";

        [ObservableProperty]
        public partial string ModelText { get; set; } = "Model";

        [ObservableProperty]
        public partial string AppVersionText { get; set; } = "Application Version";

        [ObservableProperty]
        public partial string LibVersionText { get; set; } = "Library Version";

        [ObservableProperty]
        public partial string BtFwVersionText { get; set; } = "Bluetooth Firmware Version";

        [ObservableProperty]
        public partial string RfidFwVersionText { get; set; } = "RFID Firmware Version";

        [ObservableProperty]
        public partial string SiliconlabFwVersionText { get; set; } = "SiliconLab IC Firmware Version";

        [ObservableProperty]
        public partial string SerialNumberText { get; set; } = "Reader Serial Number";

        [ObservableProperty]
        public partial string PcbSerialNumberText { get; set; } = "PCB Serial Number";

        public ViewModelAbout(IMauiDialogService dialog) : base(dialog)
        {
        }

        public override void OnAppearing()
        {
            base.OnAppearing();
            Load();
        }

        /// <summary>
        /// Reads the reader version information. Every call is guarded because the reader
        /// may not be connected (or the module may not exist) when the page is opened.
        /// </summary>
        public void Load()
        {
            var reader = GlobalVariable._reader;

            ModelText = "Model " + Safe(() => reader.rfid.GetFullModelName(), "Unknown");
            AppVersionText = "Application Version " + Tools.GetAppVersion();
            LibVersionText = "Library Version " + Safe(() => reader.GetVersion().ToString(), "Unknown");
            BtFwVersionText = "Bluetooth Firmware Version " + Safe(() => Version2String(reader.bluetoothIC.GetFirmwareVersion()), "Unknown");
            RfidFwVersionText = "RFID Firmware Version " + Safe(() => reader.rfid.GetFirmwareVersionString(), "Unknown");

            SiliconlabFwVersionText = Safe(() =>
            {
                var prefix = reader.rfid.GetModelName() == "CS710S" ? "ATMEL IC Firmware Version " : "SiliconLab IC Firmware Version ";
                return prefix + Version2String(reader.siliconlabIC.GetFirmwareVersion());
            }, "Unknown");

            SerialNumberText = "Reader Serial Number " + Safe(() => reader.siliconlabIC.GetSerialNumberSync(), "Unknown");
            PcbSerialNumberText = "PCB Serial Number " + Safe(() => reader.rfid.GetPCBAssemblyCode(), "Unknown");
        }

        [RelayCommand]
        private async Task OpenPrivacyPolicyAsync()
        {
            try
            {
                await Launcher.OpenAsync(new Uri(PrivacyPolicyUrl));
            }
            catch (Exception)
            {
                await Dialog.ShowAlertAsync("Could not open privacy policy in browser", "Error", "OK");
            }
        }

        private static string Version2String(uint ver)
        {
            return string.Format("{0}.{1}.{2}", (ver >> 16) & 0xff, (ver >> 8) & 0xff, ver & 0xff);
        }

        private static string Safe(Func<string> getter, string fallback)
        {
            try
            {
                var value = getter();
                return string.IsNullOrEmpty(value) ? fallback : value;
            }
            catch (Exception)
            {
                return fallback;
            }
        }
    }
}
