using System.Threading.Tasks;

namespace MauiSqliteDemo19795333
{

    public partial class MainPage : ContentPage
    {
        private readonly LocalDbService _dbService;
        private int _editClientesId;
      

        public MainPage(LocalDbService dbService)
        {
            InitializeComponent();
            _dbService = dbService;
            Task.Run(async()=> listView.ItemsSource = await _dbService.GetClientesAsync());
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {

        }

        private async void SaveButton_Clicked(object sender, EventArgs e)
        {
            if (_editClientesId == 0)
            {

                await _dbService.Create(new Clientes
                {
                    NombreCliente = nombreEntryField.Text,
                    Email=emailEntryField.Text,
                    Movil=movilEntryField.Text
                });
                _editClientesId = 0;

            }

             nombreEntryField.Text  = string.Empty;
             emailEntryField.Text= string.Empty;
            movilEntryField.Text = string.Empty;

            listView.ItemsSource = await _dbService.GetClientesAsync();
        }

        private async void listView_ItemTapped(object sender, ItemTappedEventArgs e)
        {
            var clientes = (Clientes)e.Item;
            var action = await DisplayActionSheet("Action", "CANCEL", null, "Edit", "DELETE");

            switch (action)
            {
                case "Edit":
                    _editClientesId = clientes.Id;
                    nombreEntryField.Text = clientes.NombreCliente;
                    emailEntryField.Text = clientes.Email;
                    movilEntryField.Text = clientes.Movil;

                    break;

                case "Delete":
                    await _dbService.Delete(clientes);
                    listView.ItemsSource = await _dbService.GetClientesAsync();
                    break;

            }
        }
    }

}
