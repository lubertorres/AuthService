using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Models;

[Table("usuario", Schema = "auth")]
[Index("Email", Name = "UQ__usuario__AB6E6164B8D2827E", IsUnique = true)]
public partial class Usuario
{
    [Key]
    [Column("usuarioID")]
    public int UsuarioId { get; set; }

    [Column("nombre")]
    [StringLength(60)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [Column("email")]
    [StringLength(100)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [Column("passwordHash")]
    [StringLength(255)]
    [Unicode(false)]
    public string PasswordHash { get; set; } = null!;

    [Column("fechaRegistro", TypeName = "datetime")]
    public DateTime FechaRegistro { get; set; }

    [Column("activo")]
    public bool Activo { get; set; }
}
