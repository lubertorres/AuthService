namespace AuthService.Common
{
    public class ApiResponse
    {
        public int CodigoRespuesta { get; set; }
        public string Mensaje { get; set; }
        public object? Data { get; set; }

        public int CodigoRespuestaHttp { get; set; } = 200;

        public static ApiResponse Ok(string mensaje, object? data = null)
            => new ApiResponse { CodigoRespuesta = 0, Mensaje = mensaje, Data = data, CodigoRespuestaHttp = 200 };

        public static ApiResponse Error(string mensaje, int codigo = 1, int http = 400)
            => new ApiResponse { CodigoRespuesta = codigo, Mensaje = mensaje, CodigoRespuestaHttp = http };
    }
}
