using CatalogoMercado.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CatalogoApi.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }
        public void OnException(ExceptionContext context)
        {
            var (statusCode, problem) = context.Exception switch
            {
                NotFoundException ex => (StatusCodes.Status404NotFound, new ProblemDetails
                {
                    Title = "Recurso não encontrado",
                    Detail = ex.Message,
                    Status = StatusCodes.Status404NotFound
                }),

                ValidationException ex => (StatusCodes.Status422UnprocessableEntity, new ValidationProblemDetails(
                    ex.Errors.ToDictionary(e => e.Key, e => e.Value))
                {
                    Title = "Erro de validação",
                    Detail = ex.Message,
                    Status = StatusCodes.Status422UnprocessableEntity
                }),

                _ => (StatusCodes.Status500InternalServerError, new ProblemDetails
                {

                    Title = "Erro interno do servidor",
                    Detail = "Ocorreu um erro inesperado. Tente novamente mais tarde.",
                    Status = StatusCodes.Status500InternalServerError
                })
            };

            // Loga erro interno com stack trace; domínio apenas como warning
            if (context.Exception is DomainException)
                _logger.LogWarning(context.Exception, "Exceção de domínio: {Message}", context.Exception.Message);
            else
                _logger.LogError(context.Exception, "Exceção não tratada: {Message}", context.Exception.Message);

            problem.Instance = context.HttpContext.Request.Path;
            problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

            context.Result = new ObjectResult(problem) { StatusCode = statusCode };
            context.ExceptionHandled = true;
        }
    }
}
