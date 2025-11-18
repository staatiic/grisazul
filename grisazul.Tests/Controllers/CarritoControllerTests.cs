using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using grisazul.Data;
using grisazul.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace grisazul.Tests.Controllers;

public class CarritoControllerTests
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

    // Casos de éxito / flujo normal

    [Test]
    public async Task Index_ClienteSinCarrito_DevuelveVistaSinCarrito()
    {
        var controller = TestInfrastructure.CreateCarritoController(_context);

        var result = await controller.Index();

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        Assert.That(view!.Model, Is.Null);
    }

    [Test]
    public async Task Index_ClienteConCarrito_DevuelveCarritoConItems()
    {
        var usuarioId = 1;
        var carrito = new Carrito
        {
            IdUsuario = usuarioId,
            Items = new List<ItemCarrito>
            {
                new ItemCarrito
                {
                    IdProducto = 10,
                    Cantidad = 2,
                    PrecioUnitarioAlMomento = 100
                }
            }
        };

        _context.Carritos.Add(carrito);
        await _context.SaveChangesAsync();

        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId);

        var result = await controller.Index();

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        var modelo = view!.Model as Carrito;
        Assert.That(modelo, Is.Not.Null);
        Assert.That(modelo!.Items.Count, Is.EqualTo(1));
    }

    [Test]
    public async Task AjustarCantidad_AgregaNuevoItem_RespetaStock()
    {
        _context.Productos.Add(new Producto
        {
            IdProducto = 1,
            Nombre = "Producto",
            Precio = 50,
            Stock = 3
        });
        await _context.SaveChangesAsync();

        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId: 1);

        var result = await controller.Agregar(1);

        Assert.That(result, Is.TypeOf<RedirectToActionResult>());

        var carrito = _context.Carritos
            .Include(c => c.Items)
            .FirstOrDefault(c => c.IdUsuario == 1);

        Assert.That(carrito, Is.Not.Null);
        var item = carrito!.Items.Single();
        Assert.That(item.Cantidad, Is.EqualTo(1));
        Assert.That(item.PrecioUnitarioAlMomento, Is.EqualTo(50));
    }

    [Test]
    public async Task AjustarCantidad_NoSuperaStockDisponible()
    {
        _context.Productos.Add(new Producto
        {
            IdProducto = 1,
            Nombre = "Producto",
            Precio = 100,
            Stock = 2
        });
        await _context.SaveChangesAsync();

        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId: 1);

        await controller.Agregar(1);
        await controller.Incrementar(1);
        await controller.Incrementar(1);

        var carrito = _context.Carritos
            .Include(c => c.Items)
            .FirstOrDefault(c => c.IdUsuario == 1);

        Assert.That(carrito, Is.Not.Null);
        var item = carrito!.Items.Single();
        Assert.That(item.Cantidad, Is.EqualTo(2));
    }

    [Test]
    public async Task AjustarCantidad_DisminuirHastaCero_EliminaItem()
    {
        _context.Productos.Add(new Producto
        {
            IdProducto = 1,
            Nombre = "Producto",
            Precio = 10,
            Stock = 10
        });
        await _context.SaveChangesAsync();

        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId: 1);

        await controller.Agregar(1);
        await controller.Disminuir(1);

        var carrito = _context.Carritos
            .Include(c => c.Items)
            .FirstOrDefault(c => c.IdUsuario == 1);

        Assert.That(carrito, Is.Not.Null);
        Assert.That(carrito!.Items.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task Eliminar_ProductoExistente_LoEliminaDelCarrito()
    {
        var usuarioId = 1;
        var carrito = new Carrito
        {
            IdUsuario = usuarioId,
            Items = new List<ItemCarrito>
            {
                new ItemCarrito
                {
                    IdProducto = 5,
                    Cantidad = 1,
                    PrecioUnitarioAlMomento = 20
                }
            }
        };

        _context.Carritos.Add(carrito);
        await _context.SaveChangesAsync();

        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId);

        var result = await controller.Eliminar(5);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Index"));
        Assert.That(controller.TempData["MensajeCarrito"], Is.EqualTo("Producto eliminado del carrito."));

        var carritoDb = _context.Carritos
            .Include(c => c.Items)
            .First(c => c.IdUsuario == usuarioId);

        Assert.That(carritoDb.Items.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task Index_ClienteVeBanderaEsAdminEnFalse()
    {
        var controller = TestInfrastructure.CreateCarritoController(_context, usuarioId: 1, rol: "Cliente");

        var result = await controller.Index();

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        Assert.That(controller.ViewBag.EsAdmin, Is.False);
    }
}


