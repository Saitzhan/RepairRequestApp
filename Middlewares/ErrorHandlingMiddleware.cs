using System.Net; //содержит коды ответов HTTP 200, 400, 500 и т.д.)
using System.Text.Json; //Нужен для превращения С# обьектов в JSON
using Microsoft.AspNetCore.Http; //базовые типы ASP:NET для работы с запросами

namespace RepairRequestApp.Middlewares
{
    //Этот класс будет перехватывать любые ошибки в приложении
    // и возвращать человеку (или Swagger) аккуратный JSON вместо "Internal Server Error"
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        
        //конструктор принимает следующий компонент конвейр
        public ErrorHandlingMiddleware (RequestDelegate next)
        {
            _next = next;
        }

        //Этот метод вызывает на каждом методе HTTP-запрос
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                //Пробуем вызвать следующий middleware(или контроллер)
                await _next(context);
            }
            catch (Exception ex) {
                //Если где то в коде выброситься исключение оно попадет сюда
            }
        }

        //Отдельный метод формирует красивый JSON ответ об ошибке
        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var response = new
            {
                status = (int)HttpStatusCode.InternalServerError,
                message = ex.Message
            };
            //Превращаем его в JSON
            var payload=JsonSerializer.Serialize(response);

            //Настараиваем ответ
            context.Response.ContentType = "application/json"; //Тип JSON
            context.Response.StatusCode= (int)HttpStatusCode.InternalServerError; //Статус - 500

            //Отправляем клиенту JSON
            return context.Response.WriteAsJsonAsync(payload);
        }
    }

}
