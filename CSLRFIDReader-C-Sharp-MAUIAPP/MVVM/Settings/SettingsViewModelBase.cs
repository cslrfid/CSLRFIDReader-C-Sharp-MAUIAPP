using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CSLHandheldReader_C_Sharp_MAUIAPP.Services;

namespace CSLHandheldReader_C_Sharp_MAUIAPP.Maui.ViewModels
{
    /// <summary>
    /// Shared base for every Settings page view model.
    ///
    /// Notes:
    /// - <see cref="GlobalVariable._config"/> is null until a reader is connected and
    ///   RFState.INITIALIZATION_COMPLETE has been raised. It is also *replaced* wholesale by
    ///   CONFIG.Load(), therefore the configuration must never be cached in a field: always
    ///   read it through <see cref="Config"/>.
    /// - All reader interaction goes through GlobalVariable._reader, the single shared reader
    ///   instance used by the whole application.
    /// </summary>
    public abstract partial class SettingsViewModelBase : ObservableObject
    {
        protected readonly IMauiDialogService Dialog;

        /// <summary>True when a reader is connected and the configuration is available.</summary>
        [ObservableProperty]
        public partial bool IsReaderConnected { get; set; }

        protected SettingsViewModelBase(IMauiDialogService dialog)
        {
            Dialog = dialog;
        }

        /// <summary>The live configuration, or null when no reader is connected.</summary>
        protected CONFIG? Config => GlobalVariable._config;

        /// <summary>True when the reader is connected and its configuration has been loaded.</summary>
        protected bool HasConfig => GlobalVariable._config != null;

        /// <summary>
        /// Verifies that a reader with a loaded configuration is available.
        /// Shows a message and returns false when it is not.
        /// </summary>
        protected async Task<bool> RequireConfigAsync(string action = "apply these settings")
        {
            if (HasConfig)
                return true;

            await Dialog.ShowAlertAsync(
                $"Please connect to a reader before you try to {action}.",
                "Reader Not Connected",
                "OK");

            return false;
        }

        /// <summary>
        /// Refreshes <see cref="IsReaderConnected"/>. Call it whenever the page appears.
        /// </summary>
        public virtual void OnAppearing()
        {
            IsReaderConnected = HasConfig;
        }

        /// <summary>
        /// Called when the page disappears.
        /// </summary>
        public virtual void OnDisappearing()
        {
        }

        /// <summary>
        /// Parses an unsigned integer entry, restoring <paramref name="fallback"/> and showing
        /// <paramref name="errorMessage"/> when the text is not a valid number.
        /// </summary>
        protected static bool TryParseUInt(string? text, uint min, uint max, out uint value, out string errorMessage)
        {
            value = 0;
            errorMessage = "Value not valid!!!";

            if (!uint.TryParse(text, out value))
                return false;

            if (value < min || value > max)
            {
                errorMessage = $"Value must be between {min} and {max}!";
                value = 0;
                return false;
            }

            return true;
        }
    }
}
