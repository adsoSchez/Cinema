using System;
using System.Collections.Generic;

namespace Cinema.Models;

public partial class Reservas
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public int PeliculaId { get; set; }

    public DateTime? FechaReserva { get; set; }

    public int CantidadBoletos { get; set; }

    public virtual Peliculas? Pelicula { get; set; } = null!;

    public virtual Usuarios? Usuario { get; set; } = null!;
}
