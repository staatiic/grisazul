using System.Threading.Tasks;
using grisazul.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NUnit.Framework;

namespace grisazul.Tests.Filters;

public class RequireRoleAttributeTests
{
    private static ActionExecutingContext CreateContext(int? usuarioId, string? rol)
    {
        var httpContext = new DefaultHttpContext
        {
            Session = new DummySession()
        };

        if (usuarioId.HasValue)
        {
            httpContext.Session.SetInt32("UsuarioId", usuarioId.Value);
        }

        if (rol is not null)
        {
            httpContext.Session.SetString("UsuarioRol", rol);
        }

        var controller = new TestController
        {
            TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider())
        };

        var actionContext = new ActionContext(
            httpContext,
            new Microsoft.AspNetCore.Routing.RouteData(),
            new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor(),
            new Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary());

        return new ActionExecutingContext(
            actionContext,
            new System.Collections.Generic.List<IFilterMetadata>(),
            new System.Collections.Generic.Dictionary<string, object?>(),
            controller);
    }

    [Test]
    public void WithoutSession_RedirectsToLogin()
    {
        var filter = new RequireRoleAttribute("Administrador");
        var context = CreateContext(usuarioId: null, rol: null);

        filter.OnActionExecuting(context);

        var redirect = context.Result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Login"));
        Assert.That(redirect.ControllerName, Is.EqualTo("Usuario"));
    }

    [Test]
    public void WithWrongRole_RedirectsToProductoIndex_AndSetsTempData()
    {
        var filter = new RequireRoleAttribute("Administrador");
        var context = CreateContext(usuarioId: 1, rol: "Cliente");

        filter.OnActionExecuting(context);

        var redirect = context.Result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Index"));
        Assert.That(redirect.ControllerName, Is.EqualTo("Producto"));

        var controller = (TestController)context.Controller;
        Assert.That(controller.TempData["Error"], Is.EqualTo("No tienes permisos para acceder a esta sección."));
    }
}

/// <summary>
/// Controlador concreto mínimo para pruebas del filtro RequireRoleAttribute.
/// </summary>
public class TestController : Controller
{
}


