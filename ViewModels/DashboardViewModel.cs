using CommunityToolkit.Mvvm.ComponentModel;
using NanoGuardian.App.Models;

namespace NanoGuardian.App.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    // La etiqueta [ObservableProperty] hace magia: avisa a la pantalla automáticamente si el dato cambia
    [ObservableProperty]
    private Alerta alertaActual;

    public DashboardViewModel()
    {
        // Datos simulados por hoy
        AlertaActual = new Alerta 
        { 
            Paciente = "Juan Hernandez", 
            FuerzaImpactoG = 4, 
            Estado = "Monitoreando..." 
        };
    }
}
