using Crud_Eventos_Maui_Prueba.ViewModels;
using Microsoft.Maui.Controls;

namespace Crud_Eventos_Maui_Prueba.Views
{
    public partial class EventosPage : ContentPage
    {
        private readonly EventosViewModel _viewModel;

        public EventosPage(EventosViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.CargarEventos();
        }
    }
}
