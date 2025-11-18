using System.Collections.Generic;
using System.Threading.Tasks;
using grisazul.Controllers;
using grisazul.Data;
using grisazul.Models;
using grisazul.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NUnit.Framework;

namespace grisazul.Tests.Controllers;

public class PedidoControllerNegativeTests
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

    private static PedidoController CreateController(ApplicationDbContext context, int? usuarioId = 1, string rol = "Cliente")
    {
        var controller = new PedidoController(context);
        var httpContext = new DefaultHttpContext
        {
            Session = new DummySession()
        };
        if (usuarioId.HasValue)
        {
            httpContext.Session.SetInt32("UsuarioId", usuarioId.Value);
        }
        httpContext.Session.SetString("UsuarioRol", rol);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
        controller.TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider());
        return controller;
    }

    [Test]
    public async Task Crear_SinUsuario_RedireccionaALogin()
    {
        var controller = CreateController(_context, usuarioId: null);

        var result = await controller.Crear(new ConfirmarPedidoViewModel());

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Login"));
        Assert.That(redirect.ControllerName, Is.EqualTo("Usuario"));
    }

    [Test]
    public async Task Crear_SinProductosEnCarrito_RedireccionaACarritoConError()
    {
        var usuarioId = 1;
        var controller = CreateController(_context, usuarioId);

        var result = await controller.Crear(new ConfirmarPedidoViewModel());

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ControllerName, Is.EqualTo("Carrito"));
        Assert.That(controller.TempData["ErrorCarrito"], Is.EqualTo("Tu carrito está vacío."));
    }

    [Test]
    public async Task Confirmar_ComoAdministrador_RedireccionaAIndexConError()
    {
        var controller = CreateController(_context, usuarioId: 1, rol: "Administrador");

        var result = await controller.Confirmar();

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Index"));
        Assert.That(controller.TempData["Error"], Is.EqualTo("Los administradores solo pueden visualizar pedidos."));
    }

    [Test]
    public async Task Confirmar_SinUsuario_RedireccionaALogin()
    {
        var controller = CreateController(_context, usuarioId: null);

        var result = await controller.Confirmar();

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Login"));
        Assert.That(redirect.ControllerName, Is.EqualTo("Usuario"));
    }
}


