
using Microsoft.AspNetCore.Mvc;
using Reservas.Abstracciones;
using Reservas.Web.Models;

namespace Reservas.Web.Controllers;

public class ReservasController : Controller
{
    private readonly IServicioReservas _servicio;
    private readonly IRepositorioSalas _repoSalas;

    public ReservasController(
        IServicioReservas servicio,
        IRepositorioSalas repoSalas)
    {
        _servicio = servicio;
        _repoSalas = repoSalas;
    }

    public IActionResult Index()
    {
        return View(Mapear(
            _servicio.MisReservas(User.Identity!.Name!)));
    }

    [HttpGet]
    public IActionResult Crear(int? salaId)
    {
        ViewBag.Salas = _servicio.ListarSalas()
            .Where(s => s.Activa)
            .ToList();

        var inicio = DateTime.Now.AddDays(1).Date.AddHours(9);

        return View(new NuevaReservaVm
        {
            SalaId = salaId ?? 0,
            Inicio = inicio,
            Fin = inicio.AddHours(1)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(NuevaReservaVm modelo)
    {
        ViewBag.Salas = _servicio.ListarSalas()
            .Where(s => s.Activa)
            .ToList();

        if (!ModelState.IsValid)
            return View(modelo);

        try
        {
            var dto = new NuevaReservaDto(
                modelo.SalaId,
                modelo.Inicio!.Value,
                modelo.Fin!.Value,
                modelo.Motivo
            );

            _servicio.Crear(dto, User.Identity!.Name!);

            TempData["Exito"] = "Reserva creada.";

            return RedirectToAction(nameof(Index));
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(modelo);
        }
        catch (NoEncontradoException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(modelo);
        }
    }


    public IActionResult Detalle(int id)
    {
        var reserva = _servicio.Obtener(id);

        var esPropietario = string.Equals(
            reserva.UsuarioCorreo,
            User.Identity!.Name,
            StringComparison.OrdinalIgnoreCase
        );

        var esAdmin = User.IsInRole("Admin");

        if (!esPropietario && !esAdmin)
            return Forbid();

        return View(MapearUna(reserva));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancelar(int id)
    {
        _servicio.Cancelar(id);

        TempData["Exito"] = "Reserva cancelada.";

        return RedirectToAction(nameof(Index));
    }

    private ReservaVm MapearUna(Reserva r)
    {
        var sala = _repoSalas.ObtenerPorId(r.SalaId);

        return new ReservaVm
        {
            Id = r.Id,
            SalaNombre = sala?.Nombre ?? "Sala desconocida",
            UsuarioCorreo = r.UsuarioCorreo,
            Inicio = r.Inicio,
            Fin = r.Fin,
            Motivo = r.Motivo,
            Estado = r.Estado.ToString()
        };
    }

    private List<ReservaVm> Mapear(IEnumerable<Reserva> reservas)
    {
        return reservas.Select(MapearUna).ToList();
    }
}
