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

public class MetodoPagoControllerTests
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

    private static MetodoPagoController CreateController(ApplicationDbContext context)
    {
        var controller = new MetodoPagoController(context);
        // Necesario para que TempData no sea nulo cuando se setea el mensaje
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
    public async Task Index_SinFiltro_DevuelveMetodosOrdenados()
    {
        _context.MetodosPago.AddRange(
            new MetodoPago { Nombre = "Efectivo", Descripcion = "Pago al recibir las galletas" },
            new MetodoPago { Nombre = "Tarjeta", Descripcion = "Pago con tarjeta" });
        await _context.SaveChangesAsync();

        var controller = CreateController(_context);

        var result = await controller.Index(null);

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        var metodos = view!.Model as System.Collections.Generic.List<MetodoPago>;
        Assert.That(metodos, Is.Not.Null);
        Assert.That(metodos!.First().Nombre, Is.EqualTo("Efectivo")); // orden alfabético
    }

    [Test]
    public async Task Create_MetodoValido_LoGuardaYRedirige()
    {
        var controller = CreateController(_context);

        // Simular estado de ModelState válido
        controller.ModelState.Clear();

        var metodo = new MetodoPago { Nombre = "Transferencia", Descripcion = "Transferencia bancaria para galletas" };

        var result = await controller.Create(metodo);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Index"));
        Assert.That(_context.MetodosPago.Count(), Is.EqualTo(1));
    }

    [Test]
    public async Task Index_ConBusqueda_FiltraPorNombre()
    {
        _context.MetodosPago.AddRange(
            new MetodoPago { Nombre = "Efectivo", Descripcion = "Pago al recibir las galletas" },
            new MetodoPago { Nombre = "Tarjeta", Descripcion = "Pago con tarjeta" });
        await _context.SaveChangesAsync();

        var controller = CreateController(_context);

        var result = await controller.Index("tarj");

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        var metodos = view!.Model as System.Collections.Generic.List<MetodoPago>;
        Assert.That(metodos, Is.Not.Null);
        Assert.That(metodos!.Single().Nombre, Is.EqualTo("Tarjeta"));
    }

    [Test]
    public async Task Create_NombreDuplicado_RegresaVistaConError()
    {
        _context.MetodosPago.Add(new MetodoPago { Nombre = "Efectivo", Descripcion = "Pago al recibir" });
        await _context.SaveChangesAsync();

        var controller = CreateController(_context);

        var metodo = new MetodoPago { Nombre = "Efectivo", Descripcion = "Otro" };

        var result = await controller.Create(metodo);

        var view = result as ViewResult;
        Assert.That(view, Is.Not.Null);
        Assert.That(controller.ModelState[nameof(MetodoPago.Nombre)]!.Errors, Is.Not.Empty);
    }
}


