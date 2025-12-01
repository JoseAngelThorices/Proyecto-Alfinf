using System;
using Microsoft.Maui.Controls;

namespace AlfinfData.Views
{
    public partial class MenuPage : ContentPage
    {
        public MenuPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Animación de entrada desde la izquierda
            await MenuPanel.TranslateTo(0, 0, 250, Easing.CubicOut);
        }

        private async void OnBackgroundTapped(object sender, EventArgs e)
        {
            // Animación de salida hacia la izquierda
            await MenuPanel.TranslateTo(-300, 0, 200, Easing.CubicIn);
            await Shell.Current.GoToAsync("..");
        }
    }
}
