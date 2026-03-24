namespace DL
{
    public class Producto
    {
        private static readonly HttpClient _clienteHttp = new HttpClient
        {
            BaseAddress = new Uri("https://fakestoreapi.com/")
        };

        public static string ObtenerRespuesta(string endpoint)
        {
            HttpResponseMessage respuesta = _clienteHttp
                .GetAsync(endpoint)
                .GetAwaiter()
                .GetResult();

            if (!respuesta.IsSuccessStatusCode)
                throw new HttpRequestException(
                    $"Error al consumir la API. Status: {respuesta.StatusCode}");

            string json = respuesta.Content
                .ReadAsStringAsync()
                .GetAwaiter()
                .GetResult();

            return json;
        }

    }
}
