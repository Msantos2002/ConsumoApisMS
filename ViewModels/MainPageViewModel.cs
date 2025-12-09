using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ConsumoApisMS.Services;

namespace ConsumoApisMS.ViewModels
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        private readonly Api1Service _api1Service;
        private readonly Api2Service _api2Service;

        public MainPageViewModel(Api1Service api1Service, Api2Service api2Service)
        {
            _api1Service = api1Service;
            _api2Service = api2Service;

            CargarApi1Command = new Command(async () => await CargarApi1Async());
            CargarApi2Command = new Command(async () => await CargarApi2Async());
        }

        public ICommand CargarApi1Command { get; }
        public ICommand CargarApi2Command { get; }

        private string _textoApi1;
        public string TextoApi1
        {
            get => _textoApi1;
            set { _textoApi1 = value; OnPropertyChanged(); }
        }

        private string _textoApi2;
        public string TextoApi2
        {
            get => _textoApi2;
            set { _textoApi2 = value; OnPropertyChanged(); }
        }

        private bool _estaCargando;
        public bool EstaCargando
        {
            get => _estaCargando;
            set { _estaCargando = value; OnPropertyChanged(); }
        }

        private string _pokemonId = "bulbasaur";
        public string PokemonId
        {
            get => _pokemonId;
            set { _pokemonId = value; OnPropertyChanged(); }
        }

        private async Task CargarApi1Async()
        {
            try
            {
                EstaCargando = true;
                TextoApi1 = await _api1Service.ObtenerDatosAsync();
            }
            catch (Exception ex)
            {
                TextoApi1 = ex.Message;
            }
            finally
            {
                EstaCargando = false;
            }
        }

        private async Task CargarApi2Async()
        {
            try
            {
                EstaCargando = true;
                var id = string.IsNullOrWhiteSpace(PokemonId) ? "bulbasaur" : PokemonId.Trim();
                TextoApi2 = await _api2Service.ObtenerDatosAsync(id);
            }
            catch (Exception ex)
            {
                TextoApi2 = ex.Message;
            }
            finally
            {
                EstaCargando = false;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
