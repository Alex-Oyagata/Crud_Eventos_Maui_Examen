using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Crud_Eventos_Maui_Prueba.Models;
using Crud_Eventos_Maui_Prueba.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Crud_Eventos_Maui_Prueba.ViewModels
{
    public partial class EventosViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private ObservableCollection<Evento> _eventos;

        [ObservableProperty]
        private Evento _eventoActual;

        [ObservableProperty]
        private string _searchId;

        public EventosViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Eventos = new ObservableCollection<Evento>();
            EventoActual = new Evento { Fecha = DateTime.Now };
        }

        [RelayCommand]
        public async Task CargarEventos()
        {
            var eventos = await _databaseService.GetEventosAsync();
            Eventos.Clear();
            foreach (var evento in eventos)
            {
                Eventos.Add(evento);
            }
        }

        [RelayCommand]
        public async Task GuardarEvento()
        {
            if (string.IsNullOrWhiteSpace(EventoActual.Titulo))
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "El título es obligatorio", "OK");
                }
                return;
            }

            bool esNuevo = EventoActual.Id == 0;
            await _databaseService.SaveEventoAsync(EventoActual);
            
            if (Application.Current?.MainPage != null)
            {
                string mensaje = esNuevo ? "Evento guardado con éxito" : "Evento editado con éxito";
                await Application.Current.MainPage.DisplayAlert("Éxito", mensaje, "OK");
            }

            // Refrescar lista y resetear form
            await CargarEventos();
            EventoActual = new Evento { Fecha = DateTime.Now };
        }

        [RelayCommand]
        public async Task EliminarEvento(Evento evento)
        {
            if (evento == null) return;

            if (Application.Current?.MainPage != null)
            {
                bool confirmar = await Application.Current.MainPage.DisplayAlert("Confirmar", $"¿Desea eliminar '{evento.Titulo}'?", "Sí", "No");
                if (confirmar)
                {
                    await _databaseService.DeleteEventoAsync(evento);
                    await Application.Current.MainPage.DisplayAlert("Éxito", "Evento eliminado con éxito", "OK");
                    await CargarEventos();
                }
            }
        }

        [RelayCommand]
        public void SeleccionarEvento(Evento evento)
        {
            if (evento == null) return;

            // Clonar evento para editar
            EventoActual = new Evento
            {
                Id = evento.Id,
                Titulo = evento.Titulo,
                Descripcion = evento.Descripcion,
                Fecha = evento.Fecha,
                Ubicacion = evento.Ubicacion
            };
        }

        [RelayCommand]
        public void NuevoEvento()
        {
            EventoActual = new Evento { Fecha = DateTime.Now };
        }

        [RelayCommand]
        public async Task BuscarEvento()
        {
            if (string.IsNullOrWhiteSpace(SearchId) || !int.TryParse(SearchId, out int id))
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("Aviso", "Ingrese un ID válido para buscar", "OK");
                }
                return;
            }

            var eventos = await _databaseService.GetEventosAsync();
            var evento = eventos.FirstOrDefault(e => e.Id == id);
            
            Eventos.Clear();
            if (evento != null)
            {
                Eventos.Add(evento);
            }
            else
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("Aviso", "No se encontró el evento con el ID especificado", "OK");
                }
            }
        }
    }
}
