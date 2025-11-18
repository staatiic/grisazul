using System.Collections.Generic;
using System.Threading.Tasks;
using grisazul.Data;
using grisazul.Models;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace grisazul.Tests.Controllers;

public class CarritoControllerNegativeTests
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

    // Casos de error / caminos negativos

    [Test]
    public async Task Index_SinUsuario_RedireccionaALogin()
    {
        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId: null);

        var result = await controller.Index();

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Login"));
        Assert.That(redirect.ControllerName, Is.EqualTo("Usuario"));
    }

    [Test]
    public async Task Index_Administrador_RedireccionaAPedidos()
    {
        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId: 1, rol: "Administrador");

        var result = await controller.Index();

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Index"));
        Assert.That(redirect.ControllerName, Is.EqualTo("Pedido"));
        Assert.That(controller.TempData["Error"], Is.Not.Null);
    }

    [Test]
    public async Task Agregar_Administrador_NoPermiteModificarCarrito()
    {
        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId: 1, rol: "Administrador");

        var result = await controller.Agregar(1);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ControllerName, Is.EqualTo("Pedido"));
        Assert.That(controller.TempData["Error"], Is.Not.Null);
    }

    [Test]
    public async Task AjustarCantidad_SinUsuario_SolicitaLogin()
    {
        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId: null);

        var result = await controller.Agregar(1);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Login"));
        Assert.That(redirect.ControllerName, Is.EqualTo("Usuario"));
    }

    [Test]
    public async Task AjustarCantidad_ProductoInexistente_EstableceError()
    {
        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId: 1);

        var result = await controller.Agregar(999);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Index"));
        Assert.That(controller.TempData["ErrorCarrito"], Is.Not.Null);
    }

    [Test]
    public async Task AjustarCantidad_SinStock_NoPermiteAgregar()
    {
        _context.Productos.Add(new Producto
        {
            IdProducto = 1,
            Nombre = "Producto sin stock",
            Precio = 10,
            Stock = 0
        });
        await _context.SaveChangesAsync();

        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId: 1);

        var result = await controller.Agregar(1);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Index"));
        Assert.That(controller.TempData["ErrorCarrito"], Is.EqualTo("Este producto está agotado en este momento."));
    }

    [Test]
    public async Task Eliminar_SinCarrito_MarcaError()
    {
        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId: 1);

        var result = await controller.Eliminar(1);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Index"));
        Assert.That(controller.TempData["ErrorCarrito"], Is.EqualTo("No encontramos tu carrito."));
    }

    [Test]
    public async Task Eliminar_ProductoNoEnCarrito_MarcaError()
    {
        var usuarioId = 1;
        _context.Carritos.Add(new Models.Carrito
        {
            IdUsuario = usuarioId,
            Items = new List<ItemCarrito>()
        });
        await _context.SaveChangesAsync();

        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId);

        var result = await controller.Eliminar(99);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Index"));
        Assert.That(controller.TempData["ErrorCarrito"], Is.EqualTo("El producto no está en tu carrito."));
    }
}


