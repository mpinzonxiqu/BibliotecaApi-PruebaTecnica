# Proyecto BibliotecaMVC

Este proyecto consiste en una aplicación ASP.NET MVC que implementa un sistema de gestión de **Libros**, **Usuarios** y **Publicaciones**, cumpliendo con los requerimientos de creación de modelos, controladores, vistas, validaciones y persistencia de datos.

---

## Estructura del Proyecto

```
BibliotecaMVC/
│
├── Controllers/
│   ├── LibrosController.cs
│   ├── UsuariosController.cs
│   └── PublicacionesController.cs
│
├── Models/
│   ├── Libro.cs
│   ├── Usuario.cs
│   └── Publicacion.cs
│
├── Views/
│   ├── Libros/
│   │   ├── Index.cshtml
│   │   └── Create.cshtml
│   ├── Usuarios/
│   │   ├── Index.cshtml
│   │   └── Create.cshtml
│   └── Publicaciones/
│       ├── Index.cshtml
│       └── Create.cshtml
│
├── App_Data/
│   └── (BD local si se usa EF con SQL Server)
│
├── Global.asax.cs (configuración de rutas)
├── web.config
└── BibliotecaMVC.csproj
```

---

##  Tecnologías utilizadas

* ASP.NET MVC 5 / ASP.NET Core MVC
* C#
* Entity Framework (Code First o Database First)
* SQL Server (archivo `.bak` para restauración)
* Bootstrap para estilos de formularios

---

## Modelos

### Libro.cs

```csharp
public class Libro
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Titulo { get; set; }

    [Required]
    [StringLength(150)]
    public string Autor { get; set; }

    public decimal Precio { get; set; }
    public int Stock { get; set; }
}
```

### Usuario.cs

```csharp
public class Usuario
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }
}
```

### Publicacion.cs

```csharp
public class Publicacion
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Titulo { get; set; }

    [Required]
    public string Contenido { get; set; }

    public DateTime FechaPublicacion { get; set; }

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; }
}
```

---

##  Base de Datos (Tablas SQL)

* **Usuarios**: `Id`, `Nombre`, `Email`
* **Libros**: `Id`, `Titulo`, `Autor`, `Precio`, `Stock`
* **Publicaciones**: `Id`, `Titulo`, `Contenido`, `FechaPublicacion`, `UsuarioId`

Relaciones:

* `Publicaciones.UsuarioId` → FK referencia a `Usuarios.Id`

El entregable incluye archivo `.bak` de SQL Server.

---

## 🔄 Flujo del Sistema

1. **LibrosController**: Maneja acciones `Index` (listado) y `Create` (crear libro con validaciones).
2. **UsuariosController**: Gestión de usuarios con validaciones de email único.
3. **PublicacionesController**: Permite crear publicaciones asociadas a un usuario.
4. **Validaciones de Formularios**: Usando DataAnnotations y Bootstrap.

---

## ▶️ Ejecución del proyecto

1. Restaurar la base de datos usando el archivo `.bak` en SQL Server.
2. Configurar la cadena de conexión en `web.config`:

```xml
<connectionStrings>
  <add name="DefaultConnection" connectionString="Data Source=.;Initial Catalog=BibliotecaDB;Integrated Security=True" providerName="System.Data.SqlClient" />
</connectionStrings>
```

