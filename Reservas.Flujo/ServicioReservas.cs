
using Reservas.Abstracciones;

namespace Reservas.Flujo;

public class ServicioReservas : IServicioReservas
{
    private readonly IRepositorioReservas _reservas;
    private readonly IRepositorioSalas _salas;

    public ServicioReservas(
        IRepositorioReservas reservas,
        IRepositorioSalas salas)
    {
        _reservas = reservas;
        _salas = salas;
    }

    public IReadOnlyList<Sala> ListarSalas() =>
        _salas.ObtenerTodas();

    public Reserva Obtener(int id) =>
        _reservas.ObtenerPorId(id)
        ?? throw new NoEncontradoException("Reserva", id);

    public Reserva Crear(NuevaReservaDto datos, string usuarioCorreo)
    {
        var ahora = DateTime.Now;

        if (datos.Inicio < ahora)
            throw new ReglaNegocioException(
                "La fecha de inicio no puede estar en el pasado.");

        if (datos.Inicio > ahora.AddYears(1))
            throw new ReglaNegocioException(
                "No se permiten reservas con más de un año de anticipación.");

        if (datos.Fin > ahora.AddYears(1))
            throw new ReglaNegocioException(
                "La fecha de finalización no puede superar un año de anticipación.");

        if (datos.Fin <= datos.Inicio)
            throw new ReglaNegocioException(
                "La fecha de finalización debe ser posterior al inicio.");

        if (string.IsNullOrWhiteSpace(usuarioCorreo))
            throw new ReglaNegocioException(
                "No se pudo identificar al usuario.");

        if (string.IsNullOrWhiteSpace(datos.Motivo) ||
            datos.Motivo.Trim().Length < 3 ||
            datos.Motivo.Trim().Length > 200)
        {
            throw new ReglaNegocioException(
                "El motivo debe tener entre 3 y 200 caracteres.");
        }

        var sala = _salas.ObtenerPorId(datos.SalaId)
            ?? throw new NoEncontradoException("Sala", datos.SalaId);

        if (!sala.Activa)
            throw new ReglaNegocioException(
                "No se puede reservar una sala inactiva.");

        var traslape = _reservas.ObtenerTodas().Any(r =>
            r.SalaId == datos.SalaId &&
            r.Estado == EstadoReserva.Confirmada &&
            datos.Inicio < r.Fin &&
            datos.Fin > r.Inicio);

        if (traslape)
            throw new ReglaNegocioException(
                "La sala ya está reservada en ese horario.");

        var reserva = new Reserva
        {
            SalaId = datos.SalaId,
            UsuarioCorreo = usuarioCorreo,
            Inicio = datos.Inicio,
            Fin = datos.Fin,
            Motivo = datos.Motivo.Trim(),
            Estado = EstadoReserva.Confirmada
        };

        _reservas.Agregar(reserva);

        return reserva;
    }

    public void Cancelar(int id)
    {
        var reserva = Obtener(id);
        reserva.Estado = EstadoReserva.Cancelada;
        _reservas.Actualizar(reserva);
    }

    public IReadOnlyList<Reserva> MisReservas(string correo) =>
        _reservas.ObtenerPorUsuario(correo)
            .OrderBy(r => r.Inicio)
            .ToList();

    public IReadOnlyList<Reserva> Todas() =>
        _reservas.ObtenerTodas()
            .OrderBy(r => r.Inicio)
            .ToList();
}
