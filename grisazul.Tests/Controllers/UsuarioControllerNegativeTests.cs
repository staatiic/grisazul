using System.Threading.Tasks;
using grisazul.Controllers;
using grisazul.Data;
using grisazul.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NUnit.Framework;

namespace grisazul.Tests.Controllers;

public class UsuarioControllerNegativeTests
{
    private ApplicationDbContext _context = null!;

    [SetUp]
    public void SetUp()
    {
        _context = TestInfrastructure.CreateInMemoryContext();
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private static UsuarioController CreateController(ApplicationDbContext context)
    {
        var controller = new UsuarioController(context);
        var httpContext = new DefaultHttpContext
        {
            Session = new DummySession()
        };
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
        controller.TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider());
        return controller;
    }

    [Test]
    public async Task Login_DatosIncompletos_MuestraMensajeError()
    {
        var controller = CreateController(_context);

        var result = await controller.Login(new Usuario { Correo = "", Contraseña = "" });

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        Assert.That(controller.TempData["Mensaje"], Is.EqualTo("Por favor, completa todos los campos"));
    }

    [Test]
    public async Task Login_CredencialesIncorrectas_MuestraMensajeError()
    {
        var controller = CreateController(_context);

        var result = await controller.Login(new Usuario { Correo = "x@galletas.com", Contraseña = "123" });

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        Assert.That(controller.TempData["Mensaje"], Is.EqualTo("Correo o contraseña incorrectos"));
    }

    [Test]
    public async Task Login_CorreoValidoContraseñaVacia_MarcaCamposIncompletos()
    {
        var controller = CreateController(_context);

        var result = await controller.Login(new Usuario { Correo = "cliente@galletas.com", Contraseña = "" });

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        Assert.That(controller.TempData["Mensaje"], Is.EqualTo("Por favor, completa todos los campos"));
    }

    [Test]
    public async Task Login_UsuarioInactivo_MuestraMensajeError()
    {
        // Usuario existe pero con Estado = false (desactivado)
        _context.Usuarios.Add(new Usuario
        {
            Nombre = "Bloqueado",
            Apellido = "Cookie",
            Correo = "bloqueado@galletas.com",
            Contraseña = "hash",
            Telefono = "5559999999",
            Rol = "Cliente",
            Estado = false
        });
        await _context.SaveChangesAsync();

        var controller = CreateController(_context);

        var result = await controller.Login(new Usuario
        {
            Correo = "bloqueado@galletas.com",
            Contraseña = "cualquier"
        });

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        Assert.That(controller.TempData["Mensaje"], Is.EqualTo("Correo o contraseña incorrectos"));
    }
}


