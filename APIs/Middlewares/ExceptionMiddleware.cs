using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Services.Exceptions;

namespace APIs.Middlewares;



public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IHostEnvironment _env;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IProblemDetailsService _problemDetailsService;
    
    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger,
                                IHostEnvironment env ,IProblemDetailsService problemDetailsService)
    {
        _next = next;
        _logger = logger;
        _env = env;
        _problemDetailsService = problemDetailsService;

    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next.Invoke(context);
        }
        catch (Exception e)
        {
            _logger.LogError(e, e.Message);
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/problem+json";
             
            if (e is not ResultException )
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                
            }
            
             var problemDetails = e is ResultException exception
                 ? new ProblemDetails()
                 { 
                    // Type = nameof(exception.StatusCode),
                     Status = exception.StatusCode,
                     Title =  exception.Error,
                     Detail = exception.Message,
                 }
                 : new ProblemDetails()
                 {
                    // Type   = "Server Error",
                     Status = StatusCodes.Status500InternalServerError,
                     Title  = e.Message,
                     Detail = _env.IsDevelopment() ? e.StackTrace.ToString():null,
                     
                     
                 };
             
            
           var problemDetailsContext = new ProblemDetailsContext
            {
                HttpContext = context,
                ProblemDetails = problemDetails
            };
           
           

           await _problemDetailsService.WriteAsync(problemDetailsContext);

        }
    }
}