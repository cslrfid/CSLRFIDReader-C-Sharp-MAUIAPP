using CSLHandheldReader_C_Sharp_MAUIAPP.Maui.ViewModels;
using CSLHandheldReader_C_Sharp_MAUIAPP.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CSLHandheldReader_C_Sharp_MAUIAPP.Maui.Views
{
    public partial class PageSettingPowerSequencing : ContentPage
    {
        private readonly ViewModelSettingPowerSequencing _viewModel;

        public PageSettingPowerSequencing()
        {
            InitializeComponent();

            var dialogService = Handler?.MauiContext?.Services.GetService<IMauiDialogService>() ?? new MauiDialogService();

            _viewModel = new ViewModelSettingPowerSequencing(dialogService);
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

        /// <summary>
        /// Forwards the entry focus loss to the view model, which validates the value.
        /// </summary>
        private async void OnNumberOfPowerUnfocused(object sender, EventArgs e)
        {
            await _viewModel.ApplyNumberOfPowerAsync();
        }
    }
}
