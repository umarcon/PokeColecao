using System.Net;
using System.Text;

namespace PokeColecao.Infrastructure.Tests
{
    public class HandlerFalso : HttpMessageHandler
    {
        private readonly string _json;

        public HandlerFalso(string json)
        {
            _json = json;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var resposta = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(_json, Encoding.UTF8, "application/json")
            };

            return Task.FromResult(resposta);
        }
    }
}