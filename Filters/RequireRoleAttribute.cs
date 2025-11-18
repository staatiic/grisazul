using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace grisazul.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequireRoleAttribute : ActionFilterAttribute
    {
        private readonly string[] _rolesPermitidos;

        public RequireRoleAttribute(params string[] rolesPermitidos)
        {
            _rolesPermitidos = rolesPermitidos ?? Array.Empty<string>();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var httpContext = context.HttpContext;
            var session = httpContext.Session;

            var usuarioId = session.GetInt32("UsuarioId");
            var rol = session.GetString("UsuarioRol");

            if (!usuarioId.HasValue || string.IsNullOrEmpty(rol))
            {
                context.Result = new RedirectToActionResult("Login", "Usuario", null);
                return;
            }

            if (_rolesPermitidos.Length > 0 && !_rolesPermitidos.Contains(rol))
            {
                if (context.Controller is Controller controller)
                {
                    controller.TempData["Error"] = "No tienes permisos para acceder a esta sección.";
                }

                    context.Result = new RedirectToActionResult("Index", "Producto", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}

