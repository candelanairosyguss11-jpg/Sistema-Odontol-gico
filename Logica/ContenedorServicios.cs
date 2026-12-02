using Sistema_Odontológico;

namespace Sistema_Odontológico;
public class ContenedorServicios
{
    public ServicioUsuarios Usuarios { get; }
    public ServicioPacientes Pacientes { get; }
    public ServicioTratamientos Tratamientos { get; }
    public ServicioTurnos Turnos { get; }
    public ServicioHistorias Historias { get; }
    public ServicioObraSocial ObrasSociales { get; }
    

    public ContenedorServicios()
    {
        var repoPacientes = new RepositorioJson<Paciente>("pacientes.json");

        Usuarios = new ServicioUsuarios(
            new RepositorioJson<Odontologo>("odontologos.json"),
            new RepositorioJson<Secretario>("secretarios.json"),
            repoPacientes);

        Pacientes = new ServicioPacientes(repoPacientes, Usuarios);
        Tratamientos = new ServicioTratamientos(new RepositorioJson<Tratamiento>("tratamientos.json"));
        Turnos = new ServicioTurnos(new RepositorioJson<Turno>("turnos.json"), Pacientes, Tratamientos);
        Historias = new ServicioHistorias(new RepositorioJson<HistoriaClinica>("historias.json"), Pacientes, Tratamientos);
        ObrasSociales = new ServicioObraSocial(new RepositorioJson<ObraSocial>("obrassociales.json"));
    }
}