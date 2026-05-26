using S5dchinchin.Modelos;


namespace S5dchinchin.Views;

public partial class vPersona : ContentPage
{
    private int _personaId;

	public vPersona()
	{
		InitializeComponent();
        LoadPeople();
	}

    private void btnAgregar_Clicked(object? sender, EventArgs e)
    {
        lblStatus.Text = "";

        App.PersonRepo.AddNewPerson(txtName.Text);

        lblStatus.Text = App.PersonRepo.Status;

        txtName.Text = "";
        ClearSelection();
        LoadPeople();
    }

    private void btnActualizar_Clicked(object? sender, EventArgs e)
    {
        lblStatus.Text = "";

        App.PersonRepo.UpdatePerson(_personaId, txtName.Text);

        lblStatus.Text = App.PersonRepo.Status;

        txtName.Text = "";
        ClearSelection();
        LoadPeople();
    }

    private void btnEliminar_Clicked(object? sender, EventArgs e)
    {
        lblStatus.Text = "";

        App.PersonRepo.DeletePerson(_personaId);

        lblStatus.Text = App.PersonRepo.Status;

        txtName.Text = "";
        ClearSelection();
        LoadPeople();
    }

    private void btnLimpiar_Clicked(object? sender, EventArgs e)
    {
        txtName.Text = "";
        lblStatus.Text = "";
        ClearSelection();
    }

    private void btnListar_Clicked(object? sender, EventArgs e)
    {
        lblStatus.Text = "";

        List<Persona> people = LoadPeople();

        lblStatus.Text = $"Total registros: {people.Count}";
    }

    private void ListarPersonas_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Persona person)
            return;

        _personaId = person.Id;
        txtName.Text = person.Name;
        lblStatus.Text = $"Seleccionado Id: {person.Id}";
    }

    private List<Persona> LoadPeople()
    {
        List<Persona> people = App.PersonRepo.GetAllPerson();
        ListarPersonas.ItemsSource = null;
        ListarPersonas.ItemsSource = people;

        return people;
    }

    private void ClearSelection()
    {
        _personaId = 0;
        ListarPersonas.SelectedItem = null;
    }
}
