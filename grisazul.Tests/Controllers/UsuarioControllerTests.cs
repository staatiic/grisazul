using System.Linq;
using System.Threading.Tasks;
using grisazul.Controllers;
using grisazul.Data;
using grisazul.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace grisazul.Tests.Controllers;

public class UsuarioControllerTests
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
    public async Task Registro_UsuarioNuevo_GuardaComoClienteActivo()
    {
        var controller = CreateController(_context);

        var usuario = new Usuario
        {
            Nombre = "Cliente de galletas",
            Apellido = "Cookie",
            Correo = "cliente@galletas.com",
            Contraseña = "galleta123",
            Telefono = "5551234567"
        };

        var result = await controller.Registro(usuario);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Login"));

        var usuarioGuardado = _context.Usuarios.Single();
        Assert.That(usuarioGuardado.Rol, Is.EqualTo("Cliente"));
        Assert.That(usuarioGuardado.Estado, Is.True);
        Assert.That(usuarioGuardado.Contraseña, Is.Not.EqualTo("galleta123")); // debe estar hasheada
    }

    [Test]
    public async Task Registro_CorreoDuplicado_NoGuardaYMarcaMensaje()
    {
        _context.Usuarios.Add(new Usuario
        {
            Nombre = "Otro",
            Apellido = "Cookie",
            Correo = "repetido@galletas.com",
            Contraseña = "hash",
            Telefono = "5551234567",
            Rol = "Cliente",
            Estado = true
        });
        await _context.SaveChangesAsync();

        var controller = CreateController(_context);

        var usuario = new Usuario
        {
            Nombre = "Nuevo",
            Correo = "repetido@galletas.com",
            Contraseña = "galleta123"
        };

        var result = await controller.Registro(usuario);

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        Assert.That(_context.Usuarios.Count(), Is.EqualTo(1)); // no se agregó
        Assert.That(controller.TempData["Mensaje"], Is.EqualTo("Este correo ya está registrado"));
    }

    [Test]
    public async Task Login_AdminRedirigeACategoria()
    {
        var usuario = new Usuario
        {
            Nombre = "Admin Galletas",
            Apellido = "Boss",
            Correo = "admin@galletas.com",
            Contraseña = "admin123",
            Telefono = "5550000000",
            Rol = "Administrador",
            Estado = true
        };
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        var controller = CreateController(_context);

        var modeloLogin = new Usuario
        {
            Correo = usuario.Correo,
            Contraseña = "admin123"
        };

        var result = await controller.Login(modeloLogin);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ControllerName, Is.EqualTo("Categoria"));
    }

    [Test]
    public async Task Login_ClienteRedirigeAPerfil()
    {
        var usuario = new Usuario
        {
            Nombre = "Cliente",
            Apellido = "Cookie",
            Correo = "cliente@galletas.com",
            Contraseña = "cliente123",
            Telefono = "5551111111",
            Rol = "Cliente",
            Estado = true
        };
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        var controller = CreateController(_context);

        var modeloLogin = new Usuario
        {
            Correo = usuario.Correo,
            Contraseña = "cliente123"
        };

        var result = await controller.Login(modeloLogin);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ControllerName, Is.EqualTo("Perfil"));
    }

    [Test]
    public void Login_Get_ConAdminEnSesion_RedireccionaACategoria()
    {
        var controller = CreateController(_context);
        controller.HttpContext.Session.SetInt32("UsuarioId", 1);
        controller.HttpContext.Session.SetString("UsuarioRol", "Administrador");

        var result = controller.Login();

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ControllerName, Is.EqualTo("Categoria"));
    }

    [Test]
    public void Login_Get_ConClienteEnSesion_RedireccionaAPerfil()
    {
        var controller = CreateController(_context);
        controller.HttpContext.Session.SetInt32("UsuarioId", 1);
        controller.HttpContext.Session.SetString("UsuarioRol", "Cliente");

        var result = controller.Login();

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ControllerName, Is.EqualTo("Perfil"));
    }

    [Test]
    public void Logout_LimpiaSesionYRedireccionaALogin()
    {
        var controller = CreateController(_context);
        controller.HttpContext.Session.SetInt32("UsuarioId", 1);

        var result = controller.Logout();

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Login"));
        Assert.That(controller.HttpContext.Session.Keys, Is.Empty);
    }
}


