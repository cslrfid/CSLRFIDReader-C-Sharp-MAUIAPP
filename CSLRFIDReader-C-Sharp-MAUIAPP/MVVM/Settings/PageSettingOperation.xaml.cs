using System;
using CSLHandheldReader_C_Sharp_MAUIAPP.Maui.ViewModels;
using CSLHandheldReader_C_Sharp_MAUIAPP.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CSLHandheldReader_C_Sharp_MAUIAPP.Maui.Views
{
    public partial class PageSettingOperation : ContentPage
    {
        private readonly ViewModelSettingOperation _viewModel;

        public PageSettingOperation()
        {
            InitializeComponent();

            var dialogService = Handler?.MauiContext?.Services.GetService<IMauiDialogService>() ?? new MauiDialogService();

            _viewModel = new ViewModelSettingOperation(dialogService);
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _viewModel.OnAppearing();
        }

        protected override void OnDisappearing()
        {
            _viewModel.OnDisappearing();
            base.OnDisappearing();
        }

        #region Entry validation forwarding

        private async void OnPowerUnfocused(object sender, EventArgs e)
        {
            await _viewModel.ValidatePowerAsync();
        }

        private async void OnInventoryDurationUnfocused(object sender, EventArgs e)
        {
            await _viewModel.ValidateInventoryDurationAsync();
        }

        private async void OnCompactInventoryDelayUnfocused(object sender, EventArgs e)
        {
            await _viewModel.ValidateCompactInventoryDelayAsync();
        }

        private async void OnIntraPacketDelayUnfocused(object sender, EventArgs e)
        {
            await _viewModel.ValidateIntraPacketDelayAsync();
        }

        private async void OnDuplicateEliminationRollingWindowUnfocused(object sender, EventArgs e)
        {
            await _viewModel.ValidateDuplicateEliminationRollingWindowAsync();
        }

        private async void OnTagPopulationUnfocused(object sender, EventArgs e)
        {
            await _viewModel.ValidateTagPopulationAsync();
        }

        private async void OnQOverrideCompleted(object sender, EventArgs e)
        {
            await _viewModel.ValidateQOverrideAsync();
        }

        #endregion
    }
}
