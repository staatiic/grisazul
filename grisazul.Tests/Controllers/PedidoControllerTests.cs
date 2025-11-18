using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using grisazul.Controllers;
using grisazul.Data;
using grisazul.Models;
using grisazul.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace grisazul.Tests.Controllers;

public class PedidoControllerTests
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
    public async Task Index_ClienteAutenticado_RegresaVistaConLista()
    {
        // No hace falta poblar la BD, solo verificar que para un cliente logueado
        // la acción devuelve una vista con una lista de pedidos (aunque esté vacía).
        var controller = CreateController(_context, usuarioId: 1, rol: "Cliente");

        var result = await controller.Index();

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        Assert.That(view!.Model, Is.TypeOf<List<Pedido>>());
    }

    [Test]
    public async Task Confirmar_ClienteSinDireccion_RedireccionaAPerfil()
    {
        var usuarioId = 1;
        // Carrito con galletas
        var producto = new Producto { IdProducto = 1, Nombre = "Galletas choco", Precio = 50, Stock = 10 };
        _context.Productos.Add(producto);
        var carrito = new Carrito
        {
            IdUsuario = usuarioId,
            Items = new List<ItemCarrito>
            {
                new ItemCarrito
                {
                    IdProducto = 1,
                    Cantidad = 2,
                    PrecioUnitarioAlMomento = 50
                }
            }
        };
        _context.Carritos.Add(carrito);
        await _context.SaveChangesAsync();

        var controller = CreateController(_context, usuarioId, "Cliente");

        var result = await controller.Confirmar();

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ControllerName, Is.EqualTo("Perfil"));
    }

    [Test]
    public async Task Index_AdministradorPuedeVerListaDePedidos()
    {
        _context.Pedidos.AddRange(
            new Pedido { IdUsuario = 1, Fecha = DateTime.UtcNow, Total = 100, Estado = "pendiente", IdMetodo = 1 },
            new Pedido { IdUsuario = 2, Fecha = DateTime.UtcNow, Total = 200, Estado = "pendiente", IdMetodo = 1 }
        );
        await _context.SaveChangesAsync();

        var controller = CreateController(_context, usuarioId: 99, rol: "Administrador");

        var result = await controller.Index();

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        var pedidos = view!.Model as List<Pedido>;
        Assert.That(pedidos, Is.Not.Null);
        Assert.That(controller.ViewBag.EsAdmin, Is.True);
    }

    [Test]
    public void Exito_ColocaIdEnViewBag_YDevuelveVista()
    {
        var controller = CreateController(_context, usuarioId: 1, rol: "Cliente");

        var result = controller.Exito(42);

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        Assert.That(controller.ViewBag.IdPedido, Is.EqualTo(42));
    }
}


