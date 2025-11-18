using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using grisazul.Controllers;
using grisazul.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace grisazul.Tests;

/// <summary>
/// Utilidades compartidas para los tests (contexto en memoria, HttpContext, TempData, etc.).
/// </summary>
public static class TestInfrastructure
{
    public static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    public static CarritoController CreateCarritoController(
        ApplicationDbContext context,
        int? usuarioId = 1,
        string? rol = "Cliente")
    {
        var controller = new CarritoController(context);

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

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
        controller.TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider());

        return controller;
    }
}

/// <summary>
/// Implementación mínima de ISession para usar en los tests de controladores.
/// </summary>
public class DummySession : ISession
{
    private readonly Dictionary<string, byte[]> _store = new();

    public IEnumerable<string> Keys => _store.Keys;

    public string Id { get; } = Guid.NewGuid().ToString();

    public bool IsAvailable => true;

    public void Clear() => _store.Clear();

    public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    public void Remove(string key) => _store.Remove(key);

    public void Set(string key, byte[] value) => _store[key] = value;

    public bool TryGetValue(string key, out byte[]? value) => _store.TryGetValue(key, out value);
}

/// <summary>
/// Proveedor de TempData en memoria para pruebas unitarias.
/// </summary>
public class FakeTempDataProvider : ITempDataProvider
{
    private readonly Dictionary<string, object?> _data = new();

    public IDictionary<string, object?> LoadTempData(HttpContext context) => new Dictionary<string, object?>(_data);

    public void SaveTempData(HttpContext context, IDictionary<string, object?> values)
    {
        _data.Clear();
        foreach (var kv in values)
        {
            _data[kv.Key] = kv.Value;
        }
    }
}


