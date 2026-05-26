using Microsoft.Extensions.DependencyInjection;
using S5dchinchin.Repositorios;

namespace S5dchinchin
{
    public partial class App : Application

    {
        public static PersonRepository PersonRepo { get; private set; } = null!;
        public App(PersonRepository repo)
        {
            InitializeComponent();
            PersonRepo = repo;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Views.vPersona());
        }
    }
}
