using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using grisazul.Models;

namespace grisazul.Notificaciones
{
    public static class PedidoNotificador
    {
        public static async Task EnviarConfirmacionWhatsAppAsync(Pedido pedido)
        {
            if (pedido?.Usuario == null)
            {
                return;
            }

            await EnviarWhatsAppAsync(pedido);
        }

        private static async Task EnviarWhatsAppAsync(Pedido pedido)
        {
            var usuario = pedido.Usuario;
            if (usuario == null)
            {
                return;
            }

            var telefonoRaw = usuario.Telefono ?? string.Empty;
            var telefonoDigits = new string(telefonoRaw.Where(char.IsDigit).ToArray());

            if (string.IsNullOrWhiteSpace(telefonoDigits))
            {
                Console.WriteLine($"[WhatsApp] Pedido #{pedido.IdPedido} no tiene teléfono disponible.");
                return;
            }

            var numeroE164 = telefonoDigits.StartsWith("52", StringComparison.Ordinal)
                ? $"+{telefonoDigits}"
                : $"+52{telefonoDigits}";

            var accountSid = Environment.GetEnvironmentVariable("TWILIO_ACCOUNT_SID");
            var authToken = Environment.GetEnvironmentVariable("TWILIO_AUTH_TOKEN");
            var fromWhatsApp = Environment.GetEnvironmentVariable("TWILIO_WHATSAPP_FROM");

            if (string.IsNullOrWhiteSpace(accountSid) || string.IsNullOrWhiteSpace(authToken) || string.IsNullOrWhiteSpace(fromWhatsApp))
            {
                Console.WriteLine("[WhatsApp] Falta configurar TWILIO_ACCOUNT_SID, TWILIO_AUTH_TOKEN o TWILIO_WHATSAPP_FROM.");
                return;
            }

            var body = $"Hola {usuario.Nombre}, tu pedido #{pedido.IdPedido} está confirmado.";

            try
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://api.twilio.com/") };
                var request = new HttpRequestMessage(HttpMethod.Post, $"2010-04-01/Accounts/{accountSid}/Messages.json")
                {
                    Content = new FormUrlEncodedContent(new System.Collections.Generic.Dictionary<string, string>
                    {
                        {"From", fromWhatsApp.StartsWith("whatsapp:", StringComparison.OrdinalIgnoreCase) ? fromWhatsApp : $"whatsapp:{fromWhatsApp}"},
                        {"To", $"whatsapp:{numeroE164}"},
                        {"Body", body}
                    })
                };

                var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{accountSid}:{authToken}"));
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);

                using var response = await client.SendAsync(request);
                Console.WriteLine($"[WhatsApp] Pedido #{pedido.IdPedido} -> {numeroE164}, status {response.StatusCode}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WhatsApp] Error al enviar pedido #{pedido.IdPedido}: {ex.Message}");
            }
        }
    }
}
